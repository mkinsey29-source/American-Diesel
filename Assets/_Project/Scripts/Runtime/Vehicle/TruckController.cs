using System;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.World;

namespace AmericanDiesel.Runtime.Vehicle
{
    [Serializable]
    public struct TruckWheelSlot
    {
        public WheelCollider Collider;
        public Transform VisualMesh;
        public bool IsSteerAxle;
        public bool IsRearDriveAxle;
        public bool IsLeftSide;
    }

    /// <summary>
    /// Sim-cade multi-axle American semi-truck physics controller supporting both
    /// HighwayRoad rigs and SevereVocational 6x6 / 8x6 workhorses, with live mud traction,
    /// ground-clearance bottoming detection, fuel consumption, tire chains, and anti-roll stabilization.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TruckController : MonoBehaviour
    {
        [Header("Axles & Wheels")]
        [SerializeField] private TruckWheelSlot[] wheels;
        [SerializeField] private Transform centerOfMassAnchor;
        [SerializeField] private Transform fifthWheelPivot;
        [SerializeField] private Light[] headlights;
        [SerializeField] private Light[] amberStrobeLights;

        [Header("Steering & Chassis Tuning")]
        [SerializeField] private float lowSpeedMaxSteerAngle = 42f; // Tight urban alley backing & RGN cornering
        [SerializeField] private float highSpeedMaxSteerAngle = 14f;
        [SerializeField] private float steeringResponseSpeed = 7.8f;
        [SerializeField] private float antiRollForce = 28000f;
        [SerializeField] private float downforceFactor = 35f;

        [Header("Runtime Build Config")]
        [SerializeField] private TruckBuildConfig buildConfig = new TruckBuildConfig();

        private Rigidbody _rb;
        private TruckDamageController _damageController;
        private DrivetrainSimulation _drivetrain;
        private DrivetrainOutput _lastOutput;
        private SurfacePhysicsResult _currentSurfaceStats;
        private TerrainSurfaceType _dominantSurface = TerrainSurfaceType.Asphalt;

        private float _steerInput;
        private float _smoothedSteer;
        private float _currentSteerAngleDeg;
        private float _throttleInput;
        private float _brakeInput;
        private DriveMode _driveMode = DriveMode.DriveAuto;
        private int _requestedManualGear = 1;
        private bool _parkingBrake;
        private bool _diffLockEngaged;
        private bool _awd6x6Engaged;
        private int _jakeBrakeStage = 2; // 0 = Off, 1 = Low, 2 = Med, 3 = Full 6-cyl
        private bool _gearHoldEnabled;
        private bool _lowReverseSelected = true;
        private bool _headlightsOn = true;
        private bool _strobesOn;
        private bool _wipersOn;
        private bool _tireChainsActive;
        private float _attachedTrailerMassKg;
        private float _brakeEffectivenessMultiplier = 1.0f;

        public DrivetrainOutput Telemetry => _lastOutput;
        public SurfacePhysicsResult CurrentSurfaceStats => _currentSurfaceStats;
        public TerrainSurfaceType DominantSurface => _dominantSurface;
        public DriveMode CurrentDriveMode => _driveMode;
        public TruckBuildConfig BuildConfig => buildConfig;
        public Transform FifthWheelPivot => fifthWheelPivot;
        public bool IsAutomatedTransmission => _drivetrain == null || _drivetrain.Config.IsAutomatedTransmission;
        public bool GearHoldEnabled => _gearHoldEnabled;
        public int JakeBrakeStage => _jakeBrakeStage;
        public bool JakeBrakeEnabled => _jakeBrakeStage > 0;
        public bool ParkingBrake => _parkingBrake;
        public bool DiffLockEngaged => _diffLockEngaged;
        public bool Awd6x6Engaged => _awd6x6Engaged;
        public bool HeadlightsOn => _headlightsOn;
        public bool StrobesOn => _strobesOn;
        public bool WipersOn => _wipersOn;
        public bool TireChainsActive => _tireChainsActive;
        public float SmoothedSteer => _smoothedSteer;
        public float CurrentSteerAngleDegrees => _currentSteerAngleDeg;
        public Rigidbody Body => _rb;
        public float FuelRemainingLiters => _drivetrain != null ? _drivetrain.FuelLiters : 0f;
        public float FuelCapacityLiters => _drivetrain != null ? _drivetrain.FuelCapacityLiters : 680f;
        public float FuelNormalized => FuelCapacityLiters > 0f ? Mathf.Clamp01(FuelRemainingLiters / FuelCapacityLiters) : 0f;
        public bool IsLowFuel => FuelNormalized < 0.15f;
        public float BrakeEffectivenessMultiplier => _brakeEffectivenessMultiplier;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _damageController = GetComponent<TruckDamageController>();
            InitializeFromConfig(buildConfig);
        }

