using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;
using AmericanDiesel.Runtime.Gameplay;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace AmericanDiesel.Runtime.Input
{
    public enum TabletSteerMode
    {
        VirtualWheel = 0,
        TouchButtons = 1,
        TiltGyro = 2
    }

    /// <summary>
    /// Unified Android Tablet Touch + Bluetooth Gamepad + Desktop Keyboard input router.
    /// Feeds steering, analog-style gas/brake pedals, trolley spike brake, gears, and vocational toggles to TruckController.
    /// </summary>
    public class TabletInputManager : MonoBehaviour
    {
        [SerializeField] private TruckController truck;
        [SerializeField] private TabletSteerMode steerMode = TabletSteerMode.VirtualWheel;
        [SerializeField] private float tiltSensitivity = 2.1f;

        // Touch HUD inputs updated every frame by TabletHudController
        private float _touchSteer;
        private float _touchThrottle;
        private float _touchBrake;
        private bool _touchTrolleyBrake;

        public TabletSteerMode SteerMode => steerMode;
        public float ActiveSteer { get; private set; }
        public float ActiveThrottle { get; private set; }
        public float ActiveBrake { get; private set; }
        public bool TrolleySpikeBrakeHeld { get; private set; }

        public void BindTruck(TruckController targetTruck)
        {
            truck = targetTruck;
        }

        public void SetSteerMode(TabletSteerMode mode) => steerMode = mode;

        public void CycleSteerMode()
        {
            steerMode = (TabletSteerMode)(((int)steerMode + 1) % 3);
        }

        public void SetTouchInputs(float steer, float throttle, float brake, bool trolleyBrake)
        {
            _touchSteer = Mathf.Clamp(steer, -1f, 1f);
            _touchThrottle = Mathf.Clamp01(throttle);
            _touchBrake = Mathf.Clamp01(brake);
            _touchTrolleyBrake = trolleyBrake;
        }

        private void Update()
        {
            if (truck == null) return;

            float steer = _touchSteer;
            float throttle = _touchThrottle;
            float brake = _touchBrake;
            bool trolley = _touchTrolleyBrake;

            // Optional Tablet Tilt steering
            if (steerMode == TabletSteerMode.TiltGyro && Mathf.Abs(_touchSteer) < 0.01f)
            {
                Vector3 accel = UnityEngine.Input.acceleration;
                if (accel.sqrMagnitude > 0.01f)
                {
                    steer = Mathf.Clamp(accel.x * tiltSensitivity, -1f, 1f);
                }
            }

            // Desktop / Unity Editor keyboard testing (WASD + Arrows + Space + Vocational shortcuts)
            float keySteer = UnityEngine.Input.GetAxis("Horizontal");
            float keyVertical = UnityEngine.Input.GetAxis("Vertical");
            if (Mathf.Abs(keySteer) > 0.05f) steer = keySteer;
            if (keyVertical > 0.05f) throttle = Mathf.Max(throttle, keyVertical);
            if (keyVertical < -0.05f) brake = Mathf.Max(brake, -keyVertical);
            if (UnityEngine.Input.GetKey(KeyCode.Space)) brake = 1f;
            if (UnityEngine.Input.GetKey(KeyCode.B)) trolley = true;

            if (UnityEngine.Input.GetKeyDown(KeyCode.P)) truck.ToggleParkingBrake();
            if (UnityEngine.Input.GetKeyDown(KeyCode.J)) truck.ToggleJakeBrake();
            if (UnityEngine.Input.GetKeyDown(KeyCode.K)) truck.ToggleDiffLock();
            if (UnityEngine.Input.GetKeyDown(KeyCode.X)) truck.ToggleAwd6x6();
            if (UnityEngine.Input.GetKeyDown(KeyCode.L)) truck.ToggleHeadlights();
            if (UnityEngine.Input.GetKeyDown(KeyCode.W) && UnityEngine.Input.GetKey(KeyCode.LeftShift)) truck.ToggleWipers();
            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha1)) truck.SetDriveMode(DriveMode.DriveAuto);
            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha2)) truck.SetDriveMode(DriveMode.LowRangeCrawler);
            if (UnityEngine.Input.GetKeyDown(KeyCode.R)) truck.SetDriveMode(DriveMode.Reverse);
            if (UnityEngine.Input.GetKeyDown(KeyCode.E)) truck.ShiftManualGear(+1);
            if (UnityEngine.Input.GetKeyDown(KeyCode.Q)) truck.ShiftManualGear(-1);

#if ENABLE_INPUT_SYSTEM
            // Native Bluetooth Gamepad support on Android Tablets (Xbox / PlayStation / Backbone)
            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                float padSteer = pad.leftStick.x.ReadValue();
                if (Mathf.Abs(padSteer) > 0.1f) steer = padSteer;
                float rt = pad.rightTrigger.ReadValue();
                float lt = pad.leftTrigger.ReadValue();
                if (rt > 0.05f) throttle = Mathf.Max(throttle, rt);
                if (lt > 0.05f) brake = Mathf.Max(brake, lt);
                if (pad.leftShoulder.isPressed) trolley = true;
                if (pad.buttonNorth.wasPressedThisFrame) truck.ToggleDiffLock();
                if (pad.buttonWest.wasPressedThisFrame) truck.ToggleAwd6x6();
                if (pad.buttonEast.wasPressedThisFrame) truck.ToggleParkingBrake();
            }
#endif

            ActiveSteer = steer;
            ActiveThrottle = throttle;
            ActiveBrake = brake;
            TrolleySpikeBrakeHeld = trolley;

            truck.SetDriverInputs(steer, throttle, brake);
        }
    }
}
