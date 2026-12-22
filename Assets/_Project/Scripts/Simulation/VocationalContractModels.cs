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

    [Serializable]
    public sealed class VocationalContract
    {
        public string Id;
        public string Title;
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
    }

    public sealed class ContractCompletionResult
    {
        public int BasePayout { get; set; }
        public int StormBonus { get; set; }
        public int CleanDeliveryBonus { get; set; }
        public int DamagePenalty { get; set; }
        public int TotalPayout { get; set; }
        public int ReputationEarned { get; set; }
    }

    /// <summary>
    /// Tracks active contracts, player cash, diesel fueling transactions, and vocational reputation.
    /// </summary>
    public sealed class ContractEconomyManager
    {
        public const float LitersPerUsGallon = 3.78541f;
        public const float DefaultDieselPricePerGallon = 4.15f;

        public int PlayerCash { get; private set; }
        public int VocationalReputation { get; private set; }
        public VocationalContract ActiveContract { get; private set; }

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
                    PickupZone = "Timber Ridge Landing",
                    DeliveryZone = "Cascade Sawmill",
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
                    PickupZone = "Container Port Pier 4",
                    DeliveryZone = "Harbor City Cold Storage",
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
                    PickupZone = "Rail Intermodal Yard",
                    DeliveryZone = "Harbor City Distribution",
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
                    PickupZone = "Redrock Quarry Pit",
                    DeliveryZone = "Downtown Concrete Batch",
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
                    PickupZone = "Harbor Heavy Port Terminal",
                    DeliveryZone = "Redrock Quarry Upper Bench",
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
                    PickupZone = "Harbor Fuel Refinery",
                    DeliveryZone = "Mountain Relay Outpost",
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
                    PickupZone = "River Valley Grain Silos",
                    DeliveryZone = "Harbor City Distribution",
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
                    PickupZone = "Cascade Timber Sawmill",
                    DeliveryZone = "Cascade Hardware & Builders Store",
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
        }

        public ContractCompletionResult CompleteActiveContract(float cargoDamagePercent, float weatherWetness)
        {
            if (ActiveContract == null) throw new InvalidOperationException("No active contract to complete.");

            float clampedDamage = cargoDamagePercent < 0f ? 0f : (cargoDamagePercent > 1f ? 1f : cargoDamagePercent);
            float clampedWetness = weatherWetness < 0f ? 0f : (weatherWetness > 1f ? 1f : weatherWetness);

            int basePay = ActiveContract.BasePayout;
            int stormBonus = clampedWetness >= 0.55f ? (int)Math.Round(basePay * 0.25f) : 0;
            int cleanBonus = clampedDamage <= 0.02f ? (int)Math.Round(basePay * 0.15f) : 0;
            int penalty = (int)Math.Round(basePay * clampedDamage * 0.65f);

            int total = Math.Max(250, basePay + stormBonus + cleanBonus - penalty);
            int rep = ActiveContract.ReputationReward + (stormBonus > 0 ? 15 : 0);

            PlayerCash += total;
            VocationalReputation += rep;

            var result = new ContractCompletionResult
            {
                BasePayout = basePay,
                StormBonus = stormBonus,
                CleanDeliveryBonus = cleanBonus,
                DamagePenalty = penalty,
                TotalPayout = total,
                ReputationEarned = rep
            };

            ActiveContract = null;
            return result;
        }

        /// <summary>
        /// Purchases diesel fuel at a truck stop, returning actual liters pumped and dollar cost.
        /// </summary>
        public bool TryPurchaseFuel(
            float requestedLiters,
            float pricePerGallon,
            out float purchasedLiters,
            out int dollarCost)
        {
            purchasedLiters = 0f;
            dollarCost = 0;
            if (requestedLiters <= 0.01f || pricePerGallon <= 0f) return false;

            float gallonsNeeded = requestedLiters / LitersPerUsGallon;
            int fullCost = (int)Math.Ceiling(gallonsNeeded * pricePerGallon);

            if (fullCost <= PlayerCash)
            {
                purchasedLiters = requestedLiters;
                dollarCost = fullCost;
                PlayerCash -= dollarCost;
                return true;
            }

            if (PlayerCash <= 0) return false;

            float affordableGallons = PlayerCash / pricePerGallon;
            purchasedLiters = affordableGallons * LitersPerUsGallon;
            dollarCost = PlayerCash;
            PlayerCash = 0;
            return purchasedLiters > 0.01f;
        }

        public bool TrySpendCash(int amount)
        {
            if (amount < 0 || amount > PlayerCash) return false;
            PlayerCash -= amount;
            return true;
        }
    }
}
