using System;
using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;

namespace AmericanDiesel.Runtime.Gameplay
{
    /// <summary>
    /// Manages active freight, reefer, logging, quarry, and multi-axle heavy-haul contracts,
    /// trailer swapping, fueling transactions, and completion payouts.
    /// </summary>
    public class JobSessionController : MonoBehaviour
    {
        [SerializeField] private TruckController playerTruck;
        [SerializeField] private TrailerHitchController activeTrailer;
        [SerializeField] private Transform deliveryBeacon;
        [SerializeField] private float deliveryRadiusMeters = 15f;

        private ContractEconomyManager _economy;
        private List<VocationalContract> _contracts;
        private int _contractIndex;
        private string _statusToast = string.Empty;
        private float _toastTimer;

        public ContractEconomyManager Economy => _economy;
        public VocationalContract ActiveContract => _economy?.ActiveContract;
        public string StatusToast => _toastTimer > 0f ? _statusToast : string.Empty;

        public event Action<ContractCompletionResult> OnContractCompleted;

        private void Awake()
        {
            _economy = new ContractEconomyManager(startingCash: 15000, startingRep: 0);
            _contracts = ContractEconomyManager.CreateStarterContracts();
        }

        public void BindSession(TruckController truck, TrailerHitchController trailer, Transform beacon)
        {
            playerTruck = truck;
            activeTrailer = trailer;
            deliveryBeacon = beacon;

            if (_economy == null) _economy = new ContractEconomyManager(startingCash: 15000, startingRep: 0);
            if (_contracts == null || _contracts.Count == 0) _contracts = ContractEconomyManager.CreateStarterContracts();

            StartContractByIndex(0);
        }

        public void CycleContract()
        {
            StartContractByIndex(_contractIndex + 1);
            if (ActiveContract != null)
            {
                ShowToast($"Contract: {ActiveContract.Title} ({TrailerSpec.GetSpec(ActiveContract.TrailerType).DisplayName})");
            }
        }

        public void StartContractByIndex(int index)
        {
            if (_contracts == null || _contracts.Count == 0) return;
            _contractIndex = ((index % _contracts.Count) + _contracts.Count) % _contracts.Count;
            VocationalContract contract = _contracts[_contractIndex];
            _economy.AcceptContract(contract);

            if (activeTrailer != null && playerTruck != null)
            {
                if (playerTruck.BuildConfig.IsStraightTruckUpfit)
                {
                    activeTrailer.Detach();
                    activeTrailer.gameObject.SetActive(false);
                }
                else
                {
                    activeTrailer.gameObject.SetActive(true);
                    activeTrailer.ConfigureForTrailerAndCargo(
                        contract.TrailerType,
                        contract.CargoMassKg,
                        contract.CargoCenterOfGravityHeightMeters);
                    if (playerTruck.FifthWheelPivot != null)
                    {
                        activeTrailer.AttachToTruck(playerTruck, playerTruck.FifthWheelPivot);
                    }
                }
            }
        }

        public void ShowToast(string message, float duration = 4.5f)
        {
            _statusToast = message;
            _toastTimer = duration;
        }

        public float GetDistanceToDeliveryMeters()
        {
            if (playerTruck == null || deliveryBeacon == null) return 0f;
            return Vector3.Distance(playerTruck.transform.position, deliveryBeacon.position);
        }

        private void Update()
        {
            if (_toastTimer > 0f) _toastTimer -= Time.deltaTime;
            if (_economy == null || _economy.ActiveContract == null || playerTruck == null || deliveryBeacon == null) return;

            float dist = Vector3.Distance(playerTruck.transform.position, deliveryBeacon.position);
            bool slowEnough = playerTruck.Telemetry.SpeedMph < 4.5f;

            if (dist <= deliveryRadiusMeters && slowEnough)
            {
                float damage = activeTrailer != null && activeTrailer.IsAttached ? activeTrailer.CargoDamageNormalized : 0f;
                float wetness = WeatherManager.Instance != null ? WeatherManager.Instance.Wetness : 0f;

                ContractCompletionResult result = _economy.CompleteActiveContract(damage, wetness);
                ShowToast($"DELIVERED! +${result.TotalPayout:N0} (Storm +${result.StormBonus:N0} | Clean +${result.CleanDeliveryBonus:N0})", 6f);
                OnContractCompleted?.Invoke(result);

                StartContractByIndex(_contractIndex + 1);
            }
        }
    }
}
