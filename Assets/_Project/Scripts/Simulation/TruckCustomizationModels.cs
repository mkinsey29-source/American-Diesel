using System;
using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    /// <summary>
    /// Enforces realistic separation between Highway/Road trucks (classic long-noses & modern aero sleepers)
    /// and purpose-built Severe-Duty Vocational trucks (high clearance, heavy steel bumpers, dump/log upfits).
    /// </summary>
    public enum TruckDutyClass
    {
        HighwayRoad = 0,
        SevereVocational = 1
    }

    /// <summary>
    /// Controls clean content rollout so launch resources focus on iconic headliners
    /// (W900L, 389, T680 Aero, T880/49X Vocational) while vintage classics & extra rigs arrive as progression/add-on packs.
    /// </summary>
    public enum ReleaseTier
    {
        CoreLaunch = 0,
        ProgressionUnlock = 1,
        BonusAddOnPack = 2
    }

    public enum TruckBodyCategory
    {
        ClassicLongNose = 0,
        ModernHeavyHighway = 1,
        AerodynamicHighway = 2,
        SevereVocational = 3
    }

    public enum TruckChassisId
    {
        // Classic & Modern Long-Nose Highway Semi-Trucks (Lore-friendly inspired names)
        WestStar49XHighway = 0,
        KenwayW990 = 1,
        KenwayW900L = 2,
        KenwayW900VintageCat = 3, // Older W900 styling with classic CAT 3406E / C15 engine
        Peterman389 = 4,
        Peterman589 = 5,
        FreightMasterClassicXL = 6,
        FreightMasterCoronado = 7,

        // Modern Aerodynamic Highway Cruisers
        FreightMasterCascadiaAero = 20,
        KenwayT680Aero = 21,
        Peterman579Aero = 22,
        WestStar57XAero = 23,

        // Dedicated Severe-Duty Vocational Trucks
        WestStar49XVocational = 100,
        KenwayT880Vocational = 101,
        KenwayW900BVocational = 102,
        Peterman567Vocational = 103,
        FreightMaster122SD = 104
    }

    /// <summary>
    /// Iconic American heavy diesel engine sound & torque character profiles.
    /// </summary>
    public enum DieselEngineSoundFamily
    {
        CatC15StraightPipe = 0,     // Deep throaty bass rumble, loud turbo whistle, sharp raspy Jake brake
        DetroitSeries60Whistle = 1, // Signature high-pitched turbo spool & smooth inline-6 growl
        CumminsX15HeavyBark = 2,    // Crisp diesel clatter, punchy midrange, deep 3-stage Jake cadence
        PaccarMx13Modern = 3        // Refined modern aero/vocational diesel tone
    }

    public enum CabStyle
    {
        VocationalDayCab = 0,
        ShortBunkVocational = 1,
        FlatTopSleeper = 2,
        MidRoofSleeper = 3,
        HighRoofAeroSleeper = 4
    }

    public enum WheelbaseStyle
    {
        ShortVocational215 = 0,
        StandardHighway244 = 1,
        ExtendedLong265 = 2,
        StretchedShowRig295 = 3 // Highway classic long-nose show builds only
    }

    public enum TrimPackage
    {
        ShowChrome = 0,
        MurderedOutStealth = 1,
        WorkSpecPaintedSteel = 2,
        BrushedAluminumWork = 3,
        MurderedOutWork = 4
    }

    public enum ExhaustStyle
    {
        TallMiterDualStacks8Inch = 0,
        BullhaulerDualStacks8Inch = 1,
        FlatTopStraightDualStacks = 2,
        CurvedWestCoastStacks = 3,
        UnderFrameWeedBurner = 4,
        SingleVocationalWorkStack = 5,
        ShieldedDualWorkStacks = 6
    }

    public enum BumperStyle
    {
        // Road-only bumpers
        TexasSquareChromeDrop20Inch = 0,
        TaperedGullwingChrome = 1,
        ColorMatchedStreetBox = 2,
        AeroIntegratedFairingBumper = 3,

        // Vocational-only bumpers
        HeavySteelTowPin = 10,
        BrushGuardBullbar = 11,
        HeavyRecoveryWinch = 12
    }

    public enum VisorStyle
    {
        None = 0,
        StandardFactoryVisor = 1,
        BowTieDropVisor = 2,
        Monster14InchDropVisor = 3
    }

    public enum AirCleanerStyle
    {
        InternalUnderHood = 0,
        DualExternalChromeVortox = 1,
        DualChromeVortoxWithLedBars = 2,
        SideMountedClassicIntakeGrille = 3,
        VocationalDustSnorkelPreCleaner = 4
    }

    public enum HeadlightStyle
    {
        ModernLedHalo = 0,
        DualRoundClassic = 1,
        SquareHalogen389Style = 2,
        AeroProjectorLed = 3,
        CagedVocationalLed = 4
    }

    public enum LiveryPattern
    {
        SolidGloss = 0,
        StealthFlat = 1,
        TwoToneSkirt = 2,
        RetroMultiStripe = 3,
        AeroFleetAccent = 4,
        VocationalFleetSafety = 5
    }

    public enum AxleConfiguration
    {
        Tandem6x4 = 0,
        AllWheelDrive6x6 = 1,
        TriDrive8x6Heavy = 2
    }

    public enum VocationalUpfitType
    {
        NoneHighwayFifthWheel = 0,
        HeavyLoggingFifthWheel = 1,
        TriDriveHeavyHaulFifthWheel = 2,
        QuarryDumpBody16Yd = 3,
        SelfLoaderLogBunk = 4
    }

    [Serializable]
    public sealed class TruckBuildConfig
    {
        public string PresetName = "WestStar 49X — Crimson Stealth";
        public ReleaseTier ReleaseTier = ReleaseTier.CoreLaunch;
        public TruckDutyClass DutyClass = TruckDutyClass.HighwayRoad;
        public TruckBodyCategory BodyCategory = TruckBodyCategory.ModernHeavyHighway;
        public TruckChassisId ChassisId = TruckChassisId.WestStar49XHighway;
        public DieselEngineSoundFamily EngineSoundFamily = DieselEngineSoundFamily.DetroitSeries60Whistle;
        public TransmissionType Transmission = TransmissionType.DetroitDT12Automated;
        public CabStyle CabStyle = CabStyle.HighRoofAeroSleeper;
        public WheelbaseStyle Wheelbase = WheelbaseStyle.StandardHighway244;
        public SuspensionStance SuspensionStance = SuspensionStance.HighwayStandard;
        public TrimPackage TrimPackage = TrimPackage.MurderedOutStealth;
        public ExhaustStyle ExhaustStyle = ExhaustStyle.UnderFrameWeedBurner;
        public BumperStyle BumperStyle = BumperStyle.ColorMatchedStreetBox;
        public VisorStyle VisorStyle = VisorStyle.BowTieDropVisor;
        public AirCleanerStyle AirCleanerStyle = AirCleanerStyle.InternalUnderHood;
        public HeadlightStyle HeadlightStyle = HeadlightStyle.ModernLedHalo;
        public LiveryPattern LiveryPattern = LiveryPattern.SolidGloss;
        public AxleConfiguration AxleConfig = AxleConfiguration.Tandem6x4;
        public TireCompound TireCompound = TireCompound.Highway;

        // Paint
        public string PrimaryColorHex = "#8E0D17";
        public string AccentColorHex = "#141416";

        // Road & Show-Truck Customizations (W900L, 389, 589, W990, Classic XL, Coronado, Aero)
        public bool HasChromeHalfFenders = false;
        public bool HasLowerCabSkirts = false;
        public bool HasWatermelonCabLights = false;
        public bool HasChickenFrameLights = false;
        public bool HasAeroRoofFairing = false;
        public bool HasFullAeroSideSkirts = false;

        // Dedicated Vocational Customizations & Add-Ons (Work-spec ONLY)
        public VocationalUpfitType VocationalUpfit = VocationalUpfitType.NoneHighwayFifthWheel;
        public bool HasHeadacheRack = false;
        public bool HasAmberStrobeBar = false;
        public bool HasForestryBrushCage = false;
        public bool HasDustSnorkelPreCleaner = false;
        public bool HasSteerableLiftAxle = false;
        public bool HasTireChains = false;
        public bool HasSteelQuarterFenders = false;
        public bool HasRearWorkFloodlights = false;

        // Mechanical Specs
        public bool HasDiffLock = true;
        public float EngineHorsepower = 525f;
        public float PeakTorqueNm = 2500f;
        public float ChassisMassKg = 9300f;
        public int PurchasePrice = 120000;

        public bool HasStraightPipeAcoustics =>
            ExhaustStyle == ExhaustStyle.TallMiterDualStacks8Inch ||
            ExhaustStyle == ExhaustStyle.BullhaulerDualStacks8Inch ||
            ExhaustStyle == ExhaustStyle.FlatTopStraightDualStacks;

        public bool SupportsAwd6x6 =>
            AxleConfig == AxleConfiguration.AllWheelDrive6x6 ||
            AxleConfig == AxleConfiguration.TriDrive8x6Heavy;

        public bool IsStraightTruckUpfit =>
            VocationalUpfit == VocationalUpfitType.QuarryDumpBody16Yd ||
            VocationalUpfit == VocationalUpfitType.SelfLoaderLogBunk;
    }

    /// <summary>
    /// Enforces realistic compatibility between HighwayRoad (Classic Long-Nose + Aero)
    /// and SevereVocational truck builds so vocational workhorses stay authentic.
    /// </summary>
    public static class TruckCustomizationValidator
    {
        public static bool IsVocationalChassis(TruckChassisId chassisId) => (int)chassisId >= 100;
        public static bool IsAeroChassis(TruckChassisId chassisId) => (int)chassisId >= 20 && (int)chassisId < 100;

        public static List<string> Validate(TruckBuildConfig config)
        {
            var errors = new List<string>();
            if (config == null)
            {
                errors.Add("TruckBuildConfig cannot be null.");
                return errors;
            }

            bool chassisIsVocational = IsVocationalChassis(config.ChassisId);
            if (config.DutyClass == TruckDutyClass.SevereVocational && !chassisIsVocational)
            {
                errors.Add($"Chassis {config.ChassisId} is a highway chassis and cannot be configured as SevereVocational.");
            }
            else if (config.DutyClass == TruckDutyClass.HighwayRoad && chassisIsVocational)
            {
                errors.Add($"Chassis {config.ChassisId} is a dedicated vocational chassis and cannot be configured as HighwayRoad.");
            }

            if (config.DutyClass == TruckDutyClass.SevereVocational)
            {
                if (config.SuspensionStance == SuspensionStance.ShowLowered)
                {
                    errors.Add("Severe-duty vocational trucks cannot use ShowLowered suspension.");
                }
                if (config.Wheelbase == WheelbaseStyle.StretchedShowRig295)
                {
                    errors.Add("Severe-duty vocational trucks cannot use StretchedShowRig295 show wheelbases.");
                }
                if (config.BumperStyle == BumperStyle.TexasSquareChromeDrop20Inch ||
                    config.BumperStyle == BumperStyle.TaperedGullwingChrome ||
                    config.BumperStyle == BumperStyle.ColorMatchedStreetBox ||
                    config.BumperStyle == BumperStyle.AeroIntegratedFairingBumper)
                {
                    errors.Add("Severe-duty vocational trucks require vocational steel/bullbar/winch bumpers, not road bumpers.");
                }
                if (config.TrimPackage == TrimPackage.ShowChrome)
                {
                    errors.Add("Severe-duty vocational trucks cannot equip ShowChrome lowrider trim packages.");
                }
                if (config.CabStyle == CabStyle.HighRoofAeroSleeper)
                {
                    errors.Add("Severe-duty vocational trucks use Day Cabs or Short Bunks, not HighRoofAeroSleeper cabs.");
                }
                if (config.HasLowerCabSkirts || config.HasChromeHalfFenders || config.HasFullAeroSideSkirts)
                {
                    errors.Add("Low show skirts, mirror chrome half-fenders, and aero fairings are restricted to HighwayRoad trucks.");
                }
                if (config.VocationalUpfit == VocationalUpfitType.NoneHighwayFifthWheel)
                {
                    errors.Add("Severe-duty vocational trucks must select a vocational fifth-wheel or body upfit.");
                }
            }
            else
            {
                if (config.SuspensionStance == SuspensionStance.LiftedForestryOffRoad)
                {
                    errors.Add("HighwayRoad trucks cannot install LiftedForestryOffRoad suspension.");
                }
                if (config.VocationalUpfit != VocationalUpfitType.NoneHighwayFifthWheel)
                {
                    errors.Add("HighwayRoad trucks cannot install vocational dump beds, self-loaders, or logging fifth-wheels.");
                }
                if (config.HasForestryBrushCage || config.HasDustSnorkelPreCleaner || config.HasAmberStrobeBar || config.HasSteerableLiftAxle)
                {
                    errors.Add("Forestry brush cages, dust snorkels, strobe bars, and vocational lift axles require a SevereVocational chassis.");
                }
                if (config.BumperStyle == BumperStyle.BrushGuardBullbar || config.BumperStyle == BumperStyle.HeavyRecoveryWinch)
                {
                    errors.Add("Heavy brush-guard bullbars and recovery winch bumpers are restricted to SevereVocational trucks.");
                }
            }

            return errors;
        }

        public static void SanitizeToDutyClass(TruckBuildConfig config)
        {
            if (config == null) return;

            if (config.DutyClass == TruckDutyClass.SevereVocational)
            {
                if (!IsVocationalChassis(config.ChassisId)) config.ChassisId = TruckChassisId.WestStar49XVocational;
                config.BodyCategory = TruckBodyCategory.SevereVocational;
                if (config.SuspensionStance == SuspensionStance.ShowLowered || config.SuspensionStance == SuspensionStance.HighwayStandard)
                {
                    config.SuspensionStance = SuspensionStance.VocationalHighClearance;
                }
                if (config.Wheelbase == WheelbaseStyle.StretchedShowRig295)
                {
                    config.Wheelbase = WheelbaseStyle.ShortVocational215;
                }
                if ((int)config.BumperStyle < 10) config.BumperStyle = BumperStyle.HeavySteelTowPin;
                if (config.TrimPackage == TrimPackage.ShowChrome) config.TrimPackage = TrimPackage.WorkSpecPaintedSteel;
                if (config.CabStyle == CabStyle.HighRoofAeroSleeper || config.CabStyle == CabStyle.FlatTopSleeper)
                {
                    config.CabStyle = CabStyle.VocationalDayCab;
                }
                if (config.VocationalUpfit == VocationalUpfitType.NoneHighwayFifthWheel)
                {
                    config.VocationalUpfit = VocationalUpfitType.HeavyLoggingFifthWheel;
                }
                config.HasLowerCabSkirts = false;
                config.HasChromeHalfFenders = false;
                config.HasFullAeroSideSkirts = false;
                config.HasAeroRoofFairing = false;
            }
            else
            {
                if (IsVocationalChassis(config.ChassisId)) config.ChassisId = TruckChassisId.WestStar49XHighway;
                if (config.SuspensionStance == SuspensionStance.LiftedForestryOffRoad || config.SuspensionStance == SuspensionStance.VocationalHighClearance)
                {
                    config.SuspensionStance = SuspensionStance.HighwayStandard;
                }
                if ((int)config.BumperStyle >= 10)
                {
                    config.BumperStyle = IsAeroChassis(config.ChassisId)
                        ? BumperStyle.AeroIntegratedFairingBumper
                        : BumperStyle.TaperedGullwingChrome;
                }
                config.VocationalUpfit = VocationalUpfitType.NoneHighwayFifthWheel;
                config.HasForestryBrushCage = false;
                config.HasDustSnorkelPreCleaner = false;
                config.HasAmberStrobeBar = false;
                config.HasSteerableLiftAxle = false;
                config.HasRearWorkFloodlights = false;
            }
        }
    }

    /// <summary>
    /// Full American Diesel roster: Classic Long-Nose Show Rigs (W900L, 389, 589, W990, Classic XL, Coronado),
    /// Modern Heavy & Aerodynamic Cruisers (49X, Cascadia, T680, 579, 57X), and Dedicated Severe-Duty Vocational Trucks.
    /// </summary>
    public static class TruckCatalog
    {
        public static List<TruckBuildConfig> GetHighwayPresets()
        {
            return new List<TruckBuildConfig>
            {
                // Reference Photo 1: Gloss Dark Red Western Star 49X Stealth Sleeper
                new TruckBuildConfig
                {
                    PresetName = "WestStar 49X — Crimson Stealth",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ModernHeavyHighway,
                    ChassisId = TruckChassisId.WestStar49XHighway,
                    EngineSoundFamily = DieselEngineSoundFamily.DetroitSeries60Whistle,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.StandardHighway244,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.MurderedOutStealth,
                    ExhaustStyle = ExhaustStyle.UnderFrameWeedBurner,
                    BumperStyle = BumperStyle.ColorMatchedStreetBox,
                    VisorStyle = VisorStyle.BowTieDropVisor,
                    HeadlightStyle = HeadlightStyle.ModernLedHalo,
                    LiveryPattern = LiveryPattern.SolidGloss,
                    TireCompound = TireCompound.Highway,
                    PrimaryColorHex = "#8E0D17",
                    AccentColorHex = "#141416",
                    HasLowerCabSkirts = true,
                    EngineHorsepower = 525f,
                    PeakTorqueNm = 2500f,
                    ChassisMassKg = 9250f,
                    PurchasePrice = 0
                },
                // Reference Photo 2: Nardo Grey Western Star 49X Dual-Stack Stealth
                new TruckBuildConfig
                {
                    PresetName = "WestStar 49X — Nardo Grey Dual-Stack",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ModernHeavyHighway,
                    ChassisId = TruckChassisId.WestStar49XHighway,
                    EngineSoundFamily = DieselEngineSoundFamily.DetroitSeries60Whistle,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.ExtendedLong265,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.MurderedOutStealth,
                    ExhaustStyle = ExhaustStyle.TallMiterDualStacks8Inch,
                    BumperStyle = BumperStyle.ColorMatchedStreetBox,
                    VisorStyle = VisorStyle.BowTieDropVisor,
                    HeadlightStyle = HeadlightStyle.ModernLedHalo,
                    LiveryPattern = LiveryPattern.StealthFlat,
                    TireCompound = TireCompound.AllTerrain,
                    PrimaryColorHex = "#8C9196",
                    AccentColorHex = "#151618",
                    HasLowerCabSkirts = true,
                    EngineHorsepower = 565f,
                    PeakTorqueNm = 2680f,
                    ChassisMassKg = 9350f,
                    PurchasePrice = 128000
                },
                // Reference Photo 4: Midnight Blue Kenworth W990 Show-Truck
                new TruckBuildConfig
                {
                    PresetName = "Kenway W990 — Midnight Blue Show Rig",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ClassicLongNose,
                    ChassisId = TruckChassisId.KenwayW990,
                    EngineSoundFamily = DieselEngineSoundFamily.CumminsX15HeavyBark,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.StretchedShowRig295,
                    SuspensionStance = SuspensionStance.ShowLowered,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.TallMiterDualStacks8Inch,
                    BumperStyle = BumperStyle.TexasSquareChromeDrop20Inch,
                    VisorStyle = VisorStyle.Monster14InchDropVisor,
                    HeadlightStyle = HeadlightStyle.SquareHalogen389Style,
                    LiveryPattern = LiveryPattern.TwoToneSkirt,
                    TireCompound = TireCompound.Highway,
                    PrimaryColorHex = "#12428C",
                    AccentColorHex = "#12151C",
                    HasChromeHalfFenders = true,
                    HasWatermelonCabLights = true,
                    HasChickenFrameLights = true,
                    EngineHorsepower = 605f,
                    PeakTorqueNm = 2780f,
                    ChassisMassKg = 9300f,
                    PurchasePrice = 165000
                },
                // Reference Photo 5: Retro Brown & Cream 2020 Kenworth W990
                new TruckBuildConfig
                {
                    PresetName = "Kenway W990 — Retro 2020 Stripes",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ClassicLongNose,
                    ChassisId = TruckChassisId.KenwayW990,
                    EngineSoundFamily = DieselEngineSoundFamily.CumminsX15HeavyBark,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.ExtendedLong265,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.TallMiterDualStacks8Inch,
                    BumperStyle = BumperStyle.TaperedGullwingChrome,
                    VisorStyle = VisorStyle.BowTieDropVisor,
                    HeadlightStyle = HeadlightStyle.SquareHalogen389Style,
                    LiveryPattern = LiveryPattern.RetroMultiStripe,
                    TireCompound = TireCompound.AllTerrain,
                    PrimaryColorHex = "#6A361E",
                    AccentColorHex = "#F1E9DC",
                    HasWatermelonCabLights = true,
                    EngineHorsepower = 580f,
                    PeakTorqueNm = 2720f,
                    ChassisMassKg = 9450f,
                    PurchasePrice = 158000
                },
                // Classic Kenworth W900L Custom Show-Rig (CAT C15 Straight-Pipe + Eaton 18-Speed Manual!)
                new TruckBuildConfig
                {
                    PresetName = "Kenway W900L — Bullhauler Chrome Legend",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ClassicLongNose,
                    ChassisId = TruckChassisId.KenwayW900L,
                    EngineSoundFamily = DieselEngineSoundFamily.CatC15StraightPipe,
                    Transmission = TransmissionType.Eaton18SpeedHeavyManual,
                    CabStyle = CabStyle.FlatTopSleeper,
                    Wheelbase = WheelbaseStyle.StretchedShowRig295,
                    SuspensionStance = SuspensionStance.ShowLowered,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.BullhaulerDualStacks8Inch,
                    BumperStyle = BumperStyle.TexasSquareChromeDrop20Inch,
                    VisorStyle = VisorStyle.Monster14InchDropVisor,
                    AirCleanerStyle = AirCleanerStyle.DualChromeVortoxWithLedBars,
                    HeadlightStyle = HeadlightStyle.SquareHalogen389Style,
                    LiveryPattern = LiveryPattern.TwoToneSkirt,
                    TireCompound = TireCompound.Highway,
                    PrimaryColorHex = "#1A1F29",
                    AccentColorHex = "#C99A2E",
                    HasChromeHalfFenders = true,
                    HasWatermelonCabLights = true,
                    HasChickenFrameLights = true,
                    EngineHorsepower = 625f,
                    PeakTorqueNm = 2850f,
                    ChassisMassKg = 9400f,
                    PurchasePrice = 168000
                },
                // Vintage Older-Model Kenworth W900 with CAT 3406E/C15 Engine & Older Styling (Progression / Classic Add-On)
                new TruckBuildConfig
                {
                    PresetName = "Kenway W900 Vintage — CAT 3406E Classic",
                    ReleaseTier = ReleaseTier.BonusAddOnPack,
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ClassicLongNose,
                    ChassisId = TruckChassisId.KenwayW900VintageCat,
                    EngineSoundFamily = DieselEngineSoundFamily.CatC15StraightPipe,
                    Transmission = TransmissionType.Eaton18SpeedHeavyManual,
                    CabStyle = CabStyle.FlatTopSleeper,
                    Wheelbase = WheelbaseStyle.ExtendedLong265,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.CurvedWestCoastStacks,
                    BumperStyle = BumperStyle.TaperedGullwingChrome,
                    VisorStyle = VisorStyle.BowTieDropVisor,
                    AirCleanerStyle = AirCleanerStyle.DualExternalChromeVortox,
                    HeadlightStyle = HeadlightStyle.DualRoundClassic,
                    LiveryPattern = LiveryPattern.RetroMultiStripe,
                    TireCompound = TireCompound.AllTerrain,
                    PrimaryColorHex = "#6A361E",
                    AccentColorHex = "#EFE4CE",
                    HasChromeHalfFenders = true,
                    HasWatermelonCabLights = true,
                    EngineHorsepower = 550f,
                    PeakTorqueNm = 2650f,
                    ChassisMassKg = 9500f,
                    PurchasePrice = 152000
                },
                // Classic Peterbilt 389 Custom Long-Hood (CAT C15 Straight-Pipe + Eaton 18-Speed Manual!)
                new TruckBuildConfig
                {
                    PresetName = "Peterman 389 — Heritage Red & White Custom",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ClassicLongNose,
                    ChassisId = TruckChassisId.Peterman389,
                    EngineSoundFamily = DieselEngineSoundFamily.CatC15StraightPipe,
                    Transmission = TransmissionType.Eaton18SpeedHeavyManual,
                    CabStyle = CabStyle.FlatTopSleeper,
                    Wheelbase = WheelbaseStyle.StretchedShowRig295,
                    SuspensionStance = SuspensionStance.ShowLowered,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.FlatTopStraightDualStacks,
                    BumperStyle = BumperStyle.TexasSquareChromeDrop20Inch,
                    VisorStyle = VisorStyle.Monster14InchDropVisor,
                    AirCleanerStyle = AirCleanerStyle.DualChromeVortoxWithLedBars,
                    HeadlightStyle = HeadlightStyle.SquareHalogen389Style,
                    LiveryPattern = LiveryPattern.RetroMultiStripe,
                    TireCompound = TireCompound.Highway,
                    PrimaryColorHex = "#A8131A",
                    AccentColorHex = "#F4F4F2",
                    HasChromeHalfFenders = true,
                    HasWatermelonCabLights = true,
                    HasChickenFrameLights = true,
                    EngineHorsepower = 625f,
                    PeakTorqueNm = 2850f,
                    ChassisMassKg = 9450f,
                    PurchasePrice = 176000
                },
                // Modern Peterbilt 589 Highway
                new TruckBuildConfig
                {
                    PresetName = "Peterman 589 — Modern Chrome Executive",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ClassicLongNose,
                    ChassisId = TruckChassisId.Peterman589,
                    EngineSoundFamily = DieselEngineSoundFamily.CumminsX15HeavyBark,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.ExtendedLong265,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.CurvedWestCoastStacks,
                    BumperStyle = BumperStyle.TaperedGullwingChrome,
                    VisorStyle = VisorStyle.BowTieDropVisor,
                    AirCleanerStyle = AirCleanerStyle.DualExternalChromeVortox,
                    HeadlightStyle = HeadlightStyle.ModernLedHalo,
                    LiveryPattern = LiveryPattern.SolidGloss,
                    TireCompound = TireCompound.AllTerrain,
                    PrimaryColorHex = "#1E2B3C",
                    AccentColorHex = "#D8DDE4",
                    HasChromeHalfFenders = true,
                    EngineHorsepower = 605f,
                    PeakTorqueNm = 2780f,
                    ChassisMassKg = 9400f,
                    PurchasePrice = 182000
                },
                // Reference Photo 3: Older Freightliner Classic XL Red & White Stripes
                new TruckBuildConfig
                {
                    PresetName = "FreightMaster Classic XL — Vintage Red & White",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ClassicLongNose,
                    ChassisId = TruckChassisId.FreightMasterClassicXL,
                    EngineSoundFamily = DieselEngineSoundFamily.DetroitSeries60Whistle,
                    CabStyle = CabStyle.MidRoofSleeper,
                    Wheelbase = WheelbaseStyle.ExtendedLong265,
                    SuspensionStance = SuspensionStance.ShowLowered,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.CurvedWestCoastStacks,
                    BumperStyle = BumperStyle.TexasSquareChromeDrop20Inch,
                    VisorStyle = VisorStyle.Monster14InchDropVisor,
                    AirCleanerStyle = AirCleanerStyle.SideMountedClassicIntakeGrille,
                    HeadlightStyle = HeadlightStyle.SquareHalogen389Style,
                    LiveryPattern = LiveryPattern.RetroMultiStripe,
                    TireCompound = TireCompound.Highway,
                    PrimaryColorHex = "#A5121B",
                    AccentColorHex = "#F5F5F5",
                    HasChromeHalfFenders = true,
                    HasWatermelonCabLights = true,
                    EngineHorsepower = 550f,
                    PeakTorqueNm = 2580f,
                    ChassisMassKg = 9280f,
                    PurchasePrice = 139000
                },
                // Reference Photo 7: Freightliner Coronado Orange & White Dual-Round Headlights
                new TruckBuildConfig
                {
                    PresetName = "FreightMaster Coronado — Orange & White Cruiser",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.ClassicLongNose,
                    ChassisId = TruckChassisId.FreightMasterCoronado,
                    EngineSoundFamily = DieselEngineSoundFamily.DetroitSeries60Whistle,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.ExtendedLong265,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.CurvedWestCoastStacks,
                    BumperStyle = BumperStyle.TaperedGullwingChrome,
                    VisorStyle = VisorStyle.BowTieDropVisor,
                    AirCleanerStyle = AirCleanerStyle.SideMountedClassicIntakeGrille,
                    HeadlightStyle = HeadlightStyle.DualRoundClassic,
                    LiveryPattern = LiveryPattern.TwoToneSkirt,
                    TireCompound = TireCompound.AllTerrain,
                    PrimaryColorHex = "#F3F4F6",
                    AccentColorHex = "#E86414",
                    HasLowerCabSkirts = true,
                    EngineHorsepower = 540f,
                    PeakTorqueNm = 2550f,
                    ChassisMassKg = 9250f,
                    PurchasePrice = 142000
                },
                // Aerodynamic Highway Lineup: Cascadia, T680, 579, 57X inspired
                new TruckBuildConfig
                {
                    PresetName = "FreightMaster Cascadia Aero — Intermodal Express",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.AerodynamicHighway,
                    ChassisId = TruckChassisId.FreightMasterCascadiaAero,
                    EngineSoundFamily = DieselEngineSoundFamily.DetroitSeries60Whistle,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.StandardHighway244,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.MurderedOutStealth,
                    ExhaustStyle = ExhaustStyle.UnderFrameWeedBurner,
                    BumperStyle = BumperStyle.AeroIntegratedFairingBumper,
                    VisorStyle = VisorStyle.StandardFactoryVisor,
                    HeadlightStyle = HeadlightStyle.AeroProjectorLed,
                    LiveryPattern = LiveryPattern.AeroFleetAccent,
                    TireCompound = TireCompound.Highway,
                    PrimaryColorHex = "#EAECEF",
                    AccentColorHex = "#1B4E8C",
                    HasAeroRoofFairing = true,
                    HasFullAeroSideSkirts = true,
                    EngineHorsepower = 505f,
                    PeakTorqueNm = 2450f,
                    ChassisMassKg = 8600f,
                    PurchasePrice = 118000
                },
                new TruckBuildConfig
                {
                    PresetName = "Kenway T680 Aero — NextGen Sleeper",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.AerodynamicHighway,
                    ChassisId = TruckChassisId.KenwayT680Aero,
                    EngineSoundFamily = DieselEngineSoundFamily.PaccarMx13Modern,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.StandardHighway244,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.UnderFrameWeedBurner,
                    BumperStyle = BumperStyle.AeroIntegratedFairingBumper,
                    VisorStyle = VisorStyle.StandardFactoryVisor,
                    HeadlightStyle = HeadlightStyle.AeroProjectorLed,
                    LiveryPattern = LiveryPattern.AeroFleetAccent,
                    TireCompound = TireCompound.Highway,
                    PrimaryColorHex = "#243040",
                    AccentColorHex = "#C2C8D0",
                    HasAeroRoofFairing = true,
                    HasFullAeroSideSkirts = true,
                    EngineHorsepower = 510f,
                    PeakTorqueNm = 2500f,
                    ChassisMassKg = 8650f,
                    PurchasePrice = 124000
                },
                new TruckBuildConfig
                {
                    PresetName = "Peterman 579 Aero — Ultraloft Highway",
                    DutyClass = TruckDutyClass.HighwayRoad,
                    BodyCategory = TruckBodyCategory.AerodynamicHighway,
                    ChassisId = TruckChassisId.Peterman579Aero,
                    EngineSoundFamily = DieselEngineSoundFamily.PaccarMx13Modern,
                    CabStyle = CabStyle.HighRoofAeroSleeper,
                    Wheelbase = WheelbaseStyle.StandardHighway244,
                    SuspensionStance = SuspensionStance.HighwayStandard,
                    TrimPackage = TrimPackage.ShowChrome,
                    ExhaustStyle = ExhaustStyle.UnderFrameWeedBurner,
                    BumperStyle = BumperStyle.AeroIntegratedFairingBumper,
                    VisorStyle = VisorStyle.StandardFactoryVisor,
                    HeadlightStyle = HeadlightStyle.AeroProjectorLed,
                    LiveryPattern = LiveryPattern.SolidGloss,
                    TireCompound = TireCompound.Highway,
                    PrimaryColorHex = "#7E1722",
                    AccentColorHex = "#D2D5DA",
                    HasAeroRoofFairing = true,
                    HasFullAeroSideSkirts = true,
                    EngineHorsepower = 510f,
                    PeakTorqueNm = 2500f,
                    ChassisMassKg = 8700f,
                    PurchasePrice = 126000
                }
            };
        }

        public static List<TruckBuildConfig> GetVocationalPresets()
        {
            return new List<TruckBuildConfig>
            {
                new TruckBuildConfig
                {
                    PresetName = "WestStar 49X Vocational — Timber Ridge 6x6",
                    DutyClass = TruckDutyClass.SevereVocational,
                    BodyCategory = TruckBodyCategory.SevereVocational,
                    ChassisId = TruckChassisId.WestStar49XVocational,
                    EngineSoundFamily = DieselEngineSoundFamily.DetroitSeries60Whistle,
                    CabStyle = CabStyle.VocationalDayCab,
                    Wheelbase = WheelbaseStyle.ShortVocational215,
                    SuspensionStance = SuspensionStance.LiftedForestryOffRoad,
                    TrimPackage = TrimPackage.MurderedOutWork,
                    ExhaustStyle = ExhaustStyle.ShieldedDualWorkStacks,
                    BumperStyle = BumperStyle.HeavySteelTowPin,
                    VisorStyle = VisorStyle.StandardFactoryVisor,
                    AirCleanerStyle = AirCleanerStyle.VocationalDustSnorkelPreCleaner,
                    HeadlightStyle = HeadlightStyle.CagedVocationalLed,
                    LiveryPattern = LiveryPattern.VocationalFleetSafety,
                    AxleConfig = AxleConfiguration.AllWheelDrive6x6,
                    TireCompound = TireCompound.DeepMudLogging,
                    PrimaryColorHex = "#244A32",
                    AccentColorHex = "#202224",
                    VocationalUpfit = VocationalUpfitType.HeavyLoggingFifthWheel,
                    HasHeadacheRack = true,
                    HasAmberStrobeBar = true,
                    HasForestryBrushCage = true,
                    HasDustSnorkelPreCleaner = true,
                    HasSteelQuarterFenders = true,
                    HasRearWorkFloodlights = true,
                    EngineHorsepower = 565f,
                    PeakTorqueNm = 2780f,
                    ChassisMassKg = 10400f,
                    PurchasePrice = 0
                },
                new TruckBuildConfig
                {
                    PresetName = "Kenway T880 Vocational — Redrock 16-Yd Dump",
                    DutyClass = TruckDutyClass.SevereVocational,
                    BodyCategory = TruckBodyCategory.SevereVocational,
                    ChassisId = TruckChassisId.KenwayT880Vocational,
                    EngineSoundFamily = DieselEngineSoundFamily.PaccarMx13Modern,
                    CabStyle = CabStyle.VocationalDayCab,
                    Wheelbase = WheelbaseStyle.ShortVocational215,
                    SuspensionStance = SuspensionStance.VocationalHighClearance,
                    TrimPackage = TrimPackage.WorkSpecPaintedSteel,
                    ExhaustStyle = ExhaustStyle.SingleVocationalWorkStack,
                    BumperStyle = BumperStyle.HeavySteelTowPin,
                    VisorStyle = VisorStyle.StandardFactoryVisor,
                    AirCleanerStyle = AirCleanerStyle.VocationalDustSnorkelPreCleaner,
                    HeadlightStyle = HeadlightStyle.CagedVocationalLed,
                    LiveryPattern = LiveryPattern.VocationalFleetSafety,
                    AxleConfig = AxleConfiguration.AllWheelDrive6x6,
                    TireCompound = TireCompound.AllTerrain,
                    PrimaryColorHex = "#C88A16",
                    AccentColorHex = "#26282B",
                    VocationalUpfit = VocationalUpfitType.QuarryDumpBody16Yd,
                    HasAmberStrobeBar = true,
                    HasSteerableLiftAxle = true,
                    HasDustSnorkelPreCleaner = true,
                    HasSteelQuarterFenders = true,
                    HasRearWorkFloodlights = true,
                    EngineHorsepower = 510f,
                    PeakTorqueNm = 2550f,
                    ChassisMassKg = 12200f,
                    PurchasePrice = 138000
                },
                new TruckBuildConfig
                {
                    PresetName = "Kenway W900B Vocational — Self-Loader Logger",
                    DutyClass = TruckDutyClass.SevereVocational,
                    BodyCategory = TruckBodyCategory.SevereVocational,
                    ChassisId = TruckChassisId.KenwayW900BVocational,
                    EngineSoundFamily = DieselEngineSoundFamily.CatC15StraightPipe,
                    CabStyle = CabStyle.VocationalDayCab,
                    Wheelbase = WheelbaseStyle.ExtendedLong265,
                    SuspensionStance = SuspensionStance.LiftedForestryOffRoad,
                    TrimPackage = TrimPackage.BrushedAluminumWork,
                    ExhaustStyle = ExhaustStyle.ShieldedDualWorkStacks,
                    BumperStyle = BumperStyle.BrushGuardBullbar,
                    VisorStyle = VisorStyle.StandardFactoryVisor,
                    HeadlightStyle = HeadlightStyle.SquareHalogen389Style,
                    LiveryPattern = LiveryPattern.SolidGloss,
                    AxleConfig = AxleConfiguration.TriDrive8x6Heavy,
                    TireCompound = TireCompound.DeepMudLogging,
                    PrimaryColorHex = "#7A231B",
                    AccentColorHex = "#2A2B2E",
                    VocationalUpfit = VocationalUpfitType.SelfLoaderLogBunk,
                    HasHeadacheRack = true,
                    HasAmberStrobeBar = true,
                    HasForestryBrushCage = true,
                    HasTireChains = true,
                    HasSteelQuarterFenders = true,
                    HasRearWorkFloodlights = true,
                    EngineHorsepower = 605f,
                    PeakTorqueNm = 2880f,
                    ChassisMassKg = 12800f,
                    PurchasePrice = 168000
                },
                new TruckBuildConfig
                {
                    PresetName = "Peterman 567 Vocational — Tri-Drive Heavy Haul",
                    DutyClass = TruckDutyClass.SevereVocational,
                    BodyCategory = TruckBodyCategory.SevereVocational,
                    ChassisId = TruckChassisId.Peterman567Vocational,
                    EngineSoundFamily = DieselEngineSoundFamily.CumminsX15HeavyBark,
                    CabStyle = CabStyle.ShortBunkVocational,
                    Wheelbase = WheelbaseStyle.ExtendedLong265,
                    SuspensionStance = SuspensionStance.VocationalHighClearance,
                    TrimPackage = TrimPackage.BrushedAluminumWork,
                    ExhaustStyle = ExhaustStyle.ShieldedDualWorkStacks,
                    BumperStyle = BumperStyle.HeavyRecoveryWinch,
                    VisorStyle = VisorStyle.StandardFactoryVisor,
                    AirCleanerStyle = AirCleanerStyle.VocationalDustSnorkelPreCleaner,
                    HeadlightStyle = HeadlightStyle.CagedVocationalLed,
                    LiveryPattern = LiveryPattern.VocationalFleetSafety,
                    AxleConfig = AxleConfiguration.TriDrive8x6Heavy,
                    TireCompound = TireCompound.DeepMudLogging,
                    PrimaryColorHex = "#D4D7DC",
                    AccentColorHex = "#C24A14",
                    VocationalUpfit = VocationalUpfitType.TriDriveHeavyHaulFifthWheel,
                    HasHeadacheRack = true,
                    HasAmberStrobeBar = true,
                    HasSteerableLiftAxle = true,
                    HasDustSnorkelPreCleaner = true,
                    HasSteelQuarterFenders = true,
                    HasRearWorkFloodlights = true,
                    EngineHorsepower = 625f,
                    PeakTorqueNm = 2950f,
                    ChassisMassKg = 11900f,
                    PurchasePrice = 188000
                },
                new TruckBuildConfig
                {
                    PresetName = "FreightMaster 122SD — Severe Recovery 6x6",
                    DutyClass = TruckDutyClass.SevereVocational,
                    BodyCategory = TruckBodyCategory.SevereVocational,
                    ChassisId = TruckChassisId.FreightMaster122SD,
                    EngineSoundFamily = DieselEngineSoundFamily.DetroitSeries60Whistle,
                    CabStyle = CabStyle.VocationalDayCab,
                    Wheelbase = WheelbaseStyle.ShortVocational215,
                    SuspensionStance = SuspensionStance.LiftedForestryOffRoad,
                    TrimPackage = TrimPackage.MurderedOutWork,
                    ExhaustStyle = ExhaustStyle.ShieldedDualWorkStacks,
                    BumperStyle = BumperStyle.HeavyRecoveryWinch,
                    VisorStyle = VisorStyle.StandardFactoryVisor,
                    AirCleanerStyle = AirCleanerStyle.VocationalDustSnorkelPreCleaner,
                    HeadlightStyle = HeadlightStyle.CagedVocationalLed,
                    LiveryPattern = LiveryPattern.StealthFlat,
                    AxleConfig = AxleConfiguration.AllWheelDrive6x6,
                    TireCompound = TireCompound.DeepMudLogging,
                    PrimaryColorHex = "#3A444E",
                    AccentColorHex = "#E5A119",
                    VocationalUpfit = VocationalUpfitType.HeavyLoggingFifthWheel,
                    HasHeadacheRack = true,
                    HasAmberStrobeBar = true,
                    HasForestryBrushCage = true,
                    HasDustSnorkelPreCleaner = true,
                    HasTireChains = true,
                    HasSteelQuarterFenders = true,
                    HasRearWorkFloodlights = true,
                    EngineHorsepower = 600f,
                    PeakTorqueNm = 2850f,
                    ChassisMassKg = 10900f,
                    PurchasePrice = 156000
                }
            };
        }

        public static List<TruckBuildConfig> GetAllSignaturePresets()
        {
            var all = new List<TruckBuildConfig>();
            all.AddRange(GetVocationalPresets());
            all.AddRange(GetHighwayPresets());
            return all;
        }
    }
}
