using System;

namespace AmericanDiesel.Simulation
{
    public enum TransmissionType
    {
        DetroitDT12Automated = 0,     // 12-speed Automated (auto shifts + skip-shift when light + Gear Hold)
        Eaton10SpeedManual = 1,       // Classic 10-speed manual (+ / - shift)
        Eaton13SpeedManual = 2,       // Highway 13-speed manual with high-range half-splits
        Eaton18SpeedHeavyManual = 3   // Heavy Haul / Vocational 18-speed with LL creeper gears
    }

    public enum DriveMode
    {
        Park = 0,
        Reverse = 1,
        Neutral = 2,
        DriveAuto = 3,
        LowRangeCrawler = 4,
        SequentialManual = 5
    }

    public sealed class DrivetrainConfig
    {
        public TransmissionType Transmission { get; set; } = TransmissionType.DetroitDT12Automated;
        public float Horsepower { get; set; } = 525f;
        public float PeakTorqueNm { get; set; } = 2500f;
        public float IdleRpm { get; set; } = 650f;
        public float GovernorRpm { get; set; } = 2100f; // Hard diesel governor capping speed in every gear
        public float PeakTorqueRpm { get; set; } = 1350f;
        public float FinalDriveRatio { get; set; } = 3.55f;
        public float WheelRadiusMeters { get; set; } = 0.53f;
        public float MaxBrakeTorqueNm { get; set; } = 17500f;
        public float MaxJakeBrakeTorqueNm { get; set; } = 5200f; // Stage 3 full 6-cylinder compression brake
        public float FuelCapacityLiters { get; set; } = 680f;

        public bool IsAutomatedTransmission => Transmission == TransmissionType.DetroitDT12Automated;

        public float[] GetForwardGearRatios()
        {
            switch (Transmission)
            {
                case TransmissionType.Eaton10SpeedManual:
                    return new float[] { 12.80f, 9.25f, 6.76f, 4.90f, 3.58f, 2.61f, 1.89f, 1.38f, 1.00f, 0.74f };

                case TransmissionType.Eaton13SpeedManual:
                    return new float[]
                    {
                        12.31f, 8.64f, 6.11f, 4.43f, 3.23f,
                        2.29f, 1.95f, 1.62f, 1.38f, 1.17f, 1.00f, 0.86f, 0.73f
                    };

                case TransmissionType.Eaton18SpeedHeavyManual:
                    // Real Eaton Fuller RTLO-18918B ratios: LL (14.40), LH (12.29), 1L..8H (0.73)
                    return new float[]
                    {
                        14.40f, 12.29f, 8.56f, 7.30f, 6.05f, 5.16f, 4.38f, 3.74f, 3.20f, 2.73f,
                        2.28f, 1.95f, 1.62f, 1.38f, 1.17f, 1.00f, 0.86f, 0.73f
                    };

                case TransmissionType.DetroitDT12Automated:
                default:
                    // Real Detroit DT12 Overdrive ratios (1st 11.67 -> 12th 0.78)
                    return new float[]
                    {
                        11.67f, 9.10f, 7.05f, 5.50f, 4.40f, 3.43f,
                        2.65f, 2.07f, 1.60f, 1.25f, 1.00f, 0.78f
                    };
            }
        }

        public string GetGearDisplayLabel(int gearIndex)
        {
            if (gearIndex < 0) return gearIndex == -2 ? "RL" : "R";
            if (gearIndex == 0) return "N";

            if (Transmission == TransmissionType.Eaton18SpeedHeavyManual)
            {
                string[] labels18 = new string[]
                {
                    "LL", "LH", "1L", "1H", "2L", "2H", "3L", "3H", "4L", "4H",
                    "5L", "5H", "6L", "6H", "7L", "7H", "8L", "8H"
                };
                int idx = Math.Max(0, Math.Min(labels18.Length - 1, gearIndex - 1));
                return labels18[idx];
            }

            if (Transmission == TransmissionType.Eaton13SpeedManual)
            {
                string[] labels13 = new string[]
                {
                    "L", "1", "2", "3", "4", "5L", "5H", "6L", "6H", "7L", "7H", "8L", "8H"
                };
                int idx = Math.Max(0, Math.Min(labels13.Length - 1, gearIndex - 1));
                return labels13[idx];
            }

            return Transmission == TransmissionType.DetroitDT12Automated ? $"A{gearIndex}" : $"{gearIndex}";
        }

