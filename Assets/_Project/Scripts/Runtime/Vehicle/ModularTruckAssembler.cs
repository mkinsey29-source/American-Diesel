using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Vehicle
{
    /// <summary>
    /// Modular Rig Shop customizer supporting both HighwayRoad builds (sleepers, drop visors,
    /// show-chrome/stealth trims, chrome drop bumpers, skirts) and SevereVocational builds
    /// (day cabs, steel tow-pin/bullbar/winch bumpers, headache racks, amber strobe bars,
    /// forestry brush cages, dust snorkels, and dump/log straight-truck upfits).
    /// </summary>
    public class ModularTruckAssembler : MonoBehaviour
    {
        [Header("Body & Trim Renderers")]
        [SerializeField] private Renderer[] primaryPaintRenderers;
        [SerializeField] private Renderer[] accentStripeRenderers;
        [SerializeField] private Renderer[] trimMetalRenderers;

        [Header("Road Truck Sockets")]
        [SerializeField] private GameObject sleeperHighRoofGroup;
        [SerializeField] private GameObject sleeperFlatTopGroup;
        [SerializeField] private GameObject bowTieDropVisorObject;
        [SerializeField] private GameObject chromeHalfFendersGroup;
        [SerializeField] private GameObject lowerCabSkirtsGroup;
        [SerializeField] private GameObject deepDropBumperObject;
        [SerializeField] private GameObject streetBoxBumperObject;
        [SerializeField] private GameObject dualTallStacksGroup;

        [Header("Dedicated Vocational Sockets")]
        [SerializeField] private GameObject heavySteelTowPinBumper;
        [SerializeField] private GameObject brushGuardBullbarGroup;
        [SerializeField] private GameObject recoveryWinchBumperGroup;
        [SerializeField] private GameObject headacheRackGroup;
        [SerializeField] private GameObject amberStrobeBarGroup;
        [SerializeField] private GameObject forestryBrushCageGroup;
        [SerializeField] private GameObject dustSnorkelPreCleanerGroup;
        [SerializeField] private GameObject quarryDumpBodyUpfitGroup;
        [SerializeField] private GameObject selfLoaderLogUpfitGroup;
        [SerializeField] private GameObject vocationalWorkStacksGroup;

        [Header("Interior Dash Reference")]
        [SerializeField] private TruckCabInteriorController cabInterior;

        private Material _primaryPaintMat;
        private Material _accentPaintMat;
        private Material _trimMat;

        private List<TruckBuildConfig> _allPresets;
        private int _currentPresetIndex;

        public TruckBuildConfig CurrentConfig { get; private set; }

        public void BindAllModularParts(
            Renderer[] primaryRenderers,
            Renderer[] accentRenderers,
            Renderer[] trimRenderers,
            GameObject highRoofSleeper,
            GameObject flatTopSleeper,
            GameObject dropVisor,
            GameObject chromeFenders,
            GameObject cabSkirts,
            GameObject chromeDropBumper,
            GameObject streetBumper,
            GameObject tallRoadStacks,
            GameObject steelTowPinBumper,
            GameObject bullbar,
            GameObject winchBumper,
            GameObject headacheRack,
            GameObject strobeBar,
            GameObject brushCage,
            GameObject dustSnorkel,
            GameObject dumpBody,
            GameObject selfLoaderBody,
            GameObject workStacks,
            TruckCabInteriorController interior = null)
        {
            primaryPaintRenderers = primaryRenderers;
            accentStripeRenderers = accentRenderers;
            trimMetalRenderers = trimRenderers;
            sleeperHighRoofGroup = highRoofSleeper;
            sleeperFlatTopGroup = flatTopSleeper;
            bowTieDropVisorObject = dropVisor;
            chromeHalfFendersGroup = chromeFenders;
            lowerCabSkirtsGroup = cabSkirts;
            deepDropBumperObject = chromeDropBumper;
            streetBoxBumperObject = streetBumper;
            dualTallStacksGroup = tallRoadStacks;
            heavySteelTowPinBumper = steelTowPinBumper;
            brushGuardBullbarGroup = bullbar;
            recoveryWinchBumperGroup = winchBumper;
            headacheRackGroup = headacheRack;
            amberStrobeBarGroup = strobeBar;
            forestryBrushCageGroup = brushCage;
            dustSnorkelPreCleanerGroup = dustSnorkel;
            quarryDumpBodyUpfitGroup = dumpBody;
            selfLoaderLogUpfitGroup = selfLoaderBody;
            vocationalWorkStacksGroup = workStacks;
            cabInterior = interior;
        }

        public void ApplyBuild(TruckBuildConfig config, TruckController controller = null)
        {
            if (config == null) return;
            TruckCustomizationValidator.SanitizeToDutyClass(config);
            CurrentConfig = config;
            EnsureMaterials();

            Color primary = ParseHex(config.PrimaryColorHex, new Color(0.55f, 0.05f, 0.09f));
            Color accent = ParseHex(config.AccentColorHex, new Color(0.10f, 0.10f, 0.12f));

            bool isFlatPaint = config.LiveryPattern == LiveryPattern.StealthFlat ||
                               config.LiveryPattern == LiveryPattern.VocationalFleetSafety;
            ConfigureUrpMaterial(_primaryPaintMat, primary, metallic: isFlatPaint ? 0.10f : 0.35f, smoothness: isFlatPaint ? 0.42f : 0.88f);
            ConfigureUrpMaterial(_accentPaintMat, accent, metallic: 0.20f, smoothness: 0.72f);

            switch (config.TrimPackage)
            {
                case TrimPackage.ShowChrome:
                    ConfigureUrpMaterial(_trimMat, new Color(0.92f, 0.94f, 0.97f), metallic: 0.96f, smoothness: 0.96f);
                    break;
                case TrimPackage.BrushedAluminumWork:
                    ConfigureUrpMaterial(_trimMat, new Color(0.70f, 0.72f, 0.75f), metallic: 0.82f, smoothness: 0.62f);
                    break;
                case TrimPackage.WorkSpecPaintedSteel:
                    ConfigureUrpMaterial(_trimMat, new Color(0.24f, 0.26f, 0.28f), metallic: 0.45f, smoothness: 0.38f);
                    break;
                case TrimPackage.MurderedOutWork:
                case TrimPackage.MurderedOutStealth:
                default:
                    ConfigureUrpMaterial(_trimMat, new Color(0.08f, 0.08f, 0.09f), metallic: 0.52f, smoothness: 0.58f);
                    break;
            }

            AssignMaterial(primaryPaintRenderers, _primaryPaintMat);
            AssignMaterial(accentStripeRenderers,
                config.LiveryPattern == LiveryPattern.SolidGloss || config.LiveryPattern == LiveryPattern.StealthFlat
                    ? _primaryPaintMat
                    : _accentPaintMat);
            AssignMaterial(trimMetalRenderers, _trimMat);

            bool isVocational = config.DutyClass == TruckDutyClass.SevereVocational;

            // Road cab / style toggles (strictly disabled on vocational builds)
            SetActiveSafe(sleeperHighRoofGroup, !isVocational && (config.CabStyle == CabStyle.HighRoofAeroSleeper || config.CabStyle == CabStyle.MidRoofSleeper));
            SetActiveSafe(sleeperFlatTopGroup, !isVocational && config.CabStyle == CabStyle.FlatTopSleeper);
            SetActiveSafe(bowTieDropVisorObject, !isVocational && config.VisorStyle != VisorStyle.None);
            SetActiveSafe(chromeHalfFendersGroup, !isVocational && config.HasChromeHalfFenders);
            SetActiveSafe(lowerCabSkirtsGroup, !isVocational && (config.HasLowerCabSkirts || config.HasFullAeroSideSkirts));
            SetActiveSafe(deepDropBumperObject, !isVocational && (config.BumperStyle == BumperStyle.TexasSquareChromeDrop20Inch || config.BumperStyle == BumperStyle.TaperedGullwingChrome));
            SetActiveSafe(streetBoxBumperObject, !isVocational && (config.BumperStyle == BumperStyle.ColorMatchedStreetBox || config.BumperStyle == BumperStyle.AeroIntegratedFairingBumper));
            SetActiveSafe(dualTallStacksGroup, !isVocational && config.ExhaustStyle != ExhaustStyle.UnderFrameWeedBurner);

            // Dedicated vocational add-ons & upfits (strictly disabled on road builds)
            SetActiveSafe(heavySteelTowPinBumper, isVocational && config.BumperStyle == BumperStyle.HeavySteelTowPin);
            SetActiveSafe(brushGuardBullbarGroup, isVocational && config.BumperStyle == BumperStyle.BrushGuardBullbar);
            SetActiveSafe(recoveryWinchBumperGroup, isVocational && config.BumperStyle == BumperStyle.HeavyRecoveryWinch);
            SetActiveSafe(headacheRackGroup, isVocational && config.HasHeadacheRack);
            SetActiveSafe(amberStrobeBarGroup, isVocational && config.HasAmberStrobeBar);
            SetActiveSafe(forestryBrushCageGroup, isVocational && config.HasForestryBrushCage);
            SetActiveSafe(dustSnorkelPreCleanerGroup, isVocational && config.HasDustSnorkelPreCleaner);
            SetActiveSafe(quarryDumpBodyUpfitGroup, isVocational && config.VocationalUpfit == VocationalUpfitType.QuarryDumpBody16Yd);
            SetActiveSafe(selfLoaderLogUpfitGroup, isVocational && config.VocationalUpfit == VocationalUpfitType.SelfLoaderLogBunk);
            SetActiveSafe(vocationalWorkStacksGroup, isVocational);

            if (cabInterior != null) cabInterior.ApplyInteriorDashStyle(config);
            if (controller != null) controller.InitializeFromConfig(config);
        }

        public TruckBuildConfig CyclePreset(TruckController controller = null)
        {
            if (_allPresets == null || _allPresets.Count == 0)
            {
                _allPresets = TruckCatalog.GetAllSignaturePresets();
            }

            _currentPresetIndex = (_currentPresetIndex + 1) % _allPresets.Count;
            TruckBuildConfig next = _allPresets[_currentPresetIndex];
            ApplyBuild(next, controller);
            return next;
        }

        private void EnsureMaterials()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) urpLit = Shader.Find("Standard");

            if (_primaryPaintMat == null) _primaryPaintMat = new Material(urpLit);
            if (_accentPaintMat == null) _accentPaintMat = new Material(urpLit);
            if (_trimMat == null) _trimMat = new Material(urpLit);
        }

        private static void ConfigureUrpMaterial(Material mat, Color color, float metallic, float smoothness)
        {
            if (mat == null) return;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        }

        private static void AssignMaterial(Renderer[] renderers, Material mat)
        {
            if (renderers == null || mat == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].sharedMaterial = mat;
            }
        }

        private static void SetActiveSafe(GameObject go, bool active)
        {
            if (go != null) go.SetActive(active);
        }

        private static Color ParseHex(string hex, Color fallback)
        {
            if (!string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out Color parsed)) return parsed;
            return fallback;
        }
    }
}
