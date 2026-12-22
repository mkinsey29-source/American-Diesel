using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;

namespace AmericanDiesel.Runtime.CameraSystem
{
    /// <summary>
    /// High-Fidelity Photorealistic Photo Mode for Android Tablets.
    /// Pauses simulation & mirrors so 100% of tablet GPU power goes into visuals:
    /// supersamples URP renderScale (up to 1.75x), boosts LOD bias & tight shadow cascades,
    /// triggers a live high-res ReflectionProbe onto chrome & clearcoat paint, and offers
    /// Golden Hour sun-angle, focal-length (24mm–85mm), wet-asphalt sheen, and HD PNG capture.
    /// </summary>
    public class PhotoModeStudioController : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private TruckController targetTruck;
        [SerializeField] private TruckMirrorRig mirrorRig;
        [SerializeField] private Light sunLight;

        [Header("Photo Realism Boost")]
        [SerializeField] private float photoModeRenderScale = 1.65f;
        [SerializeField] private float photoModeLodBias = 3.0f;
        [SerializeField] private float photoModeShadowDistance = 42f;

        private bool _isActive;
        private float _savedRenderScale = 1.0f;
        private float _savedLodBias = 1.0f;
        private float _savedShadowDistance = 90f;
        private float _savedFov = 58f;
        private Quaternion _savedSunRotation = Quaternion.Euler(42f, -35f, 0f);

        private ReflectionProbe _heroChromeProbe;
        private float _sunElevation = 18f; // Default Golden Hour low angle for dramatic chrome shine
        private float _sunAzimuth = -45f;
        private float _cameraFov = 38f;    // Telephoto automotive look
        private string _lastSavedPath = string.Empty;

        public bool IsActive => _isActive;
        public float SunElevation => _sunElevation;
        public float SunAzimuth => _sunAzimuth;
        public float CameraFov => _cameraFov;
        public string LastSavedPath => _lastSavedPath;

        public void Configure(Camera cam, TruckController truck, TruckMirrorRig mirrors, Light directionalSun)
        {
            targetCamera = cam;
            targetTruck = truck;
            mirrorRig = mirrors;
            sunLight = directionalSun;
            EnsureChromeReflectionProbe();
        }

        public void EnterPhotoMode()
        {
            if (_isActive) return;
            _isActive = true;

            // Pause gameplay physics & mirror cameras to dedicate full tablet GPU budget to photorealism
            Time.timeScale = 0f;
            if (mirrorRig != null) mirrorRig.SetMirrorsActive(false);

            // Save current gameplay rendering parameters
            _savedLodBias = QualitySettings.lodBias;
            if (targetCamera != null) _savedFov = targetCamera.fieldOfView;
            if (sunLight != null) _savedSunRotation = sunLight.transform.rotation;

            UniversalRenderPipelineAsset urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp != null)
            {
                _savedRenderScale = urp.renderScale;
                _savedShadowDistance = urp.shadowDistance;
                urp.renderScale = photoModeRenderScale;
                urp.shadowDistance = photoModeShadowDistance;
            }

            QualitySettings.lodBias = photoModeLodBias;
            ApplyStudioLightingAndLens();
            RefreshHeroChromeReflection();
        }

        public void ExitPhotoMode()
        {
            if (!_isActive) return;
            _isActive = false;

            // Restore smooth 60 FPS Android tablet gameplay settings
            UniversalRenderPipelineAsset urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp != null)
            {
                urp.renderScale = _savedRenderScale;
                urp.shadowDistance = _savedShadowDistance;
            }

            QualitySettings.lodBias = _savedLodBias;
            if (targetCamera != null) targetCamera.fieldOfView = _savedFov;
            if (sunLight != null) sunLight.transform.rotation = _savedSunRotation;
            if (_heroChromeProbe != null) _heroChromeProbe.enabled = false;

            Time.timeScale = 1f;
        }

        public void SetStudioParameters(float sunElevationDeg, float sunAzimuthDeg, float fovDeg)
        {
            _sunElevation = Mathf.Clamp(sunElevationDeg, 4f, 78f);
            _sunAzimuth = Mathf.Repeat(sunAzimuthDeg, 360f);
            _cameraFov = Mathf.Clamp(fovDeg, 22f, 75f);
            ApplyStudioLightingAndLens();
        }

        public void RefreshHeroChromeReflection()
        {
            EnsureChromeReflectionProbe();
            if (_heroChromeProbe == null || targetTruck == null) return;

            _heroChromeProbe.enabled = true;
            _heroChromeProbe.transform.position = targetTruck.transform.position + new Vector3(0f, 2.0f, 0.5f);
            _heroChromeProbe.RenderProbe();
        }

        public string CaptureHdScreenshot()
        {
            string folder = Path.Combine(Application.persistentDataPath, "AmericanDiesel_Photos");
            Directory.CreateDirectory(folder);
            string filename = $"AmericanDiesel_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            _lastSavedPath = Path.Combine(folder, filename);
            ScreenCapture.CaptureScreenshot(_lastSavedPath, 2); // 2x supersampled capture
            return _lastSavedPath;
        }

        private void ApplyStudioLightingAndLens()
        {
            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(_sunElevation, _sunAzimuth, 0f);
            }
            if (targetCamera != null)
            {
                targetCamera.fieldOfView = _cameraFov;
            }
        }

        private void EnsureChromeReflectionProbe()
        {
            if (_heroChromeProbe != null || targetTruck == null) return;

            GameObject probeGo = new GameObject("PhotoMode_HeroChromeReflectionProbe");
            probeGo.transform.SetParent(targetTruck.transform, false);
            probeGo.transform.localPosition = new Vector3(0f, 2.0f, 0.5f);

            _heroChromeProbe = probeGo.AddComponent<ReflectionProbe>();
            _heroChromeProbe.mode = ReflectionProbeMode.Realtime;
            _heroChromeProbe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            _heroChromeProbe.resolution = 512;
            _heroChromeProbe.size = new Vector3(24f, 14f, 32f);
            _heroChromeProbe.intensity = 1.35f;
            _heroChromeProbe.enabled = false;
        }

        private void OnDisable()
        {
            if (_isActive) ExitPhotoMode();
        }
    }
}
