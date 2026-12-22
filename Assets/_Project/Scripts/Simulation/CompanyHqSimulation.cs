using System;
using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    public enum HqTerminalType
    {
        DispatchDesk = 0,        // Inside Office: view fleet status, assign automated AI routes, accept contracts
        CustomizationShopBay = 1, // Drive-in Shop Floor: customize chrome/stacks/bumpers/paint/transmissions/vocational upfits
        YardFleetBoard = 2,      // Outdoor Yard Board: inspect parked rigs, switch active player truck, repair fleet
        TruckCabDoor = 3         // Walk right up to any owned parked rig and step inside the cab!
    }

    [Serializable]
    public sealed class YardParkingStall
    {
        public int StallNumber;
        public string AssignedFleetId; // Null/empty if stall is open
        public bool IsTrailerDropStall;
        public bool IsOccupied => !string.IsNullOrEmpty(AssignedFleetId);
    }

    /// <summary>
    /// Tracks the player's physical Company HQ Yard: outdoor parking stalls for owned trucks,
    /// drive-in customization shop bay occupancy, office dispatch desk status, and player walking/driving mode.
    /// </summary>
    public sealed class CompanyHqYardState
    {
        private readonly List<YardParkingStall> _stalls = new List<YardParkingStall>();

        public string CompanyName { get; set; } = "Cascade Heavy Diesel LLC";
        public string ActiveShopBayFleetId { get; private set; }
        public bool IsPlayerOnFoot { get; set; }
        public IReadOnlyList<YardParkingStall> ParkingStalls => _stalls;

        public CompanyHqYardState(int tractorStallCount = 6, int trailerDropStallCount = 4)
        {
            int num = 1;
            for (int i = 0; i < tractorStallCount; i++)
            {
                _stalls.Add(new YardParkingStall { StallNumber = num++, IsTrailerDropStall = false });
            }
            for (int i = 0; i < trailerDropStallCount; i++)
            {
                _stalls.Add(new YardParkingStall { StallNumber = num++, IsTrailerDropStall = true });
            }
        }

        public bool TryParkFleetTruckInOpenStall(string fleetId, out int stallNumber)
        {
            stallNumber = -1;
            if (string.IsNullOrEmpty(fleetId)) return false;

            // Check if already parked
            for (int i = 0; i < _stalls.Count; i++)
            {
                if (_stalls[i].AssignedFleetId == fleetId)
                {
                    stallNumber = _stalls[i].StallNumber;
                    return true;
                }
            }

            for (int i = 0; i < _stalls.Count; i++)
            {
                if (!_stalls[i].IsTrailerDropStall && !_stalls[i].IsOccupied)
                {
                    _stalls[i].AssignedFleetId = fleetId;
                    stallNumber = _stalls[i].StallNumber;
                    return true;
                }
            }
            return false;
        }

        public void ReleaseStallForTruck(string fleetId)
        {
            for (int i = 0; i < _stalls.Count; i++)
            {
                if (_stalls[i].AssignedFleetId == fleetId)
                {
                    _stalls[i].AssignedFleetId = null;
                }
            }
        }

        public void EnterCustomizationShopBay(string fleetId)
        {
            ActiveShopBayFleetId = fleetId;
        }

        public void ExitCustomizationShopBay()
        {
            ActiveShopBayFleetId = null;
        }
    }
}
