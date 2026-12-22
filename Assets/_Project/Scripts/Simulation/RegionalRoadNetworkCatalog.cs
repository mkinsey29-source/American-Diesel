using System;

namespace AmericanDiesel.Simulation
{
    /// <summary>
    /// Full Steam PC 24 km x 20 km Pacific Northwest commercial truck road network graph.
    /// Aligns exact coordinates with the live playable Harbor City HQ / Boulevard / 4 Rural Backcountry Zones
    /// AND extends across the full 12-sector Harbor City Metro, I-5 Freight Corridor, Rural Towns,
    /// and 9-sector Cascade Falls Metro — complete with realistic Low-Clearance Railroad Bridges,
    /// Weight-Restricted Bridges, No-Oversize Downtown Streets, and Heavy-Haul Beltway Bypasses!
    /// </summary>
    public static class RegionalRoadNetworkCatalog
    {
        public static TruckGpsRoadGraph BuildPacificNorthwestSteamRoadGraph()
        {
            var g = new TruckGpsRoadGraph();

            // =========================================================================
            // 1. LIVE PLAYABLE HARBOR CITY CORE & COMPANY HQ (Exact Unity World Coords)
            // =========================================================================
            g.AddNode(new RoadGraphNode { Id = "hq_yard", DisplayName = "Company HQ Yard & Rig Shop", X = -50f, Z = -8f, IsDepotOrLandmark = true });
            g.AddNode(new RoadGraphNode { Id = "blvd_south", DisplayName = "Harbor Blvd & HQ Gate", X = 0f, Z = 0f });
            g.AddNode(new RoadGraphNode { Id = "dock_grocery", DisplayName = "Harbor Market Tight Alley Dock", X = -38f, Z = 42f, IsDepotOrLandmark = true, LinkedDepotId = "city_grocery_01" });
            g.AddNode(new RoadGraphNode { Id = "dock_coldstorage", DisplayName = "Harbor Cold-Storage Warehouse", X = 51f, Z = 40f, IsDepotOrLandmark = true, LinkedDepotId = "warehouse_cold_01" });
            g.AddNode(new RoadGraphNode { Id = "int_market", DisplayName = "Harbor Blvd & Market Ave", X = 0f, Z = 72f, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "fuel_harbor", DisplayName = "Harbor City PNW Diesel Stop", X = 24f, Z = 112f, IsDepotOrLandmark = true, IsFuelStop = true, LinkedDepotId = "harbor_truck_stop" });
            g.AddNode(new RoadGraphNode { Id = "dock_ironworks", DisplayName = "IronWorks Heavy Equipment Yard", X = -44f, Z = 112f, IsDepotOrLandmark = true, LinkedDepotId = "heavy_equip_yard" });
            g.AddNode(new RoadGraphNode { Id = "int_industrial", DisplayName = "Harbor Blvd & Industrial Ave", X = 0f, Z = 152f, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "blvd_north_rural", DisplayName = "Harbor Blvd North Rural Split", X = 0f, Z = 218f });

            // =========================================================================
            // 2. LIVE PLAYABLE 4 RURAL BACKCOUNTRY ZONES (Exact Unity World Coords)
            // =========================================================================
            g.AddNode(new RoadGraphNode { Id = "dock_sawmill", DisplayName = "Cascade Timber Sawmill", X = 98f, Z = 218f, IsDepotOrLandmark = true, LinkedDepotId = "cascade_sawmill" });
            g.AddNode(new RoadGraphNode { Id = "timber_grade_top", DisplayName = "Timber Ridge Lower Junction", X = 0f, Z = 292f });
            g.AddNode(new RoadGraphNode { Id = "timber_bridge", DisplayName = "Timber Ridge Narrow Plank Bridge", X = 0f, Z = 404f });
            g.AddNode(new RoadGraphNode { Id = "dock_timber", DisplayName = "Timber Ridge Upper Clear-Cut Landing", X = 0f, Z = 524f, IsDepotOrLandmark = true, LinkedDepotId = "timber_landing_01" });
            g.AddNode(new RoadGraphNode { Id = "quarry_switchback", DisplayName = "Redrock Hairpin Switchback", X = 138f, Z = 314f });
            g.AddNode(new RoadGraphNode { Id = "dock_quarry", DisplayName = "Redrock Quarry Crusher Bench", X = 132f, Z = 438f, IsDepotOrLandmark = true, LinkedDepotId = "redrock_quarry" });
            g.AddNode(new RoadGraphNode { Id = "river_ford", DisplayName = "River Valley Flooded Creek Ford", X = -172f, Z = 152f });
            g.AddNode(new RoadGraphNode { Id = "dock_farm", DisplayName = "River Valley Grain Silos", X = -224f, Z = 152f, IsDepotOrLandmark = true });

            // =========================================================================
            // 3. GREATER HARBOR CITY METRO (STEAM PC FULL 12-SECTOR 4 km x 3 km CITY!)
            // =========================================================================
            g.AddNode(new RoadGraphNode { Id = "hc_port_pier4", DisplayName = "Harbor Container Port Pier 4 & Ro-Ro", X = -1150f, Z = -880f, IsDepotOrLandmark = true, LinkedDepotId = "port_pier4" });
            g.AddNode(new RoadGraphNode { Id = "hc_shipyard_refinery", DisplayName = "South Shipyard & Fuel Refinery", X = -180f, Z = -920f, IsDepotOrLandmark = true, IsFuelStop = true });
            g.AddNode(new RoadGraphNode { Id = "hc_rail_steel", DisplayName = "West Rail Intermodal & Steel Yard", X = -1050f, Z = 80f, IsDepotOrLandmark = true, LinkedDepotId = "steel_lumber_yard" });
            g.AddNode(new RoadGraphNode { Id = "hc_downtown_west", DisplayName = "Downtown Financial Plaza", X = 720f, Z = -520f, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "hc_old_underpass", DisplayName = "Old Waterfront Rail Underpass (12'8\" LOW)", X = 1480f, Z = -520f, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "hc_midtown_hardware", DisplayName = "Midtown Hardware & Builders Strip", X = 1520f, Z = 150f, IsDepotOrLandmark = true, LinkedDepotId = "city_hardware_01" });
            g.AddNode(new RoadGraphNode { Id = "hc_beltway_se", DisplayName = "Harbor Beltway South-East Interchange", X = 1850f, Z = -880f, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "hc_beltway_ne", DisplayName = "Harbor Beltway East Logistics Park", X = 1850f, Z = 920f, IsDepotOrLandmark = true, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "hc_i5_interchange", DisplayName = "I-5 North Freight Interchange & Truck Plaza", X = 860f, Z = 1120f, IsDepotOrLandmark = true, IsFuelStop = true, IsSignalizedIntersection = true });

            // =========================================================================
            // 4. INTERSTATE 5 CORRIDOR & RURAL TOWNS (OKC-to-Tulsa Regional Scale!)
            // =========================================================================
            g.AddNode(new RoadGraphNode { Id = "town_pinecrest", DisplayName = "Pinecrest Crossroads (Rural Town)", X = 4200f, Z = 3100f, IsDepotOrLandmark = true, IsFuelStop = true, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "i5_weigh_scales", DisplayName = "I-5 DOT Weigh Scales & Rest Plaza", X = 6800f, Z = 4400f, IsDepotOrLandmark = true, IsFuelStop = true });
            g.AddNode(new RoadGraphNode { Id = "town_cedar_creek", DisplayName = "Cedar Creek Rural Feed Mill", X = 9400f, Z = 3600f, IsDepotOrLandmark = true, IsFuelStop = true, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "i5_gorge_bypass", DisplayName = "I-5 Gorge Viaduct Heavy-Haul Bypass", X = 9600f, Z = 5900f });
            g.AddNode(new RoadGraphNode { Id = "town_twin_pines", DisplayName = "Twin Pines Heavy-Haul Travel Center", X = 12200f, Z = 7600f, IsDepotOrLandmark = true, IsFuelStop = true, IsSignalizedIntersection = true });

            // =========================================================================
            // 5. ANCHOR CITY B: CASCADE FALLS METRO (STEAM PC FULL 9-SECTOR 3 km x 3 km CITY!)
            // =========================================================================
            g.AddNode(new RoadGraphNode { Id = "cf_west_steel", DisplayName = "Cascade Falls Steel Mill & Intermodal", X = 14200f, Z = 9200f, IsDepotOrLandmark = true, IsFuelStop = true, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "cf_south_beltway", DisplayName = "Cascade Falls South Freight Beltway", X = 15400f, Z = 9100f, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "cf_heavy_machinery", DisplayName = "Cascade Falls Heavy Machinery & RGN Hub", X = 14300f, Z = 10400f, IsDepotOrLandmark = true, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "cf_downtown", DisplayName = "Cascade Falls Downtown Retail & Alleys", X = 15400f, Z = 10400f, IsDepotOrLandmark = true, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "cf_reefer_hub", DisplayName = "Cascade Falls Regional Cold-Storage Hub", X = 16600f, Z = 10400f, IsDepotOrLandmark = true, IsSignalizedIntersection = true });
            g.AddNode(new RoadGraphNode { Id = "cf_power_plant", DisplayName = "Cascade Falls North Power Plant (Heavy Transformer)", X = 14400f, Z = 11500f, IsDepotOrLandmark = true });
            g.AddNode(new RoadGraphNode { Id = "cf_north_ring", DisplayName = "Cascade Falls North Ring Road & Truck Plaza", X = 15600f, Z = 11500f, IsDepotOrLandmark = true, IsFuelStop = true, IsSignalizedIntersection = true });

            // =========================================================================
            // EDGES: HARBOR CITY CORE & RURAL BACKCOUNTRY
            // =========================================================================
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hq_yard", ToNodeId = "blvd_south", RoadName = "HQ Industrial Driveway", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 25f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "blvd_south", ToNodeId = "int_market", RoadName = "Harbor City Blvd", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 35f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "int_market", ToNodeId = "dock_grocery", RoadName = "Market Alley West", RoadClass = RoadSegmentClass.TightCityStreet, SpeedLimitMph = 20f, AllowsOversizeHeavyHaul = false, WeightLimitTons = 45f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "int_market", ToNodeId = "dock_coldstorage", RoadName = "Cold-Storage Access Way", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 25f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "int_market", ToNodeId = "int_industrial", RoadName = "Harbor City Blvd", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 35f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "int_industrial", ToNodeId = "fuel_harbor", RoadName = "Diesel Stop Service Lane", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 20f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "int_industrial", ToNodeId = "dock_ironworks", RoadName = "IronWorks Heavy Pad Gate", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 25f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "int_industrial", ToNodeId = "blvd_north_rural", RoadName = "Harbor City Blvd North", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 40f });

            // Rural Backcountry Edges
            g.AddEdge(new RoadGraphEdge { FromNodeId = "blvd_north_rural", ToNodeId = "dock_sawmill", RoadName = "Sawmill Gravel Road", RoadClass = RoadSegmentClass.UnpavedGravelHaul, SpeedLimitMph = 25f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "blvd_north_rural", ToNodeId = "timber_grade_top", RoadName = "Timber Ridge 10% Haul Grade", RoadClass = RoadSegmentClass.UnpavedGravelHaul, SpeedLimitMph = 20f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "timber_grade_top", ToNodeId = "timber_bridge", RoadName = "Off-Camber Clay Logging Road", RoadClass = RoadSegmentClass.TimberMudTrack, SpeedLimitMph = 12f, RequiresVocationalHighClearance = true, AllowsOversizeHeavyHaul = false, WeightLimitTons = 55f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "timber_bridge", ToNodeId = "dock_timber", RoadName = "Upper Timber Mud Bog", RoadClass = RoadSegmentClass.TimberMudTrack, SpeedLimitMph = 10f, RequiresVocationalHighClearance = true, AllowsOversizeHeavyHaul = false, WeightLimitTons = 55f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "timber_grade_top", ToNodeId = "quarry_switchback", RoadName = "Redrock Rocky Mountain Grade", RoadClass = RoadSegmentClass.UnpavedGravelHaul, SpeedLimitMph = 18f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "quarry_switchback", ToNodeId = "dock_quarry", RoadName = "Redrock Upper Quarry Switchback", RoadClass = RoadSegmentClass.UnpavedGravelHaul, SpeedLimitMph = 15f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "int_industrial", ToNodeId = "river_ford", RoadName = "River Valley Dirt Lane", RoadClass = RoadSegmentClass.UnpavedGravelHaul, SpeedLimitMph = 22f, RequiresVocationalHighClearance = true });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "river_ford", ToNodeId = "dock_farm", RoadName = "Flooded Creek Ford Crossing", RoadClass = RoadSegmentClass.TimberMudTrack, SpeedLimitMph = 12f, RequiresVocationalHighClearance = true, WeightLimitTons = 45f });

