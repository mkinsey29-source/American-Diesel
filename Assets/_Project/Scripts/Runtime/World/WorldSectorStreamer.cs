using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.World
{
    /// <summary>
    /// Streams 1 km x 1 km sectors of the 16 km x 16 km Pacific Northwest twin-metro corridor
    /// (Harbor City Metro <-> Rural Towns, Logging Mountains, Quarry & Farms <-> Cascade Falls Metro)
    /// dynamically around the player using PlatformQualityProfile (Steam PC vs. Android Tablet).
    /// </summary>
    public class WorldSectorStreamer : MonoBehaviour
    {
        [SerializeField] private Transform playerAnchor;
        [SerializeField] private TargetPlatformTier platformTier = TargetPlatformTier.AndroidTabletFlagship;

        private readonly Dictionary<WorldSectorCoord, WorldSectorDescriptor> _blueprintLookup =
            new Dictionary<WorldSectorCoord, WorldSectorDescriptor>();
        private readonly Dictionary<WorldSectorCoord, GameObject> _loadedSectorRoots =
            new Dictionary<WorldSectorCoord, GameObject>();

        private PlatformQualityProfile _activeProfile;
        private WorldSectorCoord _lastPlayerSector;
        private string _currentSectorLabel = "Harbor City — Company HQ Yard & Industrial Belt";
        private Shader _litShader;
        private Material _metroGroundMat;
        private Material _quarryGroundMat;
        private Material _ruralGroundMat;
        private Material _highwayRoadMat;

        public PlatformQualityProfile ActiveProfile => _activeProfile;
        public string CurrentSectorLabel => _currentSectorLabel;
        public int LoadedSectorCount => _loadedSectorRoots.Count;

        public void Initialize(Transform anchor, TargetPlatformTier? overrideTier = null)
        {
            playerAnchor = anchor;
            _litShader = AmericanDiesel.Runtime.Rendering.RuntimeShaderLibrary.GetLitShader();
            EnsureSharedMaterials();

            if (overrideTier.HasValue)
            {
                platformTier = overrideTier.Value;
            }
            else
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                platformTier = TargetPlatformTier.AndroidTabletFlagship;
#else
                platformTier = TargetPlatformTier.SteamPcUltra;
#endif
            }

            _activeProfile = PlatformQualityProfile.GetProfile(platformTier);

            _blueprintLookup.Clear();
            List<WorldSectorDescriptor> blueprint = RegionalCorridorMap.CreatePacificNorthwestRegionalBlueprint();
            for (int i = 0; i < blueprint.Count; i++)
            {
                _blueprintLookup[blueprint[i].Coord] = blueprint[i];
            }

            RefreshStreamingAroundPlayer(force: true);
        }

        private void OnDestroy()
        {
            DestroyMaterialSafe(ref _metroGroundMat);
            DestroyMaterialSafe(ref _quarryGroundMat);
            DestroyMaterialSafe(ref _ruralGroundMat);
            DestroyMaterialSafe(ref _highwayRoadMat);
        }

        private void EnsureSharedMaterials()
        {
            if (_litShader == null)
            {
                _litShader = AmericanDiesel.Runtime.Rendering.RuntimeShaderLibrary.GetLitShader();
            }
            if (_metroGroundMat == null) _metroGroundMat = CreateColorMaterial(_litShader, new Color(0.28f, 0.30f, 0.32f));
            if (_quarryGroundMat == null) _quarryGroundMat = CreateColorMaterial(_litShader, new Color(0.46f, 0.39f, 0.33f));
            if (_ruralGroundMat == null) _ruralGroundMat = CreateColorMaterial(_litShader, new Color(0.15f, 0.27f, 0.14f));
            if (_highwayRoadMat == null) _highwayRoadMat = CreateColorMaterial(_litShader, new Color(0.16f, 0.17f, 0.19f));
        }

        private static Material CreateColorMaterial(Shader shader, Color color)
        {
            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            return mat;
        }

        private static void DestroyMaterialSafe(ref Material mat)
        {
            if (mat != null)
            {
                Destroy(mat);
                mat = null;
            }
        }

        private void Update()
        {
            if (playerAnchor == null || _activeProfile == null) return;
            RefreshStreamingAroundPlayer(force: false);
        }

        private void RefreshStreamingAroundPlayer(bool force)
        {
            // Offset origin so Harbor City HQ sits cleanly in Sector (2, 3)
            float regionX = playerAnchor.position.x + 2500f;
            float regionZ = playerAnchor.position.z + 3500f;
            WorldSectorCoord current = RegionalCorridorMap.WorldPosToSector(regionX, regionZ);

            if (!force && current.Equals(_lastPlayerSector)) return;
            _lastPlayerSector = current;

            if (_blueprintLookup.TryGetValue(current, out WorldSectorDescriptor desc))
            {
                _currentSectorLabel = desc.SectorName;
            }
            else
            {
                _currentSectorLabel = $"Pacific Northwest Rural Highway ({current.X},{current.Z})";
            }

            List<WorldSectorCoord> desiredList = RegionalCorridorMap.GetActiveSectorsAround(current, _activeProfile.ActiveSectorLoadRadius);
            HashSet<WorldSectorCoord> desiredSet = new HashSet<WorldSectorCoord>(desiredList);

            // Unload sectors outside active streaming ring
            List<WorldSectorCoord> toUnload = new List<WorldSectorCoord>();
            foreach (var kvp in _loadedSectorRoots)
            {
                if (!desiredSet.Contains(kvp.Key))
                {
                    toUnload.Add(kvp.Key);
                }
            }
            for (int i = 0; i < toUnload.Count; i++)
            {
                if (_loadedSectorRoots[toUnload[i]] != null) Destroy(_loadedSectorRoots[toUnload[i]]);
                _loadedSectorRoots.Remove(toUnload[i]);
            }

            // Stream in newly entered sectors (skipping the handcrafted HQ/Harbor vertical slice center Sector(2,3))
            for (int i = 0; i < desiredList.Count; i++)
            {
                WorldSectorCoord coord = desiredList[i];
                if (_loadedSectorRoots.ContainsKey(coord)) continue;
                if (coord.X == 2 && coord.Z == 3) continue; // Handcrafted Harbor City HQ core already loaded

                GameObject sectorGo = InstantiateProceduralSector(coord);
                _loadedSectorRoots[coord] = sectorGo;
            }
        }

        private GameObject InstantiateProceduralSector(WorldSectorCoord coord)
        {
            EnsureSharedMaterials();
            _blueprintLookup.TryGetValue(coord, out WorldSectorDescriptor desc);
            string label = desc != null ? desc.SectorName : $"RuralCorridor_{coord.X}_{coord.Z}";

            GameObject root = new GameObject($"StreamedSector_{coord.X}_{coord.Z}_{label}");
            root.transform.SetParent(transform, false);

            // Convert regional sector coord back to Unity scene world center relative to Sector(2,3)
            float centerX = (coord.X - 2) * RegionalCorridorMap.SectorSizeMeters;
            float centerZ = (coord.Z - 3) * RegionalCorridorMap.SectorSizeMeters;
            root.transform.position = new Vector3(centerX, 0f, centerZ);

            // Lightweight distant sector ground + highway corridor strip reusing cached materials
            Material groundMat = desc != null && desc.Biome == RegionalZoneBiome.InlandMetroCity
                ? _metroGroundMat
                : (desc != null && desc.Biome == RegionalZoneBiome.OpenPitQuarryPass
                    ? _quarryGroundMat
                    : _ruralGroundMat);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "SectorTerrainPlate";
            ground.transform.SetParent(root.transform, false);
            ground.transform.localPosition = new Vector3(0f, -0.62f, 0f);
            ground.transform.localScale = new Vector3(RegionalCorridorMap.SectorSizeMeters, 1f, RegionalCorridorMap.SectorSizeMeters);
            ground.GetComponent<Renderer>().sharedMaterial = groundMat;
            ground.AddComponent<SurfaceZone>().Configure(
                desc != null && desc.Biome == RegionalZoneBiome.TimberLoggingMountains
                    ? TerrainSurfaceType.LooseDirt
                    : TerrainSurfaceType.PackedGravel,
                0.2f);

            // Interstate / Arterial spine connecting Harbor City <-> Cascade Falls
            GameObject highway = GameObject.CreatePrimitive(PrimitiveType.Cube);
            highway.name = "SectorHighwayCorridor";
            highway.transform.SetParent(root.transform, false);
            highway.transform.localPosition = new Vector3(0f, -0.02f, 0f);
            highway.transform.localScale = new Vector3(RoadScaleStandards.FourLaneBoulevardWidthMeters + 4.88f, 0.2f, RegionalCorridorMap.SectorSizeMeters);
            highway.GetComponent<Renderer>().sharedMaterial = _highwayRoadMat;
            highway.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);

            return root;
        }
    }
}
