using System;
using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    public enum ContractCategory
    {
        CityPortFreight = 0,
        RefrigeratedFreight = 1,
        TimberLogging = 2,
        QuarryAggregate = 3,
        HeavyHaulOversize = 4,
        StormEmergency = 5
    }

    public enum TrailerType
    {
        NoneStraightTruck = 0,
        DryVan53 = 1,
        Reefer53 = 2,
        Flatbed48 = 3,
        LogBunkTrailer = 4,
        EndDumpTrailer = 5,
        TriAxleLowboy = 6,
        MultiAxleHeavyHaulRgn = 7, // Extra-long RGN with Jeep Dolly + Rear Booster Axle + Oversize Banners
        FuelTanker = 8
    }

    [Serializable]
    public sealed class TrailerSpec
    {
        public TrailerType Type;
        public string DisplayName;
        public float LengthMeters;
        public float WidthMeters;
        public float EmptyMassKg;
        public int AxleCount;
        public bool HasReeferUnit;
        public bool HasJeepDolly;
        public bool HasRearBoosterAxle;
        public bool RequiresOversizeBanner;
        public float KingpinToRearAxleMeters;

        public static TrailerSpec GetSpec(TrailerType type)
        {
            switch (type)
            {
                case TrailerType.DryVan53:
                    return new TrailerSpec
                    {
                        Type = type,
                        DisplayName = "53' Dry Van",
                        LengthMeters = 16.15f,
                        WidthMeters = 2.59f,
                        EmptyMassKg = 6800f,
                        AxleCount = 2,
                        KingpinToRearAxleMeters = 12.2f
                    };

                case TrailerType.Reefer53:
                    return new TrailerSpec
                    {
                        Type = type,
                        DisplayName = "53' Refrigerated Reefer",
                        LengthMeters = 16.15f,
                        WidthMeters = 2.59f,
                        EmptyMassKg = 7450f,
                        AxleCount = 2,
                        HasReeferUnit = true,
                        KingpinToRearAxleMeters = 12.2f
                    };

                case TrailerType.Flatbed48:
                    return new TrailerSpec
                    {
                        Type = type,
                        DisplayName = "48' Heavy Flatbed",
                        LengthMeters = 14.63f,
                        WidthMeters = 2.59f,
                        EmptyMassKg = 5400f,
                        AxleCount = 2,
                        KingpinToRearAxleMeters = 11.4f
                    };

                case TrailerType.LogBunkTrailer:
                    return new TrailerSpec
                    {
                        Type = type,
                        DisplayName = "Vocational Log Bunk Trailer",
                        LengthMeters = 13.40f,
                        WidthMeters = 2.59f,
                        EmptyMassKg = 5800f,
                        AxleCount = 2,
                        KingpinToRearAxleMeters = 10.6f
                    };

                case TrailerType.EndDumpTrailer:
                    return new TrailerSpec
                    {
                        Type = type,
                        DisplayName = "Quarry Frameless End-Dump",
                        LengthMeters = 11.80f,
                        WidthMeters = 2.59f,
                        EmptyMassKg = 6900f,
                        AxleCount = 3,
                        KingpinToRearAxleMeters = 9.5f
                    };

                case TrailerType.TriAxleLowboy:
                    return new TrailerSpec
                    {
                        Type = type,
                        DisplayName = "55-Ton Tri-Axle Lowboy RGN",
                        LengthMeters = 16.40f,
                        WidthMeters = 2.90f,
                        EmptyMassKg = 10800f,
                        AxleCount = 3,
                        RequiresOversizeBanner = true,
                        KingpinToRearAxleMeters = 13.2f
                    };

                case TrailerType.MultiAxleHeavyHaulRgn:
                    return new TrailerSpec
                    {
                        Type = type,
                        DisplayName = "85-Ton Multi-Axle Heavy Haul (Jeep + RGN + Booster)",
                        LengthMeters = 23.80f, // Extra-long setup requiring wide swings at town intersections!
                        WidthMeters = 3.35f,
                        EmptyMassKg = 17500f,
                        AxleCount = 6,
                        HasJeepDolly = true,
                        HasRearBoosterAxle = true,
                        RequiresOversizeBanner = true,
                        KingpinToRearAxleMeters = 19.6f
                    };

                case TrailerType.FuelTanker:
                    return new TrailerSpec
                    {
                        Type = type,
                        DisplayName = "42' Stainless Fuel Tanker",
                        LengthMeters = 13.10f,
                        WidthMeters = 2.55f,
                        EmptyMassKg = 6200f,
                        AxleCount = 2,
                        KingpinToRearAxleMeters = 10.1f
                    };

                default:
                    return new TrailerSpec
                    {
                        Type = TrailerType.NoneStraightTruck,
                        DisplayName = "Straight Truck Body",
                        LengthMeters = 0f,
                        WidthMeters = 0f,
                        EmptyMassKg = 0f,
                        AxleCount = 0
                    };
            }
        }
    }

    public static class BuiltDockIds
    {
        public const string HarborMarketAlley = "dock_harbor_market_alley";
        public const string HarborColdStorage = "dock_harbor_cold_storage";
        public const string IronWorksHeavyPad = "dock_ironworks_heavy_pad";
        public const string CascadeSawmill = "dock_cascade_sawmill";
        public const string TimberRidgeLanding = "dock_timber_ridge_landing";
        public const string RedrockQuarryBench = "dock_redrock_quarry_bench";
        public const string RiverValleySilos = "dock_river_valley_silos";

        public static readonly string[] AllIds = new[]
        {
            HarborMarketAlley,
            HarborColdStorage,
            IronWorksHeavyPad,
            CascadeSawmill,
            TimberRidgeLanding,
            RedrockQuarryBench,
            RiverValleySilos
        };
    }

    public enum ContractLifecycleState
    {
        None = 0,
        AssignedAwaitingPickup = 1,
        LoadedEnRoute = 2,
        Delivered = 3
    }

    [Serializable]
    public sealed class VocationalContract
    {
        public string Id;
        public string Title;
        public string PickupDockId;
        public string DeliveryDockId;
        public string PickupZone;
        public string DeliveryZone;
        public ContractCategory Category;
        public TruckDutyClass RecommendedDutyClass;
        public TrailerType TrailerType;
        public float CargoMassKg;
        public float CargoCenterOfGravityHeightMeters;
        public int BasePayout;
        public int ReputationReward;
        public bool IsOversizeHeavyHaul;

        public bool RequiresTrailer => TrailerType != TrailerType.NoneStraightTruck;
    }

    public sealed class ContractCompletionResult
    {
        public int BasePayout { get; set; }
        public int StormBonus { get; set; }
        public int CleanDeliveryBonus { get; set; }
        public int BackingBonus { get; set; }
        public int DamagePenalty { get; set; }
        public int WreckerDebtDeducted { get; set; }
        public int TotalPayout { get; set; }
        public int NetCashCredited { get; set; }
        public int ReputationEarned { get; set; }
    }

    /// <summary>
    /// Tracks active contracts, explicit pickup/delivery lifecycle states, player cash,
    /// wrecker recovery debt, frame-rate-independent diesel fueling, and vocational reputation.
    /// </summary>
    public sealed class ContractEconomyManager
    {
        public const float LitersPerUsGallon = 3.78541f;
        public const float DefaultDieselPricePerGallon = 4.15f;

        private double _fuelFractionalDebtDollars;

        public int PlayerCash { get; private set; }
        public int WreckerDebtUsd { get; private set; }
        public int VocationalReputation { get; private set; }
        public VocationalContract ActiveContract { get; private set; }
        public ContractLifecycleState ActiveContractState { get; private set; } = ContractLifecycleState.None;

        public ContractEconomyManager(int startingCash = 15000, int startingRep = 0)
        {
            PlayerCash = startingCash;
            VocationalReputation = startingRep;
        }

        public static List<VocationalContract> CreateStarterContracts()
        {
            return new List<VocationalContract>
            {
                new VocationalContract
                {
                    Id = "timber_01",
                    Title = "Douglas Fir Timber Haul",
                    PickupDockId = BuiltDockIds.TimberRidgeLanding,
                    DeliveryDockId = BuiltDockIds.CascadeSawmill,
                    PickupZone = "Timber Ridge Upper Clear-Cut Landing",
                    DeliveryZone = "Cascade Timber Sawmill Lumber Dock",
                    Category = ContractCategory.TimberLogging,
                    RecommendedDutyClass = TruckDutyClass.SevereVocational,
                    TrailerType = TrailerType.LogBunkTrailer,
                    CargoMassKg = 24500f,
                    CargoCenterOfGravityHeightMeters = 2.35f,
                    BasePayout = 4800,
                    ReputationReward = 35
                },
                new VocationalContract
                {
                    Id = "reefer_01",
                    Title = "Harbor Cold-Chain Reefer Freight",
                    PickupDockId = BuiltDockIds.IronWorksHeavyPad,
                    DeliveryDockId = BuiltDockIds.HarborColdStorage,
                    PickupZone = "IronWorks Staging Yard",
                    DeliveryZone = "Harbor Cold-Storage Dock Bay 2",
                    Category = ContractCategory.RefrigeratedFreight,
                    RecommendedDutyClass = TruckDutyClass.HighwayRoad,
                    TrailerType = TrailerType.Reefer53,
                    CargoMassKg = 19800f,
                    CargoCenterOfGravityHeightMeters = 2.00f,
                    BasePayout = 3600,
                    ReputationReward = 22
                },
                new VocationalContract
                {
                    Id = "dryvan_01",
                    Title = "Downtown Retail Dry Van",
                    PickupDockId = BuiltDockIds.HarborColdStorage,
                    DeliveryDockId = BuiltDockIds.HarborMarketAlley,
                    PickupZone = "Harbor Cold-Storage Dock Bay 2",
                    DeliveryZone = "Harbor Market Tight Alley Dock",
                    Category = ContractCategory.CityPortFreight,
                    RecommendedDutyClass = TruckDutyClass.HighwayRoad,
                    TrailerType = TrailerType.DryVan53,
                    CargoMassKg = 18500f,
                    CargoCenterOfGravityHeightMeters = 1.95f,
                    BasePayout = 3100,
                    ReputationReward = 20
                },
                new VocationalContract
                {
                    Id = "quarry_01",
                    Title = "Crushed Basalt Dump Run",
                    PickupDockId = BuiltDockIds.RedrockQuarryBench,
                    DeliveryDockId = BuiltDockIds.IronWorksHeavyPad,
                    PickupZone = "Redrock Quarry Upper Crusher Bench",
                    DeliveryZone = "IronWorks Heavy Equipment Yard",
                    Category = ContractCategory.QuarryAggregate,
                    RecommendedDutyClass = TruckDutyClass.SevereVocational,
                    TrailerType = TrailerType.EndDumpTrailer,
                    CargoMassKg = 27500f,
                    CargoCenterOfGravityHeightMeters = 1.85f,
                    BasePayout = 5400,
                    ReputationReward = 40
                },
                new VocationalContract
                {
                    Id = "heavyhaul_01",
                    Title = "Oversize Mining Excavator (Multi-Axle Heavy Haul)",
                    PickupDockId = BuiltDockIds.IronWorksHeavyPad,
                    DeliveryDockId = BuiltDockIds.RedrockQuarryBench,
                    PickupZone = "IronWorks Oversize RGN Staging Pad",
                    DeliveryZone = "Redrock Quarry Upper Crusher Bench",
                    Category = ContractCategory.HeavyHaulOversize,
                    RecommendedDutyClass = TruckDutyClass.SevereVocational,
                    TrailerType = TrailerType.MultiAxleHeavyHaulRgn,
                    CargoMassKg = 54000f,
                    CargoCenterOfGravityHeightMeters = 1.75f,
                    BasePayout = 11800,
                    ReputationReward = 95,
                    IsOversizeHeavyHaul = true
                },
                new VocationalContract
                {
                    Id = "storm_01",
                    Title = "Emergency Diesel Generator Fuel",
                    PickupDockId = BuiltDockIds.IronWorksHeavyPad,
                    DeliveryDockId = BuiltDockIds.TimberRidgeLanding,
                    PickupZone = "IronWorks Staging Yard",
                    DeliveryZone = "Timber Ridge Upper Clear-Cut Landing",
                    Category = ContractCategory.StormEmergency,
                    RecommendedDutyClass = TruckDutyClass.SevereVocational,
                    TrailerType = TrailerType.FuelTanker,
                    CargoMassKg = 22000f,
                    CargoCenterOfGravityHeightMeters = 2.15f,
                    BasePayout = 6500,
                    ReputationReward = 55
                },
                new VocationalContract
                {
                    Id = "farm_01",
                    Title = "River Valley Flood-Ford Grain Haul",
                    PickupDockId = BuiltDockIds.RiverValleySilos,
                    DeliveryDockId = BuiltDockIds.HarborColdStorage,
                    PickupZone = "River Valley Grain Silos Loading Bay",
                    DeliveryZone = "Harbor Cold-Storage Dock Bay 2",
                    Category = ContractCategory.TimberLogging,
                    RecommendedDutyClass = TruckDutyClass.SevereVocational,
                    TrailerType = TrailerType.EndDumpTrailer,
                    CargoMassKg = 23500f,
                    CargoCenterOfGravityHeightMeters = 2.20f,
                    BasePayout = 5900,
                    ReputationReward = 45
                },
                new VocationalContract
                {
                    Id = "sawmill_flatbed_01",
                    Title = "Cascade Sawmill Kiln-Dried Lumber",
                    PickupDockId = BuiltDockIds.CascadeSawmill,
                    DeliveryDockId = BuiltDockIds.HarborMarketAlley,
                    PickupZone = "Cascade Timber Sawmill Lumber Dock",
                    DeliveryZone = "Harbor Market Tight Alley Dock",
                    Category = ContractCategory.CityPortFreight,
                    RecommendedDutyClass = TruckDutyClass.HighwayRoad,
                    TrailerType = TrailerType.Flatbed48,
                    CargoMassKg = 21200f,
                    CargoCenterOfGravityHeightMeters = 2.05f,
                    BasePayout = 4200,
                    ReputationReward = 30
                }
            };
        }

        public void AcceptContract(VocationalContract contract)
        {
            ActiveContract = contract ?? throw new ArgumentNullException(nameof(contract));
            ActiveContractState = ContractLifecycleState.AssignedAwaitingPickup;
        }

        public bool TryConfirmPickup(
            string currentDockId,
            bool isTrailerAttached,
            bool isStraightTruckUpfit,
            out string failureReason)
        {
            failureReason = string.Empty;
            if (ActiveContract == null)
            {
                failureReason = "No active contract assigned.";
                return false;
            }
            if (ActiveContractState != ContractLifecycleState.AssignedAwaitingPickup)
            {
                failureReason = "Active contract is not awaiting pickup.";
                return false;
            }
            if (!string.Equals(currentDockId, ActiveContract.PickupDockId, StringComparison.Ordinal))
            {
                failureReason = $"Wrong pickup dock (expected {ActiveContract.PickupDockId}).";
                return false;
            }
            if (ActiveContract.RequiresTrailer && !isStraightTruckUpfit && !isTrailerAttached)
            {
                failureReason = "Trailer must be coupled before loading this contract.";
                return false;
            }

            ActiveContractState = ContractLifecycleState.LoadedEnRoute;
            return true;
        }

        public bool TryCompleteActiveContract(
            string currentDockId,
            bool isTrailerAttached,
            bool isStraightTruckUpfit,
            float cargoDamagePercent,
            float weatherWetness,
            out ContractCompletionResult result,
            out string failureReason,
            float backingDifficultyBonusRate = 0f)
        {
            result = null;
            failureReason = string.Empty;

            if (ActiveContract == null)
            {
                failureReason = "No active contract to complete.";
                return false;
            }
            if (ActiveContractState != ContractLifecycleState.LoadedEnRoute)
            {
                failureReason = "Cargo has not been picked up yet.";
                return false;
            }
            if (!string.Equals(currentDockId, ActiveContract.DeliveryDockId, StringComparison.Ordinal))
            {
                failureReason = $"Wrong delivery dock (expected {ActiveContract.DeliveryDockId}).";
                return false;
            }
            if (ActiveContract.RequiresTrailer && !isStraightTruckUpfit && !isTrailerAttached)
            {
                failureReason = "Trailer must be attached at delivery for this contract.";
                return false;
            }

            float clampedDamage = cargoDamagePercent < 0f ? 0f : (cargoDamagePercent > 1f ? 1f : cargoDamagePercent);
            float clampedWetness = weatherWetness < 0f ? 0f : (weatherWetness > 1f ? 1f : weatherWetness);
            float clampedBackingRate = backingDifficultyBonusRate < 0f ? 0f : backingDifficultyBonusRate;

            int basePay = ActiveContract.BasePayout;
            int stormBonus = clampedWetness >= 0.55f ? (int)Math.Round(basePay * 0.25f) : 0;
            int cleanBonus = clampedDamage <= 0.02f ? (int)Math.Round(basePay * 0.15f) : 0;
            int backingBonus = clampedBackingRate > 0f ? (int)Math.Round(basePay * clampedBackingRate) : 0;
            int penalty = (int)Math.Round(basePay * clampedDamage * 0.65f);

            int total = Math.Max(250, basePay + stormBonus + cleanBonus + backingBonus - penalty);
            int debtRepaid = Math.Min(WreckerDebtUsd, total);
            WreckerDebtUsd -= debtRepaid;
            int netCredited = total - debtRepaid;

            int rep = ActiveContract.ReputationReward + (stormBonus > 0 ? 15 : 0);

            PlayerCash += netCredited;
            VocationalReputation += rep;

            result = new ContractCompletionResult
            {
                BasePayout = basePay,
                StormBonus = stormBonus,
                CleanDeliveryBonus = cleanBonus,
                BackingBonus = backingBonus,
                DamagePenalty = penalty,
                WreckerDebtDeducted = debtRepaid,
                TotalPayout = total,
                NetCashCredited = netCredited,
                ReputationEarned = rep
            };

            ActiveContract = null;
            ActiveContractState = ContractLifecycleState.Delivered;
            return true;
        }

        public ContractCompletionResult CompleteActiveContract(
            float cargoDamagePercent,
            float weatherWetness,
            float backingDifficultyBonusRate = 0f)
        {
            if (ActiveContract == null) throw new InvalidOperationException("No active contract to complete.");
            if (!TryCompleteActiveContract(
                ActiveContract.DeliveryDockId,
                isTrailerAttached: true,
                isStraightTruckUpfit: false,
                cargoDamagePercent,
                weatherWetness,
                out ContractCompletionResult result,
                out string reason,
                backingDifficultyBonusRate))
            {
                throw new InvalidOperationException(reason);
            }
            return result;
        }

        /// <summary>
        /// Charges a Heavy Wrecker recovery fee. Takes what is available from PlayerCash and
        /// records any unpaid remainder as WreckerDebtUsd (repaid automatically from future payouts)
        /// so recovery is never free below $850 and never soft-locks the player.
        /// </summary>
        public void ChargeWreckerRecovery(int feeUsd, out int paidFromCash, out int addedToDebt)
        {
            int clampedFee = Math.Max(0, feeUsd);
            paidFromCash = Math.Min(PlayerCash, clampedFee);
            PlayerCash -= paidFromCash;
            addedToDebt = clampedFee - paidFromCash;
            WreckerDebtUsd += addedToDebt;
        }

        /// <summary>
        /// Purchases diesel fuel at a truck stop while carrying fractional dollar remainders
        /// forward across frames so pumping 400 L at 60 FPS costs the exact same as a single purchase.
        /// </summary>
        public bool TryPurchaseFuel(
            float requestedLiters,
            float pricePerGallon,
            out float purchasedLiters,
            out int dollarCost)
        {
            purchasedLiters = 0f;
            dollarCost = 0;
            if (requestedLiters <= 0.0001f || pricePerGallon <= 0f) return false;

            double exactCost = (requestedLiters / (double)LitersPerUsGallon) * pricePerGallon;
            double totalPending = _fuelFractionalDebtDollars + exactCost;

            if (totalPending <= PlayerCash + 1e-6)
            {
                int wholeDollars = (int)Math.Floor(totalPending + 1e-9);
                if (wholeDollars > PlayerCash) wholeDollars = PlayerCash;

                _fuelFractionalDebtDollars = Math.Max(0.0, totalPending - wholeDollars);
                PlayerCash -= wholeDollars;
                dollarCost = wholeDollars;
                purchasedLiters = requestedLiters;
                return true;
            }

            double maxAffordableDollars = PlayerCash - _fuelFractionalDebtDollars;
            if (maxAffordableDollars <= 1e-6) return false;

            double affordableGallons = maxAffordableDollars / pricePerGallon;
            purchasedLiters = (float)(affordableGallons * LitersPerUsGallon);
            dollarCost = PlayerCash;
            PlayerCash = 0;
            _fuelFractionalDebtDollars = 0.0;
            return purchasedLiters > 0.0001f;
        }

        public bool TrySpendCash(int amount)
        {
            if (amount < 0 || amount > PlayerCash) return false;
            PlayerCash -= amount;
            return true;
        }
    }
}
