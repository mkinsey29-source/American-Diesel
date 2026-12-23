using System;

namespace AmericanDiesel.Simulation
{
    public struct RolloverInput
    {
        public float TractorRollDegrees;       // Signed tilt around forward axis
        public float TrailerRollDegrees;       // Signed tilt around trailer forward axis
        public float CargoCenterOfGravityMeters;
        public float SpeedMph;
        public bool IsThrottleApplied;
        public TerrainSurfaceType Surface;
    }

    public struct RolloverAndStuckOutput
    {
        public float PeakRollDegrees;
        public float TipRiskNormalized;        // 0 = level, 1 = rolling over
        public bool IsTipWarning;              // > ~16 deg (adjusted by cargo CoG height)
        public bool IsRolledOver;              // > 56 deg sustained tilt
        public bool IsBoggedDownStuck;         // Full throttle in mud/river ford for > 3.5s with < 1.2 MPH progress
        public float StuckDurationSeconds;
    }

    /// <summary>
    /// Simulates high-CoG rural logging/quarry rollover risk, deep-mud bogged-down detection,
    /// heavy vocational winch pull tension, and roadside heavy-wrecker recovery fees.
    /// </summary>
    public sealed class RolloverAndRecoverySimulation
    {
        public const int HeavyWreckerRecoveryFeeUsd = 850;
        public const float MaxWinchReachMeters = 32f;
        public const float UnloadedCenterOfGravityMeters = 1.45f;

        private float _stuckTimer;
        private float _rolledOverTimer;

        public static float ResolveActiveCargoCogMeters(VocationalContract contract, ContractLifecycleState state)
        {
            if (contract == null || state != ContractLifecycleState.LoadedEnRoute)
            {
                return UnloadedCenterOfGravityMeters;
            }
            float raw = contract.CargoCenterOfGravityHeightMeters;
            return raw > 0f ? Clamp(raw, 1.2f, 2.8f) : UnloadedCenterOfGravityMeters;
        }

        public void ResetState()
        {
            _stuckTimer = 0f;
            _rolledOverTimer = 0f;
        }

        public RolloverAndStuckOutput Step(RolloverInput input, float deltaTime)
        {
            float dt = Math.Max(0.001f, Math.Min(deltaTime, 0.1f));

            float absTractorRoll = Math.Abs(input.TractorRollDegrees);
            float absTrailerRoll = Math.Abs(input.TrailerRollDegrees);
            float peakRoll = Math.Max(absTractorRoll, absTrailerRoll);

            // Tall timber log bunks (CoG ~2.35m) tip at noticeably shallower off-camber angles than lowboys!
            float cogFactor = Clamp(input.CargoCenterOfGravityMeters / 1.85f, 0.85f, 1.38f);
            float criticalRollDeg = 34f / cogFactor; // ~25 deg for tall log load, ~34 deg for standard
            float tipRisk = Clamp01((peakRoll - 6f) / Math.Max(10f, criticalRollDeg - 6f));

            if (peakRoll >= 56f)
            {
                _rolledOverTimer += dt;
            }
            else
            {
                _rolledOverTimer = Math.Max(0f, _rolledOverTimer - dt * 2f);
            }

            bool isOffRoadHazard = input.Surface == TerrainSurfaceType.MudTrack ||
                                   input.Surface == TerrainSurfaceType.RiverFord ||
                                   input.Surface == TerrainSurfaceType.LooseDirt;

            if (isOffRoadHazard && input.IsThrottleApplied && input.SpeedMph < 1.4f && peakRoll < 56f)
            {
                _stuckTimer += dt;
            }
            else
            {
                _stuckTimer = Math.Max(0f, _stuckTimer - dt * 2.5f);
            }

            return new RolloverAndStuckOutput
            {
                PeakRollDegrees = peakRoll,
                TipRiskNormalized = tipRisk,
                IsTipWarning = tipRisk >= 0.58f && _rolledOverTimer < 1.0f,
                IsRolledOver = _rolledOverTimer >= 1.2f,
                IsBoggedDownStuck = _stuckTimer >= 3.5f,
                StuckDurationSeconds = _stuckTimer
            };
        }

        /// <summary>
        /// Computes realistic heavy recovery winch pulling force (Newtons) based on truck duty class
        /// and bumper equipment. HeavyRecoveryWinch bumpers pull 45,000 lb (~200 kN) effortlessly;
        /// standard vocational tow-pin winches pull lighter rescue tension.
        /// </summary>
        public static float ComputeWinchPullForceNewtons(TruckBuildConfig config, float distanceMeters)
        {
            if (config == null || distanceMeters > MaxWinchReachMeters || distanceMeters < 1.5f)
            {
                return 0f;
            }

            if (config.DutyClass != TruckDutyClass.SevereVocational)
            {
                // Highway road trucks only carry a light emergency strap pull (not a heavy vocational hydraulic winch)
                return 55000f;
            }

            if (config.BumperStyle == BumperStyle.HeavyRecoveryWinch)
            {
                return 210000f; // 45,000 lb hydraulic severe-duty recovery winch!
            }

            return 145000f; // Heavy vocational tow-pin auxiliary winch
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
    }
}
