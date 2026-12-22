using UnityEngine;

namespace AmericanDiesel.Runtime.Traffic
{
    public enum TrafficVehicleClass
    {
        CitySedan = 0,
        PickupTruck = 1,
        LocalBoxVan = 2,
        CitySuv = 3
    }

    /// <summary>
    /// Believable Harbor City AI traffic vehicle that obeys lane waypoints, stops cleanly for
    /// 4-way red lights, yields when the player's semi or oversize RGN trailer swings across lanes
    /// or backs into an urban dock, and illuminates brake lights when slowing.
    /// </summary>
    public class AiTrafficVehicle : MonoBehaviour
    {
        [SerializeField] private TrafficVehicleClass vehicleClass = TrafficVehicleClass.CitySedan;
        [SerializeField] private float cruiseSpeedMps = 12.5f; // ~28 MPH city boulevard
        [SerializeField] private float accelerationMps2 = 4.5f;
        [SerializeField] private float brakingMps2 = 9.5f;
        [SerializeField] private float sensorRangeMeters = 14.5f;
        [SerializeField] private Renderer brakeLightRenderer;

        private Vector3[] _laneWaypoints;
        private TrafficLightIntersection[] _intersections;
        private int _waypointIndex;
        private float _currentSpeedMps;
        private Material _brakeOffMat;
        private Material _brakeOnMat;

        public string DisplayLabel => vehicleClass switch
        {
            TrafficVehicleClass.PickupTruck => "Traffic Pickup Truck",
            TrafficVehicleClass.LocalBoxVan => "City Delivery Van",
            TrafficVehicleClass.CitySuv => "Traffic SUV",
            _ => "Traffic Sedan"
        };

        public void Initialize(
            TrafficVehicleClass vClass,
            Vector3[] loopWaypoints,
            TrafficLightIntersection[] signals,
            float targetSpeedMps,
            Renderer brakeLamp = null,
            int startIndex = 0)
        {
            vehicleClass = vClass;
            _laneWaypoints = loopWaypoints;
            _intersections = signals;
            cruiseSpeedMps = Mathf.Max(5f, targetSpeedMps);
            brakeLightRenderer = brakeLamp;

            if (_laneWaypoints != null && _laneWaypoints.Length > 1)
            {
                _waypointIndex = ((startIndex % _laneWaypoints.Length) + _laneWaypoints.Length) % _laneWaypoints.Length;
                transform.position = _laneWaypoints[_waypointIndex];
                int nextIdx = (_waypointIndex + 1) % _laneWaypoints.Length;
                Vector3 dir = _laneWaypoints[nextIdx] - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir.normalized);
                _waypointIndex = nextIdx;
            }

            EnsureBrakeMaterials();
        }

        private void Update()
        {
            if (_laneWaypoints == null || _laneWaypoints.Length < 2) return;

            Vector3 target = _laneWaypoints[_waypointIndex];
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;
            float distToWp = toTarget.magnitude;

            if (distToWp < 2.2f)
            {
                _waypointIndex = (_waypointIndex + 1) % _laneWaypoints.Length;
                target = _laneWaypoints[_waypointIndex];
                toTarget = target - transform.position;
                toTarget.y = 0f;
            }

            Vector3 desiredDir = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized : transform.forward;
            float targetSpeed = cruiseSpeedMps;

            // 1. Check red/yellow traffic signals ahead before entering intersection box
            if (ShouldStopForTrafficLight(desiredDir))
            {
                targetSpeed = 0f;
            }

            // 2. Check for player truck, swinging RGN trailer, or lead AI vehicle directly ahead
            if (targetSpeed > 0f && CheckObstacleAhead(out float obstacleDist))
            {
                if (obstacleDist < 6.5f) targetSpeed = 0f;
                else targetSpeed = Mathf.Min(targetSpeed, cruiseSpeedMps * ((obstacleDist - 6.5f) / (sensorRangeMeters - 6.5f)));
            }

            // 3. Smooth acceleration / braking
            bool isBraking = targetSpeed < _currentSpeedMps - 0.4f || targetSpeed < 0.2f;
            float rate = isBraking ? brakingMps2 : accelerationMps2;
            _currentSpeedMps = Mathf.MoveTowards(_currentSpeedMps, targetSpeed, rate * Time.deltaTime);

            if (_currentSpeedMps > 0.05f)
            {
                Quaternion desiredRot = Quaternion.LookRotation(desiredDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * 5.2f);
                transform.position += transform.forward * (_currentSpeedMps * Time.deltaTime);
            }

            if (brakeLightRenderer != null && _brakeOffMat != null)
            {
                brakeLightRenderer.sharedMaterial = isBraking ? _brakeOnMat : _brakeOffMat;
            }
        }

        private bool ShouldStopForTrafficLight(Vector3 forwardDir)
        {
            if (_intersections == null) return false;

            for (int i = 0; i < _intersections.Length; i++)
            {
                TrafficLightIntersection sig = _intersections[i];
                if (sig == null) continue;

                Vector3 toCenter = sig.transform.position - transform.position;
                toCenter.y = 0f;
                float dist = toCenter.magnitude;

                // Stop cleanly right at the stop bar (between 10m and 21m before intersection center, only while approaching)
                if (dist > 10.5f && dist < sig.StopZoneRadiusMeters + 3.5f && Vector3.Dot(forwardDir, toCenter.normalized) > 0.72f)
                {
                    if (!sig.IsGreenForDirection(forwardDir))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool CheckObstacleAhead(out float closestDistance)
        {
            closestDistance = sensorRangeMeters;
            Vector3 origin = transform.position + Vector3.up * 1.15f + transform.forward * 2.4f;

            // Swept sphere catches both cars AND elevated trailer/RGN decks swinging across the lane!
            if (Physics.SphereCast(origin, 1.05f, transform.forward, out RaycastHit hit, sensorRangeMeters))
            {
                if (hit.collider != null && !hit.collider.isTrigger && !hit.collider.transform.IsChildOf(transform))
                {
                    closestDistance = hit.distance;
                    return true;
                }
            }
            return false;
        }

        private void EnsureBrakeMaterials()
        {
            if (_brakeOffMat != null) return;
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            _brakeOffMat = new Material(unlit);
            _brakeOnMat = new Material(unlit);
            SetMatColor(_brakeOffMat, new Color(0.28f, 0.04f, 0.04f));
            SetMatColor(_brakeOnMat, new Color(1.0f, 0.12f, 0.08f));
        }

        private static void SetMatColor(Material m, Color c)
        {
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }
    }
}
