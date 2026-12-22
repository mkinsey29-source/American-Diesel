using System;

namespace AmericanDiesel.Simulation
{
    public enum TerrainSurfaceType
    {
        Asphalt = 0,
        PackedGravel = 1,
        LooseDirt = 2,
        MudTrack = 3,
        RiverFord = 4
    }

    public enum TireCompound
    {
        Highway = 0,
        AllTerrain = 1,
        DeepMudLogging = 2
    }

    public enum SuspensionStance
    {
        ShowLowered = 0,              // Highway road show-truck only (low ground clearance)
        HighwayStandard = 1,          // Standard OTR highway tractor height
        VocationalHighClearance = 2,  // Factory severe-duty heavy axle clearance
        LiftedForestryOffRoad = 3     // Lifted logging / mud / quarry suspension
    }

    public readonly struct SurfacePhysicsResult
    {
        public float ForwardGrip { get; }
        public float LateralGrip { get; }
        public float RollingDrag { get; }
        public float SinkageMeters { get; }
        public float WheelSpinResistance { get; }
        public bool IsBottomingOut { get; }

        public SurfacePhysicsResult(
            float forwardGrip,
            float lateralGrip,
            float rollingDrag,
            float sinkageMeters,
            float wheelSpinResistance,
            bool isBottomingOut)
        {
            ForwardGrip = forwardGrip;
            LateralGrip = lateralGrip;
            RollingDrag = rollingDrag;
            SinkageMeters = sinkageMeters;
            WheelSpinResistance = wheelSpinResistance;
            IsBottomingOut = isBottomingOut;
        }
    }

