using System;
using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;

namespace AmericanDiesel.Runtime.Gameplay
{
    /// <summary>
    /// Manages active contracts, trailer switching, physical dock-bay alignment scoring,
    /// backing difficulty bonuses, cargo damage penalties, and delivery completions.
    /// </summary>
    public class JobSessionController : MonoBehaviour
    {
        [SerializeField] private TruckController playerTruck;
        [SerializeField] private TrailerHitchController activeTrailer;
        [SerializeField] private TruckDamageController damageController;
        [SerializeField] private DockBayTrigger[] dockBays;

        private ContractEconomyManager _economy;
        private List<VocationalContract> _contracts;
        private int _contractIndex;
        private DockBayTrigger _activeDockBay;
        private DockAlignmentResult _activeDockAlignment;
        private string _statusToast = string.Empty;
        private float _toastTimer;

        public ContractEconomyManager Economy => _economy;
        public VocationalContract ActiveContract => _economy?.ActiveContract;
        public DockBayTrigger ActiveDockBay => _activeDockBay;
        public DockAlignmentResult ActiveDockAlignment => _activeDockAlignment;
        public string StatusToast => _toastTimer > 0f ? _statusToast : string.Empty;

        public event Action<ContractCompletionResult> OnContractCompleted;

        private void Awake()
        {
            _economy = new ContractEconomyManager(startingCash: 15000, startingRep: 0);
            _contracts = ContractEconomyManager.CreateStarterContracts();
        }

        public void BindSession(
            TruckController truck,
            TrailerHitchController trailer,
            DockBayTrigger[] docks,
            TruckDamageController damage = null)
        {
            playerTruck = truck;
            activeTrailer = trailer;
            dockBays = docks;
            damageController = damage != null ? damage : (truck != null ? truck.GetComponent<TruckDamageController>() : null);

            if (_economy == null) _economy = new ContractEconomyManager(startingCash: 15000, startingRep: 0);
            if (_contracts == null || _contracts.Count == 0) _contracts = ContractEconomyManager.CreateStarterContracts();

            StartContractByIndex(0);
        }

        public void CycleContract()
        {
            StartContractByIndex(_contractIndex + 1);
            if (ActiveContract != null)
            {
                string dockLabel = _activeDockBay != null ? $"{_activeDockBay.DepotName} ({_activeDockBay.Difficulty})" : ActiveContract.DeliveryZone;
                ShowToast($"Load: {ActiveContract.Title} -> {dockLabel}", 5f);
            }
        }

        public void StartContractByIndex(int index)
        {
            if (_contracts == null || _contracts.Count == 0) return;
            _contractIndex = ((index % _contracts.Count) + _contracts.Count) % _contracts.Count;
            VocationalContract contract = _contracts[_contractIndex];
            _economy.AcceptContract(contract);
            damageController?.ResetCargoForNewContract();

            // Select matching realistic dock bay for this contract
            _activeDockBay = PickDockBayForContract(contract);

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
                        activeTrailer.AttachToTruck(playerTruck, playerTruck.FifthWheelPivot, snapPosition: true);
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
            if (playerTruck == null || _activeDockBay == null) return 0f;
            return Vector3.Distance(playerTruck.transform.position, _activeDockBay.transform.position);
        }

        private DockBayTrigger PickDockBayForContract(VocationalContract contract)
        {
            if (dockBays == null || dockBays.Length == 0) return null;

            DockDifficulty desired = DockDifficulty.StandardSightSide90;
            if (contract.IsOversizeHeavyHaul || contract.TrailerType == TrailerType.MultiAxleHeavyHaulRgn)
            {
                desired = DockDifficulty.HeavyHaulOversizePad;
            }
            else if (contract.Category == ContractCategory.CityPortFreight)
            {
                desired = DockDifficulty.TightUrbanAlleyDock;
            }
            else if (contract.Category == ContractCategory.TimberLogging || contract.Category == ContractCategory.StormEmergency)
            {
                desired = DockDifficulty.EasyPullThrough;
            }

            for (int i = 0; i < dockBays.Length; i++)
            {
                if (dockBays[i] != null && dockBays[i].Difficulty == desired)
                {
                    return dockBays[i];
                }
            }
            return dockBays[0];
        }

        private void Update()
        {
            if (_toastTimer > 0f) _toastTimer -= Time.deltaTime;
            if (_economy == null || _economy.ActiveContract == null || playerTruck == null || _activeDockBay == null) return;

            _activeDockAlignment = _activeDockBay.EvaluateRig(playerTruck, activeTrailer);

            if (_activeDockAlignment.IsValidToComplete)
            {
                float cargoDamage = damageController != null
                    ? damageController.CargoDamage
                    : (activeTrailer != null && activeTrailer.IsAttached ? activeTrailer.CargoDamageNormalized : 0f);
                float wetness = WeatherManager.Instance != null ? WeatherManager.Instance.Wetness : 0f;

                ContractCompletionResult result = _economy.CompleteActiveContract(cargoDamage, wetness);
                int backingBonus = Mathf.RoundToInt(result.BasePayout * _activeDockAlignment.DifficultyPayoutBonusRate);
                if (backingBonus > 0)
                {
                    result.TotalPayout += backingBonus;
                    // Credit backing difficulty bonus via clean delivery adjustment
                }

                ShowToast(
                    $"DOCKED! +${result.TotalPayout:N0} (Dock Bonus +${backingBonus:N0} | Storm +${result.StormBonus:N0})",
                    6.5f);

                OnContractCompleted?.Invoke(result);
                StartContractByIndex(_contractIndex + 1);
            }
        }
    }
}