        public void SetAttachedTrailerMass(float trailerMassKg)
        {
            _attachedTrailerMassKg = Mathf.Max(0f, trailerMassKg);
        }

        public void SetBrakeEffectivenessMultiplier(float effectivenessMultiplier)
        {
            _brakeEffectivenessMultiplier = Mathf.Clamp(effectivenessMultiplier, 0.25f, 1.0f);
        }

        public void ConfigureRuntimeParts(
            TruckWheelSlot[] wheelSlots,
            Transform comAnchor,
            Transform fifthWheel,
            Light[] truckHeadlights,
            Light[] strobeLights = null)
        {
            wheels = wheelSlots;
            centerOfMassAnchor = comAnchor;
            fifthWheelPivot = fifthWheel;
            headlights = truckHeadlights;
            amberStrobeLights = strobeLights;
            ApplyCenterOfMass();
            ApplyHeadlights();
        }

        public void InitializeFromConfig(TruckBuildConfig config)
        {
            float? preservedFuel = _drivetrain != null ? _drivetrain.FuelLiters : (float?)null;
            float? preservedAir = _drivetrain != null ? _drivetrain.AirPressurePsi : (float?)null;

            buildConfig = config ?? new TruckBuildConfig();
            TruckCustomizationValidator.SanitizeToDutyClass(buildConfig);
            if (_rb == null) _rb = GetComponent<Rigidbody>();

            _rb.mass = Mathf.Max(6500f, buildConfig.ChassisMassKg);
            _rb.linearDamping = 0.05f;
            _rb.angularDamping = 0.55f;
            ApplyCenterOfMass();

            float tankLiters = buildConfig.CabStyle == CabStyle.HighRoofAeroSleeper ? 1050f :
                               buildConfig.CabStyle == CabStyle.FlatTopSleeper ? 850f : 600f;

            var drivetrainConfig = new DrivetrainConfig
            {
                Transmission = buildConfig.Transmission,
                Horsepower = buildConfig.EngineHorsepower,
                PeakTorqueNm = buildConfig.PeakTorqueNm,
                FinalDriveRatio = buildConfig.DutyClass == TruckDutyClass.SevereVocational ? 4.10f : 3.55f,
                FuelCapacityLiters = tankLiters
            };
            _drivetrain = new DrivetrainSimulation(drivetrainConfig, preservedFuel, preservedAir);

            _driveMode = drivetrainConfig.IsAutomatedTransmission ? DriveMode.DriveAuto : DriveMode.SequentialManual;
            _requestedManualGear = 1;
            _gearHoldEnabled = false;

            if (!buildConfig.SupportsAwd6x6) _awd6x6Engaged = false;
            if (!buildConfig.HasDiffLock) _diffLockEngaged = false;
            _tireChainsActive = buildConfig.HasTireChains;
            _strobesOn = buildConfig.HasAmberStrobeBar;

            ApplySuspensionRideHeight();
            ApplyHeadlights();
        }

        public void SetDriverInputs(float steer, float throttle, float brake)
        {
            _steerInput = Mathf.Clamp(steer, -1f, 1f);
            _throttleInput = Mathf.Clamp01(throttle);
            _brakeInput = Mathf.Clamp01(brake);
        }

