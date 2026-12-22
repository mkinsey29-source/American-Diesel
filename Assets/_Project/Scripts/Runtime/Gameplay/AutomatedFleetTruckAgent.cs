using System;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;

namespace AmericanDiesel.Runtime.Gameplay
{
    /// <summary>
    /// Live 3D automated company fleet truck driving physically through Cascade County.
    /// Wears the player's exact customized TruckBuildConfig via ModularTruckAssembler,
    /// follows real road waypoints between pickup and delivery depots, and pays company revenue
    /// when completing runs — so you literally pass your own custom rigs out on the road!
    /// </summary>
    public class AutomatedFleetTruckAgent : MonoBehaviour
    {
        [SerializeField] private float cruiseSpeedMps = 13.5f; // ~30 mph city/rural AI cruise
        [SerializeField] private float turnSmoothSpeed = 3.5f;
        [SerializeField] private float waypointArrivalRadius = 3.5f;

        private OwnedFleetTruck _fleetRecord;
        private Vector3[] _routeWaypoints;
        private int _currentWaypointIndex;
        private bool _reversingRoute;

        public OwnedFleetTruck FleetRecord => _fleetRecord;
        public event Action<OwnedFleetTruck> OnDeliveryLegCompleted;

        public void InitializeAgent(OwnedFleetTruck fleetRecord, Vector3[] waypoints, float speedMps = 13.5f)
        {
            _fleetRecord = fleetRecord;
            _routeWaypoints = waypoints;
            cruiseSpeedMps = Mathf.Max(4f, speedMps);
            _currentWaypointIndex = 0;
            _reversingRoute = false;

            if (_routeWaypoints != null && _routeWaypoints.Length > 0)
            {
                transform.position = _routeWaypoints[0];
                if (_routeWaypoints.Length > 1)
                {
                    Vector3 dir = (_routeWaypoints[1] - _routeWaypoints[0]);
                    dir.y = 0f;
                    if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir.normalized);
                }
            }
        }

        private void Update()
        {
            if (_routeWaypoints == null || _routeWaypoints.Length < 2) return;

            Vector3 target = _routeWaypoints[_currentWaypointIndex];
            Vector3 toTarget = target - transform.position;
            Vector3 flatDir = new Vector3(toTarget.x, 0f, toTarget.z);
            float dist = flatDir.magnitude;

            if (dist <= waypointArrivalRadius)
            {
                AdvanceWaypoint();
                return;
            }

            // Smooth steering toward next waypoint
            if (flatDir.sqrMagnitude > 0.01f)
            {
                Quaternion desiredRot = Quaternion.LookRotation(flatDir.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * turnSmoothSpeed);
            }

            // Smoothly follow elevation and forward velocity
            Vector3 step = toTarget.normalized * (cruiseSpeedMps * Time.deltaTime);
            transform.position += step;

            if (_fleetRecord != null)
            {
                _fleetRecord.RouteProgressNormalized = Mathf.Clamp01((float)_currentWaypointIndex / (_routeWaypoints.Length - 1));
            }
        }

        private void AdvanceWaypoint()
        {
            if (!_reversingRoute)
            {
                _currentWaypointIndex++;
                if (_currentWaypointIndex >= _routeWaypoints.Length)
                {
                    _currentWaypointIndex = _routeWaypoints.Length - 2;
                    _reversingRoute = true;
                    OnDeliveryLegCompleted?.Invoke(_fleetRecord);
                }
            }
            else
            {
                _currentWaypointIndex--;
                if (_currentWaypointIndex < 0)
                {
                    _currentWaypointIndex = 1;
                    _reversingRoute = false;
                    OnDeliveryLegCompleted?.Invoke(_fleetRecord);
                }
            }
        }
    }
}
