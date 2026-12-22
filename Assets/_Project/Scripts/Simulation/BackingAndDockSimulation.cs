using System;

namespace AmericanDiesel.Simulation
{
    public enum DockAlignmentState
    {
        NotInDockArea = 0,
        Approaching = 1,
        AdjustAngle = 2,
        AdjustLateralCenter = 3,
        ReadyToSetParkingBrake = 4,
        DockedComplete = 5
    }

    public struct DockAlignmentInput
    {
        public float LateralOffsetMeters;      // Signed distance from bay centerline
        public float LongitudinalErrorMeters;  // Distance from ideal rear-bumper stop line
        public float HeadingAngleErrorDegrees; // Angle between trailer forward and bay exit direction
        public float SpeedMph;
        public bool ParkingBrakeEngaged;
        public DockDifficulty Difficulty;
    }

    public struct DockAlignmentResult
    {
        public DockAlignmentState State;
        public float AlignmentScoreNormalized; // 0..1
        public string GuidancePrompt;
        public bool IsValidToComplete;
        public float DifficultyPayoutBonusRate; // +0% easy, +15% standard 90, +35% tight alley / heavy haul
    }

    /// <summary>
    /// Precision backing throttle curves and realistic loading-dock parking evaluation
    /// so tight alley backs feel tight, predictable, and genuinely rewarding.
    /// </summary>
    public static class BackingAndDockSimulation
    {
        /// <summary>
        /// Shapes tablet pedal input into an ultra-smooth micro-creep curve in Reverse or Low-Range
        /// so drivers can inch a 53' trailer or RGN accurately up to a concrete dock plate.
        /// </summary>
        public static float ComputePrecisionThrottle(float rawThrottle, bool isBackingOrLowCrawler)
        {
            float clamped = rawThrottle < 0f ? 0f : (rawThrottle > 1f ? 1f : rawThrottle);
            if (!isBackingOrLowCrawler) return clamped;

            // Gentle exponential curve: light taps deliver controlled 1-3 MPH creeping torque
            return (float)Math.Pow(clamped, 1.85) * 0.62f;
        }

        public static float GetDifficultyBonusRate(DockDifficulty difficulty)
        {
            switch (difficulty)
            {
                case DockDifficulty.EasyPullThrough: return 0.0f;
                case DockDifficulty.StandardSightSide90: return 0.15f;
                case DockDifficulty.TightUrbanAlleyDock: return 0.35f;
                case DockDifficulty.HeavyHaulOversizePad: return 0.30f;
                default: return 0.0f;
            }
        }

        public static DockAlignmentResult EvaluateDockAlignment(DockAlignmentInput input)
        {
            float absLat = Math.Abs(input.LateralOffsetMeters);
            float absLong = Math.Abs(input.LongitudinalErrorMeters);
            float absAngle = Math.Abs(input.HeadingAngleErrorDegrees);

            // Realistic dock tolerances (slightly tighter on Standard/Urban dock plates than open Heavy Haul pads)
            float maxLat = input.Difficulty == DockDifficulty.HeavyHaulOversizePad ? 1.35f : 0.72f;
            float maxLong = input.Difficulty == DockDifficulty.HeavyHaulOversizePad ? 2.40f : 1.35f;
            float maxAngle = input.Difficulty == DockDifficulty.HeavyHaulOversizePad ? 10.0f : 7.5f;

            float latScore = 1f - Math.Min(1f, absLat / (maxLat * 2.5f));
            float longScore = 1f - Math.Min(1f, absLong / (maxLong * 3.5f));
            float angleScore = 1f - Math.Min(1f, absAngle / (maxAngle * 3.0f));
            float totalScore = (latScore * 0.35f) + (longScore * 0.35f) + (angleScore * 0.30f);

            bool insideZone = absLat <= maxLat && absLong <= maxLong && absAngle <= maxAngle;
            bool stopped = input.SpeedMph < 1.2f;
            float bonus = GetDifficultyBonusRate(input.Difficulty);

            if (insideZone && stopped && input.ParkingBrakeEngaged)
            {
                return new DockAlignmentResult
                {
                    State = DockAlignmentState.DockedComplete,
                    AlignmentScoreNormalized = totalScore,
                    GuidancePrompt = "DOCKED CLEANLY! DELIVERY COMPLETE",
                    IsValidToComplete = true,
                    DifficultyPayoutBonusRate = bonus
                };
            }

            if (insideZone)
            {
                return new DockAlignmentResult
                {
                    State = DockAlignmentState.ReadyToSetParkingBrake,
                    AlignmentScoreNormalized = totalScore,
                    GuidancePrompt = stopped
                        ? "ALIGNED! SET PARKING BRAKE (P) TO DELIVER"
                        : "ALIGNED! COME TO A FULL STOP & SET PARK (P)",
                    IsValidToComplete = false,
                    DifficultyPayoutBonusRate = bonus
                };
            }

            if (absLong > maxLong * 4.5f || absLat > maxLat * 5.0f)
            {
                return new DockAlignmentResult
                {
                    State = DockAlignmentState.NotInDockArea,
                    AlignmentScoreNormalized = totalScore,
                    GuidancePrompt = string.Empty,
                    IsValidToComplete = false,
                    DifficultyPayoutBonusRate = bonus
                };
            }

            if (absAngle > maxAngle)
            {
                string dir = input.HeadingAngleErrorDegrees > 0f ? "LEFT" : "RIGHT";
                return new DockAlignmentResult
                {
                    State = DockAlignmentState.AdjustAngle,
                    AlignmentScoreNormalized = totalScore,
                    GuidancePrompt = $"STRAIGHTEN TRAILER ({absAngle:0}° OFF — PULL UP / STEER {dir})",
                    IsValidToComplete = false,
                    DifficultyPayoutBonusRate = bonus
                };
            }

            if (absLat > maxLat)
            {
                string side = input.LateralOffsetMeters > 0f ? "LEFT" : "RIGHT";
                return new DockAlignmentResult
                {
                    State = DockAlignmentState.AdjustLateralCenter,
                    AlignmentScoreNormalized = totalScore,
                    GuidancePrompt = $"CENTER IN BAY ({absLat:0.0}m OFF — SHIFT {side})",
                    IsValidToComplete = false,
                    DifficultyPayoutBonusRate = bonus
                };
            }

            string foreAft = input.LongitudinalErrorMeters > 0f ? $"BACK UP {absLong:0.0}m TO DOCK PLATE" : $"PULL FORWARD {absLong:0.0}m";
            return new DockAlignmentResult
            {
                State = DockAlignmentState.Approaching,
                AlignmentScoreNormalized = totalScore,
                GuidancePrompt = foreAft,
                IsValidToComplete = false,
                DifficultyPayoutBonusRate = bonus
            };
        }
    }
}
