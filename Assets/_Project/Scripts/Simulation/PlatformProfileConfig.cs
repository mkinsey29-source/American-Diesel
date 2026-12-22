using System;

namespace AmericanDiesel.Simulation
{
    public enum TargetPlatformTier
    {
        AndroidTabletStandard = 0,
        AndroidTabletFlagship = 1,
        SteamPcMedium = 2,
        SteamPcUltra = 3
    }

    /// <summary>
    /// Shared cross-platform streaming, traffic, and rendering budgets so American Diesel
    /// ships seamlessly on BOTH Steam PC (full regional corridor density) and Android Tablets
    /// from the exact same Unity 6 URP codebase.
    /// </summary>
    [Serializable]
    public sealed class PlatformQualityProfile
    {
        public TargetPlatformTier Tier;
        public int ActiveSectorLoadRadius;    // 1 = 3x3 sectors (9 sq km), 2 = 5x5 sectors (25 sq km)
        public int MaxSimultaneousAiTraffic;
        public int MaxVisibleAutomatedFleetRigs;
        public float MirrorRefreshHz;
        public int MirrorTextureWidth;
        public float GameplayRenderScale;
        public float PhotoModeRenderScale;
        public float ShadowDistanceMeters;
        public bool SupportsExternalSteeringWheelSdk;

        public static PlatformQualityProfile GetProfile(TargetPlatformTier tier)
        {
            switch (tier)
            {
                case TargetPlatformTier.AndroidTabletStandard:
                    return new PlatformQualityProfile
                    {
                        Tier = tier,
                        ActiveSectorLoadRadius = 1,
                        MaxSimultaneousAiTraffic = 18,
                        MaxVisibleAutomatedFleetRigs = 4,
                        MirrorRefreshHz = 24f,
                        MirrorTextureWidth = 256,
                        GameplayRenderScale = 0.90f,
                        PhotoModeRenderScale = 1.50f,
                        ShadowDistanceMeters = 75f,
                        SupportsExternalSteeringWheelSdk = false
                    };

                case TargetPlatformTier.AndroidTabletFlagship:
                    return new PlatformQualityProfile
                    {
                        Tier = tier,
                        ActiveSectorLoadRadius = 1,
                        MaxSimultaneousAiTraffic = 28,
                        MaxVisibleAutomatedFleetRigs = 6,
                        MirrorRefreshHz = 30f,
                        MirrorTextureWidth = 320,
                        GameplayRenderScale = 1.0f,
                        PhotoModeRenderScale = 1.75f,
                        ShadowDistanceMeters = 110f,
                        SupportsExternalSteeringWheelSdk = false
                    };

                case TargetPlatformTier.SteamPcMedium:
                    return new PlatformQualityProfile
                    {
                        Tier = tier,
                        ActiveSectorLoadRadius = 2,
                        MaxSimultaneousAiTraffic = 55,
                        MaxVisibleAutomatedFleetRigs = 12,
                        MirrorRefreshHz = 60f,
                        MirrorTextureWidth = 512,
                        GameplayRenderScale = 1.0f,
                        PhotoModeRenderScale = 2.0f,
                        ShadowDistanceMeters = 180f,
                        SupportsExternalSteeringWheelSdk = true
                    };

                case TargetPlatformTier.SteamPcUltra:
                default:
                    return new PlatformQualityProfile
                    {
                        Tier = tier,
                        ActiveSectorLoadRadius = 2,
                        MaxSimultaneousAiTraffic = 95,
                        MaxVisibleAutomatedFleetRigs = 20,
                        MirrorRefreshHz = 60f,
                        MirrorTextureWidth = 768,
                        GameplayRenderScale = 1.25f,
                        PhotoModeRenderScale = 2.0f,
                        ShadowDistanceMeters = 280f,
                        SupportsExternalSteeringWheelSdk = true
                    };
            }
        }
    }
}
