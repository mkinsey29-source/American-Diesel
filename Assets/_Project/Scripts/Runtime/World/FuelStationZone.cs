using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.Gameplay;

namespace AmericanDiesel.Runtime.World
{
    /// <summary>
    /// Diesel truck-stop fueling island. Pull in, stop inside the fuel lane, and hold/tap FUEL
    /// on the tablet HUD to pump diesel and pay per gallon.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class FuelStationZone : MonoBehaviour
    {
        [SerializeField] private string stationName = "Harbor City Diesel Stop";
        [SerializeField] private float dieselPricePerGallon = ContractEconomyManager.DefaultDieselPricePerGallon;
        [SerializeField] private float pumpFlowLitersPerSecond = 85f;

        private TruckController _truckInLane;

        public string StationName => stationName;
        public float DieselPricePerGallon => dieselPricePerGallon;
        public bool IsTruckReadyToFuel =>
            _truckInLane != null && _truckInLane.Telemetry.SpeedMph < 2.0f;

        public static FuelStationZone ActiveStation { get; private set; }

        public void Configure(string nameOfStation, float pricePerGal = 4.15f)
        {
            stationName = nameOfStation;
            dieselPricePerGallon = pricePerGal;
            Collider col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            TruckController truck = other.GetComponentInParent<TruckController>();
            if (truck != null)
            {
                _truckInLane = truck;
                ActiveStation = this;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            TruckController truck = other.GetComponentInParent<TruckController>();
            if (truck != null && truck == _truckInLane)
            {
                _truckInLane = null;
                if (ActiveStation == this) ActiveStation = null;
            }
        }

        /// <summary>
        /// Pumps diesel while the player holds the FUEL button or taps Fill Tank.
        /// </summary>
        public bool PumpFuelStep(JobSessionController session, float deltaTime, out float litersAdded, out int costPaid)
        {
            litersAdded = 0f;
            costPaid = 0;
            if (!IsTruckReadyToFuel || session == null || session.Economy == null) return false;

            float missingLiters = _truckInLane.FuelCapacityLiters - _truckInLane.FuelRemainingLiters;
            if (missingLiters <= 0.1f) return false;

            float request = Mathf.Min(missingLiters, pumpFlowLitersPerSecond * Mathf.Max(0.01f, deltaTime));
            if (session.Economy.TryPurchaseFuel(request, dieselPricePerGallon, out litersAdded, out costPaid))
            {
                _truckInLane.AddFuelLiters(litersAdded);
                return true;
            }
            return false;
        }
    }
}
