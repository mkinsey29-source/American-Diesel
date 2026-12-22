using UnityEngine;

namespace AmericanDiesel.Runtime.Traffic
{
    public enum IntersectionSignalPhase
    {
        NorthSouthGreen = 0,
        NorthSouthYellow = 1,
        AllRedToEastWest = 2,
        EastWestGreen = 3,
        EastWestYellow = 4,
        AllRedToNorthSouth = 5
    }

    /// <summary>
    /// Working 4-way city traffic signal controlling North-South and East-West arterial flow
    /// with physical glowing Red/Yellow/Green lamps visible from the cab and queried by AI traffic.
    /// </summary>
    public class TrafficLightIntersection : MonoBehaviour
    {
        [Header("Cycle Timings (Seconds)")]
        [SerializeField] private float greenDuration = 12f;
        [SerializeField] private float yellowDuration = 3f;
        [SerializeField] private float allRedClearance = 1.5f;
        [SerializeField] private float stopZoneRadiusMeters = 18f;

        [Header("Signal Lamp Renderers")]
        [SerializeField] private Renderer[] nsSignalRenderers;
        [SerializeField] private Renderer[] ewSignalRenderers;

        private IntersectionSignalPhase _phase = IntersectionSignalPhase.NorthSouthGreen;
        private float _phaseTimer;

        private Material _greenMat;
        private Material _yellowMat;
        private Material _redMat;

        public IntersectionSignalPhase CurrentPhase => _phase;
        public float StopZoneRadiusMeters => stopZoneRadiusMeters;

        public void ConfigureLamps(Renderer[] northSouthLamps, Renderer[] eastWestLamps, float stopRadius = 18f)
        {
            nsSignalRenderers = northSouthLamps;
            ewSignalRenderers = eastWestLamps;
            stopZoneRadiusMeters = stopRadius;
            EnsureMaterials();
            UpdateLampVisuals();
        }

        public bool IsGreenForDirection(Vector3 forwardDir)
        {
            bool movingNorthSouth = Mathf.Abs(forwardDir.z) >= Mathf.Abs(forwardDir.x);
            if (movingNorthSouth)
            {
                return _phase == IntersectionSignalPhase.NorthSouthGreen;
            }
            return _phase == IntersectionSignalPhase.EastWestGreen;
        }

        private void Awake()
        {
            EnsureMaterials();
            UpdateLampVisuals();
        }

        private void Update()
        {
            _phaseTimer += Time.deltaTime;
            float duration = GetCurrentPhaseDuration();
            if (_phaseTimer >= duration)
            {
                _phaseTimer = 0f;
                _phase = (IntersectionSignalPhase)(((int)_phase + 1) % 6);
                UpdateLampVisuals();
            }
        }

        private float GetCurrentPhaseDuration()
        {
            switch (_phase)
            {
                case IntersectionSignalPhase.NorthSouthGreen:
                case IntersectionSignalPhase.EastWestGreen:
                    return greenDuration;
                case IntersectionSignalPhase.NorthSouthYellow:
                case IntersectionSignalPhase.EastWestYellow:
                    return yellowDuration;
                default:
                    return allRedClearance;
            }
        }

        private void UpdateLampVisuals()
        {
            Material nsMat = _phase == IntersectionSignalPhase.NorthSouthGreen ? _greenMat :
                             _phase == IntersectionSignalPhase.NorthSouthYellow ? _yellowMat : _redMat;
            Material ewMat = _phase == IntersectionSignalPhase.EastWestGreen ? _greenMat :
                             _phase == IntersectionSignalPhase.EastWestYellow ? _yellowMat : _redMat;

            ApplyMat(nsSignalRenderers, nsMat);
            ApplyMat(ewSignalRenderers, ewMat);
        }

        private void EnsureMaterials()
        {
            if (_greenMat != null) return;
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            _greenMat = MakeLampMat(unlit, new Color(0.10f, 0.92f, 0.28f));
            _yellowMat = MakeLampMat(unlit, new Color(1.0f, 0.78f, 0.08f));
            _redMat = MakeLampMat(unlit, new Color(0.95f, 0.12f, 0.10f));
        }

        private static Material MakeLampMat(Shader shader, Color c)
        {
            Material m = new Material(shader);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            return m;
        }

        private static void ApplyMat(Renderer[] renderers, Material mat)
        {
            if (renderers == null || mat == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].sharedMaterial = mat;
            }
        }
    }
}
