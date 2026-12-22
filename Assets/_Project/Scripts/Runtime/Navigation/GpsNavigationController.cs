using System;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.Gameplay;

namespace AmericanDiesel.Runtime.Navigation
{
    /// <summary>
    /// Live commercial truck GPS tracking & auto-rerouting controller.
    /// Continuously evaluates player truck position against the active TruckGpsRoadGraph route,
    /// advances turn-by-turn steps, computes remaining miles/ETA, warns on RGN wide-swing turns,
    /// and automatically recalculates a truck-legal route if the driver goes off-route.
    /// </summary>
    public class GpsNavigationController : MonoBehaviour
    {
        [SerializeField] private TruckController playerTruck;
        [SerializeField] private JobSessionController jobSession;
        [SerializeField] private float waypointPassRadiusMeters = 26f;
        [SerializeField] private float offRouteThresholdMeters = 65f;

        private TruckGpsRoadGraph _roadGraph;
        private GpsRoutePlan _activeRoute;
        private string _destinationNodeId = string.Empty;
        private int _currentStepIndex;
        private float _rerouteCooldown;
        private bool _justRerouted;
        private float _rerouteBannerTimer;

        public TruckGpsRoadGraph RoadGraph => _roadGraph;
        public GpsRoutePlan ActiveRoute => _activeRoute;
        public string DestinationNodeId => _destinationNodeId;
        public int CurrentStepIndex => _currentStepIndex;
        public float DistanceToNextTurnMeters { get; private set; }
        public float RemainingRouteMeters { get; private set; }
        public float EstimatedMinutesRemaining { get; private set; }
        public float CurrentSpeedLimitMph { get; private set; } = 35f;
        public bool IsReroutingBannerActive => _rerouteBannerTimer > 0f;

        public GpsRouteStep NextTurnStep
        {
            get
            {
                if (_activeRoute == null || !_activeRoute.Success || _activeRoute.Steps.Count == 0) return null;
                int idx = Mathf.Clamp(_currentStepIndex + 1, 0, _activeRoute.Steps.Count - 1);
                return _activeRoute.Steps[idx];
            }
        }

        public event Action<GpsRoutePlan> OnRouteUpdated;

        private void Awake()
        {
            _roadGraph = RegionalRoadNetworkCatalog.BuildPacificNorthwestSteamRoadGraph();
        }

        public void Bind(TruckController truck, JobSessionController jobs)
        {
            playerTruck = truck;
            jobSession = jobs;
            if (_roadGraph == null) _roadGraph = RegionalRoadNetworkCatalog.BuildPacificNorthwestSteamRoadGraph();

            // Route automatically to the active contract's delivery zone (or Cascade Falls demo destination)
            RouteToActiveContract();
        }

        public void RouteToActiveContract()
        {
            if (jobSession != null && jobSession.ActiveContract != null)
            {
                string goalId = MapContractToRoadNodeId(jobSession.ActiveContract);
                SetDestination(goalId);
            }
            else
            {
                SetDestination("dock_coldstorage");
            }
        }

        public bool SetDestination(string targetNodeId)
        {
            if (_roadGraph == null || playerTruck == null || string.IsNullOrEmpty(targetNodeId)) return false;

            RoadGraphNode startNode = _roadGraph.FindNearestNode(playerTruck.transform.position.x, playerTruck.transform.position.z);
            if (startNode == null) return false;

            VocationalContract contract = jobSession != null ? jobSession.ActiveContract : null;
            TruckRoutingProfile profile = TruckRoutingProfile.CreateForRig(playerTruck.BuildConfig, contract);

            _destinationNodeId = targetNodeId;
            _activeRoute = _roadGraph.ComputeTruckRoute(startNode.Id, targetNodeId, profile);
            _currentStepIndex = 0;
            UpdateLiveDistances();
            OnRouteUpdated?.Invoke(_activeRoute);
            return _activeRoute.Success;
        }

        public void ClearRoute()
        {
            _activeRoute = null;
            _destinationNodeId = string.Empty;
            _currentStepIndex = 0;
            DistanceToNextTurnMeters = 0f;
            RemainingRouteMeters = 0f;
            EstimatedMinutesRemaining = 0f;
        }

