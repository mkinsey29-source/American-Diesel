using System;
using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    public enum FleetTruckStatus
    {
        PlayerDriven = 0,
        ParkedInYard = 1,
        AutomatedOnRoute = 2
    }

    [Serializable]
    public sealed class OwnedFleetTruck
    {
        public string FleetId;
        public TruckBuildConfig BuildConfig;
        public FleetTruckStatus Status;
        public string AssignedDriverName;
        public string ActiveOriginDepotId;
        public string ActiveDestinationDepotId;
        public TrailerType AssignedTrailer;
        public float RouteProgressNormalized; // 0..1
        public int RoutePayoutUsd;
        public int LifetimeDeliveries;
        public int LifetimeProfitUsd;
    }

    /// <summary>
    /// Manages the player's growing trucking company: start with 1 self-driven rig,
    /// buy & customize more trucks, and assign automated drivers who physically drive
    /// your custom trucks across Cascade County routes generating live company revenue.
    /// </summary>
    public sealed class FleetAutomationManager
    {
        private readonly List<OwnedFleetTruck> _fleet = new List<OwnedFleetTruck>();
        private int _nextId = 1;

        public IReadOnlyList<OwnedFleetTruck> Fleet => _fleet;

        public OwnedFleetTruck AddStarterTruck(TruckBuildConfig starterConfig)
        {
            var truck = new OwnedFleetTruck
            {
                FleetId = $"RIG-{_nextId++:000}",
                BuildConfig = starterConfig ?? throw new ArgumentNullException(nameof(starterConfig)),
                Status = FleetTruckStatus.PlayerDriven,
                AssignedDriverName = "Owner-Operator (You)"
            };
            _fleet.Add(truck);
            return truck;
        }

        public bool TryPurchaseAdditionalTruck(
            TruckBuildConfig config,
            ContractEconomyManager economy,
            out OwnedFleetTruck purchased)
        {
            purchased = null;
            if (config == null || economy == null) return false;
            if (!economy.TrySpendCash(config.PurchasePrice)) return false;

            purchased = new OwnedFleetTruck
            {
                FleetId = $"RIG-{_nextId++:000}",
                BuildConfig = config,
                Status = FleetTruckStatus.ParkedInYard,
                AssignedDriverName = "Unassigned"
            };
            _fleet.Add(purchased);
            return true;
        }

        /// <summary>
        /// Assigns an automated driver to an owned truck on a realistic depot-to-depot route
        /// validated against the truck's Road vs. Severe-Duty Vocational duty class.
        /// </summary>
        public bool TryAssignAutomatedRoute(
            OwnedFleetTruck truck,
            string driverName,
            WorldDepotDefinition originDepot,
            WorldDepotDefinition destinationDepot,
            TrailerType trailerType,
            int payoutUsd)
        {
            if (truck == null || originDepot == null || destinationDepot == null) return false;
            if (truck.Status == FleetTruckStatus.PlayerDriven) return false;

            // Enforce depot & trailer realism even for automated company trucks!
            if (!WorldDepotCatalog.IsDeliveryRealistic(originDepot, trailerType, truck.BuildConfig.DutyClass) ||
                !WorldDepotCatalog.IsDeliveryRealistic(destinationDepot, trailerType, truck.BuildConfig.DutyClass))
            {
                return false;
            }

            truck.Status = FleetTruckStatus.AutomatedOnRoute;
            truck.AssignedDriverName = string.IsNullOrWhiteSpace(driverName) ? "Company Driver" : driverName;
            truck.ActiveOriginDepotId = originDepot.Id;
            truck.ActiveDestinationDepotId = destinationDepot.Id;
            truck.AssignedTrailer = trailerType;
            truck.RouteProgressNormalized = 0f;
            truck.RoutePayoutUsd = Math.Max(500, payoutUsd);
            return true;
        }

        /// <summary>
        /// Advances an automated fleet truck along its route and pays company profit on delivery completion
        /// (after deducting driver commission & diesel fuel overhead).
        /// </summary>
        public int RecordAutomatedDeliveryCompletion(OwnedFleetTruck truck, out int netCompanyProfit)
        {
            netCompanyProfit = 0;
            if (truck == null || truck.Status != FleetTruckStatus.AutomatedOnRoute) return 0;

            // Realistic owner-operator fleet economics: ~70% net profit after driver wage & fuel
            netCompanyProfit = (int)Math.Round(truck.RoutePayoutUsd * 0.70f);
            truck.LifetimeDeliveries++;
            truck.LifetimeProfitUsd += netCompanyProfit;
            truck.RouteProgressNormalized = 0f; // Loops or awaits next dispatch
            return netCompanyProfit;
        }
    }
}
