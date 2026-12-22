using UnityEngine;
using AmericanDiesel.Runtime.Vehicle;

namespace AmericanDiesel.Runtime.CameraSystem
{
    public enum TruckCameraMode
    {
        CabFirstPerson = 0,     // Inside driver seat with full dash, wheel, and live side mirrors
        LongHoodCam = 1,        // Looking over the classic long nose & stacks
        ChaseOrbitCam = 2,      // Smooth exterior chase + touch-drag orbit
        HeavyHaulAxleCheck = 3, // Wide-angle side-rear view to judge oversize trailer turns in town
        ShowTruckPhotoCam = 4   // Low free-orbit showcase camera
    }

    /// <summary>
    /// 5-mode Android tablet camera rig seamlessly switching between First-Person Cab
    /// (with live side mirrors), Long-Hood, Chase Orbit, Heavy-Haul Wide-Turn Check, and Show-Truck Photo mode.
    /// </summary>
    public class TruckCameraRig : MonoBehaviour
    {
        [SerializeField] private Camera mainCamera;
        [SerializeField] private TruckController targetTruck;
        [SerializeField] private TruckMirrorRig mirrorRig;
        [SerializeField] private PhotoModeStudioController photoStudio;
        [SerializeField] private Transform cabEyeAnchor;
        [SerializeField] private Transform hoodCamAnchor;
        [SerializeField] private TruckCameraMode currentMode = TruckCameraMode.CabFirstPerson;

        [Header("Chase & Orbit Tuning")]
        [SerializeField] private float chaseDistance = 12.5f;
        [SerializeField] private float chaseHeight = 4.6f;
        [SerializeField] private float followSmooth = 6.5f;

        private float _orbitYawOffset;
        private float _orbitPitch = 14f;
        private float _cabLookYaw;

        public TruckCameraMode CurrentMode => currentMode;

        public void Configure(
            Camera cam,
            TruckController truck,
            TruckMirrorRig mirrors,
            Transform cabAnchor,
            Transform hoodAnchor,
            PhotoModeStudioController studio = null)
        {
            mainCamera = cam;
            targetTruck = truck;
            mirrorRig = mirrors;
            photoStudio = studio;
            cabEyeAnchor = cabAnchor;
            hoodCamAnchor = hoodAnchor;
            SetCameraMode(currentMode);
        }

        public void SetCameraMode(TruckCameraMode mode)
        {
            bool wasPhoto = currentMode == TruckCameraMode.ShowTruckPhotoCam;
            currentMode = mode;
            _orbitYawOffset = 0f;
            _cabLookYaw = 0f;

            if (photoStudio != null)
            {
                if (mode == TruckCameraMode.ShowTruckPhotoCam) photoStudio.EnterPhotoMode();
                else if (wasPhoto) photoStudio.ExitPhotoMode();
            }

            if (mainCamera != null && mode != TruckCameraMode.ShowTruckPhotoCam)
            {
                mainCamera.fieldOfView = mode == TruckCameraMode.CabFirstPerson ? 66f : 58f;
            }
        }

        public void CycleCameraMode()
        {
            int next = ((int)currentMode + 1) % 5;
            SetCameraMode((TruckCameraMode)next);
        }

        public void AddTouchLookDelta(Vector2 delta)
        {
            if (currentMode == TruckCameraMode.CabFirstPerson)
            {
                _cabLookYaw = Mathf.Clamp(_cabLookYaw + delta.x * 0.25f, -72f, 72f);
            }
            else if (currentMode == TruckCameraMode.ChaseOrbitCam || currentMode == TruckCameraMode.ShowTruckPhotoCam)
            {
                _orbitYawOffset += delta.x * 0.30f;
                _orbitPitch = Mathf.Clamp(_orbitPitch - delta.y * 0.20f, 4f, 48f);
            }
        }

        private void LateUpdate()
        {
            if (mainCamera == null || targetTruck == null) return;

            Transform t = targetTruck.transform;
            Transform camT = mainCamera.transform;

            if (mirrorRig != null && currentMode != TruckCameraMode.ShowTruckPhotoCam)
            {
                mirrorRig.SetMirrorsActive(currentMode == TruckCameraMode.CabFirstPerson || currentMode == TruckCameraMode.LongHoodCam);
            }

            switch (currentMode)
            {
                case TruckCameraMode.CabFirstPerson:
                    if (cabEyeAnchor != null)
                    {
                        camT.position = cabEyeAnchor.position;
                        camT.rotation = cabEyeAnchor.rotation * Quaternion.Euler(4f, _cabLookYaw, 0f);
                    }
                    else
                    {
                        camT.position = t.TransformPoint(new Vector3(-0.52f, 2.38f, 0.55f));
                        camT.rotation = t.rotation * Quaternion.Euler(4f, _cabLookYaw, 0f);
                    }
                    break;

                case TruckCameraMode.LongHoodCam:
                    if (hoodCamAnchor != null)
                    {
                        camT.position = hoodCamAnchor.position;
                        camT.rotation = hoodCamAnchor.rotation;
                    }
                    else
                    {
                        camT.position = t.TransformPoint(new Vector3(0f, 2.25f, 1.55f));
                        camT.rotation = t.rotation * Quaternion.Euler(6f, 0f, 0f);
                    }
                    break;

                case TruckCameraMode.HeavyHaulAxleCheck:
                    Vector3 axlePos = t.TransformPoint(new Vector3(4.8f, 4.4f, 2.5f));
                    camT.position = Vector3.Lerp(camT.position, axlePos, Time.deltaTime * followSmooth);
                    camT.LookAt(t.TransformPoint(new Vector3(0f, 1.4f, -8.5f)));
                    break;

                case TruckCameraMode.ShowTruckPhotoCam:
                    float photoYaw = _orbitYawOffset + Time.unscaledTime * 10f;
                    Quaternion photoRot = Quaternion.Euler(9f, t.eulerAngles.y + 145f + photoYaw, 0f);
                    Vector3 photoPos = t.position + Vector3.up * 1.85f - (photoRot * Vector3.forward) * 9.8f;
                    camT.position = Vector3.Lerp(camT.position, photoPos, Time.unscaledDeltaTime * 7f);
                    camT.LookAt(t.position + Vector3.up * 1.65f);
                    break;

                case TruckCameraMode.ChaseOrbitCam:
                default:
                    Quaternion orbitRot = Quaternion.Euler(_orbitPitch, t.eulerAngles.y + _orbitYawOffset, 0f);
                    Vector3 desiredPos = t.position + Vector3.up * chaseHeight - (orbitRot * Vector3.forward) * chaseDistance;
                    camT.position = Vector3.Lerp(camT.position, desiredPos, Time.deltaTime * followSmooth);
                    camT.LookAt(t.position + Vector3.up * 2.0f + t.forward * 2.5f);
                    break;
            }
        }
    }
}
