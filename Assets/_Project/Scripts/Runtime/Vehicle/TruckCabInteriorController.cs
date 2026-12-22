using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Vehicle
{
    /// <summary>
    /// Animates the first-person American semi-truck cab interior: steering wheel rotation,
    /// analog speedometer, tachometer RPM, fuel & air-pressure needles, warning indicator lamps,
    /// windshield wipers, and customizable dash trim (Classic Woodgrain, Modern Dark, Work-Spec Matte).
    /// </summary>
    public class TruckCabInteriorController : MonoBehaviour
    {
        [Header("Interactive Cab Parts")]
        [SerializeField] private TruckController truck;
        [SerializeField] private Transform steeringWheelMesh;
        [SerializeField] private Transform speedoNeedle;
        [SerializeField] private Transform rpmNeedle;
        [SerializeField] private Transform fuelNeedle;
        [SerializeField] private Transform leftWiperArm;
        [SerializeField] private Transform rightWiperArm;

        [Header("Customizable Dash Trim")]
        [SerializeField] private Renderer[] dashTrimRenderers;
        [SerializeField] private Renderer lowFuelLampRenderer;
        [SerializeField] private Renderer diffLockLampRenderer;
        [SerializeField] private Renderer jakeLampRenderer;

        private float _wiperPhase;
        private Material _dashMat;
        private Material _lampOffMat;
        private Material _lampAmberMat;
        private Material _lampRedMat;

        public void ConfigureRuntimeCab(
            TruckController ownerTruck,
            Transform steeringWheel,
            Transform speedNeedle,
            Transform tachNeedle,
            Transform fuelGaugeNeedle,
            Transform wiperL,
            Transform wiperR,
            Renderer[] dashTrim,
            Renderer lowFuelLamp = null,
            Renderer diffLamp = null,
            Renderer jakeLamp = null)
        {
            truck = ownerTruck;
            steeringWheelMesh = steeringWheel;
            speedoNeedle = speedNeedle;
            rpmNeedle = tachNeedle;
            fuelNeedle = fuelGaugeNeedle;
            leftWiperArm = wiperL;
            rightWiperArm = wiperR;
            dashTrimRenderers = dashTrim;
            lowFuelLampRenderer = lowFuelLamp;
            diffLockLampRenderer = diffLamp;
            jakeLampRenderer = jakeLamp;
            EnsureMaterials();
        }

        public void ApplyInteriorDashStyle(TruckBuildConfig config)
        {
            if (config == null || dashTrimRenderers == null) return;
            EnsureMaterials();

            // Match interior dash look to truck class and heritage
            Color dashColor;
            float smoothness;
            if (config.DutyClass == TruckDutyClass.SevereVocational)
            {
                // Rugged dark matte work-spec switch-bank dashboard
                dashColor = new Color(0.14f, 0.15f, 0.16f);
                smoothness = 0.25f;
            }
            else if (config.ChassisId == TruckChassisId.Peterman389 ||
                     config.ChassisId == TruckChassisId.KenwayW900L ||
                     config.ChassisId == TruckChassisId.FreightMasterClassicXL)
            {
                // Classic American rosewood / walnut woodgrain dash panel
                dashColor = new Color(0.36f, 0.18f, 0.08f);
                smoothness = 0.78f;
            }
            else
            {
                // Modern charcoal brushed aluminum dash (W990, 589, 49X Highway)
                dashColor = new Color(0.18f, 0.20f, 0.23f);
                smoothness = 0.58f;
            }

            if (_dashMat.HasProperty("_BaseColor")) _dashMat.SetColor("_BaseColor", dashColor);
            if (_dashMat.HasProperty("_Color")) _dashMat.SetColor("_Color", dashColor);
            if (_dashMat.HasProperty("_Smoothness")) _dashMat.SetFloat("_Smoothness", smoothness);

            for (int i = 0; i < dashTrimRenderers.Length; i++)
            {
                if (dashTrimRenderers[i] != null) dashTrimRenderers[i].sharedMaterial = _dashMat;
            }
        }

        private void Update()
        {
            if (truck == null) return;

            // Rotate physical cab steering wheel realistically (±450 degrees)
            if (steeringWheelMesh != null)
            {
                steeringWheelMesh.localRotation = Quaternion.Euler(22f, 0f, -truck.SmoothedSteer * 450f);
            }

            // Analog Speedometer (0..85 MPH across 240° sweep)
            if (speedoNeedle != null)
            {
                float speedNorm = Mathf.Clamp01(truck.Telemetry.SpeedMph / 85f);
                speedoNeedle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(120f, -120f, speedNorm));
            }

            // Analog Tachometer (600..2400 RPM)
            if (rpmNeedle != null)
            {
                float rpmNorm = Mathf.Clamp01((truck.Telemetry.EngineRpm - 500f) / 1900f);
                rpmNeedle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(120f, -120f, rpmNorm));
            }

            // Analog Diesel Fuel Gauge (E..F)
            if (fuelNeedle != null)
            {
                fuelNeedle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(70f, -70f, truck.FuelNormalized));
            }

            // Windshield Wipers sweep
            if (leftWiperArm != null || rightWiperArm != null)
            {
                if (truck.WipersOn)
                {
                    _wiperPhase += Time.deltaTime * 4.2f;
                }
                else
                {
                    _wiperPhase = Mathf.MoveTowards(_wiperPhase, 0f, Time.deltaTime * 5f);
                }

                float angle = truck.WipersOn ? Mathf.Sin(_wiperPhase) * 38f : 0f;
                if (leftWiperArm != null) leftWiperArm.localRotation = Quaternion.Euler(0f, 0f, angle);
                if (rightWiperArm != null) rightWiperArm.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            // Dash warning & assist lamps
            if (_lampOffMat != null)
            {
                SetLamp(lowFuelLampRenderer, truck.IsLowFuel ? _lampRedMat : _lampOffMat);
                SetLamp(diffLockLampRenderer, truck.DiffLockEngaged ? _lampAmberMat : _lampOffMat);
                SetLamp(jakeLampRenderer, truck.Telemetry.JakeBrakeActiveIntensity > 0.1f ? _lampAmberMat : _lampOffMat);
            }
        }

        private void EnsureMaterials()
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null) unlit = Shader.Find("Unlit/Color");

            if (_dashMat == null) _dashMat = new Material(lit);
            if (_lampOffMat == null)
            {
                _lampOffMat = new Material(unlit);
                SetColor(_lampOffMat, new Color(0.12f, 0.12f, 0.12f));
            }
            if (_lampAmberMat == null)
            {
                _lampAmberMat = new Material(unlit);
                SetColor(_lampAmberMat, new Color(1.0f, 0.68f, 0.08f));
            }
            if (_lampRedMat == null)
            {
                _lampRedMat = new Material(unlit);
                SetColor(_lampRedMat, new Color(0.95f, 0.12f, 0.12f));
            }
        }

        private static void SetLamp(Renderer r, Material mat)
        {
            if (r != null && mat != null) r.sharedMaterial = mat;
        }

        private static void SetColor(Material mat, Color color)
        {
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        }
    }
}
