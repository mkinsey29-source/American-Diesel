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
            Run("DieselDrivetrain_LowRangeMultipliesTorqueAndJakeBrakesOnCoast", TestDieselDrivetrain);
            Run("DownhillBrakeFade_BuildsHeatAndTrolleySpikeReducesJackknife", TestDownhillAndTrolleyBrake);
            Run("WorldDepots_EnforceRealisticTrailerAndTruckMatching", TestWorldDepotsRealism);
            Run("FuelPurchaseAndContractPayouts_WorkAccurately", TestFuelAndContracts);
            Run("FleetAutomation_EnforcesDepotRealismAndPaysCompanyProfit", TestFleetAutomationAndTiers);

            Console.WriteLine($"\nAmerican Diesel Simulation Tests: {_passed} passed, {_failed} failed.");
            return _failed == 0 ? 0 : 1;
        }

        private static void TestAllSignaturePresetsValid()
        {
            List<TruckBuildConfig> highway = TruckCatalog.GetHighwayPresets();
            List<TruckBuildConfig> vocational = TruckCatalog.GetVocationalPresets();

            Assert(highway.Count >= 12, "Expected at least 12 highway presets (classic, modern heavy, and aero).");
            Assert(vocational.Count >= 5, "Expected at least 5 dedicated vocational presets.");

            Assert(highway.Any(p => p.BodyCategory == TruckBodyCategory.AerodynamicHighway), "Expected aerodynamic highway models.");
            Assert(highway.Any(p => p.ChassisId == TruckChassisId.FreightMasterClassicXL), "Expected FreightMaster Classic XL.");
            Assert(highway.Any(p => p.ChassisId == TruckChassisId.FreightMasterCoronado), "Expected FreightMaster Coronado.");
            Assert(highway.Any(p => p.ChassisId == TruckChassisId.KenwayW900L), "Expected Kenway W900L.");
            Assert(highway.Any(p => p.ChassisId == TruckChassisId.Peterman389), "Expected Peterman 389.");
            Assert(highway.Any(p => p.ChassisId == TruckChassisId.Peterman589), "Expected Peterman 589.");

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
            Assert(errors.Count >= 5, "Expected multiple guardrail violations when putting show-truck parts on a vocational chassis.");

            TruckCustomizationValidator.SanitizeToDutyClass(badVocational);
            List<string> afterSanitize = TruckCustomizationValidator.Validate(badVocational);
            Assert(afterSanitize.Count == 0, $"Sanitized vocational truck should be valid, got: {string.Join("; ", afterSanitize)}");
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

            List<string> errors = TruckCustomizationValidator.Validate(badHighway);
            Assert(errors.Count >= 4, "Expected guardrail violations when adding vocational dump/forestry parts to a highway truck.");
        }

        private static void TestMudTraction()
        {
            SurfacePhysicsResult highwayRig = SurfacePhysicsCalculator.Evaluate(
                TerrainSurfaceType.MudTrack, TireCompound.Highway, 1.0f,
                diffLockEngaged: false, awd6x6Engaged: false, localMudDepth: 0.9f,
                stance: SuspensionStance.HighwayStandard, tireChainsEquipped: false);

            SurfacePhysicsResult vocationalRig = SurfacePhysicsCalculator.Evaluate(
                TerrainSurfaceType.MudTrack, TireCompound.DeepMudLogging, 1.0f,
                diffLockEngaged: true, awd6x6Engaged: true, localMudDepth: 0.9f,
                stance: SuspensionStance.LiftedForestryOffRoad, tireChainsEquipped: true);

            Assert(vocationalRig.ForwardGrip > highwayRig.ForwardGrip * 2.0f, "Vocational mud setup + chains should have >2x grip in deep storm mud.");
            Assert(vocationalRig.RollingDrag < highwayRig.RollingDrag, "Vocational mud setup should have lower bogging drag than highway tires.");
        }

        private static void TestLoweredShowRigBottomOut()
        {
            SurfacePhysicsResult lowered = SurfacePhysicsCalculator.Evaluate(
                TerrainSurfaceType.MudTrack, TireCompound.Highway, 0.8f,
                false, false, 0.85f, SuspensionStance.ShowLowered, false);

            Assert(lowered.IsBottomingOut, "Lowered show-truck in deep mud should trigger IsBottomingOut.");
        }

        private static void TestDieselDrivetrain()
        {
            var sim = new DrivetrainSimulation(new DrivetrainConfig { PeakTorqueNm = 2700f, FuelCapacityLiters = 700f });

            DrivetrainOutput normal = sim.Step(new DrivetrainInput
            {
                Throttle = 1f, Mode = DriveMode.DriveAuto, ForwardSpeedMps = 2.5f
            }, 0.02f);

            DrivetrainOutput lowRange = sim.Step(new DrivetrainInput
            {
                Throttle = 1f, Mode = DriveMode.LowRangeCrawler, ForwardSpeedMps = 2.5f
            }, 0.02f);

            Assert(lowRange.TotalWheelDriveTorqueNm > normal.TotalWheelDriveTorqueNm * 1.5f,
                "Low-Range crawler should substantially multiply drive torque.");

            DrivetrainOutput jake = sim.Step(new DrivetrainInput
            {
                Throttle = 0f, Brake = 0f, Mode = DriveMode.LowRangeCrawler, JakeBrakeEnabled = true, ForwardSpeedMps = 8.0f
            }, 0.02f);

            Assert(jake.JakeBrakeActiveIntensity > 0.1f && jake.TotalServiceBrakeTorqueNm > 1500f,
                "Jake brake should engage automatically when coasting off-throttle in gear.");

            float beforeRefuel = sim.FuelLiters;
            sim.AddFuel(50f);
            Assert(sim.FuelLiters >= beforeRefuel && sim.FuelLiters <= sim.FuelCapacityLiters,
                "AddFuel should refuel cleanly without exceeding tank capacity.");
        }

        private static void TestDownhillAndTrolleyBrake()
        {
            var sim = new DownhillStabilitySimulation();
            DownhillStabilityOutput latest = default;

            // Ride service brakes hard down a 10% mountain grade with 120,000 lb heavy haul load
            for (int i = 0; i < 400; i++)
            {
                latest = sim.Step(new DownhillStabilityInput
                {
                    ServiceBrakeInput = 1.0f,
                    TrailerTrolleyBrake = false,
                    SpeedMps = 18f,
                    GrossCombinationMassKg = 54000f,
                    GradeSlopeSin = -0.10f,
                    KingpinAngleDegrees = 48f,
                    SurfaceForwardGrip = 0.45f,
                    IsTurningHard = true
                }, 0.05f);
            }

            Assert(latest.IsBrakeFadeWarning, "Riding brakes down a steep heavy grade should trigger Brake Fade warning.");
            Assert(latest.BrakeEffectivenessMultiplier < 0.85f, "Overheated brakes should suffer stopping-power fade.");
            Assert(latest.IsJackknifeWarning, "High articulation angle on slick downhill should trigger Jackknife warning.");

            DownhillStabilityOutput withSpike = sim.Step(new DownhillStabilityInput
            {
                ServiceBrakeInput = 0.2f,
                TrailerTrolleyBrake = true,
                SpeedMps = 14f,
                GrossCombinationMassKg = 54000f,
                GradeSlopeSin = -0.10f,
                KingpinAngleDegrees = 35f,
                SurfaceForwardGrip = 0.55f,
                IsTurningHard = false
            }, 0.05f);

            Assert(withSpike.TrailerStabilizingDragN > 5000f, "Trailer Trolley/Spike brake should apply stabilizing rearward drag.");
        }

        private static void TestWorldDepotsRealism()
        {
            List<WorldDepotDefinition> depots = WorldDepotCatalog.CreateCascadeCountyDepots();
            WorldDepotDefinition grocery = depots.First(d => d.Id == "city_grocery_01");
            WorldDepotDefinition equipYard = depots.First(d => d.Id == "heavy_equip_yard");
            WorldDepotDefinition logging = depots.First(d => d.Id == "timber_landing_01");

            Assert(WorldDepotCatalog.IsDeliveryRealistic(grocery, TrailerType.Reefer53, TruckDutyClass.HighwayRoad),
                "Grocery store should accept 53' Reefer highway deliveries.");
            Assert(!WorldDepotCatalog.IsDeliveryRealistic(grocery, TrailerType.MultiAxleHeavyHaulRgn, TruckDutyClass.SevereVocational),
                "Grocery store must NOT receive 85-ton multi-axle heavy haul RGNs.");
            Assert(WorldDepotCatalog.IsDeliveryRealistic(equipYard, TrailerType.MultiAxleHeavyHaulRgn, TruckDutyClass.SevereVocational),
                "Heavy Equipment Yard should accept Multi-Axle Heavy Haul RGNs.");
            Assert(WorldDepotCatalog.IsDeliveryRealistic(logging, TrailerType.LogBunkTrailer, TruckDutyClass.SevereVocational),
                "Timber Ridge Landing should accept Vocational Log Bunk trailers.");

            TrailerSpec heavySpec = TrailerSpec.GetSpec(TrailerType.MultiAxleHeavyHaulRgn);
            Assert(heavySpec.LengthMeters > 22f && heavySpec.HasJeepDolly && heavySpec.HasRearBoosterAxle && heavySpec.RequiresOversizeBanner,
                "Multi-axle heavy haul RGN spec should include extreme length, jeep dolly, booster axle, and oversize banner.");
        }

        private static void TestFuelAndContracts()
        {
            var econ = new ContractEconomyManager(startingCash: 1000, startingRep: 0);
            bool bought = econ.TryPurchaseFuel(requestedLiters: 100f, pricePerGallon: 4.15f, out float pumped, out int cost);
            Assert(bought && pumped > 99f && cost > 100 && econ.PlayerCash == 1000 - cost,
                "Fuel purchase should pump exact requested liters and deduct accurate USD cost.");

            VocationalContract heavyContract = ContractEconomyManager.CreateStarterContracts().First(c => c.IsOversizeHeavyHaul);
            econ.AcceptContract(heavyContract);
            ContractCompletionResult res = econ.CompleteActiveContract(cargoDamagePercent: 0f, weatherWetness: 0.85f);
            Assert(res.StormBonus > 0 && res.CleanDeliveryBonus > 0 && res.TotalPayout > heavyContract.BasePayout,
                "Clean storm delivery should pay both Storm and Clean Delivery bonuses.");
        }

        private static void TestFleetAutomationAndTiers()
        {
            var econ = new ContractEconomyManager(startingCash: 250000, startingRep: 50);
            var fleet = new FleetAutomationManager();

            TruckBuildConfig starter = TruckCatalog.GetVocationalPresets()[0];
            TruckBuildConfig highway389 = TruckCatalog.GetHighwayPresets().First(p => p.ChassisId == TruckChassisId.Peterman389);
            TruckBuildConfig vintageCat = TruckCatalog.GetHighwayPresets().First(p => p.ChassisId == TruckChassisId.KenwayW900VintageCat);
            Assert(vintageCat.ReleaseTier == ReleaseTier.BonusAddOnPack, "Vintage CAT W900 should belong to BonusAddOnPack tier.");

            fleet.AddStarterTruck(starter);
            bool bought = fleet.TryPurchaseAdditionalTruck(highway389, econ, out OwnedFleetTruck secondRig);
            Assert(bought && secondRig != null && fleet.Fleet.Count == 2, "Player should be able to buy a second custom rig for their fleet.");

            List<WorldDepotDefinition> depots = WorldDepotCatalog.CreateCascadeCountyDepots();
            WorldDepotDefinition port = depots.First(d => d.Id == "port_pier4");
            WorldDepotDefinition warehouse = depots.First(d => d.Id == "warehouse_cold_01");
            WorldDepotDefinition logging = depots.First(d => d.Id == "timber_landing_01");

            // Highway Pete 389 should NOT be allowed to run automated timber logging mud routes
            bool badRoute = fleet.TryAssignAutomatedRoute(secondRig, "AI Driver Mike", logging, warehouse, TrailerType.LogBunkTrailer, 4500);
            Assert(!badRoute, "Automated Highway Pete 389 must not be dispatched to a Vocational Timber Logging route.");

            // Highway Pete 389 SHOULD run automated Port -> Cold Storage Reefer routes and earn net company profit!
            bool goodRoute = fleet.TryAssignAutomatedRoute(secondRig, "AI Driver Mike", port, warehouse, TrailerType.Reefer53, 4000);
            Assert(goodRoute && secondRig.Status == FleetTruckStatus.AutomatedOnRoute, "Highway 389 should run automated Port -> Cold Storage Reefer route.");

            int profit = fleet.RecordAutomatedDeliveryCompletion(secondRig, out int net);
            Assert(profit == net && net == 2800 && secondRig.LifetimeDeliveries == 1, "Automated company delivery should record 70% net profit ($2,800).");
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