        public float GetReverseGearRatio(bool lowReverse)
        {
            if (Transmission == TransmissionType.Eaton18SpeedHeavyManual)
            {
                return lowReverse ? 15.06f : 12.85f;
            }
            return lowReverse ? 13.10f : 10.60f;
        }
    }

    public struct DrivetrainInput
    {
        public float Throttle;               // 0..1
        public float Brake;                  // 0..1
        public float ServiceBrakeFadeLoss;   // 0 = cool full brakes, up to 0.70 = thermal brake fade loss
        public DriveMode Mode;
        public bool ParkingBrake;
        public bool GearHoldEnabled;         // For DT12 automated: locks current gear so it won't upshift
        public int JakeBrakeStage;           // 0 = Off, 1 = Low (2 cyl), 2 = Med (4 cyl), 3 = Full (6 cyl)
        public int RequestedManualGear;      // 1..N for Eaton manual or DT12 manual override
        public bool LowReverseSelected;
        public float ForwardSpeedMps;
        public float GrossCombinationMassKg; // Affects DT12 empty skip-shifting!
    }

    public struct DrivetrainOutput
    {
        public float EngineRpm;
        public int CurrentGear;              // -2/-1 Reverse, 0 Neutral/Park, 1..N Forward
        public string GearLabel;
        public float GearMaxGovernedSpeedMph;
        public bool IsGovernorLimiting;
        public float TotalWheelDriveTorqueNm;
        public float TotalServiceBrakeTorqueNm;  // Service & parking air brakes ONLY (all tractor & trailer wheels)
        public float EngineBrakeDriveTorqueNm;   // Jake brake & engine overspeed drag (rear drive wheels ONLY!)
        public float JakeBrakeActiveIntensity;   // 0..1
        public float AirPressurePsi;             // 0..125 PSI
        public bool IsLowAirWarning;             // < 60 PSI buzzer + dash red lamp
        public bool AreSpringBrakesLocked;       // < 30 PSI emergency pop-out until rebuilt > 65 PSI
        public float FuelRemainingLiters;
        public float SpeedMph;
        public bool IsLowRangeActive;
    }

    /// <summary>
    /// Authentic heavy American diesel drivetrain simulation:
    /// - Per-transmission behavior (DT12 Automated with skip-shift & Gear Hold vs. Eaton 10/13/18-speed manuals)
    /// - Strict per-gear RPM governor capping speed even at 100% full throttle
    /// - 3-Stage Jake Brake compression retarding (applied strictly to rear drive wheels)
    /// - Dual-circuit Air Brake PSI system with thermal brake fade, <60 PSI warning, and <30 PSI spring brake lock!
    /// </summary>
    public sealed class DrivetrainSimulation
    {
        public const float MaxAirPressurePsi = 125f;
        public const float LowAirWarningThresholdPsi = 60f;
        public const float SpringBrakeLockThresholdPsi = 30f;
        public const float SpringBrakeReleaseThresholdPsi = 65f;

        private readonly DrivetrainConfig _config;
        private readonly float[] _forwardRatios;
        private float _currentRpm;
        private int _currentGear;
        private float _fuelLiters;
        private float _airPressurePsi = 118f;
        private bool _springBrakesPoppedOut;
        private float _shiftCooldown;
        private float _previousBrakeInput;

        public DrivetrainSimulation(
            DrivetrainConfig config,
            float? preservedFuelLiters = null,
            float? preservedAirPressurePsi = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _forwardRatios = _config.GetForwardGearRatios();
            _currentRpm = _config.IdleRpm;
            _currentGear = _config.IsAutomatedTransmission ? 1 : 1;
            _fuelLiters = preservedFuelLiters.HasValue
                ? Clamp(preservedFuelLiters.Value, 0f, _config.FuelCapacityLiters)
                : _config.FuelCapacityLiters;
            if (preservedAirPressurePsi.HasValue)
            {
                _airPressurePsi = Clamp(preservedAirPressurePsi.Value, 0f, MaxAirPressurePsi);
                _springBrakesPoppedOut = _airPressurePsi < SpringBrakeLockThresholdPsi;
            }
        }

        public DrivetrainConfig Config => _config;
        public int ForwardGearCount => _forwardRatios.Length;
        public float FuelLiters => _fuelLiters;
        public float FuelCapacityLiters => _config.FuelCapacityLiters;
        public float AirPressurePsi => _airPressurePsi;
        public int CurrentGear => _currentGear;
        public float CurrentRpm => _currentRpm;

        public void RefuelFull() => _fuelLiters = _config.FuelCapacityLiters;

