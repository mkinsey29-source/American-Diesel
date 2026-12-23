using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.World;
using AmericanDiesel.Runtime.Input;

namespace AmericanDiesel.Runtime.Vehicle
{
    /// <summary>
    /// Tracks real-time tractor & trailer rollover angle, deep-mud bogged-down status,
    /// renders a live 3D steel winch cable to nearby rural WinchAnchorPoints (trees/pilings),
    /// and performs Heavy Wrecker upright/roadside recovery so players never get permanently soft-locked.
    /// </summary>
    [RequireComponent(typeof(TruckController))]
    public class TruckRolloverAndWinchController : MonoBehaviour
    {
        private readonly RolloverAndRecoverySimulation _sim = new RolloverAndRecoverySimulation();
        private TruckController _truck;
        private TrailerHitchController _trailer;
        private TabletInputManager _input;
        private Transform[] _safeRecoveryTurnouts;

        private LineRenderer _winchLine;
        private WinchAnchorPoint _nearestAnchor;
        private float _nearestAnchorDist = 999f;
        private bool _isWinchPulling;
        private float _cargoCogMeters = 1.95f;
        private RolloverAndStuckOutput _latestState;

        private Vector3 _fallbackSafePos = new Vector3(3.66f, 1.35f, 8f);
        private Quaternion _fallbackSafeRot = Quaternion.identity;

        public event System.Action OnBelowWorldSafetyRecovered;

        public RolloverAndStuckOutput State => _latestState;
        public WinchAnchorPoint NearestAnchor => _nearestAnchor;
        public float NearestAnchorDistance => _nearestAnchorDist;
        public bool HasAnchorInRange => _nearestAnchor != null && _nearestAnchorDist <= RolloverAndRecoverySimulation.MaxWinchReachMeters;
        public bool IsWinchPulling => _isWinchPulling;

        private void Awake()
        {
            _truck = GetComponent<TruckController>();
            _fallbackSafePos = transform.position;
            _fallbackSafeRot = transform.rotation;
            SetupWinchCableRenderer();
        }

        public void Configure(
            TrailerHitchController trailer,
            TabletInputManager inputMgr,
            Transform[] safeTurnouts)
        {
            _trailer = trailer;
            _input = inputMgr;
            _safeRecoveryTurnouts = safeTurnouts;
            _fallbackSafePos = transform.position;
            _fallbackSafeRot = transform.rotation;
        }

        public void SetCargoCenterOfGravity(float cogMeters)
        {
            _cargoCogMeters = Mathf.Clamp(cogMeters, 1.2f, 2.8f);
        }

        public void SetWinchPullHeld(bool held)
        {
            _isWinchPulling = held;
        }

        public void ExecuteHeavyWreckerRecovery()
        {
            if (_truck == null || _truck.Body == null) return;

            Vector3 recoverPos = WorldGroundSafety.ShouldTriggerBelowWorldRecovery(transform.position.y)
                ? _fallbackSafePos + Vector3.up * 1.0f
                : transform.position + Vector3.up * 2.2f;
            Quaternion recoverRot = WorldGroundSafety.ShouldTriggerBelowWorldRecovery(transform.position.y)
                ? _fallbackSafeRot
                : Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

            // Pick closest safe solid rural turnout if available
            if (_safeRecoveryTurnouts != null && _safeRecoveryTurnouts.Length > 0)
            {
                Transform best = _safeRecoveryTurnouts[0];
                float bestDist = float.MaxValue;
                for (int i = 0; i < _safeRecoveryTurnouts.Length; i++)
                {
                    if (_safeRecoveryTurnouts[i] == null) continue;
                    float d = Vector3.Distance(transform.position, _safeRecoveryTurnouts[i].position);
                    if (d < bestDist)
                    {
                        bestDist = d;
                        best = _safeRecoveryTurnouts[i];
                    }
                }
                if (best != null)
                {
                    recoverPos = best.position + Vector3.up * 1.35f;
                    recoverRot = best.rotation;
                }
            }

            _truck.Body.linearVelocity = Vector3.zero;
            _truck.Body.angularVelocity = Vector3.zero;
            transform.position = recoverPos;
            transform.rotation = recoverRot;

            if (_trailer != null && _trailer.IsAttached && _truck.FifthWheelPivot != null)
            {
                Rigidbody trb = _trailer.GetComponent<Rigidbody>();
                if (trb != null)
                {
                    trb.linearVelocity = Vector3.zero;
                    trb.angularVelocity = Vector3.zero;
                }
                _trailer.AttachToTruck(_truck, _truck.FifthWheelPivot, snapPosition: true);
            }

            _sim.ResetState();
            _isWinchPulling = false;
        }

