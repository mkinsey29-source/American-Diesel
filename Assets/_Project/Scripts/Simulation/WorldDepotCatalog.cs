using System;
using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    public enum DeliverySiteType
    {
        RetailStoreDock = 0,         // Grocery / retail stores: smaller local deliveries, 48'-53' dry van & reefer only
        DistributionWarehouse = 1,   // Big-box warehouses & cold storage: 53' dry vans & reefers
        ContainerPortTerminal = 2,   // Port piers & rail yards: containers, reefers, flatbeds, heavy-haul imports
        FlatbedSupplyYard = 3,       // Steel yard / lumber yard / building supply: 48' flatbeds & tri-axle lowboys
        HeavyEquipmentYard = 4,      // Heavy machinery dealer & staging: lowboys & multi-axle heavy haul RGNs
        TimberLoggingLanding = 5,    // Mountain mud clear-cuts: vocational log trailers, self-loaders, forestry lowboys
        SawmillFacility = 6,         // Receives raw logs (vocational), ships finished lumber (flatbeds)
        QuarryAndBatchPlant = 7,     // Open-pit quarry & concrete plants: dump trucks, end-dumps, mining heavy haul
        FuelRefineryAndDepot = 8     // Fuel racks & truck stops: fuel tankers & diesel refueling
    }

    [Serializable]
    public sealed class WorldDepotDefinition
    {
        public string Id;
        public string DisplayName;
        public string DistrictName;
        public DeliverySiteType SiteType;
        public bool TightUrbanAccess;
        public bool HasDieselFuelingIsland;
        public List<TrailerType> AllowedTrailers = new List<TrailerType>();
        public List<TruckDutyClass> AllowedDutyClasses = new List<TruckDutyClass>();

        public bool SupportsTrailer(TrailerType trailer) => AllowedTrailers.Contains(trailer);
        public bool SupportsDutyClass(TruckDutyClass dutyClass) => AllowedDutyClasses.Contains(dutyClass);
    }

    /// <summary>
    /// Realistic pickup & delivery depot directory across Cascade County (Harbor City + Rural Zones).
    /// Ensures retail stores receive realistic dry-van/reefer store deliveries while flatbeds,
    /// heavy machinery, logging, and quarry runs route to authentic industrial and rural facilities.
    /// </summary>
    public static class WorldDepotCatalog
    {
        public static List<WorldDepotDefinition> CreateCascadeCountyDepots()
        {
            return new List<WorldDepotDefinition>
            {
                new WorldDepotDefinition
                {
                    Id = "city_grocery_01",
                    DisplayName = "Harbor Market & Grocery",
                    DistrictName = "Harbor City Downtown",
                    SiteType = DeliverySiteType.RetailStoreDock,
                    TightUrbanAccess = true,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.HighwayRoad },
                    AllowedTrailers = new List<TrailerType> { TrailerType.DryVan53, TrailerType.Reefer53 }
                },
                new WorldDepotDefinition
                {
                    Id = "city_hardware_01",
                    DisplayName = "Cascade Hardware & Builders Store",
                    DistrictName = "Harbor City Midtown",
                    SiteType = DeliverySiteType.RetailStoreDock,
                    TightUrbanAccess = true,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.HighwayRoad },
                    AllowedTrailers = new List<TrailerType> { TrailerType.DryVan53, TrailerType.Flatbed48 }
                },
                new WorldDepotDefinition
                {
                    Id = "warehouse_cold_01",
                    DisplayName = "Harbor Cold-Storage Distribution",
                    DistrictName = "Harbor City Industrial",
                    SiteType = DeliverySiteType.DistributionWarehouse,
                    TightUrbanAccess = false,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.HighwayRoad },
                    AllowedTrailers = new List<TrailerType> { TrailerType.Reefer53, TrailerType.DryVan53 }
                },
                new WorldDepotDefinition
                {
                    Id = "port_pier4",
                    DisplayName = "Container Port Pier 4 & Heavy Ro-Ro",
                    DistrictName = "South Coast Port",
                    SiteType = DeliverySiteType.ContainerPortTerminal,
                    TightUrbanAccess = false,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.HighwayRoad, TruckDutyClass.SevereVocational },
                    AllowedTrailers = new List<TrailerType>
                    {
                        TrailerType.DryVan53,
                        TrailerType.Reefer53,
                        TrailerType.Flatbed48,
                        TrailerType.TriAxleLowboy,
                        TrailerType.MultiAxleHeavyHaulRgn
                    }
                },
                new WorldDepotDefinition
                {
                    Id = "steel_lumber_yard",
                    DisplayName = "Pacific Steel & Structural Yard",
                    DistrictName = "Industrial Belt",
                    SiteType = DeliverySiteType.FlatbedSupplyYard,
                    TightUrbanAccess = false,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.HighwayRoad, TruckDutyClass.SevereVocational },
                    AllowedTrailers = new List<TrailerType> { TrailerType.Flatbed48, TrailerType.TriAxleLowboy }
                },
                new WorldDepotDefinition
                {
                    Id = "heavy_equip_yard",
                    DisplayName = "IronWorks Heavy Equipment Yard",
                    DistrictName = "Industrial Belt",
                    SiteType = DeliverySiteType.HeavyEquipmentYard,
                    TightUrbanAccess = false,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.SevereVocational },
                    AllowedTrailers = new List<TrailerType> { TrailerType.TriAxleLowboy, TrailerType.MultiAxleHeavyHaulRgn }
                },
                new WorldDepotDefinition
                {
                    Id = "cascade_sawmill",
                    DisplayName = "Cascade Timber Sawmill",
                    DistrictName = "Industrial / Forest Border",
                    SiteType = DeliverySiteType.SawmillFacility,
                    TightUrbanAccess = false,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.SevereVocational, TruckDutyClass.HighwayRoad },
                    AllowedTrailers = new List<TrailerType>
                    {
                        TrailerType.LogBunkTrailer,
                        TrailerType.NoneStraightTruck,
                        TrailerType.Flatbed48
                    }
                },
                new WorldDepotDefinition
                {
                    Id = "timber_landing_01",
                    DisplayName = "Timber Ridge Clear-Cut Landing",
                    DistrictName = "Timber Ridge (NW Rural)",
                    SiteType = DeliverySiteType.TimberLoggingLanding,
                    TightUrbanAccess = true,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.SevereVocational },
                    AllowedTrailers = new List<TrailerType>
                    {
                        TrailerType.LogBunkTrailer,
                        TrailerType.NoneStraightTruck,
                        TrailerType.TriAxleLowboy,
                        TrailerType.FuelTanker
                    }
                },
                new WorldDepotDefinition
                {
                    Id = "redrock_quarry",
                    DisplayName = "Redrock Open-Pit Quarry",
                    DistrictName = "Redrock Pass (NE Rural)",
                    SiteType = DeliverySiteType.QuarryAndBatchPlant,
                    TightUrbanAccess = false,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.SevereVocational },
                    AllowedTrailers = new List<TrailerType>
                    {
                        TrailerType.EndDumpTrailer,
                        TrailerType.NoneStraightTruck,
                        TrailerType.TriAxleLowboy,
                        TrailerType.MultiAxleHeavyHaulRgn
                    }
                },
                new WorldDepotDefinition
                {
                    Id = "harbor_truck_stop",
                    DisplayName = "Harbor City Diesel Stop & Fuel Rack",
                    DistrictName = "Harbor City Beltway",
                    SiteType = DeliverySiteType.FuelRefineryAndDepot,
                    TightUrbanAccess = false,
                    HasDieselFuelingIsland = true,
                    AllowedDutyClasses = new List<TruckDutyClass> { TruckDutyClass.HighwayRoad, TruckDutyClass.SevereVocational },
                    AllowedTrailers = new List<TrailerType> { TrailerType.FuelTanker, TrailerType.DryVan53 }
                }
            };
        }

        public static bool IsDeliveryRealistic(WorldDepotDefinition depot, TrailerType trailer, TruckDutyClass dutyClass)
        {
            if (depot == null) return false;
            return depot.SupportsTrailer(trailer) && depot.SupportsDutyClass(dutyClass);
        }
    }
}