        /// <summary>
        /// Splits service brakes across all tractor wheels and restricts Jake / engine brake
        /// retarding strictly to rear drive wheels (never steer axle or trailer wheels).
        /// </summary>
        public static float ComputeWheelBrakeTorqueNm(
            bool isRearDriveAxle,
            int totalTractorWheels,
            int rearDriveWheels,
            DrivetrainOutput output)
        {
            int safeTotal = Math.Max(1, totalTractorWheels);
            int safeDrive = Math.Max(1, rearDriveWheels);
            float serviceShare = output.TotalServiceBrakeTorqueNm / safeTotal;
            float engineBrakeShare = isRearDriveAxle ? (output.EngineBrakeDriveTorqueNm / safeDrive) : 0f;
            return serviceShare + engineBrakeShare;
        }

        public void AddFuel(float liters)
        {
            if (liters <= 0f) return;
            _fuelLiters = Math.Min(_config.FuelCapacityLiters, _fuelLiters + liters);
        }

        public void RechargeAirFull()
        {
            _airPressurePsi = MaxAirPressurePsi;
            _springBrakesPoppedOut = false;
        }

        /// <summary>
        /// Exact physical governed top speed (MPH) in the specified gear at 2,100 RPM governor.
        /// </summary>
        public float ComputeGovernedSpeedMphForGear(int gearIndex, bool lowReverse = false)
        {
            float ratio = GetEffectiveRatio(gearIndex, lowReverse);
            if (ratio <= 0.01f) return 0f;
            float wheelRpmAtGov = _config.GovernorRpm / ratio;
            float mps = (wheelRpmAtGov / 60f) * (2f * (float)Math.PI * _config.WheelRadiusMeters);
            return mps * 2.236936f;
        }