        private void FixedUpdate()
        {
            if (_truck == null || _truck.Body == null) return;

            // Below-world safety net (free automatic recovery if truck ever falls below solid ground)
            if (WorldGroundSafety.ShouldTriggerBelowWorldRecovery(transform.position.y))
            {
                ExecuteHeavyWreckerRecovery();
                OnBelowWorldSafetyRecovered?.Invoke();
                return;
            }

            // Also rescue an uncoupled trailer if it ever falls below the world
            if (_trailer != null && !_trailer.IsAttached &&
                WorldGroundSafety.ShouldTriggerBelowWorldRecovery(_trailer.transform.position.y))
            {
                Rigidbody trb = _trailer.GetComponent<Rigidbody>();
                if (trb != null)
                {
                    trb.linearVelocity = Vector3.zero;
                    trb.angularVelocity = Vector3.zero;
                }
                _trailer.transform.position = transform.position - transform.forward * 12f + Vector3.up * 1.5f;
                _trailer.transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            }

            float tractorRoll = NormalizeSignedAngle(transform.eulerAngles.z);
            float trailerRoll = (_trailer != null && _trailer.IsAttached)
                ? NormalizeSignedAngle(_trailer.transform.eulerAngles.z)
                : 0f;

            bool throttleHeld = _input != null && _input.ActiveThrottle > 0.25f;

            _latestState = _sim.Step(new RolloverInput
            {
                TractorRollDegrees = tractorRoll,
                TrailerRollDegrees = trailerRoll,
                CargoCenterOfGravityMeters = _cargoCogMeters,
                SpeedMph = _truck.Telemetry.SpeedMph,
                IsThrottleApplied = throttleHeld,
                Surface = _truck.DominantSurface
            }, Time.fixedDeltaTime);

            UpdateBestWinchAnchor();

            bool pullingNow = (_isWinchPulling || UnityEngine.Input.GetKey(KeyCode.V)) && HasAnchorInRange;
            if (pullingNow)
            {
                Vector3 hookOrigin = transform.TransformPoint(new Vector3(0f, 1.0f, 3.85f));
                Vector3 anchorPos = _nearestAnchor.HookWorldPosition;
                Vector3 pullDir = (anchorPos - hookOrigin);
                float dist = pullDir.magnitude;

                float pullForce = RolloverAndRecoverySimulation.ComputeWinchPullForceNewtons(_truck.BuildConfig, dist);
                if (pullForce > 0f && dist > 1.5f)
                {
                    // Apply smooth hydraulic winch pull at the front tow-pin/winch bumper
                    _truck.Body.AddForceAtPosition(pullDir.normalized * pullForce, hookOrigin, ForceMode.Force);
                    if (_truck.ParkingBrake) _truck.ToggleParkingBrake();
                }

                if (_winchLine != null)
                {
                    _winchLine.enabled = true;
                    _winchLine.SetPosition(0, hookOrigin);
                    _winchLine.SetPosition(1, anchorPos);
                }
            }
            else if (_winchLine != null)
            {
                _winchLine.enabled = false;
            }
        }

        private void UpdateBestWinchAnchor()
        {
            WinchAnchorPoint[] anchors = FindObjectsByType<WinchAnchorPoint>(FindObjectsSortMode.None);
            WinchAnchorPoint best = null;
            float bestScore = float.MaxValue;
            float bestDist = 999f;

            Vector3 truckPos = transform.position;
            Vector3 fwd = transform.forward;

            for (int i = 0; i < anchors.Length; i++)
            {
                WinchAnchorPoint a = anchors[i];
                if (a == null) continue;
                Vector3 delta = a.HookWorldPosition - truckPos;
                float dist = delta.magnitude;
                if (dist > RolloverAndRecoverySimulation.MaxWinchReachMeters || dist < 2.0f) continue;

                // Strongly prefer anchors in front of the truck so winch pulls forward out of mud!
                float forwardDot = Vector3.Dot(fwd, delta.normalized);
                float score = dist - (forwardDot * 10f);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = a;
                    bestDist = dist;
                }
            }

            _nearestAnchor = best;
            _nearestAnchorDist = bestDist;
        }

        private void SetupWinchCableRenderer()
        {
            _winchLine = gameObject.AddComponent<LineRenderer>();
            _winchLine.positionCount = 2;
            _winchLine.startWidth = 0.06f;
            _winchLine.endWidth = 0.06f;
            _winchLine.enabled = false;

            Shader unlit = AmericanDiesel.Runtime.Rendering.RuntimeShaderLibrary.GetUnlitColorShader();
            Material mat = new Material(unlit);
            Color cableColor = new Color(0.95f, 0.72f, 0.12f);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", cableColor);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", cableColor);
            _winchLine.sharedMaterial = mat;
        }

        private static float NormalizeSignedAngle(float deg)
        {
            deg %= 360f;
            if (deg > 180f) deg -= 360f;
            if (deg < -180f) deg += 360f;
            return deg;
        }
    }
}
