using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Vehicle
{
    /// <summary>
    /// Articulated semi-trailer controller supporting Dry Vans, 53' Reefers, Log Bunks,
    /// Quarry End-Dumps, Fuel Tankers, and Extra-Long Multi-Axle Heavy Haul RGN rigs
    /// (with Jeep Dolly, Rear Booster Axle, Oversize Banners, and wide-turn off-tracking).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TrailerHitchController : MonoBehaviour
    {
        [Header("Trailer Setup")]
        [SerializeField] private Transform kingpinAnchor;
        [SerializeField] private WheelCollider[] trailerWheels;
        [SerializeField] private Transform[] trailerWheelVisuals;
        [SerializeField] private float maxTrailerBrakeTorque = 10500f;

        [Header("Visual Cargo & Variant Groups")]
        [SerializeField] private GameObject dryVanBodyGroup;
        [SerializeField] private GameObject reeferUnitGroup;
        [SerializeField] private GameObject logBunkCargoGroup;
        [SerializeField] private GameObject endDumpBodyGroup;
        [SerializeField] private GameObject heavyHaulDeckGroup;
        [SerializeField] private GameObject heavyHaulOversizeBanners;
        [SerializeField] private GameObject heavyHaulJeepAndBoosterVisuals;
        [SerializeField] private GameObject tankerBodyGroup;

        private Rigidbody _trailerRb;
        private ConfigurableJoint _hitchJoint;
        private TruckController _attachedTruck;
        private TrailerSpec _activeSpec;
        private float _accumulatedDamage;

        public bool IsAttached => _attachedTruck != null && _hitchJoint != null;
        public float CargoDamageNormalized => Mathf.Clamp01(_accumulatedDamage);
        public TrailerSpec ActiveSpec => _activeSpec;

        private void Awake()
        {
            _trailerRb = GetComponent<Rigidbody>();
            _trailerRb.mass = 6800f;
            _trailerRb.linearDamping = 0.04f;
            _trailerRb.angularDamping = 0.5f;
        }

        public void ConfigureRuntimeParts(
            Transform kingpin,
            WheelCollider[] wheels,
            Transform[] wheelVisuals,
            GameObject dryVan = null,
            GameObject reeferUnit = null,
            GameObject logCargo = null,
            GameObject endDump = null,
            GameObject heavyDeck = null,
            GameObject oversizeBanners = null,
            GameObject jeepAndBooster = null,
            GameObject tanker = null)
        {
            kingpinAnchor = kingpin;
            trailerWheels = wheels;
            trailerWheelVisuals = wheelVisuals;
            dryVanBodyGroup = dryVan;
            reeferUnitGroup = reeferUnit;
            logBunkCargoGroup = logCargo;
            endDumpBodyGroup = endDump;
            heavyHaulDeckGroup = heavyDeck;
            heavyHaulOversizeBanners = oversizeBanners;
            heavyHaulJeepAndBoosterVisuals = jeepAndBooster;
            tankerBodyGroup = tanker;
        }

        public void ConfigureForTrailerAndCargo(TrailerType trailerType, float cargoMassKg, float centerOfGravityHeightMeters)
        {
            if (_trailerRb == null) _trailerRb = GetComponent<Rigidbody>();
            _activeSpec = TrailerSpec.GetSpec(trailerType);

            _trailerRb.mass = Mathf.Max(4000f, _activeSpec.EmptyMassKg + Mathf.Max(0f, cargoMassKg));
            float rearBiasZ = _activeSpec.Type == TrailerType.MultiAxleHeavyHaulRgn ? -4.2f : -1.2f;
            _trailerRb.centerOfMass = new Vector3(0f, Mathf.Clamp(centerOfGravityHeightMeters * 0.55f, 0.75f, 1.85f), rearBiasZ);
            _accumulatedDamage = 0f;

            // Toggle visual trailer variant meshes
            SetActiveSafe(dryVanBodyGroup, trailerType == TrailerType.DryVan53 || trailerType == TrailerType.Reefer53);
            SetActiveSafe(reeferUnitGroup, trailerType == TrailerType.Reefer53);
            SetActiveSafe(logBunkCargoGroup, trailerType == TrailerType.LogBunkTrailer);
            SetActiveSafe(endDumpBodyGroup, trailerType == TrailerType.EndDumpTrailer);
            SetActiveSafe(heavyHaulDeckGroup, trailerType == TrailerType.TriAxleLowboy || trailerType == TrailerType.MultiAxleHeavyHaulRgn || trailerType == TrailerType.Flatbed48);
            SetActiveSafe(heavyHaulOversizeBanners, _activeSpec.RequiresOversizeBanner);
            SetActiveSafe(heavyHaulJeepAndBoosterVisuals, _activeSpec.HasJeepDolly || _activeSpec.HasRearBoosterAxle);
            SetActiveSafe(tankerBodyGroup, trailerType == TrailerType.FuelTanker);

            // Adjust kingpin longitudinal offset for extreme-length Heavy Haul rigs so off-tracking is genuinely wider!
            if (kingpinAnchor != null)
            {
                float kingpinZ = trailerType == TrailerType.MultiAxleHeavyHaulRgn ? 9.8f : 5.4f;
                kingpinAnchor.localPosition = new Vector3(0f, 1.2f, kingpinZ);
            }
        }

        public void AttachToTruck(TruckController truck, Transform fifthWheelPivot)
        {
            if (truck == null || fifthWheelPivot == null) return;
            Detach();

            _attachedTruck = truck;
            if (_trailerRb == null) _trailerRb = GetComponent<Rigidbody>();

            Vector3 localKingpin = kingpinAnchor != null
                ? transform.InverseTransformPoint(kingpinAnchor.position)
                : new Vector3(0f, 1.2f, 5.4f);

            transform.rotation = truck.transform.rotation;
            transform.position = fifthWheelPivot.position - transform.TransformVector(localKingpin);

            _hitchJoint = gameObject.AddComponent<ConfigurableJoint>();
            _hitchJoint.connectedBody = truck.Body;
            _hitchJoint.autoConfigureConnectedAnchor = false;
            _hitchJoint.anchor = localKingpin;
            _hitchJoint.connectedAnchor = truck.transform.InverseTransformPoint(fifthWheelPivot.position);

            _hitchJoint.xMotion = ConfigurableJointMotion.Locked;
            _hitchJoint.yMotion = ConfigurableJointMotion.Locked;
            _hitchJoint.zMotion = ConfigurableJointMotion.Locked;

            _hitchJoint.angularXMotion = ConfigurableJointMotion.Limited;
            _hitchJoint.angularYMotion = ConfigurableJointMotion.Limited;
            _hitchJoint.angularZMotion = ConfigurableJointMotion.Limited;

            _hitchJoint.lowAngularXLimit = new SoftJointLimit { limit = -16f };
            _hitchJoint.highAngularXLimit = new SoftJointLimit { limit = 16f };
            _hitchJoint.angularYLimit = new SoftJointLimit { limit = 78f };
            _hitchJoint.angularZLimit = new SoftJointLimit { limit = 10f };
        }

        public void Detach()
        {
            if (_hitchJoint != null)
            {
                Destroy(_hitchJoint);
                _hitchJoint = null;
            }
            _attachedTruck = null;
        }

        private void FixedUpdate()
        {
            if (trailerWheels == null) return;

            float appliedBrake;
            if (!IsAttached)
            {
                appliedBrake = maxTrailerBrakeTorque * 1.4f;
            }
            else if (_attachedTruck.ParkingBrake)
            {
                appliedBrake = maxTrailerBrakeTorque * 1.25f;
            }
            else
            {
                float normalizedTractorBrake = Mathf.Clamp01(_attachedTruck.Telemetry.TotalServiceBrakeTorqueNm / 16500f);
                appliedBrake = normalizedTractorBrake * maxTrailerBrakeTorque;
            }

            for (int i = 0; i < trailerWheels.Length; i++)
            {
                WheelCollider wc = trailerWheels[i];
                if (wc == null) continue;
                wc.brakeTorque = appliedBrake;
                wc.motorTorque = 0f;

                if (trailerWheelVisuals != null && i < trailerWheelVisuals.Length && trailerWheelVisuals[i] != null)
                {
                    wc.GetWorldPose(out Vector3 pos, out Quaternion rot);
                    trailerWheelVisuals[i].position = pos;
                    trailerWheelVisuals[i].rotation = rot;
                }
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            float impact = collision.relativeVelocity.magnitude;
            if (impact > 4.5f)
            {
                _accumulatedDamage = Mathf.Clamp01(_accumulatedDamage + (impact - 4.5f) * 0.035f);
            }
        }

        private static void SetActiveSafe(GameObject go, bool active)
        {
            if (go != null) go.SetActive(active);
        }
    }
}