        public DrivetrainOutput Step(DrivetrainInput input, float deltaTime)
        {
            float dt = Math.Max(0.001f, Math.Min(deltaTime, 0.1f));
            if (_shiftCooldown > 0f) _shiftCooldown -= dt;

            float throttle = Clamp01(input.Throttle);
            float brake = Clamp01(input.Brake);
            float absSpeedMps = Math.Abs(input.ForwardSpeedMps);
            float speedMph = absSpeedMps * 2.236936f;

            // 1. Air Brake PSI Simulation (Fanning/pumping drains air; engine compressor rebuilds it!)
            UpdateAirBrakeSystem(brake, dt);
            bool effectiveParkingLock = input.ParkingBrake || _springBrakesPoppedOut;

            // 2. Determine Active Gear according to Transmission Type (DT12 Automated vs Eaton 10/13/18 Manual)
            int maxGear = _forwardRatios.Length;
            bool isLowCrawlerMode = input.Mode == DriveMode.LowRangeCrawler;

            if (input.Mode == DriveMode.Park || input.Mode == DriveMode.Neutral)
            {
                _currentGear = 0;
            }
            else if (input.Mode == DriveMode.Reverse)
            {
                _currentGear = input.LowReverseSelected ? -2 : -1;
            }
            else if (!_config.IsAutomatedTransmission || input.Mode == DriveMode.SequentialManual)
            {
                // Real Eaton Fuller 10/13/18-speed manual: strictly stays in the driver's chosen gear!
                _currentGear = ClampInt(input.RequestedManualGear, 1, maxGear);
            }
            else
            {
                // Detroit DT12 Automated: shifts automatically UNLESS driver activates Gear Hold!
                if (_currentGear < 1)
                {
                    // Realistic DT12 empty skip-start: starts in 3rd when bobtail/light, 1st when loaded heavy!
                    bool isLightBobtail = input.GrossCombinationMassKg > 0f && input.GrossCombinationMassKg < 13000f;
                    _currentGear = (isLightBobtail && !isLowCrawlerMode) ? 3 : 1;
                }

                if (!input.GearHoldEnabled)
                {
                    int capGear = isLowCrawlerMode ? Math.Min(4, maxGear) : maxGear;
                    if (_currentGear > capGear) _currentGear = capGear;
                    UpdateAutomatedShifting(absSpeedMps, throttle, 1, capGear, input.GrossCombinationMassKg);
                }
            }

            // 3. Engine RPM & Hard Per-Gear Governor Speed Cap
            float effectiveRatio = GetEffectiveRatio(_currentGear, input.LowReverseSelected);
            float wheelRpm = (absSpeedMps / (2f * (float)Math.PI * _config.WheelRadiusMeters)) * 60f;
            float coupledRpm = _currentGear != 0 ? (wheelRpm * effectiveRatio) : 0f;
            float gearGovMph = ComputeGovernedSpeedMphForGear(_currentGear, input.LowReverseSelected);

            float targetRpm;
            if (_currentGear != 0)
            {
                float slipLaunchRpm = _config.IdleRpm + throttle * 480f;
                targetRpm = Math.Max(coupledRpm, slipLaunchRpm);
            }
            else
            {
                targetRpm = _config.IdleRpm + throttle * (_config.GovernorRpm - _config.IdleRpm) * 0.80f;
            }

            targetRpm = Clamp(targetRpm, _config.IdleRpm, _config.GovernorRpm + 280f);
            float rpmLerp = 1f - (float)Math.Exp(-dt * 9.0f);
            _currentRpm = _currentRpm + (targetRpm - _currentRpm) * rpmLerp;

            // Strict Diesel Governor: full throttle pulls hard up to ~1980 RPM, then smoothly cuts fuel to 0 at 2100 RPM!
            bool governorLimiting = false;
            float governorFactor = 1.0f;
            if (_currentGear != 0 && coupledRpm >= _config.GovernorRpm - 140f)
            {
                governorLimiting = true;
                governorFactor = 1.0f - Clamp01((coupledRpm - (_config.GovernorRpm - 140f)) / 140f);
            }

            float engineTorqueNm = 0f;
            if (_fuelLiters > 0f && _currentGear != 0 && !effectiveParkingLock)
            {
                float curveFactor = EvaluateDieselTorqueCurve(_currentRpm);
                engineTorqueNm = _config.PeakTorqueNm * curveFactor * throttle * governorFactor;
            }

            float directionSign = _currentGear < 0 ? -1f : 1f;
            float totalWheelDriveTorque = engineTorqueNm * effectiveRatio * 0.87f * directionSign;

            // Gentle engine overspeed braking if rolling past the current gear's governed speed (e.g. downhill in low gear)
            float overspeedEngineDragNm = 0f;
            if (_currentGear != 0 && coupledRpm > _config.GovernorRpm + 40f)
            {
                float overRatio = Clamp01((coupledRpm - _config.GovernorRpm) / 350f);
                overspeedEngineDragNm = 3200f * overRatio;
            }

            // 4. 3-Stage Jake Brake (Stage 1: 35%, Stage 2: 68%, Stage 3: 100% 6-cylinder bark!)
            int jakeStage = ClampInt(input.JakeBrakeStage, 0, 3);
            float jakeIntensity = 0f;
            float jakeBrakeTorque = 0f;
            if (jakeStage > 0 && _currentGear != 0 && throttle < 0.05f && absSpeedMps > 1.8f && _currentRpm > 950f)
            {
                float stageMult = jakeStage == 1 ? 0.35f : (jakeStage == 2 ? 0.68f : 1.0f);
                float rpmFactor = Clamp01((_currentRpm - 950f) / (_config.GovernorRpm - 950f));
                jakeIntensity = stageMult * (0.40f + 0.60f * rpmFactor);
                jakeBrakeTorque = _config.MaxJakeBrakeTorqueNm * jakeIntensity;
            }

            // Service brakes scale with available air pressure AND thermal brake fade (until spring brakes lock!)
            float airBrakeEffectiveness = Clamp(_airPressurePsi / 85f, 0.25f, 1.0f);
            float thermalFadeEffectiveness = Clamp(1f - input.ServiceBrakeFadeLoss, 0.25f, 1.0f);
            float serviceBrakeTorque = effectiveParkingLock
                ? _config.MaxBrakeTorqueNm * 1.35f
                : (brake * _config.MaxBrakeTorqueNm * airBrakeEffectiveness * thermalFadeEffectiveness);
            float engineBrakeDriveTorque = effectiveParkingLock ? 0f : (jakeBrakeTorque + overspeedEngineDragNm);

            // 5. Diesel Fuel Burn
            if (_fuelLiters > 0f)
            {
                float idleBurn = 0.0025f;
                float loadBurn = (_currentGear != 0 ? throttle * governorFactor * 0.022f : throttle * 0.006f) * (_config.Horsepower / 500f);
                _fuelLiters = Math.Max(0f, _fuelLiters - (idleBurn + loadBurn) * dt);
            }

            return new DrivetrainOutput
            {
                EngineRpm = _currentRpm,
                CurrentGear = _currentGear,
                GearLabel = _config.GetGearDisplayLabel(_currentGear),
                GearMaxGovernedSpeedMph = gearGovMph,
                IsGovernorLimiting = governorLimiting,
                TotalWheelDriveTorqueNm = totalWheelDriveTorque,
                TotalServiceBrakeTorqueNm = serviceBrakeTorque,
                EngineBrakeDriveTorqueNm = engineBrakeDriveTorque,
                JakeBrakeActiveIntensity = jakeIntensity,
                AirPressurePsi = _airPressurePsi,
                IsLowAirWarning = _airPressurePsi < LowAirWarningThresholdPsi,
                AreSpringBrakesLocked = _springBrakesPoppedOut,
                FuelRemainingLiters = _fuelLiters,
                SpeedMph = speedMph,
                IsLowRangeActive = isLowCrawlerMode || (_currentGear >= 1 && _currentGear <= 4)
            };
        }

