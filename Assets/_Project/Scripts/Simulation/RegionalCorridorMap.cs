using System;
using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    public enum RegionalZoneBiome
    {
        CoastalMetroCity = 0,     // Anchor City A: Harbor City (Port, Downtown, HQ Yard, Industrial)
        InlandMetroCity = 1,      // Anchor City B: Cascade Falls (Distribution Hub, Steel Mill, Retail)
        InterstateCorridor = 2,   // Divided 4-lane highway connecting Metro A <-> Metro B (OKC-to-Tulsa feel!)
        SmallRuralTown = 3,       // Highway crossroads town (Truck Stop, Feed Store, Hardware Dock)
        TimberLoggingMountains = 4, // Pacific Northwest steep rainy pine logging roads & mud landings
        OpenPitQuarryPass = 5,    // Rocky switchbacks & open-pit aggregate quarry
        RiverValleyFarms = 6      // Rolling 2-lane backroads, silos, barns, and flooded creek crossings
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
    }

    /// <summary>
    /// Regional 16 km x 16 km (16x16 1-km sectors) corridor blueprint inspired by an OKC-to-Tulsa
    /// twin-metro driving scale set in the Pacific Northwest:
    /// Anchor City A (Harbor City) <-> Rural Highway Towns, Logging Mountains, Quarry & Farms <-> Anchor City B (Cascade Falls).
    /// Supports 35+ signalized intersections and 45+ unique pickup/delivery docks streamed seamlessly.
    /// </summary>
    public static class RegionalCorridorMap
    {
        public const float SectorSizeMeters = 1000f; // 1 km x 1 km per streamed world sector
        public const int GridWidthSectors = 16;      // 16 km East-West
        public const int GridDepthSectors = 16;      // 16 km North-South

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
                // === ANCHOR CITY A: HARBOR CITY METRO (South-West Quadrant, 6 dense sectors) ===
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(2, 2), SectorName = "Harbor City — Container Port & Heavy Ro-Ro", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 7, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(3, 2), SectorName = "Harbor City — Downtown Retail & Tight Alleys", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 6, DockBayCount = 6, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(2, 3), SectorName = "Harbor City — Company HQ Yard & Industrial Belt", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 5, HasDieselTruckStop = true, IsCompanyHqSector = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(3, 3), SectorName = "Harbor City — Cold-Storage & Distribution Park", Biome = RegionalZoneBiome.CoastalMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 6, HasDieselTruckStop = false },

                // === RURAL CORRIDOR, HIGHWAY TOWNS, LOGGING MOUNTAINS, QUARRY & FARMS (Between Metros) ===
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(4, 4), SectorName = "Cascade Timber Sawmill & Rail Siding", Biome = RegionalZoneBiome.TimberLoggingMountains, SignalizedIntersectionCount = 1, DockBayCount = 4, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(3, 5), SectorName = "Timber Ridge — Lower Logging Haul Grade", Biome = RegionalZoneBiome.TimberLoggingMountains, SignalizedIntersectionCount = 0, DockBayCount = 2, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(2, 6), SectorName = "Timber Ridge — Upper Mud Clear-Cut Landings", Biome = RegionalZoneBiome.TimberLoggingMountains, SignalizedIntersectionCount = 0, DockBayCount = 3, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(6, 5), SectorName = "Pinecrest Crossroads (Rural Highway Town)", Biome = RegionalZoneBiome.SmallRuralTown, SignalizedIntersectionCount = 3, DockBayCount = 4, HasDieselTruckStop = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(7, 6), SectorName = "Interstate 5 Corridor — Weigh Scales & Rest Area", Biome = RegionalZoneBiome.InterstateCorridor, SignalizedIntersectionCount = 0, DockBayCount = 1, HasDieselTruckStop = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(5, 7), SectorName = "Redrock Open-Pit Quarry & Mountain Pass", Biome = RegionalZoneBiome.OpenPitQuarryPass, SignalizedIntersectionCount = 0, DockBayCount = 3, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(8, 5), SectorName = "River Valley Farms & Grain Silos", Biome = RegionalZoneBiome.RiverValleyFarms, SignalizedIntersectionCount = 1, DockBayCount = 4, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(9, 7), SectorName = "Cedar Creek Rural Backroads & Fuel Outpost", Biome = RegionalZoneBiome.RiverValleyFarms, SignalizedIntersectionCount = 1, DockBayCount = 2, HasDieselTruckStop = true },

                // === ANCHOR CITY B: CASCADE FALLS METRO (North-East Quadrant, OKC-to-Tulsa Twin-City Corridor!) ===
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(11, 10), SectorName = "Cascade Falls — West Intermodal & Steel Mill", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 6, HasDieselTruckStop = true },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(12, 10), SectorName = "Cascade Falls — Downtown & Commercial District", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 6, DockBayCount = 5, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(11, 11), SectorName = "Cascade Falls — Heavy Machinery & Equipment Hub", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 3, DockBayCount = 4, HasDieselTruckStop = false },
                new WorldSectorDescriptor { Coord = new WorldSectorCoord(12, 11), SectorName = "Cascade Falls — Regional Distribution & Reefer Hub", Biome = RegionalZoneBiome.InlandMetroCity, SignalizedIntersectionCount = 4, DockBayCount = 6, HasDieselTruckStop = false }
            };
        }

        public static void ComputeRegionalTotals(out int totalSectors, out int totalIntersections, out int totalDockBays, out int totalTruckStops)
        {
            List<WorldSectorDescriptor> sectors = CreatePacificNorthwestRegionalBlueprint();
            totalSectors = sectors.Count;
            totalIntersections = 0;
            totalDockBays = 0;
            totalTruckStops = 0;
            for (int i = 0; i < sectors.Count; i++)
            {
                totalIntersections += sectors[i].SignalizedIntersectionCount;
                totalDockBays += sectors[i].DockBayCount;
                if (sectors[i].HasDieselTruckStop) totalTruckStops++;
            }
        }
    }
}
