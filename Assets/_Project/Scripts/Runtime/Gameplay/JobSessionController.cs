using System;
using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;

namespace AmericanDiesel.Runtime.Gameplay
{
    /// <summary>
    /// Manages active contracts with explicit AssignedAwaitingPickup -> LoadedEnRoute -> Delivered states,
    /// exact DockId matching (no difficulty guessing), required trailer coupling on trailer loads,
    /// physical dock-bay alignment scoring, and clean single-payout delivery completion.
    /// </summary>
    public class JobSessionController : MonoBehaviour
    {
        [SerializeField] private TruckController playerTruck;
        [SerializeField] private TrailerHitchController activeTrailer;
        [SerializeField] private TruckDamageController damageController;
        [SerializeField] private TruckRolloverAndWinchController rolloverWinch;
        [SerializeField] private DockBayTrigger[] dockBays;

        private ContractEconomyManager _economy;
        private List<VocationalContract> _contracts;
        private int _contractIndex;
        private DockBayTrigger _activePickupDockBay;
        private DockBayTrigger _activeDeliveryDockBay;
        private DockAlignmentResult _activeDockAlignment;
        private string _statusToast = string.Empty;
        private float _toastTimer;

        public ContractEconomyManager Economy => _economy;
        public VocationalContract ActiveContract => _economy?.ActiveContract;
        public ContractLifecycleState ActiveContractState => _economy != null ? _economy.ActiveContractState : ContractLifecycleState.None;
        public DockBayTrigger ActivePickupDockBay => _activePickupDockBay;
        public DockBayTrigger ActiveDeliveryDockBay => _activeDeliveryDockBay;
        public DockBayTrigger ActiveDockBay =>
            ActiveContractState == ContractLifecycleState.AssignedAwaitingPickup ? _activePickupDockBay :
            (ActiveContractState == ContractLifecycleState.LoadedEnRoute ? _activeDeliveryDockBay : null);
        public DockAlignmentResult ActiveDockAlignment => _activeDockAlignment;
        public string StatusToast => _toastTimer > 0f ? _statusToast : string.Empty;

        public event Action<ContractCompletionResult> OnContractCompleted;
        public event Action<VocationalContract, ContractLifecycleState> OnContractStateChanged;

        private void Awake()
        {
            _economy = new ContractEconomyManager(startingCash: 15000, startingRep: 0);
            _contracts = ContractEconomyManager.CreateStarterContracts();
        }

        public void BindSession(
            TruckController truck,
            TrailerHitchController trailer,
            DockBayTrigger[] docks,
            TruckDamageController damage = null,
            TruckRolloverAndWinchController rollover = null)
        {
            playerTruck = truck;
            activeTrailer = trailer;
            dockBays = docks;
            damageController = damage != null ? damage : (truck != null ? truck.GetComponent<TruckDamageController>() : null);
            rolloverWinch = rollover != null ? rollover : (truck != null ? truck.GetComponent<TruckRolloverAndWinchController>() : null);

            if (_economy == null) _economy = new ContractEconomyManager(startingCash: 15000, startingRep: 0);
            if (_contracts == null || _contracts.Count == 0) _contracts = ContractEconomyManager.CreateStarterContracts();

            StartContractByIndex(0);
        }

        public void CycleContract()
        {
            StartContractByIndex(_contractIndex + 1);
            if (ActiveContract != null)
            {
                string pickupLabel = _activePickupDockBay != null ? _activePickupDockBay.DepotName : ActiveContract.PickupZone;
                ShowToast($"Assigned: {ActiveContract.Title} — Drive to PICKUP at {pickupLabel}", 5f);
            }
        }

        public void StartContractByIndex(int index)
        {
            if (_contracts == null || _contracts.Count == 0) return;
            _contractIndex = ((index % _contracts.Count) + _contracts.Count) % _contracts.Count;
            VocationalContract contract = _contracts[_contractIndex];
            _economy.AcceptContract(contract);
            damageController?.ResetCargoForNewContract();
            _activeDockAlignment = default;

            // Resolve exact built docks by explicit PickupDockId / DeliveryDockId
            _activePickupDockBay = FindDockById(contract.PickupDockId);
            _activeDeliveryDockBay = FindDockById(contract.DeliveryDockId);

            // Stage trailer unloaded at the pickup dock (or hide for straight trucks) so pickup is genuinely required
            if (activeTrailer != null && playerTruck != null)
            {
                if (playerTruck.BuildConfig.IsStraightTruckUpfit || !contract.RequiresTrailer)
                {
                    activeTrailer.Detach();
                    activeTrailer.gameObject.SetActive(false);
                }
                else
                {
                    activeTrailer.gameObject.SetActive(true);
                    activeTrailer.Detach();
                    activeTrailer.ConfigureForTrailerAndCargo(
                        contract.TrailerType,
                        cargoMassKg: 0f,
                        cargoCogHeightMeters: RolloverAndRecoverySimulation.UnloadedCenterOfGravityMeters);

                    if (_activePickupDockBay != null)
                    {
                        Rigidbody trb = activeTrailer.GetComponent<Rigidbody>();
                        if (trb != null)
                        {
                            trb.linearVelocity = Vector3.zero;
                            trb.angularVelocity = Vector3.zero;
                        }
                        activeTrailer.transform.position = _activePickupDockBay.transform.position + Vector3.up * 0.25f;
                        activeTrailer.transform.rotation = _activePickupDockBay.transform.rotation;
                    }
                }
            }

            SyncCargoCenterOfGravity();
            OnContractStateChanged?.Invoke(contract, ActiveContractState);
        }