        private void UpdateAirBrakeSystem(float brakeInput, float dt)
        {
            // Initial brake application puff + sustained pedal air draw
            bool freshApplication = brakeInput > 0.15f && _previousBrakeInput <= 0.15f;
            if (freshApplication)
            {
                _airPressurePsi = Math.Max(0f, _airPressurePsi - 4.5f); // Real brake chamber fill drop!
            }
            if (brakeInput > 0.10f)
            {
                _airPressurePsi = Math.Max(0f, _airPressurePsi - (brakeInput * 2.6f * dt));
            }
            _previousBrakeInput = brakeInput;

            // Engine-driven air compressor builds PSI faster at higher RPM when fuel is present
            if (_fuelLiters > 0f && _airPressurePsi < MaxAirPressurePsi)
            {
                float rpmBoost = Clamp01((_currentRpm - _config.IdleRpm) / (_config.GovernorRpm - _config.IdleRpm));
                float rechargePsiPerSec = 3.2f + rpmBoost * 5.8f;
                _airPressurePsi = Math.Min(MaxAirPressurePsi, _airPressurePsi + rechargePsiPerSec * dt);
            }

            // Emergency spring brakes pop out below 30 PSI and stay locked until compressor builds back to 65 PSI
            if (_airPressurePsi <= SpringBrakeLockThresholdPsi)
            {
                _springBrakesPoppedOut = true;
            }
            else if (_springBrakesPoppedOut && _airPressurePsi >= SpringBrakeReleaseThresholdPsi)
            {
                _springBrakesPoppedOut = false;
            }
        }

        private void UpdateAutomatedShifting(float absSpeedMps, float throttle, int minGear, int maxGear, float gcwKg)
        {
            if (_shiftCooldown > 0f) return;

            float wheelRpm = (absSpeedMps / (2f * (float)Math.PI * _config.WheelRadiusMeters)) * 60f;
            float currentRatio = _forwardRatios[_currentGear - 1] * _config.FinalDriveRatio;
            float predictedRpm = wheelRpm * currentRatio;

            float upshiftRpm = 1580f + throttle * 310f;
            float downshiftRpm = 1020f + throttle * 160f;

            bool isLightBobtail = gcwKg > 0f && gcwKg < 13500f;
            int stepUp = (isLightBobtail && _currentGear <= 6 && throttle < 0.75f) ? 2 : 1;

            if (_currentGear < maxGear && predictedRpm > upshiftRpm)
            {
                _currentGear = Math.Min(maxGear, _currentGear + stepUp);
                _shiftCooldown = 0.38f;
            }
            else if (_currentGear > minGear && predictedRpm < downshiftRpm)
            {
                _currentGear--;
                _shiftCooldown = 0.30f;
            }
        }

        private float GetEffectiveRatio(int gear, bool lowReverse)
        {
            if (gear < 0) return _config.GetReverseGearRatio(lowReverse || gear == -2) * _config.FinalDriveRatio;
            if (gear == 0) return 0f;
            int idx = ClampInt(gear - 1, 0, _forwardRatios.Length - 1);
            return _forwardRatios[idx] * _config.FinalDriveRatio;
        }

        private float EvaluateDieselTorqueCurve(float rpm)
        {
            if (rpm < 950f) return Lerp(0.70f, 0.94f, Clamp01((rpm - _config.IdleRpm) / (950f - _config.IdleRpm)));
            if (rpm <= 1600f) return 1.0f;
            float over = Clamp01((rpm - 1600f) / (_config.GovernorRpm - 1600f));
            return Lerp(1.0f, 0.78f, over);
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
        private static int ClampInt(int v, int min, int max) => v < min ? min : (v > max ? max : v);
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}
