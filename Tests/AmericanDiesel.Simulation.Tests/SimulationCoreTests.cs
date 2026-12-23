using System;
using System.Collections.Generic;
using System.Linq;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Simulation.Tests
{
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static int Main()
        {
            Run("AllSignatureTruckPresets_AreValidAndProperlyClassified", TestAllSignaturePresetsValid);
            Run("VocationalGuardrails_RejectShowChromeAndLoweredStance", TestVocationalGuardrails);
            Run("HighwayGuardrails_RejectDumpBodyAndForestryCage", TestHighwayGuardrails);
            Run("MudTraction_VocationalSetupAndChainsBeatHighwayTires", TestMudTraction);
            Run("LoweredShowRig_BottomsOutInDeepMud", TestLoweredShowRigBottomOut);
            Run("Eaton18SpeedManual_GovernorCapsSpeedEvenAtFullThrottle", TestEaton18GovernorAnd3StageJake);
            Run("DetroitDT12Automated_SkipShiftsAndHonorsGearHold", TestDt12AutoAndGearHold);
            Run("AirBrakeSystem_FanningDrainsPsiTriggersBuzzerAndSpringLock", TestAirBrakePsiAndSpringLock);
            Run("DownhillBrakeFade_BuildsHeatAndTrolleySpikeReducesJackknife", TestDownhillAndTrolleyBrake);
            Run("WorldDepots_EnforceRealisticTrailerAndTruckMatching", TestWorldDepotsRealism);
            Run("FuelPurchaseAndContractPayouts_WorkAccurately", TestFuelAndContracts);
            Run("FleetAutomation_EnforcesDepotRealismAndPaysCompanyProfit", TestFleetAutomationAndTiers);
            Run("RoadScaleStandards_RgnOffTracksMoreAndRequiresSlowerCorners", TestRoadScaleAndRgnOffTracking);
            Run("TruckDamageModel_CurbScrubsImpactsAndEnginePowerDerating", TestTruckDamageModel);
            Run("BackingAndDockSimulation_PrecisionCreepAndTightAlleyScoring", TestBackingAndDockScoring);
            Run("RegionalCorridorMap_TwinMetroScaleAndSectorStreamingRing", TestRegionalCorridorScale);
            Run("PlatformProfiles_DifferentiateSteamPcAndAndroidTablets", TestPlatformProfiles);
            Run("CompanyHqYardState_ManagesStallsAndShopBayCleanly", TestCompanyHqYard);
            Run("RolloverAndMudStuck_DetectsHighCogTippingAndBoggedDownState", TestRolloverAndMudStuck);
            Run("HydraulicRecoveryWinch_VocationalWinchBumperOutpullsHighwayStrap", TestHydraulicRecoveryWinch);
            Run("RenderPipelineShaderPolicy_MatchesActivePipelineAndListsAndroidShaders", TestRenderPipelineShaderPolicy);
            Run("HqCoreGroundCoverage_CoversEntireSkippedSectorWithNoHoles", TestHqCoreGroundCoverage);
            Run("BelowWorldSafetyNet_TriggersOnlyBelowThreshold", TestBelowWorldSafetyNet);
            Run("MultitouchZoneEvaluator_SupportsSimultaneousSteerAndGas", TestMultitouchSimultaneousSteerAndGas);
            Run("DeliveryLoop_RejectsNoPickupNoTrailerWrongDockAndRepeatPayout", TestDeliveryLoopGuards);
            Run("StarterContracts_HaveExplicitValidDistinctPickupAndDeliveryDockIds", TestStarterContractsExplicitDockIds);
            Run("BackingBonus_CreditsPlayerCashMatchingTotalPayout", TestBackingBonusCreditsPlayerCash);
            Run("FuelPurchase_IsFrameRateIndependentAcross60FpsPumping", TestFuelPurchaseIsFrameRateIndependent);
            Run("DrivetrainRebuild_PreservesFuelAndAirPressureOnCustomization", TestDrivetrainRebuildPreservesFuelAndAir);
            Run("WreckerRecovery_RecordsDebtBelowFeeAndRepaysOnNextDelivery", TestWreckerRecoveryDebtBelowFee);
            Run("ThermalBrakeFade_ReducesActualServiceBrakeTorque", TestThermalBrakeFadeReducesServiceBrakeTorque);
            Run("JakeBrake_AppliesStrictlyToRearDriveWheelsNotSteerOrTrailer", TestJakeBrakeAppliesOnlyToRearDriveWheels);
            Run("CargoCenterOfGravity_UsesActiveContractHeightForRolloverRisk", TestCargoCogHeightAffectsRolloverRisk);
            Run("TrailerOnlyDamage_IsDetectedAsRepairableAtFuelStop", TestTrailerOnlyDamageIsRepairableAtFuelStop);

            Console.WriteLine($"\nAmerican Diesel Simulation Tests: {_passed} passed, {_failed} failed.");
            return _failed == 0 ? 0 : 1;
        }

        private static void TestAllSignaturePresetsValid()
        {
            List<TruckBuildConfig> highway = TruckCatalog.GetHighwayPresets();
            List<TruckBuildConfig> vocational = TruckCatalog.GetVocationalPresets();

            Assert(highway.Count >= 13, "Expected at least 13 highway presets (classic, vintage CAT, modern heavy, and aero).");
            Assert(vocational.Count >= 5, "Expected at least 5 dedicated vocational presets.");

            foreach (TruckBuildConfig preset in TruckCatalog.GetAllSignaturePresets())
            {
                List<string> errors = TruckCustomizationValidator.Validate(preset);
                Assert(errors.Count == 0, $"Preset '{preset.PresetName}' failed validation: {string.Join("; ", errors)}");
            }
        }

        private static void TestVocationalGuardrails()
        {
            var badVocational = new TruckBuildConfig
            {
                DutyClass = TruckDutyClass.SevereVocational,
                ChassisId = TruckChassisId.WestStar49XVocational,
                SuspensionStance = SuspensionStance.ShowLowered,
                TrimPackage = TrimPackage.ShowChrome,
                BumperStyle = BumperStyle.TexasSquareChromeDrop20Inch,
                CabStyle = CabStyle.HighRoofAeroSleeper,
                HasLowerCabSkirts = true,
                VocationalUpfit = VocationalUpfitType.NoneHighwayFifthWheel
            };

            List<string> errors = TruckCustomizationValidator.Validate(badVocational);
            Assert(errors.Count >= 5, "Expected multiple guardrail violations on bad vocational build.");

            TruckCustomizationValidator.SanitizeToDutyClass(badVocational);
            Assert(TruckCustomizationValidator.Validate(badVocational).Count == 0, "Sanitized vocational build must be valid.");
        }

        private static void TestHighwayGuardrails()
        {
            var badHighway = new TruckBuildConfig
            {
                DutyClass = TruckDutyClass.HighwayRoad,
                ChassisId = TruckChassisId.Peterman389,
                SuspensionStance = SuspensionStance.LiftedForestryOffRoad,
                BumperStyle = BumperStyle.BrushGuardBullbar,
                VocationalUpfit = VocationalUpfitType.QuarryDumpBody16Yd,
                HasForestryBrushCage = true
            };
            Assert(TruckCustomizationValidator.Validate(badHighway).Count >= 4, "Expected guardrail violations on bad highway build.");
        }

        private static void TestMudTraction()
        {
            SurfacePhysicsResult highwayRig = SurfacePhysicsCalculator.Evaluate(
                TerrainSurfaceType.MudTrack, TireCompound.Highway, 1.0f, false, false, 0.9f, SuspensionStance.HighwayStandard, false);
            SurfacePhysicsResult vocationalRig = SurfacePhysicsCalculator.Evaluate(
                TerrainSurfaceType.MudTrack, TireCompound.DeepMudLogging, 1.0f, true, true, 0.9f, SuspensionStance.LiftedForestryOffRoad, true);

            Assert(vocationalRig.ForwardGrip > highwayRig.ForwardGrip * 2.0f, "Vocational mud setup + chains should have >2x grip in deep storm mud.");
            Assert(vocationalRig.RollingDrag < highwayRig.RollingDrag, "Vocational mud setup should have lower bogging drag.");
        }

        private static void TestLoweredShowRigBottomOut()
        {
            SurfacePhysicsResult lowered = SurfacePhysicsCalculator.Evaluate(
                TerrainSurfaceType.MudTrack, TireCompound.Highway, 0.8f, false, false, 0.85f, SuspensionStance.ShowLowered, false);
            Assert(lowered.IsBottomingOut, "Lowered show-truck in deep mud should trigger IsBottomingOut.");
        }

        private static void TestEaton18GovernorAnd3StageJake()
        {
            var sim = new DrivetrainSimulation(new DrivetrainConfig
            {
                Transmission = TransmissionType.Eaton18SpeedHeavyManual,
                PeakTorqueNm = 2850f,
                FinalDriveRatio = 3.70f,
                GovernorRpm = 2100f
            });

            // LL (gear 1, 14.40:1) should govern at a low crawler speed (~4.5-6 MPH)
            float llMaxMph = sim.ComputeGovernedSpeedMphForGear(1);
            Assert(llMaxMph > 3.5f && llMaxMph < 6.5f, $"Expected Eaton 18-speed LL max governed speed 3.5-6.5 MPH, got {llMaxMph:0.0}");

            // At 100% full throttle while rolling ABOVE LL's governed speed, governor must cut drive torque to 0 Nm!
            DrivetrainOutput overGov = sim.Step(new DrivetrainInput
            {
                Throttle = 1.0f,
                Mode = DriveMode.SequentialManual,
                RequestedManualGear = 1,
                ForwardSpeedMps = 4.0f // ~8.9 MPH (well past LL 2100 RPM governor)
            }, 0.02f);

            Assert(overGov.GearLabel == "LL" && overGov.IsGovernorLimiting && overGov.TotalWheelDriveTorqueNm <= 0.1f,
                "Full throttle in LL above governor speed must be strictly capped to 0 drive torque.");

            // 3-Stage Jake Brake in gear 11 (5L, ~1820 RPM at 27 MPH): Stage 3 must retard much harder than Stage 1
            DrivetrainOutput jake1 = sim.Step(new DrivetrainInput
            {
                Throttle = 0f, Mode = DriveMode.SequentialManual, RequestedManualGear = 11, JakeBrakeStage = 1, ForwardSpeedMps = 12f
            }, 0.02f);
            DrivetrainOutput jake3 = sim.Step(new DrivetrainInput
            {
                Throttle = 0f, Mode = DriveMode.SequentialManual, RequestedManualGear = 11, JakeBrakeStage = 3, ForwardSpeedMps = 12f
            }, 0.02f);

            Assert(jake3.JakeBrakeActiveIntensity > jake1.JakeBrakeActiveIntensity * 2.5f &&
                   jake3.EngineBrakeDriveTorqueNm > jake1.EngineBrakeDriveTorqueNm * 2.2f &&
                   jake1.TotalServiceBrakeTorqueNm == 0f &&
                   jake3.TotalServiceBrakeTorqueNm == 0f,
                "Stage 3 Jake Brake should retard substantially harder than Stage 1 via EngineBrakeDriveTorqueNm with zero service-brake bleed.");
        }

        private static void TestDt12AutoAndGearHold()
        {
            var sim = new DrivetrainSimulation(new DrivetrainConfig
            {
                Transmission = TransmissionType.DetroitDT12Automated,
                FinalDriveRatio = 3.55f
            });

            // Accelerate in DT12 Auto up to 14 m/s (~31 MPH) -> should upshift automatically past gear 1
            DrivetrainOutput autoOut = default;
            for (int i = 0; i < 60; i++)
            {
                autoOut = sim.Step(new DrivetrainInput
                {
                    Throttle = 0.8f, Mode = DriveMode.DriveAuto, GearHoldEnabled = false, ForwardSpeedMps = 14f, GrossCombinationMassKg = 35000f
                }, 0.05f);
            }
            Assert(autoOut.CurrentGear > 3, $"DT12 Automated should upshift automatically at 31 MPH (got gear {autoOut.CurrentGear}).");

            int heldGear = autoOut.CurrentGear;
            // Now enable Gear Hold and go faster -> DT12 must NOT upshift past heldGear!
            for (int i = 0; i < 30; i++)
            {
                autoOut = sim.Step(new DrivetrainInput
                {
                    Throttle = 0.9f, Mode = DriveMode.DriveAuto, GearHoldEnabled = true, ForwardSpeedMps = 25f, GrossCombinationMassKg = 35000f
                }, 0.05f);
            }
            Assert(autoOut.CurrentGear == heldGear, "DT12 Gear Hold must lock the active gear without upshifting.");
        }

        private static void TestAirBrakePsiAndSpringLock()
        {
            var sim = new DrivetrainSimulation(new DrivetrainConfig { Transmission = TransmissionType.DetroitDT12Automated });

            DrivetrainOutput state = default;
            // Repeatedly fan/pump the service brake rapidly -> must drop air below 60 PSI (buzzer) and 30 PSI (spring brake lock!)
            for (int pump = 0; pump < 30; pump++)
            {
                state = sim.Step(new DrivetrainInput { Brake = 0.0f, Mode = DriveMode.DriveAuto, ForwardSpeedMps = 10f }, 0.04f);
                state = sim.Step(new DrivetrainInput { Brake = 1.0f, Mode = DriveMode.DriveAuto, ForwardSpeedMps = 10f }, 0.04f);
            }

            Assert(state.IsLowAirWarning && state.AreSpringBrakesLocked,
                $"Fanning brakes should trigger Low Air Warning and lock Spring Brakes (PSI={state.AirPressurePsi:0.0}).");

            // Now sit in Neutral at 1500 RPM off the brake -> compressor must recharge air above 65 PSI and release spring lock!
            for (int step = 0; step < 300; step++)
            {
                state = sim.Step(new DrivetrainInput { Throttle = 0.5f, Brake = 0f, Mode = DriveMode.Neutral, ForwardSpeedMps = 0f }, 0.05f);
            }
            Assert(!state.AreSpringBrakesLocked && state.AirPressurePsi >= 65f,
                $"Engine air compressor should rebuild PSI above 65 and unlock spring brakes (PSI={state.AirPressurePsi:0.0}).");
        }

        private static void TestDownhillAndTrolleyBrake()
        {
            var sim = new DownhillStabilitySimulation();
            DownhillStabilityOutput latest = default;
            for (int i = 0; i < 400; i++)
            {
                latest = sim.Step(new DownhillStabilityInput
                {
                    ServiceBrakeInput = 1.0f, SpeedMps = 18f, GrossCombinationMassKg = 54000f,
                    GradeSlopeSin = -0.10f, KingpinAngleDegrees = 48f, SurfaceForwardGrip = 0.45f, IsTurningHard = true
                }, 0.05f);
            }
            Assert(latest.IsBrakeFadeWarning && latest.BrakeEffectivenessMultiplier < 0.85f && latest.IsJackknifeWarning,
                "Steep heavy braking should trigger brake fade and jackknife warnings.");

            DownhillStabilityOutput withSpike = sim.Step(new DownhillStabilityInput
            {
                ServiceBrakeInput = 0.2f, TrailerTrolleyBrake = true, SpeedMps = 14f, GrossCombinationMassKg = 54000f,
                GradeSlopeSin = -0.10f, KingpinAngleDegrees = 35f, SurfaceForwardGrip = 0.55f
            }, 0.05f);
            Assert(withSpike.TrailerStabilizingDragN > 5000f, "Trailer Trolley/Spike brake should apply stabilizing drag.");
        }

        private static void TestWorldDepotsRealism()
        {
            List<WorldDepotDefinition> depots = WorldDepotCatalog.CreateCascadeCountyDepots();
            WorldDepotDefinition grocery = depots.First(d => d.Id == "city_grocery_01");
            WorldDepotDefinition equipYard = depots.First(d => d.Id == "heavy_equip_yard");
            WorldDepotDefinition logging = depots.First(d => d.Id == "timber_landing_01");

            Assert(WorldDepotCatalog.IsDeliveryRealistic(grocery, TrailerType.Reefer53, TruckDutyClass.HighwayRoad), "Grocery should accept 53' Reefer.");
            Assert(!WorldDepotCatalog.IsDeliveryRealistic(grocery, TrailerType.MultiAxleHeavyHaulRgn, TruckDutyClass.SevereVocational), "Grocery must reject 85t RGN.");
            Assert(WorldDepotCatalog.IsDeliveryRealistic(equipYard, TrailerType.MultiAxleHeavyHaulRgn, TruckDutyClass.SevereVocational), "Equip Yard accepts 85t RGN.");
            Assert(WorldDepotCatalog.IsDeliveryRealistic(logging, TrailerType.LogBunkTrailer, TruckDutyClass.SevereVocational), "Timber Landing accepts Log Bunk.");
        }

        private static void TestFuelAndContracts()
        {
            var econ = new ContractEconomyManager(startingCash: 1000, startingRep: 0);
            bool bought = econ.TryPurchaseFuel(100f, 4.15f, out float pumped, out int cost);
            Assert(bought && pumped > 99f && cost > 100 && econ.PlayerCash == 1000 - cost, "Fuel purchase math must be exact.");

            VocationalContract heavy = ContractEconomyManager.CreateStarterContracts().First(c => c.IsOversizeHeavyHaul);
            econ.AcceptContract(heavy);
            Assert(econ.TryConfirmPickup(heavy.PickupDockId, isTrailerAttached: true, isStraightTruckUpfit: false, out _),
                "Pickup at matching pickup dock with attached trailer must succeed.");
            ContractCompletionResult res = econ.CompleteActiveContract(0f, 0.85f);
            Assert(res.StormBonus > 0 && res.CleanDeliveryBonus > 0 && res.TotalPayout > heavy.BasePayout, "Storm + clean bonuses should stack.");
        }

        private static void TestFleetAutomationAndTiers()
        {
            var econ = new ContractEconomyManager(startingCash: 250000, startingRep: 50);
            var fleet = new FleetAutomationManager();
            TruckBuildConfig starter = TruckCatalog.GetVocationalPresets()[0];
            TruckBuildConfig highway389 = TruckCatalog.GetHighwayPresets().First(p => p.ChassisId == TruckChassisId.Peterman389);
            TruckBuildConfig vintageCat = TruckCatalog.GetHighwayPresets().First(p => p.ChassisId == TruckChassisId.KenwayW900VintageCat);
            Assert(vintageCat.ReleaseTier == ReleaseTier.BonusAddOnPack, "Vintage CAT W900 belongs to BonusAddOnPack.");

            fleet.AddStarterTruck(starter);
            Assert(fleet.TryPurchaseAdditionalTruck(highway389, econ, out OwnedFleetTruck secondRig), "Should purchase second rig.");

            List<WorldDepotDefinition> depots = WorldDepotCatalog.CreateCascadeCountyDepots();
            WorldDepotDefinition port = depots.First(d => d.Id == "port_pier4");
            WorldDepotDefinition warehouse = depots.First(d => d.Id == "warehouse_cold_01");
            WorldDepotDefinition logging = depots.First(d => d.Id == "timber_landing_01");

            Assert(!fleet.TryAssignAutomatedRoute(secondRig, "AI Mike", logging, warehouse, TrailerType.LogBunkTrailer, 4500), "Highway 389 cannot automate logging.");
            Assert(fleet.TryAssignAutomatedRoute(secondRig, "AI Mike", port, warehouse, TrailerType.Reefer53, 4000), "Highway 389 should automate Port->Warehouse Reefer.");
            Assert(fleet.RecordAutomatedDeliveryCompletion(secondRig, out int net) == 2800 && net == 2800, "Automated route pays 70% net profit.");
        }

        private static void TestRoadScaleAndRgnOffTracking()
        {
            float vanSweep = RoadScaleStandards.EstimateTurnOffTrackingMeters(TrailerType.DryVan53, 22f);
            float rgnSweep = RoadScaleStandards.EstimateTurnOffTrackingMeters(TrailerType.MultiAxleHeavyHaulRgn, 22f);
            Assert(rgnSweep > vanSweep * 2.0f, $"23.8m RGN off-tracking ({rgnSweep:0.0}m) should be >2x 53' dry van ({vanSweep:0.0}m).");

            float vanSafeCorner = RoadScaleStandards.ComputeSafeCornerSpeedMph(15f, 1.9f, isOversizeHeavyHaul: false);
            float rgnSafeCorner = RoadScaleStandards.ComputeSafeCornerSpeedMph(15f, 2.1f, isOversizeHeavyHaul: true);
            Assert(rgnSafeCorner < vanSafeCorner, "Heavy Haul RGN must take city corners slower than standard dry van.");
        }

        private static void TestTruckDamageModel()
        {
            var dmg = new TruckDamageSimulation();

            // Gentle dock kiss (< 1.2 m/s) should cause zero damage
            DamageEventReport gentle = dmg.RecordImpact(DamageZone.TrailerStructure, 0.9f, "Loading Dock Bumper", isTrailerHit: true);
            Assert(gentle.DeltaDamage == 0f, "Gentle slow dock contact should not damage trailer.");

            // Hard front collision damages bumper AND engine, derating horsepower
            for (int i = 0; i < 4; i++)
            {
                dmg.RecordImpact(DamageZone.FrontBumperGrille, 8.5f, "Traffic Signal Pole");
            }
            Assert(dmg.GetZoneDamage(DamageZone.EngineDrivetrain) > 0.25f && dmg.EnginePowerMultiplier < 0.95f,
                "Severe front impacts should damage engine and reduce pulling power.");

            DamageEventReport rgnScrub = dmg.RecordUnderbodyCurbScrub(3.5f, isLowboyRgn: true);
            Assert(rgnScrub.CalloutMessage.Contains("RGN") && dmg.EstimateRepairCostUsd() > 1000, "RGN curb scrub should report clearly and add repair cost.");

            DamageEventReport roll = dmg.RecordExcessiveCornerRoll(0.45f, 0.28f);
            Assert(roll.DeltaDamage > 0f && dmg.CargoDamage > 0f, "Excessive cornering G-force should damage cargo integrity.");
        }

        private static void TestBackingAndDockScoring()
        {
            // Reverse micro-creep curve softens light taps for inch-by-inch accuracy
            float normalHalf = BackingAndDockSimulation.ComputePrecisionThrottle(0.5f, false);
            float reverseHalf = BackingAndDockSimulation.ComputePrecisionThrottle(0.5f, true);
            Assert(reverseHalf < normalHalf * 0.45f, "Precision backing throttle curve should soften light taps cleanly.");

            DockAlignmentResult crooked = BackingAndDockSimulation.EvaluateDockAlignment(new DockAlignmentInput
            {
                LateralOffsetMeters = 0.2f, LongitudinalErrorMeters = 0.4f, HeadingAngleErrorDegrees = 18f,
                SpeedMph = 0f, ParkingBrakeEngaged = false, Difficulty = DockDifficulty.TightUrbanAlleyDock
            });
            Assert(crooked.State == DockAlignmentState.AdjustAngle, "Crooked trailer at 18 deg must prompt AdjustAngle.");

            DockAlignmentResult perfect = BackingAndDockSimulation.EvaluateDockAlignment(new DockAlignmentInput
            {
                LateralOffsetMeters = 0.15f, LongitudinalErrorMeters = 0.35f, HeadingAngleErrorDegrees = 2.5f,
                SpeedMph = 0.2f, ParkingBrakeEngaged = true, Difficulty = DockDifficulty.TightUrbanAlleyDock
            });
            Assert(perfect.IsValidToComplete && perfect.DifficultyPayoutBonusRate >= 0.35f,
                "Clean Tight Urban Alley dock with parking brake set should complete and award +35% bonus.");
        }

        private static void TestRegionalCorridorScale()
        {
            RegionalCorridorMap.ComputeRegionalTotals(out int sectors, out int signals, out int docks, out int stops);
            Assert(sectors >= 16, $"Expected >=16 blueprint sectors across twin-metro region, got {sectors}.");
            Assert(signals >= 40, $"Expected >=40 signalized intersections across Harbor City + Cascade Falls, got {signals}.");
            Assert(docks >= 60, $"Expected >=60 unique dock bays across region, got {docks}.");
            Assert(stops >= 5, $"Expected >=5 regional diesel truck stops, got {stops}.");

            var center = new WorldSectorCoord(6, 6);
            Assert(RegionalCorridorMap.GetActiveSectorsAround(center, 1).Count == 9, "Android radius=1 ring should stream 3x3 (9) sectors.");
            Assert(RegionalCorridorMap.GetActiveSectorsAround(center, 2).Count == 25, "Steam PC radius=2 ring should stream 5x5 (25) sectors.");
        }

        private static void TestPlatformProfiles()
        {
            PlatformQualityProfile android = PlatformQualityProfile.GetProfile(TargetPlatformTier.AndroidTabletFlagship);
            PlatformQualityProfile steam = PlatformQualityProfile.GetProfile(TargetPlatformTier.SteamPcUltra);

            Assert(steam.ActiveSectorLoadRadius > android.ActiveSectorLoadRadius, "Steam PC should stream wider sector radius.");
            Assert(steam.MaxSimultaneousAiTraffic > android.MaxSimultaneousAiTraffic * 2, "Steam PC should allow much denser traffic.");
            Assert(steam.SupportsExternalSteeringWheelSdk && !android.SupportsExternalSteeringWheelSdk, "Steam PC profile enables wheel SDK.");
        }

        private static void TestCompanyHqYard()
        {
            var hq = new CompanyHqYardState(tractorStallCount: 6, trailerDropStallCount: 4);
            Assert(hq.TryParkFleetTruckInOpenStall("RIG-001", out int stall1) && stall1 == 1, "First truck parks in Stall 1.");
            Assert(hq.TryParkFleetTruckInOpenStall("RIG-002", out int stall2) && stall2 == 2, "Second truck parks in Stall 2.");

            hq.EnterCustomizationShopBay("RIG-001");
            Assert(hq.ActiveShopBayFleetId == "RIG-001", "RIG-001 should occupy Shop Bay 1.");
            hq.ExitCustomizationShopBay();
            Assert(string.IsNullOrEmpty(hq.ActiveShopBayFleetId), "Shop Bay 1 should clear on exit.");

            hq.ReleaseStallForTruck("RIG-001");
            Assert(hq.TryParkFleetTruckInOpenStall("RIG-003", out int reused) && reused == 1, "Released Stall 1 should be reused.");
        }

        private static void TestRolloverAndMudStuck()
        {
            var sim = new RolloverAndRecoverySimulation();

            // High-CoG timber bunk (2.35m) at 19 deg off-camber tilt should trigger Tip Warning!
            RolloverAndStuckOutput tiltWarn = sim.Step(new RolloverInput
            {
                TractorRollDegrees = 14f,
                TrailerRollDegrees = 19.5f,
                CargoCenterOfGravityMeters = 2.35f,
                SpeedMph = 6f,
                IsThrottleApplied = true,
                Surface = TerrainSurfaceType.MudTrack
            }, 0.05f);
            Assert(tiltWarn.IsTipWarning && !tiltWarn.IsRolledOver, "High-CoG trailer at 19.5 deg tilt must trigger Rollover Warning.");

            // Spinning at full throttle in deep mud below 1.4 MPH for 4 seconds triggers Bogged Down Stuck!
            RolloverAndStuckOutput stuck = default;
            for (int i = 0; i < 80; i++)
            {
                stuck = sim.Step(new RolloverInput
                {
                    TractorRollDegrees = 4f,
                    TrailerRollDegrees = 5f,
                    CargoCenterOfGravityMeters = 2.0f,
                    SpeedMph = 0.5f,
                    IsThrottleApplied = true,
                    Surface = TerrainSurfaceType.MudTrack
                }, 0.05f);
            }
            Assert(stuck.IsBoggedDownStuck, "Spinning below 1.4 MPH in deep mud for 4 seconds must flag IsBoggedDownStuck.");

            // Sustained 65 deg rollover triggers IsRolledOver for Heavy Wrecker rescue
            RolloverAndStuckOutput rolled = default;
            for (int i = 0; i < 30; i++)
            {
                rolled = sim.Step(new RolloverInput
                {
                    TractorRollDegrees = 65f,
                    TrailerRollDegrees = 62f,
                    CargoCenterOfGravityMeters = 2.2f,
                    SpeedMph = 0f,
                    IsThrottleApplied = false,
                    Surface = TerrainSurfaceType.LooseDirt
                }, 0.05f);
            }
            Assert(rolled.IsRolledOver, "Sustained 65 deg tilt must flag IsRolledOver.");
        }

        private static void TestHydraulicRecoveryWinch()
        {
            TruckBuildConfig vocationalWinchRig = TruckCatalog.GetVocationalPresets().First(p => p.BumperStyle == BumperStyle.HeavyRecoveryWinch);
            TruckBuildConfig highwayRig = TruckCatalog.GetHighwayPresets()[0];

            float vocForce = RolloverAndRecoverySimulation.ComputeWinchPullForceNewtons(vocationalWinchRig, 18f);
            float hwyForce = RolloverAndRecoverySimulation.ComputeWinchPullForceNewtons(highwayRig, 18f);
            float outOfRange = RolloverAndRecoverySimulation.ComputeWinchPullForceNewtons(vocationalWinchRig, 40f);

            Assert(vocForce >= 200000f && vocForce > hwyForce * 3.0f, "Severe-duty HeavyRecoveryWinch should pull >3x stronger than highway strap.");
            Assert(outOfRange == 0f, "Winch beyond 32m max reach must return 0 pull force.");
        }

        private static void TestRenderPipelineShaderPolicy()
        {
            // When URP/SRP is active, select URP Lit / URP Unlit
            Assert(RenderPipelineShaderPolicy.SelectLitShaderName(true) == RenderPipelineShaderPolicy.UrpLitShaderName,
                "SRP active must select Universal Render Pipeline/Lit.");
            Assert(RenderPipelineShaderPolicy.SelectUnlitColorShaderName(true) == RenderPipelineShaderPolicy.UrpUnlitShaderName,
                "SRP active must select Universal Render Pipeline/Unlit for colors.");
            Assert(RenderPipelineShaderPolicy.SelectUnlitTextureShaderName(true) == RenderPipelineShaderPolicy.UrpUnlitShaderName,
                "SRP active must select Universal Render Pipeline/Unlit for textures.");

            // When Built-in RP is active (no URP asset assigned yet), never return URP shaders (which render pink)
            Assert(RenderPipelineShaderPolicy.SelectLitShaderName(false) == RenderPipelineShaderPolicy.BuiltInStandardShaderName,
                "Built-in RP must select Standard instead of URP Lit to prevent pink materials.");
            Assert(RenderPipelineShaderPolicy.SelectUnlitColorShaderName(false) == RenderPipelineShaderPolicy.BuiltInUnlitColorShaderName,
                "Built-in RP must select Unlit/Color instead of URP Unlit.");
            Assert(RenderPipelineShaderPolicy.SelectUnlitTextureShaderName(false) == RenderPipelineShaderPolicy.BuiltInUnlitTextureShaderName,
                "Built-in RP must select Unlit/Texture instead of URP Unlit.");

            // Android build shader retention list must include both URP and fallback shaders
            Assert(RenderPipelineShaderPolicy.RequiredAlwaysIncludedShaderNames.Contains(RenderPipelineShaderPolicy.UrpLitShaderName)
                && RenderPipelineShaderPolicy.RequiredAlwaysIncludedShaderNames.Contains(RenderPipelineShaderPolicy.UrpUnlitShaderName)
                && RenderPipelineShaderPolicy.RequiredAlwaysIncludedShaderNames.Contains(RenderPipelineShaderPolicy.BuiltInStandardShaderName),
                "RequiredAlwaysIncludedShaderNames must list URP Lit, URP Unlit, and fallback shaders.");
        }

        private static void TestHqCoreGroundCoverage()
        {
            Assert(WorldGroundSafety.CoversEntireSkippedHqCoreSector(),
                "PNW_ValleyGround must cover the entire skipped HQ core sector X[-500..500], Z[-500..500].");

            // Verify all four former void edges & corners plus Timber Ridge landing (Z=556) are covered
            float[] xs = new[] { -500f, -450f, 0f, 450f, 500f };
            float[] zs = new[] { -500f, -350f, 0f, 500f, 556f };
            for (int ix = 0; ix < xs.Length; ix++)
            {
                for (int iz = 0; iz < zs.Length; iz++)
                {
                    Assert(WorldGroundSafety.IsPointCoveredByHqCoreGround(xs[ix], zs[iz]),
                        $"Uncovered ground hole detected at ({xs[ix]}, {zs[iz]}).");
                }
            }
        }

        private static void TestBelowWorldSafetyNet()
        {
            Assert(!WorldGroundSafety.ShouldTriggerBelowWorldRecovery(0.0f), "Ground level Y=0 must not trigger recovery.");
            Assert(!WorldGroundSafety.ShouldTriggerBelowWorldRecovery(-5.0f), "Shallow creek bed Y=-5 must not trigger recovery.");
            Assert(WorldGroundSafety.ShouldTriggerBelowWorldRecovery(-15.0f), "Falling below -12m must trigger safety net recovery.");
        }

        private static void TestMultitouchSimultaneousSteerAndGas()
        {
            // Simulated 1280x800 landscape Android tablet
            const float screenH = 800f;
            var steerLeftRect = new TouchRect2D(16f, screenH - 112f, 96f, 96f);
            var gasPedalRect = new TouchRect2D(1180f, screenH - 138f, 84f, 122f);
            var brakePedalRect = new TouchRect2D(1086f, screenH - 138f, 84f, 122f);

            // Two independent fingers: left thumb on STEER LEFT (screenY=50 -> guiY=750) + right thumb on GAS (screenY=60 -> guiY=740)
            var touches = new[]
            {
                new TouchPoint2D { FingerId = 0, GuiX = 55f, GuiY = MultitouchZoneEvaluator.ScreenToGuiY(50f, screenH), IsActive = true },
                new TouchPoint2D { FingerId = 1, GuiX = 1220f, GuiY = MultitouchZoneEvaluator.ScreenToGuiY(60f, screenH), IsActive = true }
            };

            bool[] active = MultitouchZoneEvaluator.EvaluateZones(
                new[] { steerLeftRect, gasPedalRect, brakePedalRect },
                touches);

            Assert(active[0] && active[1] && !active[2],
                "Two independent fingers must activate STEER LEFT and GAS simultaneously without activating BRAKE.");

            // Releasing finger 0 must keep GAS active
            touches[0].IsActive = false;
            bool[] afterRelease = MultitouchZoneEvaluator.EvaluateZones(
                new[] { steerLeftRect, gasPedalRect },
                touches);
            Assert(!afterRelease[0] && afterRelease[1],
                "Releasing STEER finger must keep GAS pedal active.");
        }

        private static void TestDeliveryLoopGuards()
        {
            var econ = new ContractEconomyManager(startingCash: 10000, startingRep: 0);
            VocationalContract timber = ContractEconomyManager.CreateStarterContracts().First(c => c.Id == "timber_01");
            econ.AcceptContract(timber);
            Assert(econ.ActiveContractState == ContractLifecycleState.AssignedAwaitingPickup,
                "Newly accepted contract must start in AssignedAwaitingPickup state.");

            // 1. NO PICKUP: Cannot deliver even at exact delivery dock with trailer attached
            bool paidWithoutPickup = econ.TryCompleteActiveContract(
                timber.DeliveryDockId, isTrailerAttached: true, isStraightTruckUpfit: false,
                cargoDamagePercent: 0f, weatherWetness: 0f, out _, out _);
            Assert(!paidWithoutPickup && econ.PlayerCash == 10000,
                "Delivering without completing pickup must NOT pay out.");

            // Pickup without trailer on trailer contract must also be rejected
            Assert(!econ.TryConfirmPickup(timber.PickupDockId, isTrailerAttached: false, isStraightTruckUpfit: false, out _),
                "Pickup for trailer contract without attached trailer must be rejected.");

            // Pickup at wrong dock must be rejected
            Assert(!econ.TryConfirmPickup(timber.DeliveryDockId, isTrailerAttached: true, isStraightTruckUpfit: false, out _),
                "Pickup at wrong dock must be rejected.");

            // Valid pickup transitions to LoadedEnRoute
            Assert(econ.TryConfirmPickup(timber.PickupDockId, isTrailerAttached: true, isStraightTruckUpfit: false, out _),
                "Valid pickup at PickupDockId with trailer attached must succeed.");
            Assert(econ.ActiveContractState == ContractLifecycleState.LoadedEnRoute,
                "Confirmed pickup must enter LoadedEnRoute state.");

            // 2. NO TRAILER: Uncoupling and parking tractor at delivery dock must NOT pay out
            bool paidWithoutTrailer = econ.TryCompleteActiveContract(
                timber.DeliveryDockId, isTrailerAttached: false, isStraightTruckUpfit: false,
                cargoDamagePercent: 0f, weatherWetness: 0f, out _, out _);
            Assert(!paidWithoutTrailer && econ.PlayerCash == 10000,
                "Parking tractor without trailer on a trailer contract must NOT pay out.");

            // 3. WRONG DOCK: Parking loaded rig at pickup dock (or any non-delivery dock) must NOT pay out
            bool paidWrongDock = econ.TryCompleteActiveContract(
                timber.PickupDockId, isTrailerAttached: true, isStraightTruckUpfit: false,
                cargoDamagePercent: 0f, weatherWetness: 0f, out _, out _);
            Assert(!paidWrongDock && econ.PlayerCash == 10000,
                "Delivering at the wrong dock ID must NOT pay out.");

            // Valid delivery succeeds once
            bool paidValid = econ.TryCompleteActiveContract(
                timber.DeliveryDockId, isTrailerAttached: true, isStraightTruckUpfit: false,
                cargoDamagePercent: 0f, weatherWetness: 0f, out ContractCompletionResult res, out _);
            Assert(paidValid && res != null && econ.PlayerCash == 10000 + res.TotalPayout,
                "Valid delivery at exact DeliveryDockId with trailer must pay out.");
            Assert(econ.ActiveContract == null && econ.ActiveContractState == ContractLifecycleState.Delivered,
                "Completed contract must clear ActiveContract and enter Delivered state.");

            int cashAfterDelivery = econ.PlayerCash;

            // 4. STAYING PARKED AFTER DELIVERY: Repeated delivery evaluation must NOT pay out again
            bool repeatPay = econ.TryCompleteActiveContract(
                timber.DeliveryDockId, isTrailerAttached: true, isStraightTruckUpfit: false,
                cargoDamagePercent: 0f, weatherWetness: 0f, out _, out _);
            Assert(!repeatPay && econ.PlayerCash == cashAfterDelivery,
                "Staying parked after delivery must NOT trigger repeat payouts.");

            // Straight truck upfit IS allowed without trailer (vocational dump/log straight truck)
            VocationalContract quarry = ContractEconomyManager.CreateStarterContracts().First(c => c.Id == "quarry_01");
            econ.AcceptContract(quarry);
            Assert(econ.TryConfirmPickup(quarry.PickupDockId, isTrailerAttached: false, isStraightTruckUpfit: true, out _),
                "Straight truck upfit must be allowed to pick up without a trailer.");
            Assert(econ.TryCompleteActiveContract(quarry.DeliveryDockId, isTrailerAttached: false, isStraightTruckUpfit: true,
                0f, 0f, out _, out _),
                "Straight truck upfit must be allowed to deliver without a trailer.");
        }

        private static void TestStarterContractsExplicitDockIds()
        {
            List<VocationalContract> contracts = ContractEconomyManager.CreateStarterContracts();
            var validDockSet = new HashSet<string>(BuiltDockIds.AllIds);

            foreach (VocationalContract c in contracts)
            {
                Assert(!string.IsNullOrEmpty(c.PickupDockId) && validDockSet.Contains(c.PickupDockId),
                    $"Contract '{c.Id}' has invalid PickupDockId '{c.PickupDockId}'.");
                Assert(!string.IsNullOrEmpty(c.DeliveryDockId) && validDockSet.Contains(c.DeliveryDockId),
                    $"Contract '{c.Id}' has invalid DeliveryDockId '{c.DeliveryDockId}'.");
                Assert(c.PickupDockId != c.DeliveryDockId,
                    $"Contract '{c.Id}' must have distinct pickup and delivery docks.");
            }

            VocationalContract timber = contracts.First(c => c.Id == "timber_01");
            Assert(timber.PickupDockId == BuiltDockIds.TimberRidgeLanding && timber.DeliveryDockId == BuiltDockIds.CascadeSawmill,
                "timber_01 must pick up at Timber Ridge Landing and deliver at Cascade Sawmill.");
        }

        // Fix PR 4 — Item 4.1: Backing bonus must be credited to PlayerCash and match TotalPayout
        private static void TestBackingBonusCreditsPlayerCash()
        {
            var econ = new ContractEconomyManager(startingCash: 10000, startingRep: 0);
            VocationalContract reefer = ContractEconomyManager.CreateStarterContracts().First(c => c.Id == "reefer_01");
            econ.AcceptContract(reefer);
            Assert(econ.TryConfirmPickup(reefer.PickupDockId, true, false, out _), "Pickup should succeed.");

            // Clean dry reefer_01 delivery with 15% StandardSightSide90 backing bonus: $3600 + $540 clean + $540 backing = $4680
            Assert(econ.TryCompleteActiveContract(
                reefer.DeliveryDockId, true, false, cargoDamagePercent: 0f, weatherWetness: 0f,
                out ContractCompletionResult res, out _, backingDifficultyBonusRate: 0.15f),
                "Delivery should succeed.");

            Assert(res.BackingBonus == 540 && res.TotalPayout == 4680 && res.NetCashCredited == 4680,
                $"Expected BackingBonus $540 and TotalPayout $4680, got BackingBonus={res.BackingBonus}, Total={res.TotalPayout}.");
            Assert(econ.PlayerCash == 14680,
                $"PlayerCash must increase by full $4,680 (expected $14,680, got ${econ.PlayerCash}).");
        }

        // Fix PR 4 — Item 4.2: Fuel pumping cost must not depend on frame rate
        private static void TestFuelPurchaseIsFrameRateIndependent()
        {
            var singleEcon = new ContractEconomyManager(startingCash: 5000);
            Assert(singleEcon.TryPurchaseFuel(400f, 4.19f, out float singleLiters, out int singleCost),
                "Single 400 L purchase should succeed.");

            var sixtyFpsEcon = new ContractEconomyManager(startingCash: 5000);
            float totalLiters = 0f;
            int totalCost = 0;
            float perFrameLiters = 400f / 600f; // 10 seconds at 60 FPS
            for (int i = 0; i < 600; i++)
            {
                Assert(sixtyFpsEcon.TryPurchaseFuel(perFrameLiters, 4.19f, out float pumped, out int frameCost),
                    $"Frame {i} fuel step should succeed.");
                totalLiters += pumped;
                totalCost += frameCost;
            }

            Assert(Math.Abs(totalLiters - singleLiters) < 0.05f,
                $"Total pumped liters mismatch: single={singleLiters:0.00}, 60fps={totalLiters:0.00}.");
            Assert(totalCost == singleCost && sixtyFpsEcon.PlayerCash == singleEcon.PlayerCash,
                $"60 FPS fuel cost (${totalCost}) must equal single purchase cost (${singleCost}).");
        }

        // Fix PR 4 — Item 4.3: Rebuilding drivetrain on customization preserves fuel & air pressure
        private static void TestDrivetrainRebuildPreservesFuelAndAir()
        {
            var original = new DrivetrainSimulation(new DrivetrainConfig { FuelCapacityLiters = 850f });
            // Burn some fuel & fan air brakes
            for (int i = 0; i < 12; i++)
            {
                original.Step(new DrivetrainInput { Throttle = 0.8f, Brake = (i % 2 == 0) ? 1f : 0f, Mode = DriveMode.DriveAuto, ForwardSpeedMps = 10f }, 0.25f);
            }
            float fuelBefore = original.FuelLiters;
            float airBefore = original.AirPressurePsi;
            Assert(fuelBefore < 850f && airBefore < 118f, "Setup should drain both fuel and air pressure.");

            // Rebuilding with larger tank preserves exact fuel & air
            var rebuiltLarger = new DrivetrainSimulation(new DrivetrainConfig { FuelCapacityLiters = 1050f }, fuelBefore, airBefore);
            Assert(Math.Abs(rebuiltLarger.FuelLiters - fuelBefore) < 0.01f && Math.Abs(rebuiltLarger.AirPressurePsi - airBefore) < 0.01f,
                "Customization rebuild must preserve fuel and air pressure rather than refilling.");

            // Rebuilding with smaller tank clamps fuel to new capacity without refilling above old amount
            var rebuiltSmaller = new DrivetrainSimulation(new DrivetrainConfig { FuelCapacityLiters = 600f }, fuelBefore, airBefore);
            Assert(rebuiltSmaller.FuelLiters <= 600f && Math.Abs(rebuiltSmaller.FuelLiters - Math.Min(fuelBefore, 600f)) < 0.01f,
                "Smaller tank swap must clamp preserved fuel to new capacity.");
        }

        // Fix PR 4 — Item 4.4: Wrecker recovery below $850 records debt instead of being free
        private static void TestWreckerRecoveryDebtBelowFee()
        {
            var econ = new ContractEconomyManager(startingCash: 200, startingRep: 0);
            econ.ChargeWreckerRecovery(RolloverAndRecoverySimulation.HeavyWreckerRecoveryFeeUsd, out int paidNow, out int addedDebt);

            Assert(paidNow == 200 && addedDebt == 650 && econ.PlayerCash == 0 && econ.WreckerDebtUsd == 650,
                $"Expected $200 cash paid and $650 wrecker debt, got cashPaid={paidNow}, debt={econ.WreckerDebtUsd}.");

            // Completing next delivery automatically deducts the $650 wrecker tab
            VocationalContract load = ContractEconomyManager.CreateStarterContracts().First(c => c.Id == "dryvan_01");
            econ.AcceptContract(load);
            Assert(econ.TryConfirmPickup(load.PickupDockId, true, false, out _), "Pickup should succeed.");
            Assert(econ.TryCompleteActiveContract(load.DeliveryDockId, true, false, 0f, 0f, out ContractCompletionResult res, out _),
                "Delivery should succeed.");

            Assert(res.WreckerDebtDeducted == 650 && econ.WreckerDebtUsd == 0 && econ.PlayerCash == res.TotalPayout - 650,
                "Next delivery payout must automatically settle WreckerDebtUsd.");
        }

        // Fix PR 4 — Item 4.5: Overheated downhill brake fade must reduce actual service brake torque
        private static void TestThermalBrakeFadeReducesServiceBrakeTorque()
        {
            var downhill = new DownhillStabilitySimulation();
            DownhillStabilityOutput heated = default;
            for (int i = 0; i < 160; i++)
            {
                heated = downhill.Step(new DownhillStabilityInput
                {
                    ServiceBrakeInput = 1.0f, SpeedMps = 20f, GrossCombinationMassKg = 54000f,
                    GradeSlopeSin = -0.10f, SurfaceForwardGrip = 0.7f
                }, 0.05f);
            }
            Assert(heated.BrakeEffectivenessMultiplier < 0.75f, "Sustained downhill braking must overheat brakes.");

            var coolDrivetrain = new DrivetrainSimulation(new DrivetrainConfig());
            var hotDrivetrain = new DrivetrainSimulation(new DrivetrainConfig());

            DrivetrainOutput coolOut = coolDrivetrain.Step(new DrivetrainInput
            {
                Brake = 1.0f, ServiceBrakeFadeLoss = 0f, Mode = DriveMode.DriveAuto, ForwardSpeedMps = 18f
            }, 0.02f);
            DrivetrainOutput hotOut = hotDrivetrain.Step(new DrivetrainInput
            {
                Brake = 1.0f, ServiceBrakeFadeLoss = 1f - heated.BrakeEffectivenessMultiplier, Mode = DriveMode.DriveAuto, ForwardSpeedMps = 18f
            }, 0.02f);

            Assert(hotOut.TotalServiceBrakeTorqueNm < coolOut.TotalServiceBrakeTorqueNm * 0.80f,
                $"Brake fade must measurably reduce service brake torque (cool={coolOut.TotalServiceBrakeTorqueNm:0}, hot={hotOut.TotalServiceBrakeTorqueNm:0}).");
        }

        // Fix PR 4 — Item 4.6: Jake brake applies strictly to rear drive wheels (never front steer or trailer wheels)
        private static void TestJakeBrakeAppliesOnlyToRearDriveWheels()
        {
            var sim = new DrivetrainSimulation(new DrivetrainConfig { Transmission = TransmissionType.Eaton18SpeedHeavyManual });
            DrivetrainOutput jakeOnly = default;
            for (int i = 0; i < 10; i++)
            {
                jakeOnly = sim.Step(new DrivetrainInput
                {
                    Throttle = 0f, Brake = 0f, Mode = DriveMode.SequentialManual,
                    RequestedManualGear = 11, JakeBrakeStage = 3, ForwardSpeedMps = 12f
                }, 0.05f);
            }

            Assert(jakeOnly.EngineBrakeDriveTorqueNm > 1000f, "Stage 3 Jake must produce strong EngineBrakeDriveTorqueNm.");
            Assert(jakeOnly.TotalServiceBrakeTorqueNm == 0f, "Jake-only deceleration must output 0 TotalServiceBrakeTorqueNm so trailer brakes stay off.");

            float steerWheelBrake = DrivetrainSimulation.ComputeWheelBrakeTorqueNm(
                isRearDriveAxle: false, totalTractorWheels: 6, rearDriveWheels: 4, jakeOnly);
            float rearDriveWheelBrake = DrivetrainSimulation.ComputeWheelBrakeTorqueNm(
                isRearDriveAxle: true, totalTractorWheels: 6, rearDriveWheels: 4, jakeOnly);

            Assert(steerWheelBrake == 0f && rearDriveWheelBrake > 250f,
                $"Jake brake must apply 0 Nm to front steer wheels ({steerWheelBrake:0}) and positive torque to rear drive wheels ({rearDriveWheelBrake:0}).");
        }

        // Fix PR 4 — Item 4.7: Rollover risk must use real active contract cargo CoG height
        private static void TestCargoCogHeightAffectsRolloverRisk()
        {
            VocationalContract timber = ContractEconomyManager.CreateStarterContracts().First(c => c.Id == "timber_01");
            VocationalContract heavy = ContractEconomyManager.CreateStarterContracts().First(c => c.Id == "heavyhaul_01");

            float unloadedCog = RolloverAndRecoverySimulation.ResolveActiveCargoCogMeters(timber, ContractLifecycleState.AssignedAwaitingPickup);
            float loadedTimberCog = RolloverAndRecoverySimulation.ResolveActiveCargoCogMeters(timber, ContractLifecycleState.LoadedEnRoute);
            float loadedLowboyCog = RolloverAndRecoverySimulation.ResolveActiveCargoCogMeters(heavy, ContractLifecycleState.LoadedEnRoute);

            Assert(Math.Abs(unloadedCog - RolloverAndRecoverySimulation.UnloadedCenterOfGravityMeters) < 0.01f,
                "Unloaded/assigned contract must use unloaded CoG height.");
            Assert(Math.Abs(loadedTimberCog - 2.35f) < 0.01f && loadedTimberCog > loadedLowboyCog,
                "Loaded timber_01 must resolve its real 2.35m CoG height (higher than heavy lowboy 1.75m).");

            var simTimber = new RolloverAndRecoverySimulation();
            var simLowboy = new RolloverAndRecoverySimulation();
            RolloverAndStuckOutput outTimber = simTimber.Step(new RolloverInput { TrailerRollDegrees = 18f, CargoCenterOfGravityMeters = loadedTimberCog }, 0.05f);
            RolloverAndStuckOutput outLowboy = simLowboy.Step(new RolloverInput { TrailerRollDegrees = 18f, CargoCenterOfGravityMeters = loadedLowboyCog }, 0.05f);

            Assert(outTimber.TipRiskNormalized > outLowboy.TipRiskNormalized,
                "High-CoG timber load must register higher tip risk than low-CoG lowboy at the same roll angle.");
        }

        // Fix PR 4 — Item 4.8: Trailer-only damage must be detected as repairable at the fuel stop
        private static void TestTrailerOnlyDamageIsRepairableAtFuelStop()
        {
            var dmg = new TruckDamageSimulation();
            dmg.RecordImpact(DamageZone.TrailerStructure, impactSpeedMps: 5.0f, hitObjectLabel: "Dock Bollard");

            Assert(dmg.OverallTractorDamage == 0f, "Tractor damage should remain 0 when only trailer is hit.");
            Assert(dmg.HasAnyRepairableDamage && dmg.EstimateRepairCostUsd() > 0,
                "Trailer-only damage must flag HasAnyRepairableDamage and estimate a positive repair cost.");

            dmg.RepairAll();
            Assert(!dmg.HasAnyRepairableDamage && dmg.EstimateRepairCostUsd() == 0,
                "RepairAll must clear trailer-only damage back to 0.");
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine($"[PASS] {name}");
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine($"[FAIL] {name}: {ex.Message}");
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }
    }
}
