using System;

namespace AmericanDiesel.Simulation
{
    public enum DockDifficulty
    {
        EasyPullThrough = 0,       // Wide distribution/port yard — drive straight through or simple pull-in
        StandardSightSide90 = 1,   // Realistic warehouse 90° sight-side back with 24m concrete apron
        TightUrbanAlleyDock = 2,   // Narrow city retail/hardware alley back (17.5m apron, parked vans/bollards)
        HeavyHaulOversizePad = 3   // Extra-long RGN heavy machinery staging pad (requires wide approach swing)
    }

    /// <summary>
    /// Authentic US DOT / AASHTO commercial truck road dimensions so 53' trailers and
    /// 23.8m multi-axle Heavy Haul RGNs fit Harbor City intersections and docks realistically.
    /// </summary>
    public static class RoadScaleStandards
    {
        public const float StandardLaneWidthMeters = 3.66f;         // 12 ft US arterial/highway lane
        public const float TwoLaneRoadWidthMeters = 7.32f;          // 24 ft rural/city 2-lane
        public const float FourLaneBoulevardWidthMeters = 14.64f;   // 48 ft 4-lane city avenue
        public const float RoadShoulderWidthMeters = 2.44f;         // 8 ft paved shoulder
        public const float StandardCurbHeightMeters = 0.16f;        // 6-inch concrete city curb
        public const float StandardUrbanTurnRadiusMeters = 12.5f;   // Allows 53' trailer with proper wide swing
        public const float HeavyHaulArterialTurnRadiusMeters = 15.5f; // Allows 23.8m RGN using opposing lane swing
        public const float StandardDockBayWidthMeters = 3.90f;      // 12.8 ft dock bay (2.59m trailer + 0.65m per side)
        public const float DockPlateHeightMeters = 1.22f;           // 48-inch standard US loading dock height

        public static float GetMinimumApronDepthMeters(DockDifficulty difficulty, TrailerType trailer)
        {
            TrailerSpec spec = TrailerSpec.GetSpec(trailer);
            float trailerLen = spec.LengthMeters > 0f ? spec.LengthMeters : 10.5f;

            switch (difficulty)
            {
                case DockDifficulty.EasyPullThrough:
                    return trailerLen + 22.0f;
                case DockDifficulty.StandardSightSide90:
                    return trailerLen + 11.5f; // ~27.6m total apron for a 53' trailer (realistic warehouse)
                case DockDifficulty.TightUrbanAlleyDock:
                    return trailerLen + 5.8f;  // ~21.9m tight but mathematically workable with pull-ups!
                case DockDifficulty.HeavyHaulOversizePad:
                    return trailerLen + 14.0f;
                default:
                    return trailerLen + 12.0f;
            }
        }

        /// <summary>
        /// Estimates trailer rear-axle off-tracking inward sweep (meters) during a 90° turn.
        /// Explains why an 85-ton multi-axle RGN must swing dramatically wider than a 53' dry van!
        /// </summary>
        public static float EstimateTurnOffTrackingMeters(TrailerType trailer, float turnRadiusMeters)
        {
            TrailerSpec spec = TrailerSpec.GetSpec(trailer);
            float wheelbase = Math.Max(4.0f, spec.KingpinToRearAxleMeters);
            float r = Math.Max(wheelbase + 1.5f, turnRadiusMeters);
            // Geometric steady-state off-tracking approximation: R - sqrt(R^2 - L^2)
            double inner = Math.Sqrt(Math.Max(0.0, (r * r) - (wheelbase * wheelbase)));
            return (float)(r - inner);
        }

        /// <summary>
        /// Recommended maximum safe cornering speed (MPH) based on trailer CoG height, load mass, and turn radius.
        /// Heavy RGN generators and tall log loads must take city corners noticeably slower!
        /// </summary>
        public static float ComputeSafeCornerSpeedMph(
            float turnRadiusMeters,
            float cargoCenterOfGravityHeightMeters,
            bool isOversizeHeavyHaul)
        {
            float r = Math.Max(8f, turnRadiusMeters);
            float cog = Math.Max(1.1f, cargoCenterOfGravityHeightMeters);
            float lateralGThreshold = isOversizeHeavyHaul ? 0.24f : (0.42f / (cog * 0.62f));
            lateralGThreshold = Math.Max(0.20f, Math.Min(0.45f, lateralGThreshold));

            float maxSpeedMps = (float)Math.Sqrt(lateralGThreshold * 9.81f * r);
            return maxSpeedMps * 2.236936f;
        }
    }
}