    /// <summary>
    /// Computes sim-cade tire traction, mud drag, tire-chain boost, ground clearance bottoming-out,
    /// and visual wheel sinkage from terrain type, tire compound, stance, wetness, and drivetrain assists.
    /// </summary>
    public static class SurfacePhysicsCalculator
    {
        public static SurfacePhysicsResult Evaluate(
            TerrainSurfaceType surface,
            TireCompound tires,
            float weatherWetness,
            bool diffLockEngaged,
            bool awd6x6Engaged,
            float localMudDepth = 0.0f,
            SuspensionStance stance = SuspensionStance.HighwayStandard,
            bool tireChainsEquipped = false)
        {
            float wetness = Clamp01(weatherWetness);
            float depth = Clamp01(localMudDepth);

            float baseForward;
            float baseLateral;
            float baseDrag;
            float baseSinkage;

            switch (surface)
            {
                case TerrainSurfaceType.Asphalt:
                    baseForward = Lerp(1.05f, 0.82f, wetness);
                    baseLateral = Lerp(1.05f, 0.80f, wetness);
                    baseDrag = Lerp(0.012f, 0.020f, wetness);
                    baseSinkage = 0.0f;
                    break;

                case TerrainSurfaceType.PackedGravel:
                    baseForward = Lerp(0.80f, 0.64f, wetness);
                    baseLateral = Lerp(0.76f, 0.60f, wetness);
                    baseDrag = Lerp(0.032f, 0.055f, wetness);
                    baseSinkage = Lerp(0.01f, 0.03f, wetness);
                    break;

                case TerrainSurfaceType.LooseDirt:
                    baseForward = Lerp(0.66f, 0.40f, wetness);
                    baseLateral = Lerp(0.62f, 0.42f, wetness);
                    baseDrag = Lerp(0.055f, 0.145f, wetness);
                    baseSinkage = Lerp(0.02f, 0.09f, wetness) * (0.6f + 0.4f * depth);
                    break;

                case TerrainSurfaceType.MudTrack:
                    baseForward = Lerp(0.42f, 0.25f, wetness) * Lerp(1.0f, 0.78f, depth);
                    baseLateral = Lerp(0.45f, 0.30f, wetness);
                    baseDrag = Lerp(0.14f, 0.30f, wetness) * (0.75f + 0.55f * depth);
                    baseSinkage = Lerp(0.06f, 0.18f, wetness) * (0.65f + 0.65f * depth);
                    break;

                case TerrainSurfaceType.RiverFord:
                    baseForward = Lerp(0.50f, 0.34f, wetness);
                    baseLateral = Lerp(0.50f, 0.36f, wetness);
                    baseDrag = Lerp(0.18f, 0.28f, wetness);
                    baseSinkage = Lerp(0.05f, 0.12f, wetness);
                    break;

                default:
                    baseForward = 0.9f;
                    baseLateral = 0.9f;
                    baseDrag = 0.02f;
                    baseSinkage = 0.0f;
                    break;
            }

            bool isOffRoad = surface != TerrainSurfaceType.Asphalt;
            float tireForwardMult;
            float tireLateralMult;
            float tireDragMult;

            switch (tires)
            {
                case TireCompound.Highway:
                    tireForwardMult = isOffRoad ? 0.74f : 1.06f;
                    tireLateralMult = isOffRoad ? 0.78f : 1.05f;
                    tireDragMult = isOffRoad ? 1.28f : 0.92f;
                    break;

                case TireCompound.AllTerrain:
                    tireForwardMult = isOffRoad ? 1.06f : 0.98f;
                    tireLateralMult = isOffRoad ? 1.04f : 0.98f;
                    tireDragMult = isOffRoad ? 0.95f : 1.02f;
                    break;

                case TireCompound.DeepMudLogging:
                    tireForwardMult = isOffRoad ? 1.36f : 0.90f;
                    tireLateralMult = isOffRoad ? 1.24f : 0.88f;
                    tireDragMult = isOffRoad ? 0.76f : 1.12f;
                    break;

                default:
                    tireForwardMult = 1.0f;
                    tireLateralMult = 1.0f;
                    tireDragMult = 1.0f;
                    break;
            }

            // Tire chains bite hard into deep mud/dirt/wet gravel, while feeling rough on dry pavement
            float chainForwardMult = 1.0f;
            float chainDragMult = 1.0f;
            if (tireChainsEquipped)
            {
                if (surface == TerrainSurfaceType.MudTrack || surface == TerrainSurfaceType.LooseDirt || surface == TerrainSurfaceType.RiverFord)
                {
                    chainForwardMult = 1.24f;
                    chainDragMult = 0.85f;
                }
                else if (surface == TerrainSurfaceType.Asphalt)
                {
                    chainForwardMult = 0.88f;
                    chainDragMult = 1.30f;
                }
            }

            // Realistic ground-clearance check: taking a slammed show-truck into rutted mud drags the bumper/frame!
            bool isBottomingOut = false;
            float clearanceDragPenalty = 1.0f;
            if (stance == SuspensionStance.ShowLowered &&
                (surface == TerrainSurfaceType.MudTrack || surface == TerrainSurfaceType.RiverFord || (surface == TerrainSurfaceType.LooseDirt && depth > 0.35f)))
            {
                isBottomingOut = true;
                clearanceDragPenalty = 1.85f;
            }
            else if (stance == SuspensionStance.LiftedForestryOffRoad && isOffRoad)
            {
                clearanceDragPenalty = 0.88f;
            }

            float diffForwardBonus = (diffLockEngaged && isOffRoad) ? 1.22f : 1.0f;
            float diffLateralPenalty = (diffLockEngaged && !isOffRoad) ? 0.92f : 1.0f;

            float awdForwardBonus = (awd6x6Engaged && isOffRoad) ? 1.18f : 1.0f;
            float awdDragRelief = (awd6x6Engaged && isOffRoad) ? 0.86f : 1.0f;

            float finalForward = Clamp(baseForward * tireForwardMult * chainForwardMult * diffForwardBonus * awdForwardBonus, 0.14f, 1.35f);
            float finalLateral = Clamp(baseLateral * tireLateralMult * diffLateralPenalty, 0.22f, 1.25f);
            float finalDrag = Clamp(baseDrag * tireDragMult * chainDragMult * awdDragRelief * clearanceDragPenalty, 0.008f, 0.65f);
            float finalSinkage = Clamp(baseSinkage * (tires == TireCompound.DeepMudLogging ? 0.85f : 1.0f), 0.0f, 0.22f);
            float spinResistance = isOffRoad ? Clamp(1.0f - finalForward * 0.55f, 0.2f, 0.85f) : 0.1f;

            return new SurfacePhysicsResult(finalForward, finalLateral, finalDrag, finalSinkage, spinResistance, isBottomingOut);
        }

        private static float Clamp01(float value) => value < 0f ? 0f : (value > 1f ? 1f : value);
        private static float Clamp(float value, float min, float max) => value < min ? min : (value > max ? max : value);
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}