        public void ShowToast(string message, float duration = 4.5f)
        {
            _statusToast = message;
            _toastTimer = duration;
        }

        public float GetDistanceToDeliveryMeters()
        {
            DockBayTrigger target = ActiveDockBay;
            if (playerTruck == null || target == null) return 0f;
            return Vector3.Distance(playerTruck.transform.position, target.transform.position);
        }

        private void SyncCargoCenterOfGravity()
        {
            if (rolloverWinch == null && playerTruck != null)
            {
                rolloverWinch = playerTruck.GetComponent<TruckRolloverAndWinchController>();
            }
            if (rolloverWinch != null)
            {
                float cog = RolloverAndRecoverySimulation.ResolveActiveCargoCogMeters(ActiveContract, ActiveContractState);
                rolloverWinch.SetCargoCenterOfGravity(cog);
            }
        }

        private DockBayTrigger FindDockById(string dockId)
        {
            if (dockBays == null || string.IsNullOrEmpty(dockId)) return null;
            for (int i = 0; i < dockBays.Length; i++)
            {
                if (dockBays[i] != null && string.Equals(dockBays[i].DockId, dockId, StringComparison.Ordinal))
                {
                    return dockBays[i];
                }
            }
            return null;
        }

        private void Update()
        {
            if (_toastTimer > 0f) _toastTimer -= Time.deltaTime;
            if (_economy == null || _economy.ActiveContract == null || playerTruck == null) return;

            VocationalContract contract = _economy.ActiveContract;
            bool isStraightTruck = playerTruck.BuildConfig != null && playerTruck.BuildConfig.IsStraightTruckUpfit;
            bool isTrailerAttached = activeTrailer != null && activeTrailer.IsAttached;
            bool requireTrailer = contract.RequiresTrailer && !isStraightTruck;

            // PHASE A: PICKUP — Driver must couple trailer (if required) and stop inside the assigned pickup dock
            if (_economy.ActiveContractState == ContractLifecycleState.AssignedAwaitingPickup)
            {
                if (_activePickupDockBay == null) return;
                _activeDockAlignment = _activePickupDockBay.EvaluateRig(playerTruck, activeTrailer, requireTrailer);

                if (_activeDockAlignment.IsValidToComplete)
                {
                    if (_economy.TryConfirmPickup(_activePickupDockBay.DockId, isTrailerAttached, isStraightTruck, out _))
                    {
                        if (activeTrailer != null && !isStraightTruck && contract.RequiresTrailer)
                        {
                            activeTrailer.ConfigureForTrailerAndCargo(
                                contract.TrailerType,
                                contract.CargoMassKg,
                                contract.CargoCenterOfGravityHeightMeters);
                        }

                        SyncCargoCenterOfGravity();
                        _activeDockAlignment = default;
                        string deliveryName = _activeDeliveryDockBay != null ? _activeDeliveryDockBay.DepotName : contract.DeliveryZone;
                        ShowToast($"LOADED! {contract.Title} ({contract.CargoMassKg / 1000f:0.0}t) -> Deliver to {deliveryName}", 5.5f);
                        OnContractStateChanged?.Invoke(contract, _economy.ActiveContractState);
                    }
                }
                return;
            }

            // PHASE B: DELIVERY — Only eligible once LoadedEnRoute, with required trailer coupled, at exact DeliveryDockId
            if (_economy.ActiveContractState == ContractLifecycleState.LoadedEnRoute)
            {
                if (_activeDeliveryDockBay == null) return;
                _activeDockAlignment = _activeDeliveryDockBay.EvaluateRig(playerTruck, activeTrailer, requireTrailer);

                if (_activeDockAlignment.IsValidToComplete)
                {
                    float cargoDamage = damageController != null
                        ? damageController.CargoDamage
                        : (activeTrailer != null && activeTrailer.IsAttached ? activeTrailer.CargoDamageNormalized : 0f);
                    float wetness = WeatherManager.Instance != null ? WeatherManager.Instance.Wetness : 0f;

                    if (_economy.TryCompleteActiveContract(
                        _activeDeliveryDockBay.DockId,
                        isTrailerAttached,
                        isStraightTruck,
                        cargoDamage,
                        wetness,
                        out ContractCompletionResult result,
                        out _,
                        _activeDockAlignment.DifficultyPayoutBonusRate))
                    {
                        // Unload cargo weight from trailer after delivery
                        if (activeTrailer != null && !isStraightTruck && contract.RequiresTrailer)
                        {
                            activeTrailer.ConfigureForTrailerAndCargo(
                                contract.TrailerType,
                                0f,
                                RolloverAndRecoverySimulation.UnloadedCenterOfGravityMeters);
                        }

                        SyncCargoCenterOfGravity();
                        _activeDockAlignment = default;

                        string debtSuffix = result.WreckerDebtDeducted > 0
                            ? $" | Wrecker Tab -${result.WreckerDebtDeducted:N0}"
                            : string.Empty;
                        ShowToast(
                            $"DELIVERED! +${result.NetCashCredited:N0} (Dock Bonus +${result.BackingBonus:N0} | Storm +${result.StormBonus:N0}{debtSuffix}) — Tap NEXT LOAD",
                            6.5f);

                        OnContractCompleted?.Invoke(result);
                        OnContractStateChanged?.Invoke(null, _economy.ActiveContractState);
                        // Do NOT auto-start the next contract while still parked at the dock!
                    }
                }
            }
        }
    }
}
