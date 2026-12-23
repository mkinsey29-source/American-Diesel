namespace AmericanDiesel.Simulation
{
    /// <summary>
    /// Ground coverage constants and below-world safety-net predicates shared between
    /// the handcrafted HQ core sector (2,3) and runtime recovery controllers.
    /// </summary>
    public static class WorldGroundSafety
    {
        // Skipped HQ core sector (2,3) spans X [-500, +500] and Z [-500, +500]
        public const float HqCoreSectorMinX = -500f;
        public const float HqCoreSectorMaxX = 500f;
        public const float HqCoreSectorMinZ = -500f;
        public const float HqCoreSectorMaxZ = 500f;

        // Expanded valley ground spans X [-520, +520] and Z [-520, +600] so every edge
        // overlaps adjacent 1 km streamed sectors cleanly AND covers Timber Ridge (Z up to 556).
        public const float HqCoreGroundCenterX = 0f;
        public const float HqCoreGroundCenterY = -0.58f;
        public const float HqCoreGroundCenterZ = 40f;
        public const float HqCoreGroundWidthX = 1040f;
        public const float HqCoreGroundDepthZ = 1120f;

        // Below-world safety net threshold (meters)
        public const float DefaultFallBelowWorldThresholdY = -12f;

        public static float HqCoreGroundMinX => HqCoreGroundCenterX - (HqCoreGroundWidthX * 0.5f);
        public static float HqCoreGroundMaxX => HqCoreGroundCenterX + (HqCoreGroundWidthX * 0.5f);
        public static float HqCoreGroundMinZ => HqCoreGroundCenterZ - (HqCoreGroundDepthZ * 0.5f);
        public static float HqCoreGroundMaxZ => HqCoreGroundCenterZ + (HqCoreGroundDepthZ * 0.5f);

        public static bool IsPointCoveredByHqCoreGround(float x, float z)
        {
            return x >= HqCoreGroundMinX && x <= HqCoreGroundMaxX &&
                   z >= HqCoreGroundMinZ && z <= HqCoreGroundMaxZ;
        }

        public static bool CoversEntireSkippedHqCoreSector()
        {
            return HqCoreGroundMinX <= HqCoreSectorMinX &&
                   HqCoreGroundMaxX >= HqCoreSectorMaxX &&
                   HqCoreGroundMinZ <= HqCoreSectorMinZ &&
                   HqCoreGroundMaxZ >= HqCoreSectorMaxZ;
        }

        public static bool ShouldTriggerBelowWorldRecovery(float currentY, float thresholdY = DefaultFallBelowWorldThresholdY)
        {
            return currentY < thresholdY;
        }
    }
}