        private void Update()
        {
            if (_rerouteCooldown > 0f) _rerouteCooldown -= Time.deltaTime;
            if (_rerouteBannerTimer > 0f) _rerouteBannerTimer -= Time.deltaTime;

            if (playerTruck == null || _activeRoute == null || !_activeRoute.Success || _activeRoute.Steps.Count == 0)
            {
                return;
            }

            Vector3 pos = playerTruck.transform.position;

            // Advance waypoint index when passing current target node
            if (_currentStepIndex + 1 < _activeRoute.Steps.Count)
            {
                GpsRouteStep next = _activeRoute.Steps[_currentStepIndex + 1];
                float distToNext = FlatDistance(pos.x, pos.z, next.WorldX, next.WorldZ);
                if (distToNext <= waypointPassRadiusMeters)
                {
                    _currentStepIndex++;
                }
                else if (_rerouteCooldown <= 0f)
                {
                    // Check perpendicular deviation from current active leg for automatic truck-legal rerouting!
                    GpsRouteStep curr = _activeRoute.Steps[_currentStepIndex];
                    float offTrack = PointToSegmentDistance2D(pos.x, pos.z, curr.WorldX, curr.WorldZ, next.WorldX, next.WorldZ);
                    if (offTrack > offRouteThresholdMeters && !string.IsNullOrEmpty(_destinationNodeId))
                    {
                        _rerouteCooldown = 4.0f;
                        _rerouteBannerTimer = 3.0f;
                        SetDestination(_destinationNodeId);
                        return;
                    }
                }
            }

            UpdateLiveDistances();
        }

        private void UpdateLiveDistances()
        {
            if (playerTruck == null || _activeRoute == null || !_activeRoute.Success || _activeRoute.Steps.Count == 0)
            {
                DistanceToNextTurnMeters = 0f;
                RemainingRouteMeters = 0f;
                EstimatedMinutesRemaining = 0f;
                return;
            }

            Vector3 pos = playerTruck.transform.position;
            int nextIdx = Mathf.Clamp(_currentStepIndex + 1, 0, _activeRoute.Steps.Count - 1);
            GpsRouteStep nextStep = _activeRoute.Steps[nextIdx];

            DistanceToNextTurnMeters = FlatDistance(pos.x, pos.z, nextStep.WorldX, nextStep.WorldZ);
            CurrentSpeedLimitMph = _activeRoute.Steps[_currentStepIndex].SpeedLimitMph;

            float remDist = DistanceToNextTurnMeters;
            float remSec = DistanceToNextTurnMeters / Mathf.Max(4.5f, CurrentSpeedLimitMph * 0.44704f);

            for (int i = nextIdx; i < _activeRoute.Steps.Count - 1; i++)
            {
                GpsRouteStep a = _activeRoute.Steps[i];
                GpsRouteStep b = _activeRoute.Steps[i + 1];
                float seg = FlatDistance(a.WorldX, a.WorldZ, b.WorldX, b.WorldZ);
                remDist += seg;
                remSec += seg / Mathf.Max(4.5f, a.SpeedLimitMph * 0.44704f);
            }

            RemainingRouteMeters = remDist;
            EstimatedMinutesRemaining = remSec / 60f;
        }

        private static string MapContractToRoadNodeId(VocationalContract contract)
        {
            if (contract == null) return "dock_coldstorage";
            switch (contract.Id)
            {
                case "timber_01": return "dock_timber";
                case "reefer_01": return "dock_coldstorage";
                case "dryvan_01": return "dock_grocery";
                case "quarry_01": return "dock_quarry";
                case "heavyhaul_01": return "dock_ironworks";
                case "farm_01": return "dock_farm";
                case "sawmill_flatbed_01": return "dock_sawmill";
                case "storm_01": return "dock_timber";
                default: return "dock_coldstorage";
            }
        }

        private static float FlatDistance(float ax, float az, float bx, float bz)
        {
            float dx = bx - ax;
            float dz = bz - az;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        private static float PointToSegmentDistance2D(float px, float pz, float ax, float az, float bx, float bz)
        {
            float abx = bx - ax;
            float abz = bz - az;
            float lenSq = abx * abx + abz * abz;
            if (lenSq < 0.01f) return FlatDistance(px, pz, ax, az);
            float t = Mathf.Clamp01(((px - ax) * abx + (pz - az) * abz) / lenSq);
            return FlatDistance(px, pz, ax + abx * t, az + abz * t);
        }
    }
}