        public void SetDriveMode(DriveMode mode)
        {
            _driveMode = mode;
            if (mode == DriveMode.DriveAuto) _gearHoldEnabled = false;
        }

        public void ToggleGearHold()
        {
            if (IsAutomatedTransmission)
            {
                _gearHoldEnabled = !_gearHoldEnabled;
            }
        }

        public void ShiftManualGear(int delta)
        {
            int maxGear = _drivetrain != null ? _drivetrain.ForwardGearCount : 12;
            if (_driveMode == DriveMode.Reverse && delta > 0)
            {
                _driveMode = IsAutomatedTransmission ? DriveMode.DriveAuto : DriveMode.SequentialManual;
                _requestedManualGear = 1;
                return;
            }

            if (IsAutomatedTransmission)
            {
                // On DT12 Automated, pressing +/- locks Gear Hold at the chosen gear!
                int current = _drivetrain != null && _drivetrain.CurrentGear > 0 ? _drivetrain.CurrentGear : 1;
                _requestedManualGear = Mathf.Clamp(current + delta, 1, maxGear);
                _gearHoldEnabled = true;
                _driveMode = DriveMode.SequentialManual;
            }
            else
            {
                _driveMode = DriveMode.SequentialManual;
                _requestedManualGear = Mathf.Clamp(_requestedManualGear + delta, 1, maxGear);
            }
        }

        public void ToggleParkingBrake() => _parkingBrake = !_parkingBrake;

        public void CycleJakeBrakeStage()
        {
            _jakeBrakeStage = (_jakeBrakeStage + 1) % 4; // 0 -> 1 -> 2 -> 3 -> 0
        }

        public void ToggleJakeBrake() => CycleJakeBrakeStage();
        public void ToggleWipers() => _wipersOn = !_wipersOn;
        public void ToggleStrobes() => _strobesOn = !_strobesOn;

        public void ToggleDiffLock()
        {
            if (buildConfig.HasDiffLock) _diffLockEngaged = !_diffLockEngaged;
        }

        public void ToggleAwd6x6()
        {
            if (buildConfig.SupportsAwd6x6) _awd6x6Engaged = !_awd6x6Engaged;
        }

        public void ToggleTireChains()
        {
            if (buildConfig.DutyClass == TruckDutyClass.SevereVocational) _tireChainsActive = !_tireChainsActive;
        }

        public void ToggleHeadlights()
        {
            _headlightsOn = !_headlightsOn;
            ApplyHeadlights();
        }

        public void AddFuelLiters(float liters) => _drivetrain?.AddFuel(liters);
        public void RefuelFull() => _drivetrain?.RefuelFull();

