using System;
using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    public enum RoadSegmentClass
    {
        InterstateFreeway = 0,
        CityBeltway = 1,
        UrbanFourLaneArterial = 2,
        TightCityStreet = 3,
        RuralTwoLaneHighway = 4,
        UnpavedGravelHaul = 5,
        TimberMudTrack = 6
    }

    public enum TurnDirection
    {
        Start = 0,
        ContinueStraight = 1,
        SlightLeft = 2,
        TurnLeft = 3,
        SharpLeft = 4,
        SlightRight = 5,
        TurnRight = 6,
        SharpRight = 7,
        ArriveAtDestination = 8
    }

    [Serializable]
    public sealed class RoadGraphNode
    {
        public string Id;
        public string DisplayName;
        public float X; // Unity world X (meters)
        public float Z; // Unity world Z (meters)
        public bool IsDepotOrLandmark;
        public bool IsFuelStop;
        public bool IsSignalizedIntersection;
        public string LinkedDepotId;
    }

    [Serializable]
    public sealed class RoadGraphEdge
    {
        public string FromNodeId;
        public string ToNodeId;
        public string RoadName;
        public RoadSegmentClass RoadClass;
        public float SpeedLimitMph = 35f;
        public float BridgeClearanceMeters = 6.0f; // 4.11m = 13'6" standard US semi height!
        public float WeightLimitTons = 120f;       // Standard US 40 tons (80k lbs), Heavy Haul RGN up to 90+ tons!
        public bool AllowsCommercialTrucks = true;
        public bool AllowsOversizeHeavyHaul = true;
        public bool RequiresVocationalHighClearance = false;
        public bool Bidirectional = true;
    }

    /// <summary>
    /// Physical vehicle envelope fed to the Commercial Truck GPS router so it legally routes around
    /// low railroad underpasses, weight-restricted bridges, no-truck streets, and deep mud shortcuts.
    /// </summary>
    public struct TruckRoutingProfile
    {
        public float VehicleHeightMeters;      // ~4.11m for 53' dry van/reefer/high sleeper, ~3.4m day cab flatbed
        public float GrossWeightTons;          // ~40 tons standard loaded, ~80-95 tons Multi-Axle Heavy Haul RGN!
        public bool IsOversizeHeavyHaul;
        public TruckDutyClass DutyClass;
        public SuspensionStance Stance;

        public static TruckRoutingProfile CreateForRig(TruckBuildConfig rig, VocationalContract contract = null)
        {
            bool isHeavy = contract != null && (contract.IsOversizeHeavyHaul || contract.TrailerType == TrailerType.MultiAxleHeavyHaulRgn);
            float height = (rig != null && rig.CabStyle == CabStyle.HighRoofAeroSleeper) ? 4.12f : 3.75f;
            if (contract != null && (contract.TrailerType == TrailerType.DryVan53 || contract.TrailerType == TrailerType.Reefer53))
            {
                height = Math.Max(height, 4.12f);
            }

            float totalMassKg = (rig != null ? rig.ChassisMassKg : 9500f);
            if (contract != null)
            {
                TrailerSpec spec = TrailerSpec.GetSpec(contract.TrailerType);
                totalMassKg += spec.EmptyMassKg + contract.CargoMassKg;
            }

            return new TruckRoutingProfile
            {
                VehicleHeightMeters = height,
                GrossWeightTons = totalMassKg / 907.185f, // US short tons
                IsOversizeHeavyHaul = isHeavy,
                DutyClass = rig != null ? rig.DutyClass : TruckDutyClass.HighwayRoad,
                Stance = rig != null ? rig.SuspensionStance : SuspensionStance.HighwayStandard
            };
        }
    }

    public sealed class GpsRouteStep
    {
        public string NodeId;
        public string RoadName;
        public float WorldX;
        public float WorldZ;
        public TurnDirection Turn;
        public float SegmentDistanceMeters;
        public float SpeedLimitMph;
        public bool WideSwingAdvisory;
        public string InstructionText;
    }

    public sealed class GpsRoutePlan
    {
        public bool Success;
        public string FailureReason;
        public List<GpsRouteStep> Steps = new List<GpsRouteStep>();
        public float TotalDistanceMeters;
        public float EstimatedTravelMinutes;
        public int RestrictedSegmentsAvoided;
    }

    /// <summary>
    /// Commercial Truck A* GPS Navigation Router (Rand McNally / Garmin dezl style).
    /// Evaluates real truck height clearances, bridge weight limits, oversize heavy-haul permits,
    /// road class preferences, and lowered show-rig ground-clearance penalties across a full multi-city road graph.
    /// </summary>
    public sealed class TruckGpsRoadGraph
    {
        private readonly Dictionary<string, RoadGraphNode> _nodes = new Dictionary<string, RoadGraphNode>();
        private readonly Dictionary<string, List<RoadGraphEdge>> _adjacency = new Dictionary<string, List<RoadGraphEdge>>();

        public IReadOnlyDictionary<string, RoadGraphNode> Nodes => _nodes;

        public void AddNode(RoadGraphNode node)
        {
            if (node == null || string.IsNullOrEmpty(node.Id)) return;
            _nodes[node.Id] = node;
            if (!_adjacency.ContainsKey(node.Id))
            {
                _adjacency[node.Id] = new List<RoadGraphEdge>();
            }
        }

        public void AddEdge(RoadGraphEdge edge)
        {
            if (edge == null || !_nodes.ContainsKey(edge.FromNodeId) || !_nodes.ContainsKey(edge.ToNodeId)) return;
            _adjacency[edge.FromNodeId].Add(edge);

            if (edge.Bidirectional)
            {
                _adjacency[edge.ToNodeId].Add(new RoadGraphEdge
                {
                    FromNodeId = edge.ToNodeId,
                    ToNodeId = edge.FromNodeId,
                    RoadName = edge.RoadName,
                    RoadClass = edge.RoadClass,
                    SpeedLimitMph = edge.SpeedLimitMph,
                    BridgeClearanceMeters = edge.BridgeClearanceMeters,
                    WeightLimitTons = edge.WeightLimitTons,
                    AllowsCommercialTrucks = edge.AllowsCommercialTrucks,
                    AllowsOversizeHeavyHaul = edge.AllowsOversizeHeavyHaul,
                    RequiresVocationalHighClearance = edge.RequiresVocationalHighClearance,
                    Bidirectional = false
                });
            }
        }

        public List<RoadGraphEdge> GetAllUniqueEdges()
        {
            var seen = new HashSet<string>();
            var list = new List<RoadGraphEdge>();
            foreach (var kvp in _adjacency)
            {
                foreach (RoadGraphEdge e in kvp.Value)
                {
                    string key = string.CompareOrdinal(e.FromNodeId, e.ToNodeId) < 0
                        ? $"{e.FromNodeId}->{e.ToNodeId}"
                        : $"{e.ToNodeId}->{e.FromNodeId}";
                    if (seen.Add(key)) list.Add(e);
                }
            }
            return list;
        }

        public RoadGraphNode FindNearestNode(float worldX, float worldZ)
        {
            RoadGraphNode best = null;
            float bestDistSq = float.MaxValue;
            foreach (RoadGraphNode n in _nodes.Values)
            {
                float dx = n.X - worldX;
                float dz = n.Z - worldZ;
                float d2 = dx * dx + dz * dz;
                if (d2 < bestDistSq)
                {
                    bestDistSq = d2;
                    best = n;
                }
            }
            return best;
        }

        public bool IsEdgeLegalForTruck(RoadGraphEdge edge, TruckRoutingProfile profile, out string violationReason)
        {
            violationReason = string.Empty;
            if (!edge.AllowsCommercialTrucks)
            {
                violationReason = "No Commercial Trucks Allowed";
                return false;
            }
            if (profile.VehicleHeightMeters > edge.BridgeClearanceMeters)
            {
                violationReason = $"Low Clearance Bridge ({edge.BridgeClearanceMeters:0.00}m)";
                return false;
            }
            if (profile.GrossWeightTons > edge.WeightLimitTons)
            {
                violationReason = $"Bridge Weight Limit ({edge.WeightLimitTons:0}t)";
                return false;
            }
            if (profile.IsOversizeHeavyHaul && !edge.AllowsOversizeHeavyHaul)
            {
                violationReason = "Oversize Heavy Haul Prohibited";
                return false;
            }
            if (edge.RequiresVocationalHighClearance && profile.Stance == SuspensionStance.ShowLowered)
            {
                violationReason = "Low Show Rig Cannot Traverse Deep Off-Road Mud";
                return false;
            }
            return true;
        }

        public GpsRoutePlan ComputeTruckRoute(string startNodeId, string goalNodeId, TruckRoutingProfile profile)
        {
            if (!_nodes.ContainsKey(startNodeId) || !_nodes.ContainsKey(goalNodeId))
            {
                return new GpsRoutePlan { Success = false, FailureReason = "Start or destination node not found." };
            }

            if (startNodeId == goalNodeId)
            {
                RoadGraphNode only = _nodes[startNodeId];
                var plan = new GpsRoutePlan { Success = true };
                plan.Steps.Add(new GpsRouteStep
                {
                    NodeId = only.Id,
                    RoadName = only.DisplayName,
                    WorldX = only.X,
                    WorldZ = only.Z,
                    Turn = TurnDirection.ArriveAtDestination,
                    InstructionText = $"ARRIVED AT {only.DisplayName.ToUpperInvariant()}"
                });
                return plan;
            }

            var gScore = new Dictionary<string, float>();
            var fScore = new Dictionary<string, float>();
            var cameFromNode = new Dictionary<string, string>();
            var cameFromEdge = new Dictionary<string, RoadGraphEdge>();
            var openSet = new List<string> { startNodeId };
            var closedSet = new HashSet<string>();

            gScore[startNodeId] = 0f;
            fScore[startNodeId] = HeuristicSeconds(_nodes[startNodeId], _nodes[goalNodeId]);

            int avoidedRestrictions = 0;

            while (openSet.Count > 0)
            {
                // Pop lowest fScore node
                int bestIdx = 0;
                float bestF = fScore[openSet[0]];
                for (int i = 1; i < openSet.Count; i++)
                {
                    float f = fScore[openSet[i]];
                    if (f < bestF)
                    {
                        bestF = f;
                        bestIdx = i;
                    }
                }

                string current = openSet[bestIdx];
                if (current == goalNodeId)
                {
                    return ReconstructRoutePlan(startNodeId, goalNodeId, cameFromNode, cameFromEdge, profile, avoidedRestrictions);
                }

                openSet.RemoveAt(bestIdx);
                closedSet.Add(current);

                List<RoadGraphEdge> edges = _adjacency[current];
                for (int i = 0; i < edges.Count; i++)
                {
                    RoadGraphEdge edge = edges[i];
                    if (closedSet.Contains(edge.ToNodeId)) continue;

                    if (!IsEdgeLegalForTruck(edge, profile, out _))
                    {
                        avoidedRestrictions++;
                        continue;
                    }

                    float dist = Distance(_nodes[current], _nodes[edge.ToNodeId]);
                    float speedMps = Math.Max(4.5f, edge.SpeedLimitMph * 0.44704f);
                    float classPenalty = GetRoadClassRoutingPenalty(edge.RoadClass, profile);
                    float tentativeG = gScore[current] + (dist / speedMps) * classPenalty;

                    if (!gScore.TryGetValue(edge.ToNodeId, out float existingG) || tentativeG < existingG)
                    {
                        cameFromNode[edge.ToNodeId] = current;
                        cameFromEdge[edge.ToNodeId] = edge;
                        gScore[edge.ToNodeId] = tentativeG;
                        fScore[edge.ToNodeId] = tentativeG + HeuristicSeconds(_nodes[edge.ToNodeId], _nodes[goalNodeId]);

                        if (!openSet.Contains(edge.ToNodeId))
                        {
                            openSet.Add(edge.ToNodeId);
                        }
                    }
                }
            }

            return new GpsRoutePlan
            {
                Success = false,
                FailureReason = "No truck-legal route found (check bridge clearance, weight limits, or off-road rig requirements).",
                RestrictedSegmentsAvoided = avoidedRestrictions
            };
        }

        private GpsRoutePlan ReconstructRoutePlan(
            string startId,
            string goalId,
            Dictionary<string, string> cameFromNode,
            Dictionary<string, RoadGraphEdge> cameFromEdge,
            TruckRoutingProfile profile,
            int avoidedRestrictions)
        {
            var nodeIds = new List<string>();
            var edgesUsed = new List<RoadGraphEdge>();

            string curr = goalId;
            nodeIds.Add(curr);
            while (curr != startId && cameFromNode.ContainsKey(curr))
            {
                edgesUsed.Add(cameFromEdge[curr]);
                curr = cameFromNode[curr];
                nodeIds.Add(curr);
            }
            nodeIds.Reverse();
            edgesUsed.Reverse();

            var plan = new GpsRoutePlan
            {
                Success = true,
                RestrictedSegmentsAvoided = avoidedRestrictions
            };

            float totalDist = 0f;
            float totalSeconds = 0f;

            for (int i = 0; i < nodeIds.Count; i++)
            {
                RoadGraphNode node = _nodes[nodeIds[i]];
                RoadGraphEdge incomingEdge = i > 0 ? edgesUsed[i - 1] : null;
                RoadGraphEdge outgoingEdge = i < edgesUsed.Count ? edgesUsed[i] : null;

                float segDist = outgoingEdge != null ? Distance(node, _nodes[outgoingEdge.ToNodeId]) : 0f;
                totalDist += segDist;
                if (outgoingEdge != null)
                {
                    totalSeconds += segDist / Math.Max(4.5f, outgoingEdge.SpeedLimitMph * 0.44704f);
                }

                TurnDirection turn = ComputeTurnDirection(nodeIds, i);
                bool wideSwing = profile.IsOversizeHeavyHaul &&
                                 (turn == TurnDirection.TurnLeft || turn == TurnDirection.TurnRight ||
                                  turn == TurnDirection.SharpLeft || turn == TurnDirection.SharpRight);

                string roadLabel = outgoingEdge != null ? outgoingEdge.RoadName : (incomingEdge != null ? incomingEdge.RoadName : node.DisplayName);
                string instr = FormatInstruction(turn, roadLabel, node.DisplayName, wideSwing);

                plan.Steps.Add(new GpsRouteStep
                {
                    NodeId = node.Id,
                    RoadName = roadLabel,
                    WorldX = node.X,
                    WorldZ = node.Z,
                    Turn = turn,
                    SegmentDistanceMeters = segDist,
                    SpeedLimitMph = outgoingEdge != null ? outgoingEdge.SpeedLimitMph : 25f,
                    WideSwingAdvisory = wideSwing,
                    InstructionText = instr
                });
            }

            plan.TotalDistanceMeters = totalDist;
            plan.EstimatedTravelMinutes = totalSeconds / 60f;
            return plan;
        }

        private TurnDirection ComputeTurnDirection(List<string> path, int index)
        {
            if (index == 0) return TurnDirection.Start;
            if (index == path.Count - 1) return TurnDirection.ArriveAtDestination;

            RoadGraphNode prev = _nodes[path[index - 1]];
            RoadGraphNode curr = _nodes[path[index]];
            RoadGraphNode next = _nodes[path[index + 1]];

            float ax = curr.X - prev.X;
            float az = curr.Z - prev.Z;
            float bx = next.X - curr.X;
            float bz = next.Z - curr.Z;

            float lenA = (float)Math.Sqrt(ax * ax + az * az);
            float lenB = (float)Math.Sqrt(bx * bx + bz * bz);
            if (lenA < 0.01f || lenB < 0.01f) return TurnDirection.ContinueStraight;

            ax /= lenA; az /= lenA;
            bx /= lenB; bz /= lenB;

            float dot = Math.Max(-1f, Math.Min(1f, ax * bx + az * bz));
            float angleDeg = (float)(Math.Acos(dot) * (180.0 / Math.PI));
            // In Unity XZ plane (X right, Z forward): crossY = az*bx - ax*bz > 0 means RIGHT turn, < 0 means LEFT turn
            float crossY = (az * bx) - (ax * bz);

            if (angleDeg < 18f) return TurnDirection.ContinueStraight;
            if (crossY > 0f)
            {
                if (angleDeg < 48f) return TurnDirection.SlightRight;
                if (angleDeg < 120f) return TurnDirection.TurnRight;
                return TurnDirection.SharpRight;
            }
            else
            {
                if (angleDeg < 48f) return TurnDirection.SlightLeft;
                if (angleDeg < 120f) return TurnDirection.TurnLeft;
                return TurnDirection.SharpLeft;
            }
        }

        private static string FormatInstruction(TurnDirection turn, string roadName, string landmarkName, bool wideSwing)
        {
            string swing = wideSwing ? " — WIDE SWING (RGN)" : string.Empty;
            switch (turn)
            {
                case TurnDirection.Start: return $"HEAD ONTO {roadName.ToUpperInvariant()}";
                case TurnDirection.ContinueStraight: return $"CONTINUE ON {roadName.ToUpperInvariant()}";
                case TurnDirection.SlightLeft: return $"KEEP LEFT ONTO {roadName.ToUpperInvariant()}";
                case TurnDirection.TurnLeft: return $"TURN LEFT ONTO {roadName.ToUpperInvariant()}{swing}";
                case TurnDirection.SharpLeft: return $"SHARP LEFT ONTO {roadName.ToUpperInvariant()}{swing}";
                case TurnDirection.SlightRight: return $"KEEP RIGHT ONTO {roadName.ToUpperInvariant()}";
                case TurnDirection.TurnRight: return $"TURN RIGHT ONTO {roadName.ToUpperInvariant()}{swing}";
                case TurnDirection.SharpRight: return $"SHARP RIGHT ONTO {roadName.ToUpperInvariant()}{swing}";
                case TurnDirection.ArriveAtDestination: return $"ARRIVE AT {landmarkName.ToUpperInvariant()}";
                default: return roadName;
            }
        }

        private static float GetRoadClassRoutingPenalty(RoadSegmentClass roadClass, TruckRoutingProfile profile)
        {
            // Truck GPS naturally prefers Freeways, Beltways & 4-Lane Arterials over tight downtown streets!
            switch (roadClass)
            {
                case RoadSegmentClass.InterstateFreeway: return 0.92f;
                case RoadSegmentClass.CityBeltway: return 0.96f;
                case RoadSegmentClass.UrbanFourLaneArterial: return 1.05f;
                case RoadSegmentClass.TightCityStreet: return profile.IsOversizeHeavyHaul ? 2.4f : 1.35f;
                case RoadSegmentClass.RuralTwoLaneHighway: return 1.08f;
                case RoadSegmentClass.UnpavedGravelHaul: return profile.DutyClass == TruckDutyClass.SevereVocational ? 1.15f : 1.55f;
                case RoadSegmentClass.TimberMudTrack: return profile.DutyClass == TruckDutyClass.SevereVocational ? 1.30f : 2.80f;
                default: return 1.0f;
            }
        }

        private static float Distance(RoadGraphNode a, RoadGraphNode b)
        {
            float dx = b.X - a.X;
            float dz = b.Z - a.Z;
            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        private static float HeuristicSeconds(RoadGraphNode a, RoadGraphNode b)
        {
            // Admissible heuristic using max 70 MPH highway speed (~31.3 m/s)
            return Distance(a, b) / 31.3f;
        }
    }
}
