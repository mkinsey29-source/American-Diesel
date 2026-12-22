using System;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Traffic;

namespace AmericanDiesel.Runtime.Vehicle
{
    /// <summary>
    /// Live Unity damage controller attached to the player semi-truck.
    /// Captures tractor impacts, trailer/RGN scrapes, curb bottom-outs, and excessive cornering G-force,
    /// firing immediate HUD callouts and Android haptic vibration pulses so drivers feel every scrape.
    /// </summary>
    [RequireComponent(typeof(TruckController))]
    public class TruckDamageController : MonoBehaviour
    {
        private readonly TruckDamageSimulation _sim = new TruckDamageSimulation();
        private TruckController _truck;
        private TrailerHitchController _trailer;

        private string _latestCallout = string.Empty;
        private float _calloutTimer;
        private float _scrubCooldown;
        private float _cornerRollCooldown;
        private Vector3 _lastVelocity;

        public TruckDamageSimulation Simulation => _sim;
        public float EnginePowerMultiplier => _sim.EnginePowerMultiplier;
        public string ActiveDamageCallout => _calloutTimer > 0f ? _latestCallout : string.Empty;
        public float OverallTractorDamage => _sim.OverallTractorDamage;
        public float TrailerDamage => _sim.TrailerDamage;
        public float CargoDamage => _sim.CargoDamage;

        public event Action<DamageEventReport> OnDamageOccurred;

        private void Awake()
        {
            _truck = GetComponent<TruckController>();
        }

        public void BindTrailer(TrailerHitchController trailer)
        {
            _trailer = trailer;
        }

        public void RepairTruckAndTrailer()
        {
            _sim.RepairAll();
            ShowCallout("RIG REPAIRED TO 100% AT SERVICE BAY", 3.5f);
        }

        public void ResetCargoForNewContract()
        {
            _sim.ResetCargoDamage();
        }

        private void FixedUpdate()
        {
            if (_truck == null || _truck.Body == null) return;

            float dt = Time.fixedDeltaTime;
            if (_calloutTimer > 0f) _calloutTimer -= dt;
            if (_scrubCooldown > 0f) _scrubCooldown -= dt;
            if (_cornerRollCooldown > 0f) _cornerRollCooldown -= dt;

            // 1. Curb / underbody / RGN lowboy bottom-out scrub detection
            if (_truck.CurrentSurfaceStats.IsBottomingOut && _scrubCooldown <= 0f)
            {
                bool isRgn = _trailer != null && _trailer.IsAttached && _trailer.ActiveSpec != null &&
                             (_trailer.ActiveSpec.Type == TrailerType.MultiAxleHeavyHaulRgn || _trailer.ActiveSpec.Type == TrailerType.TriAxleLowboy);
                DamageEventReport scrub = _sim.RecordUnderbodyCurbScrub(_truck.Body.linearVelocity.magnitude, isRgn);
                if (scrub.DeltaDamage > 0f)
                {
                    EmitDamage(scrub);
                    _scrubCooldown = 1.4f;
                }
            }

            // 2. Cornering lateral G-force check (heavy RGN generators & tall log loads must take corners slower!)
            Vector3 currentVel = _truck.Body.linearVelocity;
            Vector3 accel = (currentVel - _lastVelocity) / Mathf.Max(0.005f, dt);
            _lastVelocity = currentVel;

            float lateralAccel = Mathf.Abs(Vector3.Dot(accel, transform.right));
            float lateralG = lateralAccel / 9.81f;
            bool isHeavyOversize = _trailer != null && _trailer.IsAttached && _trailer.ActiveSpec != null && _trailer.ActiveSpec.RequiresOversizeBanner;
            float safeG = isHeavyOversize ? 0.28f : 0.42f;

            if (lateralG > safeG && currentVel.magnitude > 7.5f && _cornerRollCooldown <= 0f)
            {
                DamageEventReport roll = _sim.RecordExcessiveCornerRoll(lateralG, safeG);
                if (roll.DeltaDamage > 0f)
                {
                    EmitDamage(roll);
                    _cornerRollCooldown = 1.8f;
                }
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision == null || collision.collider == null) return;
            if (_trailer != null && collision.collider.transform.IsChildOf(_trailer.transform)) return;

            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed < 1.35f) return;

            Vector3 localPoint = transform.InverseTransformPoint(collision.GetContact(0).point);
            DamageZone zone = ClassifyTractorZone(localPoint);
            string hitLabel = DescribeHitTarget(collision.collider, localPoint.x < 0f ? "LEFT" : "RIGHT");

            DamageEventReport report = _sim.RecordImpact(zone, impactSpeed, hitLabel, isTrailerHit: false);
            if (report.DeltaDamage > 0f)
            {
                EmitDamage(report);
            }
        }

        public void ReportTrailerCollision(Collision collision, Transform trailerTransform)
        {
            if (collision == null || collision.collider == null || trailerTransform == null) return;
            if (collision.collider.transform.IsChildOf(transform)) return;

            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed < 1.35f) return;

            Vector3 localPoint = trailerTransform.InverseTransformPoint(collision.GetContact(0).point);
            string side = localPoint.x < -0.5f ? "LEFT TRAILER" : (localPoint.x > 0.5f ? "RIGHT TRAILER" : "REAR TRAILER");
            string hitLabel = $"{side} vs {DescribeHitTarget(collision.collider, string.Empty)}";

            DamageEventReport report = _sim.RecordImpact(DamageZone.TrailerStructure, impactSpeed, hitLabel, isTrailerHit: true);
            if (report.DeltaDamage > 0f)
            {
                EmitDamage(report);
            }
        }

        private void EmitDamage(DamageEventReport report)
        {
            ShowCallout(report.CalloutMessage, report.IsSevereImpact ? 4.5f : 3.0f);
            OnDamageOccurred?.Invoke(report);

#if UNITY_ANDROID && !UNITY_EDITOR
            if (report.IsSevereImpact || report.DeltaDamage >= 0.025f)
            {
                Handheld.Vibrate();
            }
#endif
        }

        private void ShowCallout(string message, float duration)
        {
            _latestCallout = message;
            _calloutTimer = duration;
        }

        private static DamageZone ClassifyTractorZone(Vector3 localPoint)
        {
            if (localPoint.z > 2.4f) return DamageZone.FrontBumperGrille;
            if (localPoint.y < 0.72f) return DamageZone.TiresAndAxles;
            return DamageZone.ChassisUnderbody;
        }

        private static string DescribeHitTarget(Collider col, string sidePrefix)
        {
            AiTrafficVehicle ai = col.GetComponentInParent<AiTrafficVehicle>();
            if (ai != null) return string.IsNullOrEmpty(sidePrefix) ? ai.DisplayLabel : $"{sidePrefix} {ai.DisplayLabel}";

            string n = col.gameObject.name.ToLowerInvariant();
            if (n.Contains("curb")) return "CITY CURB";
            if (n.Contains("pole") || n.Contains("signal")) return "TRAFFIC SIGNAL POLE";
            if (n.Contains("bollard") || n.Contains("dumpster")) return "ALLEY BOLLARD / OBSTACLE";
            if (n.Contains("dock") || n.Contains("store") || n.Contains("warehouse")) return "LOADING DOCK WALL";
            return string.IsNullOrEmpty(sidePrefix) ? col.gameObject.name.ToUpperInvariant() : $"{sidePrefix} OBSTACLE";
        }
    }
}
