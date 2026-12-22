using System;
using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    public enum RegionalZoneBiome
    {
        CoastalMetroCity = 0,       // Anchor City A: Harbor City Metro (12 dense urban sectors on Steam PC!)
        InlandMetroCity = 1,        // Anchor City B: Cascade Falls Metro (9 dense urban sectors on Steam PC!)
        InterstateCorridor = 2,     // Divided 4-lane/6-lane interstate connecting Harbor City <-> Cascade Falls
        SmallRuralTown = 3,         // Crossroads highway towns (Truck stops, feed/hardware stores)
        TimberLoggingMountains = 4, // Pacific Northwest steep rainy evergreen logging roads & mud landings
        OpenPitQuarryPass = 5,      // Rocky mountain switchbacks & open-pit quarry
        RiverValleyFarms = 6        // Rural 2-lane backroads, grain silos, timber barns, flooded creek fords
    }

    [Serializable]
    public sealed class WorldSectorCoord : IEquatable<WorldSectorCoord>
    {
        public int X;
        public int Z;

        public WorldSectorCoord(int x, int z)
        {
            X = x;
            Z = z;
        }

        public bool Equals(WorldSectorCoord other) => other != null && X == other.X && Z == other.Z;
        public override bool Equals(object obj) => Equals(obj as WorldSectorCoord);
        public override int GetHashCode() => (X * 397) ^ Z;
        public override string ToString() => $"Sector({X},{Z})";
    }

    [Serializable]
    public sealed class WorldSectorDescriptor
    {
        public WorldSectorCoord Coord;
        public string SectorName;
        public RegionalZoneBiome Biome;
        public int SignalizedIntersectionCount;
        public int DockBayCount;
        public bool HasDieselTruckStop;
        public bool IsCompanyHqSector;
        public bool IncludedInAndroidCompactEdition = true;
    }

    /// <summary>
    /// Full Steam PC 24 km x 20 km (480 sq km) Pacific Northwest twin-metro corridor blueprint
    /// (modeled on an OKC-to-Tulsa driving scale) plus shared Android Tablet sector filtering:
    /// - Harbor City Metro (Steam Full): 4 km x 3 km (12 dense urban sectors, 48+ signalized intersections, 60+ docks)
    /// - Cascade Falls Metro (Steam Full): 3 km x 3 km (9 dense urban sectors, 32+ signalized intersections, 40+ docks)
    /// - Rural Highway Corridor & Backcountry: 12 sectors (Interstate exits, Pinecrest/Cedar Creek towns, Sawmill,
    ///   Timber Ridge Logging Mountains, Redrock Quarry, River Valley Farms)
    /// Total Steam PC Edition: 33 authored sectors, 90+ signalized intersections, 130+ docks, 8 diesel truck stops!
    /// </summary>
    public static class RegionalCorridorMap
    {
        public const float SectorSizeMeters = 1000f; // 1 km x 1 km per streamed world sector
        public const int GridWidthSectors = 24;      // 24 km East-West (Steam PC Full Scale)
        public const int GridDepthSectors = 20;      // 20 km North-South (Steam PC Full Scale)

        public static WorldSectorCoord WorldPosToSector(float worldX, float worldZ)
        {
            int sx = (int)Math.Floor(worldX / SectorSizeMeters);
            int sz = (int)Math.Floor(worldZ / SectorSizeMeters);
            return new WorldSectorCoord(sx, sz);
        }

        public static List<WorldSectorCoord> GetActiveSectorsAround(WorldSectorCoord center, int loadRadius)
        {
            var result = new List<WorldSectorCoord>();
            int r = Math.Max(1, Math.Min(loadRadius, 3));
            for (int dx = -r; dx <= r; dx++)
            {
                for (int dz = -r; dz <= r; dz++)
                {
                    int nx = center.X + dx;
                    int nz = center.Z + dz;
                    if (nx >= 0 && nx < GridWidthSectors && nz >= 0 && nz < GridDepthSectors)
                    {
                        result.Add(new WorldSectorCoord(nx, nz));
                    }
                }
            }
            return result;
        }

        public static List<WorldSectorDescriptor> CreatePacificNorthwestRegionalBlueprint()
        {
            return new List<WorldSectorDescriptor>
            {
                // =========================================================================
                // ANCHOR CITY A: HARBOR CITY METRO (4 km x 3 km = 12 dense urban sectors!)
                // =========================================================================
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(1, 2), SectorName = "Harbor City — West Container Port & Ro-Ro", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 3, DockBayCount = 7, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(2, 2), SectorName = "Harbor City — South Shipyard & Fuel Refinery", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 6, HasDieselTruckStop = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(3, 2), SectorName = "Harbor City — Downtown Financial & Tight Retail", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 6, DockBayCount = 6, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(4, 2), SectorName = "Harbor City — Waterfront Market & Old Underpass", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 5, DockBayCount = 5, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false },

                new WorldSectorDescriptor { Coord = new WorldSectorCoord(1, 3), SectorName = "Harbor City — Rail Intermodal & Heavy Steel Yard", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 3, DockBayCount = 6, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(2, 3), SectorName = "Harbor City — Company HQ Yard & Industrial Belt", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 5, DockBayCount = 5, HasDieselTruckStop = true, IsCompanyHqSector = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(3, 3), SectorName = "Harbor City — Cold-Storage & Distribution Park", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 5, DockBayCount = 7, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(4, 3), SectorName = "Harbor City — Midtown Shopping & Hardware Strip", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 5, DockBayCount = 5, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false },

                new WorldSectorDescriptor { Coord = new WorldSectorCoord(1, 4), SectorName = "Harbor City — North Beltway & Equipment Rental", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 3, DockBayCount = 4, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(2, 4), SectorName = "Harbor City — I-5 North Freight Interchange", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 3, HasDieselTruckStop = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(3, 4), SectorName = "Harbor City — East Logistics Mega-Warehouses", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 3, DockBayCount = 6, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(4, 4), SectorName = "Harbor City — Suburban Grocery & Bypass Loop", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 4, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false },

                // =========================================================================
                // RURAL BACKCOUNTRY, HIGHWAY TOWNS, LOGGING MOUNTAINS, QUARRY & FARMS (12 sectors)
                // =========================================================================
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(5, 5), SectorName = "Cascade Timber Sawmill & Rail Siding", Biome = RegionalZoneBiome.TimberLoggingMountains, SignalizedIntersectionCount = 1, DockBayCount = 4, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(3, 6), SectorName = "Timber Ridge — Lower Logging Haul Grade", Biome = RegionalZoneBiome.TimberLoggingMountains, SignalizedIntersectionCount = 0, DockBayCount = 2, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(2, 7), SectorName = "Timber Ridge — Off-Camber Mud & Timber Bridge", Biome = RegionalZoneBiome.TimberLoggingMountains, SignalizedIntersectionCount = 0, DockBayCount = 2, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(2, 8), SectorName = "Timber Ridge — Upper Clear-Cut Logging Landings", Biome = RegionalZoneBiome.TimberLoggingMountains, SignalizedIntersectionCount = 0, DockBayCount = 3, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(7, 6), SectorName = "Pinecrest Crossroads (Rural Highway Town)", Biome = RegionalZoneBiome.SmallRuralTown, SignalizedIntersectionCount = 3, DockBayCount = 4, HasDieselTruckStop = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(9, 7), SectorName = "Interstate 5 Corridor — DOT Weigh Scales & Rest Stop", Biome = RegionalZoneBiome.InterstateCorridor, SignalizedIntersectionCount = 0, DockBayCount = 1, HasDieselTruckStop = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(11, 8), SectorName = "Interstate 5 Corridor — Gorge Viaduct & Truck Bypass", Biome = RegionalZoneBiome.InterstateCorridor, SignalizedIntersectionCount = 0, DockBayCount = 1, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(6, 9), SectorName = "Redrock Pass — Rocky Hairpin Switchbacks", Biome = RegionalZoneBiome.OpenPitQuarryPass, SignalizedIntersectionCount = 0, DockBayCount = 2, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(6, 10), SectorName = "Redrock Open-Pit Quarry & Crusher Bench", Biome = RegionalZoneBiome.OpenPitQuarryPass, SignalizedIntersectionCount = 0, DockBayCount = 3, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(9, 5), SectorName = "River Valley Farms — Flooded Creek Ford & Silos", Biome = RegionalZoneBiome.RiverValleyFarms, SignalizedIntersectionCount = 1, DockBayCount = 4, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(12, 6), SectorName = "Cedar Creek — Rural Feed Mill & Backroads", Biome = RegionalZoneBiome.SmallRuralTown, SignalizedIntersectionCount = 2, DockBayCount = 3, HasDieselTruckStop = true, IncludedInAndroidCompactEdition = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(14, 10), SectorName = "Twin Pines Junction — Heavy-Haul Staging Travel Center", Biome = RegionalZoneBiome.SmallRuralTown, SignalizedIntersectionCount = 2, DockBayCount = 3, HasDieselTruckStop = true, IncludedInAndroidCompactEdition = false },

                // =========================================================================
                // ANCHOR CITY B: CASCADE FALLS METRO (3 km x 3 km = 9 dense urban sectors!)
                // =========================================================================
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(16, 12), SectorName = "Cascade Falls — West Intermodal & Steel Mill", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 6, HasDieselTruckStop = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(17, 12), SectorName = "Cascade Falls — South Beltway & Freight Depot", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 5, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(18, 12), SectorName = "Cascade Falls — East Auto & Building Supply Yards", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 3, DockBayCount = 5, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false },

                new WorldSectorDescriptor { Coord = new WorldSectorCoord(16, 13), SectorName = "Cascade Falls — Heavy Machinery & RGN Hub", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 3, DockBayCount = 5, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(17, 13), SectorName = "Cascade Falls — Downtown Retail & Alley Docks", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 6, DockBayCount = 5, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(18, 13), SectorName = "Cascade Falls — Regional Cold-Storage & Reefer Hub", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 6, HasDieselTruckStop = false },

                new WorldSectorDescriptor { Coord = new WorldSectorCoord(16, 14), SectorName = "Cascade Falls — North Power Plant (Heavy Transformer)", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 2, DockBayCount = 3, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(17, 14), SectorName = "Cascade Falls — North Ring Road & Truck Plaza", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 3, DockBayCount = 4, HasDieselTruckStop = true, IncludedInAndroidCompactEdition = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(18, 14), SectorName = "Cascade Falls — Regional Distribution Mega-Park", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 6, HasDieselTruckStop = false, IncludedInAndroidCompactEdition = false }
            };
        }

        public static void ComputeRegionalTotals(
            out int totalSectors,
            out int totalIntersections,
            out int totalDockBays,
            out int totalTruckStops,
            bool androidCompactOnly = false)
        {
            List<WorldSectorDescriptor> sectors = CreatePacificNorthwestRegionalBlueprint();
            totalSectors = 0;
            totalIntersections = 0;
            totalDockBays = 0;
            totalTruckStops = 0;
            for (int i = 0; i < sectors.Count; i++)
            {
                if (androidCompactOnly && !sectors[i].IncludedInAndroidCompactEdition) continue;
                totalSectors++;
                totalIntersections += sectors[i].SignalizedIntersectionCount;
                totalDockBays += sectors[i].DockBayCount;
                if (sectors[i].HasDieselTruckStop) totalTruckStops++;
            }
        }
    }
}