            // =========================================================================
            // EDGES: GREATER HARBOR CITY METRO (WITH REAL LOW BRIDGES & HEAVY BYPASSES!)
            // =========================================================================
            g.AddEdge(new RoadGraphEdge { FromNodeId = "blvd_south", ToNodeId = "hc_shipyard_refinery", RoadName = "Port Viaduct South", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 45f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_shipyard_refinery", ToNodeId = "hc_port_pier4", RoadName = "Harbor Port Heavy Ro-Ro Way", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 40f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_port_pier4", ToNodeId = "hc_rail_steel", RoadName = "West Industrial Beltway", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 45f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_rail_steel", ToNodeId = "hq_yard", RoadName = "West Freight Parkway", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 35f });

            // Downtown Financial shortcut -> REAL 12'8" (3.86m) LOW CLEARANCE RAILROAD UNDERPASS!
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_shipyard_refinery", ToNodeId = "hc_downtown_west", RoadName = "Downtown Harbor Ave", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 30f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "int_market", ToNodeId = "hc_downtown_west", RoadName = "Market Ave East", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 30f });
            g.AddEdge(new RoadGraphEdge
            {
                FromNodeId = "hc_downtown_west",
                ToNodeId = "hc_old_underpass",
                RoadName = "Old Waterfront Rail Underpass",
                RoadClass = RoadSegmentClass.TightCityStreet,
                SpeedLimitMph = 25f,
                BridgeClearanceMeters = 3.86f, // 12'8" LOW BRIDGE! Blocks 13'6" (4.12m) trailers & high sleepers!
                WeightLimitTons = 32f,
                AllowsOversizeHeavyHaul = false
            });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_old_underpass", ToNodeId = "hc_midtown_hardware", RoadName = "Midtown Main St", RoadClass = RoadSegmentClass.TightCityStreet, SpeedLimitMph = 25f, AllowsOversizeHeavyHaul = false, WeightLimitTons = 45f });

            // Truck-Legal Heavy-Haul Beltway Bypass around the Low Bridge & Tight Downtown!
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_shipyard_refinery", ToNodeId = "hc_beltway_se", RoadName = "Harbor South Truck Beltway", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 55f, BridgeClearanceMeters = 6.2f, WeightLimitTons = 140f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_beltway_se", ToNodeId = "hc_midtown_hardware", RoadName = "East Freight Arterial", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 40f, BridgeClearanceMeters = 5.5f, WeightLimitTons = 120f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_beltway_se", ToNodeId = "hc_beltway_ne", RoadName = "Harbor East Beltway Loop", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 55f, BridgeClearanceMeters = 6.2f, WeightLimitTons = 140f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_midtown_hardware", ToNodeId = "hc_beltway_ne", RoadName = "Midtown North Arterial", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 40f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "blvd_north_rural", ToNodeId = "hc_i5_interchange", RoadName = "North Industrial Connector", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 50f, BridgeClearanceMeters = 6.2f, WeightLimitTons = 140f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_beltway_ne", ToNodeId = "hc_i5_interchange", RoadName = "Harbor North Beltway", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 55f, BridgeClearanceMeters = 6.2f, WeightLimitTons = 140f });

            // =========================================================================
            // EDGES: INTERSTATE 5 CORRIDOR & RURAL HIGHWAYS -> CASCADE FALLS METRO
            // =========================================================================
            g.AddEdge(new RoadGraphEdge { FromNodeId = "hc_i5_interchange", ToNodeId = "town_pinecrest", RoadName = "Interstate 5 North", RoadClass = RoadSegmentClass.InterstateFreeway, SpeedLimitMph = 65f, BridgeClearanceMeters = 6.5f, WeightLimitTons = 150f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "town_pinecrest", ToNodeId = "i5_weigh_scales", RoadName = "Interstate 5 North", RoadClass = RoadSegmentClass.InterstateFreeway, SpeedLimitMph = 65f, BridgeClearanceMeters = 6.5f, WeightLimitTons = 150f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "i5_weigh_scales", ToNodeId = "i5_gorge_bypass", RoadName = "Interstate 5 Gorge Viaduct", RoadClass = RoadSegmentClass.InterstateFreeway, SpeedLimitMph = 65f, BridgeClearanceMeters = 6.5f, WeightLimitTons = 150f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "i5_gorge_bypass", ToNodeId = "town_twin_pines", RoadName = "Interstate 5 North", RoadClass = RoadSegmentClass.InterstateFreeway, SpeedLimitMph = 65f, BridgeClearanceMeters = 6.5f, WeightLimitTons = 150f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "town_twin_pines", ToNodeId = "cf_west_steel", RoadName = "Interstate 5 — Cascade Falls Exit", RoadClass = RoadSegmentClass.InterstateFreeway, SpeedLimitMph = 60f, BridgeClearanceMeters = 6.5f, WeightLimitTons = 150f });

            // Rural Scenic 2-Lane Backroad through Cedar Creek (Weight-restricted 42t county bridge!)
            g.AddEdge(new RoadGraphEdge { FromNodeId = "i5_weigh_scales", ToNodeId = "town_cedar_creek", RoadName = "State Route 22 East", RoadClass = RoadSegmentClass.RuralTwoLaneHighway, SpeedLimitMph = 50f, WeightLimitTons = 48f });
            g.AddEdge(new RoadGraphEdge
            {
                FromNodeId = "town_cedar_creek",
                ToNodeId = "town_twin_pines",
                RoadName = "Cedar Creek County Bridge (42t Limit)",
                RoadClass = RoadSegmentClass.RuralTwoLaneHighway,
                SpeedLimitMph = 45f,
                WeightLimitTons = 42f, // Blocks 85-ton Heavy Haul RGN -> forces I-5 Gorge Viaduct!
                AllowsOversizeHeavyHaul = false
            });

            // =========================================================================
            // EDGES: ANCHOR CITY B (CASCADE FALLS METRO — 9 SECTORS)
            // =========================================================================
            g.AddEdge(new RoadGraphEdge { FromNodeId = "cf_west_steel", ToNodeId = "cf_south_beltway", RoadName = "Cascade South Beltway", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 50f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "cf_west_steel", ToNodeId = "cf_heavy_machinery", RoadName = "West Industrial Ave", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 40f, WeightLimitTons = 150f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "cf_heavy_machinery", ToNodeId = "cf_power_plant", RoadName = "Powerhouse Heavy Haul Way", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 35f, WeightLimitTons = 150f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "cf_south_beltway", ToNodeId = "cf_downtown", RoadName = "Cascade Ave North", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 30f, AllowsOversizeHeavyHaul = false });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "cf_downtown", ToNodeId = "cf_reefer_hub", RoadName = "East Market Blvd", RoadClass = RoadSegmentClass.UrbanFourLaneArterial, SpeedLimitMph = 35f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "cf_south_beltway", ToNodeId = "cf_reefer_hub", RoadName = "Cascade East Beltway", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 50f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "cf_power_plant", ToNodeId = "cf_north_ring", RoadName = "Cascade North Ring Road", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 50f, WeightLimitTons = 150f });
            g.AddEdge(new RoadGraphEdge { FromNodeId = "cf_reefer_hub", ToNodeId = "cf_north_ring", RoadName = "Cascade North Ring Road", RoadClass = RoadSegmentClass.CityBeltway, SpeedLimitMph = 50f });

            return g;
        }
    }
}
