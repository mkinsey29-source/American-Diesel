using System;

namespace AmericanDiesel.Simulation
{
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
        public float Horsepower { get; set; } = 525f;
        public float PeakTorqueNm { get; set; } = 2500f;
        public float IdleRpm { get; set; } = 650f;
        public float RedlineRpm { get; set; } = 2100f;
        public float PeakTorqueRpm { get; set; } = 1350f;
        public float FinalDriveRatio { get; set; } = 3.70f;
        public float LowRangeMultiplier { get; set; } = 1.95f;
        public float WheelRadiusMeters { get; set; } = 0.53f;
        public float MaxBrakeTorqueNm { get; set; } = 16500f;
        public float JakeBrakeTorqueNm { get; set; } = 4400f;
        public float FuelCapacityLiters { get; set; } = 680f;

        public float[] ForwardGearRatios { get; set; } = new float[]
        {
            12.80f, 9.25f, 6.76f, 4.90f, 3.58f,
            2.61f, 1.89f, 1.38f, 1.00f, 0.74f
        };

        public float ReverseGearRatio { get; set; } = 11.50f;
    }

    public struct DrivetrainInput
    {
        public float Throttle;
        public float Brake;
        public DriveMode Mode;
        public bool ParkingBrake;
        public bool JakeBrakeEnabled;
        public int RequestedManualGear;
        public float ForwardSpeedMps;
    }

    public struct DrivetrainOutput
    {
        public float EngineRpm;
        public int CurrentGear;
        public float TotalWheelDriveTorqueNm;
        public float TotalServiceBrakeTorqueNm;
        public float JakeBrakeActiveIntensity;
        public float FuelRemainingLiters;
        public float SpeedMph;
        public bool IsLowRangeActive;
    }

    /// <summary>
    /// Sim-cade heavy American diesel drivetrain simulation (Auto D/N/R, Low-Range crawler,
    /// optional sequential shifting, Jake brake retarding, and fuel consumption).
    /// </summary>
    public sealed class DrivetrainSimulation
    {
        private readonly DrivetrainConfig _config;
        private float _currentRpm;
        private int _currentGear;
        private float _fuelLiters;
        private float _shiftCooldown;

        public DrivetrainSimulation(DrivetrainConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _currentRpm = _config.IdleRpm;
            _currentGear = 0;
            _fuelLiters = _config.FuelCapacityLiters;
        }

        public float FuelLiters => _fuelLiters;
        public float FuelCapacityLiters => _config.FuelCapacityLiters;
        public int CurrentGear => _currentGear;
        public float CurrentRpm => _currentRpm;

        public void RefuelFull() => _fuelLiters = _config.FuelCapacityLiters;

        public void AddFuel(float liters)
        {
            if (liters <= 0f) return;
            _fuelLiters = Math.Min(_config.FuelCapacityLiters, _fuelLiters + liters);
        }

        public DrivetrainOutput Step(DrivetrainInput input, float deltaTime)
        {
            float dt = Math.Max(0.001f, Math.Min(deltaTime, 0.1f));
            if (_shiftCooldown > 0f) _shiftCooldown -= dt;

            float throttle = Clamp01(input.Throttle);
            float brake = Clamp01(input.Brake);
            float absSpeedMps = Math.Abs(input.ForwardSpeedMps);
            float speedMph = absSpeedMps * 2.236936f;

            bool isLowRange = input.Mode == DriveMode.LowRangeCrawler;
            int maxGear = _config.ForwardGearRatios.Length;

            switch (input.Mode)
            {
                case DriveMode.Park:
                case DriveMode.Neutral:
                    _currentGear = 0;
                    break;

                case DriveMode.Reverse:
                    _currentGear = -1;
                    break;

                case DriveMode.SequentialManual:
                    _currentGear = ClampInt(input.RequestedManualGear, 1, maxGear);
                    break;

                case DriveMode.LowRangeCrawler:
                    if (_currentGear < 1 || _currentGear > 4) _currentGear = 1;
                    UpdateAutomaticShifting(absSpeedMps, throttle, 1, 4, _config.LowRangeMultiplier);
                    break;

                case DriveMode.DriveAuto:
                default:
                    if (_currentGear < 1) _currentGear = 1;
                    UpdateAutomaticShifting(absSpeedMps, throttle, 1, maxGear, 1.0f);
                    break;
            }

            float effectiveRatio = GetEffectiveRatio(_currentGear, isLowRange);
            float wheelRpm = (absSpeedMps / (2f * (float)Math.PI * _config.WheelRadiusMeters)) * 60f;
            float targetRpm;

            if (_currentGear != 0)
            {
                float coupledRpm = wheelRpm * effectiveRatio;
                float slipLaunchRpm = _config.IdleRpm + throttle * 520f;
                targetRpm = Math.Max(coupledRpm, slipLaunchRpm);
            }
            else
            {
                targetRpm = _config.IdleRpm + throttle * (_config.RedlineRpm - _config.IdleRpm) * 0.78f;
            }

            targetRpm = Clamp(targetRpm, _config.IdleRpm, _config.RedlineRpm + 100f);
            float rpmLerp = 1f - (float)Math.Exp(-dt * 8.5f);
            _currentRpm = _currentRpm + (targetRpm - _currentRpm) * rpmLerp;

            float engineTorqueNm = 0f;
            if (_fuelLiters > 0f && _currentGear != 0 && !input.ParkingBrake)
            {
                float curveFactor = EvaluateDieselTorqueCurve(_currentRpm);
                engineTorqueNm = _config.PeakTorqueNm * curveFactor * throttle;
                if (_currentRpm > _config.RedlineRpm) engineTorqueNm *= 0.15f;
            }

            float directionSign = _currentGear < 0 ? -1f : 1f;
            float totalWheelDriveTorque = engineTorqueNm * effectiveRatio * 0.86f * directionSign;

            float jakeIntensity = 0f;
            float jakeBrakeTorque = 0f;
            if (input.JakeBrakeEnabled && _currentGear != 0 && throttle < 0.05f && absSpeedMps > 2.0f && _currentRpm > 950f)
            {
                jakeIntensity = Clamp01((_currentRpm - 950f) / (_config.RedlineRpm - 950f));
                jakeBrakeTorque = _config.JakeBrakeTorqueNm * (0.45f + 0.55f * jakeIntensity);
            }

            float serviceBrakeTorque = input.ParkingBrake
                ? _config.MaxBrakeTorqueNm * 1.25f
                : (brake * _config.MaxBrakeTorqueNm + jakeBrakeTorque);

            if (_fuelLiters > 0f)
            {
                float idleBurn = 0.0025f;
                float loadBurn = (_currentGear != 0 ? throttle * 0.022f : throttle * 0.006f) * (_config.Horsepower / 500f);
                _fuelLiters = Math.Max(0f, _fuelLiters - (idleBurn + loadBurn) * dt);
            }

            return new DrivetrainOutput
            {
                EngineRpm = _currentRpm,
                CurrentGear = _currentGear,
                TotalWheelDriveTorqueNm = totalWheelDriveTorque,
                TotalServiceBrakeTorqueNm = serviceBrakeTorque,
                JakeBrakeActiveIntensity = jakeIntensity,
                FuelRemainingLiters = _fuelLiters,
                SpeedMph = speedMph,
                IsLowRangeActive = isLowRange
            };
        }

        private void UpdateAutomaticShifting(float absSpeedMps, float throttle, int minGear, int maxGear, float rangeMultiplier)
        {
            if (_shiftCooldown > 0f) return;

            float wheelRpm = (absSpeedMps / (2f * (float)Math.PI * _config.WheelRadiusMeters)) * 60f;
            float currentRatio = _config.ForwardGearRatios[_currentGear - 1] * _config.FinalDriveRatio * rangeMultiplier;
            float predictedRpm = wheelRpm * currentRatio;

            float upshiftRpm = 1650f + throttle * 250f;
            float downshiftRpm = 1050f + throttle * 140f;

            if (_currentGear < maxGear && predictedRpm > upshiftRpm)
            {
                _currentGear++;
                _shiftCooldown = 0.35f;
            }
            else if (_currentGear > minGear && predictedRpm < downshiftRpm)
            {
                _currentGear--;
                _shiftCooldown = 0.30f;
            }
        }

        private float GetEffectiveRatio(int gear, bool isLowRange)
        {
            float rangeMult = isLowRange ? _config.LowRangeMultiplier : 1.0f;
            if (gear < 0) return _config.ReverseGearRatio * _config.FinalDriveRatio * rangeMult;
            if (gear == 0) return 0f;
            int idx = ClampInt(gear - 1, 0, _config.ForwardGearRatios.Length - 1);
            return _config.ForwardGearRatios[idx] * _config.FinalDriveRatio * rangeMult;
        }

        private float EvaluateDieselTorqueCurve(float rpm)
        {
            if (rpm < 950f)
            {
                return Lerp(0.68f, 0.92f, Clamp01((rpm - _config.IdleRpm) / (950f - _config.IdleRpm)));
            }
            if (rpm <= 1600f) return 1.0f;
            float over = Clamp01((rpm - 1600f) / (_config.RedlineRpm - 1600f));
            return Lerp(1.0f, 0.72f, over);
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
        private static int ClampInt(int v, int min, int max) => v < min ? min : (v > max ? max : v);
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}
