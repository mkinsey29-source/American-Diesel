using System;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.CameraSystem;
using AmericanDiesel.Runtime.Input;

namespace AmericanDiesel.Runtime.Character
{
    /// <summary>
    /// Coordinates smooth transitions between driving inside a semi-truck cab and walking
    /// on foot around the Company HQ Yard, Dispatch Office, and Drive-In Customization Shop.
    /// </summary>
    public class CabEntryExitController : MonoBehaviour
    {
        [SerializeField] private TruckController activeTruck;
        [SerializeField] private FirstPersonDriverController walkingDriver;
        [SerializeField] private TruckCameraRig truckCameraRig;
        [SerializeField] private TabletInputManager truckInputManager;
        [SerializeField] private Camera mainCamera;

        private bool _isOnFoot;

        public bool IsOnFoot => _isOnFoot;
        public TruckController ActiveTruck => activeTruck;
        public FirstPersonDriverController WalkingDriver => walkingDriver;

        public event Action<bool> OnWalkingModeChanged;

        public void Configure(
            TruckController truck,
            FirstPersonDriverController driver,
            TruckCameraRig camRig,
            TabletInputManager inputMgr,
            Camera cam)
        {
            activeTruck = truck;
            walkingDriver = driver;
            truckCameraRig = camRig;
            truckInputManager = inputMgr;
            mainCamera = cam;

            if (walkingDriver != null) walkingDriver.Deactivate();
            _isOnFoot = false;
        }

        public bool CanExitCab(out string reason)
        {
            reason = string.Empty;
            if (_isOnFoot || activeTruck == null) return false;
            if (activeTruck.Telemetry.SpeedMph > 2.0f)
            {
                reason = "Come to a full stop before stepping out of the cab.";
                return false;
            }
            return true;
        }

        public bool TryExitCab()
        {
            if (!CanExitCab(out _)) return false;

            // Safely engage tractor parking brake when stepping out!
            if (!activeTruck.ParkingBrake) activeTruck.ToggleParkingBrake();
            activeTruck.SetDriverInputs(0f, 0f, 0f);

            if (truckInputManager != null) truckInputManager.enabled = false;
            if (truckCameraRig != null)
            {
                if (truckCameraRig.CurrentMode == TruckCameraMode.ShowTruckPhotoCam)
                {
                    truckCameraRig.SetCameraMode(TruckCameraMode.CabFirstPerson);
                }
                truckCameraRig.enabled = false;
            }
            if (Time.timeScale == 0f) Time.timeScale = 1f;

            // Spawn driver cleanly beside the driver-side cab steps facing the rig/yard
            Vector3 exitPos = activeTruck.transform.TransformPoint(new Vector3(-2.35f, 0.15f, 0.35f));
            Quaternion exitRot = Quaternion.LookRotation(activeTruck.transform.forward, Vector3.up);

            _isOnFoot = true;
            if (walkingDriver != null)
            {
                walkingDriver.ActivateAt(exitPos, exitRot, mainCamera);
            }

            OnWalkingModeChanged?.Invoke(true);
            return true;
        }

        public void EnterCab(TruckController targetTruck = null)
        {
            if (targetTruck != null) activeTruck = targetTruck;
            if (activeTruck == null) return;

            if (walkingDriver != null) walkingDriver.Deactivate();
            if (truckCameraRig != null)
            {
                truckCameraRig.enabled = true;
                truckCameraRig.SetCameraMode(TruckCameraMode.CabFirstPerson);
            }
            if (truckInputManager != null)
            {
                truckInputManager.BindTruck(activeTruck);
                truckInputManager.enabled = true;
            }

            _isOnFoot = false;
            OnWalkingModeChanged?.Invoke(false);
        }

        private void Update()
        {
            // Desktop / Steam PC convenience shortcut: F to Exit/Enter Cab
            if (UnityEngine.Input.GetKeyDown(KeyCode.F))
            {
                if (!_isOnFoot)
                {
                    TryExitCab();
                }
                else if (walkingDriver != null &&
                         walkingDriver.FocusedTerminal != null &&
                         walkingDriver.FocusedTerminal.TerminalType == HqTerminalType.TruckCabDoor)
                {
                    EnterCab();
                }
            }
        }
    }
}
