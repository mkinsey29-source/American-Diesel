using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;

namespace AmericanDiesel.Runtime.Gameplay
{
    /// <summary>
    /// Realistic 3D loading dock / Heavy Haul staging pad bay evaluator.
    /// Measures exact trailer centerline offset, rear-bumper stop line distance, and heading angle,
    /// lighting up 3D guide rails (Red -> Amber -> Green) so players can nail tight alley backs in their mirrors.
    /// </summary>
    public class DockBayTrigger : MonoBehaviour
    {
        [SerializeField] private string dockId = BuiltDockIds.HarborColdStorage;
        [SerializeField] private string depotName = "Harbor Cold-Storage Dock Bay 2";
        [SerializeField] private DockDifficulty difficulty = DockDifficulty.StandardSightSide90;
        [SerializeField] private float activationRangeMeters = 42f;
        [SerializeField] private Renderer[] guideRailRenderers;

        private Material _idleMat;
        private Material _amberMat;
        private Material _greenMat;

        public string DockId => dockId;
        public string DepotName => depotName;
        public DockDifficulty Difficulty => difficulty;
        public DockAlignmentResult LatestAlignment { get; private set; }
        public bool IsPlayerNearby { get; private set; }

        public void Configure(string id, string nameOfDepot, DockDifficulty dockDifficulty, Renderer[] guideRails = null)
        {
            dockId = id;
            depotName = nameOfDepot;
            difficulty = dockDifficulty;
            guideRailRenderers = guideRails;
            EnsureMaterials();
            SetRailMaterial(_idleMat);
        }

        public DockAlignmentResult EvaluateRig(TruckController truck, TrailerHitchController trailer, bool requireAttachedTrailer = true)
        {
            if (truck == null)
            {
                IsPlayerNearby = false;
                return default;
            }

            bool isStraightTruck = truck.BuildConfig != null && truck.BuildConfig.IsStraightTruckUpfit;
            bool trailerAttached = trailer != null && trailer.IsAttached;

            // Only straight trucks (or explicit non-trailer contracts) may evaluate tractor-only without a coupled trailer
            if (requireAttachedTrailer && !isStraightTruck && !trailerAttached)
            {
                float tractorDist = Vector3.Distance(truck.transform.position, transform.position);
                IsPlayerNearby = tractorDist <= activationRangeMeters;
                SetRailMaterial(IsPlayerNearby ? _amberMat : _idleMat);
                LatestAlignment = new DockAlignmentResult
                {
                    State = IsPlayerNearby ? DockAlignmentState.Approaching : DockAlignmentState.NotInDockArea,
                    IsValidToComplete = false,
                    GuidancePrompt = IsPlayerNearby ? "TRAILER REQUIRED — Couple your trailer before completing this dock!" : string.Empty
                };
                return LatestAlignment;
            }

            Transform targetBody = trailerAttached ? trailer.transform : truck.transform;
            float dist = Vector3.Distance(targetBody.position, transform.position);
            IsPlayerNearby = dist <= activationRangeMeters;

            if (!IsPlayerNearby)
            {
                SetRailMaterial(_idleMat);
                LatestAlignment = new DockAlignmentResult { State = DockAlignmentState.NotInDockArea };
                return LatestAlignment;
            }

            // Local space of the dock bay:
            // +Z = exit direction pointing outward from dock plate; (0, 0, 0) = ideal trailer center when docked
            Vector3 localPos = transform.InverseTransformPoint(targetBody.position);
            float headingErr = Vector3.SignedAngle(transform.forward, targetBody.forward, Vector3.up);

            // Allow pull-through docks to face either +Z or -Z cleanly
            if (difficulty == DockDifficulty.EasyPullThrough && Mathf.Abs(headingErr) > 90f)
            {
                headingErr = Vector3.SignedAngle(-transform.forward, targetBody.forward, Vector3.up);
            }

            var input = new DockAlignmentInput
            {
                LateralOffsetMeters = localPos.x,
                LongitudinalErrorMeters = localPos.z,
                HeadingAngleErrorDegrees = headingErr,
                SpeedMph = truck.Telemetry.SpeedMph,
                ParkingBrakeEngaged = truck.ParkingBrake,
                Difficulty = difficulty
            };

            DockAlignmentResult result = BackingAndDockSimulation.EvaluateDockAlignment(input);
            LatestAlignment = result;

            if (result.State == DockAlignmentState.ReadyToSetParkingBrake || result.State == DockAlignmentState.DockedComplete)
            {
                SetRailMaterial(_greenMat);
            }
            else if (result.State != DockAlignmentState.NotInDockArea)
            {
                SetRailMaterial(_amberMat);
            }
            else
            {
                SetRailMaterial(_idleMat);
            }

            return result;
        }

        private void EnsureMaterials()
        {
            if (_idleMat != null) return;
            Shader unlit = AmericanDiesel.Runtime.Rendering.RuntimeShaderLibrary.GetUnlitColorShader();
            _idleMat = MakeColorMat(unlit, new Color(0.85f, 0.22f, 0.16f));
            _amberMat = MakeColorMat(unlit, new Color(1.0f, 0.76f, 0.08f));
            _greenMat = MakeColorMat(unlit, new Color(0.14f, 0.92f, 0.34f));
        }

        private void SetRailMaterial(Material m)
        {
            if (guideRailRenderers == null || m == null) return;
            for (int i = 0; i < guideRailRenderers.Length; i++)
            {
                if (guideRailRenderers[i] != null) guideRailRenderers[i].sharedMaterial = m;
            }
        }

        private static Material MakeColorMat(Shader s, Color c)
        {
            Material m = new Material(s);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            return m;
        }
    }
}