        private void ApplySuspensionRideHeight()
        {
            if (wheels == null) return;
            float suspDist;
            switch (buildConfig.SuspensionStance)
            {
                case SuspensionStance.ShowLowered: suspDist = 0.14f; break;
                case SuspensionStance.VocationalHighClearance: suspDist = 0.30f; break;
                case SuspensionStance.LiftedForestryOffRoad: suspDist = 0.38f; break;
                case SuspensionStance.HighwayStandard:
                default: suspDist = 0.22f; break;
            }

            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i].Collider != null) wheels[i].Collider.suspensionDistance = suspDist;
            }
        }

        private void ApplyCenterOfMass()
        {
            if (_rb == null) return;
            if (centerOfMassAnchor != null) _rb.centerOfMass = transform.InverseTransformPoint(centerOfMassAnchor.position);
            else _rb.centerOfMass = new Vector3(0f, 0.72f, 0.45f);
        }

        private void ApplyHeadlights()
        {
            if (headlights == null) return;
            for (int i = 0; i < headlights.Length; i++)
            {
                if (headlights[i] != null) headlights[i].enabled = _headlightsOn;
            }
        }

        private void Update()
        {
            if (amberStrobeLights != null && amberStrobeLights.Length > 0)
            {
                bool flash = _strobesOn && (Mathf.FloorToInt(Time.time * 6f) % 2 == 0);
                for (int i = 0; i < amberStrobeLights.Length; i++)
                {
                    if (amberStrobeLights[i] != null) amberStrobeLights[i].enabled = flash;
                }
            }
        }

        private void FixedUpdate()
        {
            if (_drivetrain == null || wheels == null || wheels.Length == 0) return;

            float dt = Time.fixedDeltaTime;
            float forwardSpeedMps = Vector3.Dot(_rb.linearVelocity, transform.forward);

            bool precisionBackingMode = _driveMode == DriveMode.Reverse || _driveMode == DriveMode.LowRangeCrawler;
            float shapedThrottle = BackingAndDockSimulation.ComputePrecisionThrottle(_throttleInput, precisionBackingMode);

            var input = new DrivetrainInput
            {
                Throttle = shapedThrottle,
                Brake = _brakeInput,
                ServiceBrakeFadeLoss = Mathf.Clamp01(1f - _brakeEffectivenessMultiplier),
                Mode = _driveMode,
                ParkingBrake = _parkingBrake,
                GearHoldEnabled = _gearHoldEnabled,
                JakeBrakeStage = _jakeBrakeStage,
                RequestedManualGear = _requestedManualGear,
                LowReverseSelected = _lowReverseSelected,
                ForwardSpeedMps = forwardSpeedMps,
                GrossCombinationMassKg = _rb.mass + _attachedTrailerMassKg
            };
            _lastOutput = _drivetrain.Step(input, dt);

            _smoothedSteer = Mathf.MoveTowards(_smoothedSteer, _steerInput, dt * steeringResponseSpeed);
            float speedFactor = Mathf.Clamp01(_lastOutput.SpeedMph / 60f);
            float maxSteer = Mathf.Lerp(lowSpeedMaxSteerAngle, highSpeedMaxSteerAngle, speedFactor);
            if (_diffLockEngaged && _dominantSurface == TerrainSurfaceType.Asphalt)
            {
                maxSteer *= 0.85f;
            }
            _currentSteerAngleDeg = _smoothedSteer * maxSteer;

            int drivenWheelCount = 0;
            int rearDriveWheelCount = 0;
            for (int i = 0; i < wheels.Length; i++)
            {
                if (IsWheelDriven(wheels[i])) drivenWheelCount++;
                if (wheels[i].IsRearDriveAxle) rearDriveWheelCount++;
            }
            drivenWheelCount = Mathf.Max(1, drivenWheelCount);
            rearDriveWheelCount = Mathf.Max(1, rearDriveWheelCount);

            if (_damageController == null) _damageController = GetComponent<TruckDamageController>();
            float engineHealthMult = _damageController != null ? _damageController.EnginePowerMultiplier : 1.0f;

            float torquePerWheel = (_lastOutput.TotalWheelDriveTorqueNm * engineHealthMult) / drivenWheelCount;
            float weatherWetness = WeatherManager.Instance != null ? WeatherManager.Instance.Wetness : 0f;

            TerrainSurfaceType worstSurface = TerrainSurfaceType.Asphalt;
            float avgDrag = 0f;
            int groundedCount = 0;
            SurfacePhysicsResult worstStats = SurfacePhysicsCalculator.Evaluate(
                TerrainSurfaceType.Asphalt,
                buildConfig.TireCompound,
                weatherWetness,
                _diffLockEngaged,
                _awd6x6Engaged,
                0f,
                buildConfig.SuspensionStance,
                _tireChainsActive);

            for (int i = 0; i < wheels.Length; i++)
            {
                TruckWheelSlot slot = wheels[i];
                if (slot.Collider == null) continue;

                if (slot.IsSteerAxle) slot.Collider.steerAngle = _smoothedSteer * maxSteer;

                TerrainSurfaceType wheelSurface = TerrainSurfaceType.Asphalt;
                float mudDepth = 0f;
                bool grounded = slot.Collider.GetGroundHit(out WheelHit hit);
                if (grounded && hit.collider != null)
                {
                    groundedCount++;
                    SurfaceZone zone = hit.collider.GetComponent<SurfaceZone>();
                    if (zone != null)
                    {
                        wheelSurface = zone.SurfaceType;
                        mudDepth = zone.MudDepth;
                    }
                }

                SurfacePhysicsResult surfaceStats = SurfacePhysicsCalculator.Evaluate(
                    wheelSurface,
                    buildConfig.TireCompound,
                    weatherWetness,
                    _diffLockEngaged,
                    _awd6x6Engaged,
                    mudDepth,
                    buildConfig.SuspensionStance,
                    _tireChainsActive);

                if ((int)wheelSurface >= (int)worstSurface)
                {
                    worstSurface = wheelSurface;
                    worstStats = surfaceStats;
                }
                avgDrag += surfaceStats.RollingDrag;

                WheelFrictionCurve fwdFriction = slot.Collider.forwardFriction;
                fwdFriction.stiffness = surfaceStats.ForwardGrip;
                slot.Collider.forwardFriction = fwdFriction;

                WheelFrictionCurve sideFriction = slot.Collider.sidewaysFriction;
                sideFriction.stiffness = surfaceStats.LateralGrip;
                slot.Collider.sidewaysFriction = sideFriction;

                float appliedTorque = IsWheelDriven(slot) ? torquePerWheel : 0f;
                if (_diffLockEngaged && grounded && Mathf.Abs(hit.forwardSlip) > 0.65f)
                {
                    appliedTorque *= 0.85f;
                }

                slot.Collider.motorTorque = appliedTorque;
                slot.Collider.brakeTorque = DrivetrainSimulation.ComputeWheelBrakeTorqueNm(
                    slot.IsRearDriveAxle,
                    wheels.Length,
                    rearDriveWheelCount,
                    _lastOutput);

                if (slot.VisualMesh != null)
                {
                    slot.Collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
                    if (grounded && surfaceStats.SinkageMeters > 0.005f)
                    {
                        pos -= transform.up * surfaceStats.SinkageMeters;
                    }
                    slot.VisualMesh.position = pos;
                    slot.VisualMesh.rotation = rot;
                }
            }

            _dominantSurface = worstSurface;
            _currentSurfaceStats = worstStats;

            if (groundedCount > 0)
            {
                float normalizedDrag = avgDrag / wheels.Length;
                Vector3 horizontalVel = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
                _rb.AddForce(-horizontalVel * (_rb.mass * normalizedDrag * 1.45f), ForceMode.Force);
                _rb.AddForce(-transform.up * (downforceFactor * horizontalVel.magnitude), ForceMode.Force);
                ApplyAntiRollStabilization();
            }
        }

        private bool IsWheelDriven(TruckWheelSlot slot)
        {
            if (slot.IsRearDriveAxle) return true;
            if (slot.IsSteerAxle && _awd6x6Engaged && buildConfig.SupportsAwd6x6) return true;
            return false;
        }

        private void ApplyAntiRollStabilization()
        {
            for (int i = 0; i + 1 < wheels.Length; i += 2)
            {
                WheelCollider left = wheels[i].Collider;
                WheelCollider right = wheels[i + 1].Collider;
                if (left == null || right == null) continue;

                float travelL = 1.0f;
                float travelR = 1.0f;

                bool groundedL = left.GetGroundHit(out WheelHit hitL);
                if (groundedL)
                {
                    travelL = (-left.transform.InverseTransformPoint(hitL.point).y - left.radius) / left.suspensionDistance;
                }

                bool groundedR = right.GetGroundHit(out WheelHit hitR);
                if (groundedR)
                {
                    travelR = (-right.transform.InverseTransformPoint(hitR.point).y - right.radius) / right.suspensionDistance;
                }

                float rollForce = (travelL - travelR) * antiRollForce;
                if (groundedL) _rb.AddForceAtPosition(left.transform.up * -rollForce, left.transform.position);
                if (groundedR) _rb.AddForceAtPosition(right.transform.up * rollForce, right.transform.position);
            }
        }
    }
}
