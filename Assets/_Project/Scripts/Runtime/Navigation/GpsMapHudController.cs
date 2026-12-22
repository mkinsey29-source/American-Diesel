using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.Character;
using AmericanDiesel.Runtime.HQ;

namespace AmericanDiesel.Runtime.Navigation
{
    public enum RegionalMapZoomPreset
    {
        HarborCityCore = 0,          // Close-up on live playable Harbor City + HQ + 4 Rural Zones
        GreaterHarborMetro = 1,      // Full 12-sector 4x3 km Steam PC Harbor City Metro (Low Bridge + Beltway!)
        FullTwinMetroCorridor = 2    // Full 24x20 km Harbor City <-> I-5 <-> Cascade Falls Regional Map!
    }

    /// <summary>
    /// Commercial Truck GPS HUD & Expandable Steam PC Full Regional Map (press M or tap MAP).
    /// Displays Turn-by-Turn commercial truck instructions (with RGN Wide-Swing & Speed Limit signs),
    /// corner minimap, and an interactive clickable 24x20 km map showing Low Bridges, Weight Limits,
    /// Fuel Stops, Company HQ, Harbor City Metro, Rural Backcountry, and Cascade Falls Metro.
    /// </summary>
    public class GpsMapHudController : MonoBehaviour
    {
        private TruckController _truck;
        private GpsNavigationController _gps;
        private TruckCabGpsDisplay _cabDisplay;
        private CabEntryExitController _cabExit;
        private HqDispatchAndShopUi _hqUi;

        private bool _isFullMapOpen;
        private bool _showCornerMinimap = true;
        private RegionalMapZoomPreset _zoomPreset = RegionalMapZoomPreset.FullTwinMetroCorridor;
        private List<RoadGraphNode> _selectableLandmarks;

        private GUIStyle _panelStyle;
        private GUIStyle _btnStyle;
        private GUIStyle _goldBtnStyle;
        private GUIStyle _greenBtnStyle;
        private GUIStyle _redBtnStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _bigBannerStyle;

        public bool IsFullMapOpen => _isFullMapOpen;

        public void Bind(
            TruckController truck,
            GpsNavigationController gps,
            TruckCabGpsDisplay cabDisplay,
            CabEntryExitController cabExit,
            HqDispatchAndShopUi hqUi)
        {
            _truck = truck;
            _gps = gps;
            _cabDisplay = cabDisplay;
            _cabExit = cabExit;
            _hqUi = hqUi;

            _selectableLandmarks = new List<RoadGraphNode>();
            if (_gps != null && _gps.RoadGraph != null)
            {
                foreach (RoadGraphNode n in _gps.RoadGraph.Nodes.Values)
                {
                    if (n.IsDepotOrLandmark) _selectableLandmarks.Add(n);
                }
            }
        }

        public void ToggleFullRegionalMap()
        {
            _isFullMapOpen = !_isFullMapOpen;
        }

        private void Update()
        {
            // Steam PC shortcut: Press M to toggle Full 24x20 km Truck GPS Regional Map!
            if (UnityEngine.Input.GetKeyDown(KeyCode.M))
            {
                if (_hqUi == null || !_hqUi.IsModalOpen)
                {
                    ToggleFullRegionalMap();
                }
            }
            if (_isFullMapOpen && UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                _isFullMapOpen = false;
            }
        }

        private void OnGUI()
        {
            if (_truck == null || _gps == null) return;
            if ((_cabExit != null && _cabExit.IsOnFoot) || (_hqUi != null && _hqUi.IsModalOpen)) return;

            EnsureStyles();
            float w = Screen.width;
            float h = Screen.height;

            if (_isFullMapOpen)
            {
                DrawFullSteamRegionalMap(w, h);
                return;
            }

            // Compact Turn-by-Turn Truck GPS Banner below the top telemetry bar
            DrawTurnByTurnGpsBanner(w);

            // Live Corner Truck GPS Minimap + Quick [M] Full Map button (bottom-left above utilities or top-left below mirror)
            if (_showCornerMinimap && _cabDisplay != null && _cabDisplay.LiveGpsTexture != null)
            {
                float size = Mathf.Clamp(w * 0.13f, 145f, 200f);
                float mx = 14f;
                float my = h - 295f - size;
                if (my < 95f) my = 95f;

                GUI.Box(new Rect(mx, my, size + 8f, size + 30f), "TRUCK GPS [M]", _panelStyle);
                GUI.DrawTexture(new Rect(mx + 4f, my + 24f, size, size), _cabDisplay.LiveGpsTexture, ScaleMode.StretchToFill);

                if (GUI.Button(new Rect(mx, my + size + 32f, size + 8f, 30f), "OPEN REGIONAL MAP [M]", _goldBtnStyle))
                {
                    ToggleFullRegionalMap();
                }
            }
        }

        private void DrawTurnByTurnGpsBanner(float w)
        {
            GpsRoutePlan route = _gps.ActiveRoute;
            if (route == null || !route.Success) return;

            GpsRouteStep next = _gps.NextTurnStep;
            if (next == null) return;

            float bw = Mathf.Min(560f, w * 0.46f);
            float bx = (w - bw) * 0.5f;
            float by = 80f;

            string arrow = GetTurnArrow(next.Turn);
            string distStr = FormatDistanceUs(_gps.DistanceToNextTurnMeters);
            string remStr = FormatDistanceUs(_gps.RemainingRouteMeters);
            string etaStr = $"{Mathf.Max(1f, _gps.EstimatedMinutesRemaining):0} min";
            string header = _gps.IsReroutingBannerActive
                ? "↻ REROUTING (TRUCK-LEGAL BYPASS)..."
                : $"{arrow}  {next.InstructionText}   ({distStr})";

            string subLine = $"Remaining: {remStr}  •  ETA: {etaStr}  •  Speed Limit: {_gps.CurrentSpeedLimitMph:0} MPH";
            if (route.RestrictedSegmentsAvoided > 0)
            {
                subLine += $"  •  Avoided {route.RestrictedSegmentsAvoided} Truck Hazard(s)";
            }

            GUI.Box(new Rect(bx, by, bw, 50f), string.Empty, _panelStyle);
            GUI.Label(new Rect(bx + 10f, by + 4f, bw - 20f, 24f), header, next.WideSwingAdvisory ? _goldBtnStyle : _bigBannerStyle);
            GUI.Label(new Rect(bx + 10f, by + 28f, bw - 20f, 20f), subLine, _labelStyle);
        }

        private void DrawFullSteamRegionalMap(float w, float h)
        {
            float pad = 22f;
            float panelW = w - pad * 2f;
            float panelH = h - pad * 2f;

            GUI.Box(new Rect(pad, pad, panelW, panelH), string.Empty, _panelStyle);

            RegionalCorridorMap.ComputeRegionalTotals(out int sectors, out int signals, out int docks, out int stops, androidCompactOnly: false);
            GUI.Label(new Rect(pad + 16f, pad + 10f, panelW - 220f, 28f),
                $"AMERICAN DIESEL — STEAM FULL REGIONAL TRUCK GPS (24×20 km • {sectors} Sectors • {signals} Signals • {docks} Docks • {stops} Diesel Stops)",
                _bigBannerStyle);

            if (GUI.Button(new Rect(pad + panelW - 150f, pad + 10f, 134f, 34f), "CLOSE MAP [M]", _redBtnStyle))
            {
                _isFullMapOpen = false;
                return;
            }

            // Zoom Preset Bar
            float zy = pad + 46f;
            if (GUI.Button(new Rect(pad + 16f, zy, 195f, 32f), "HARBOR CORE & RURAL", _zoomPreset == RegionalMapZoomPreset.HarborCityCore ? _greenBtnStyle : _btnStyle))
                _zoomPreset = RegionalMapZoomPreset.HarborCityCore;
            if (GUI.Button(new Rect(pad + 218f, zy, 215f, 32f), "GREATER HARBOR METRO (4×3 km)", _zoomPreset == RegionalMapZoomPreset.GreaterHarborMetro ? _greenBtnStyle : _btnStyle))
                _zoomPreset = RegionalMapZoomPreset.GreaterHarborMetro;
            if (GUI.Button(new Rect(pad + 440f, zy, 250f, 32f), "FULL TWIN-METRO (HARBOR <-> CASCADE FALLS)", _zoomPreset == RegionalMapZoomPreset.FullTwinMetroCorridor ? _greenBtnStyle : _btnStyle))
                _zoomPreset = RegionalMapZoomPreset.FullTwinMetroCorridor;

            // Right Side Clickable Destination List (Quick-Route to any City / Rural / Heavy Haul / Fuel Stop!)
            float listW = 310f;
            float mapAreaX = pad + 16f;
            float mapAreaY = zy + 40f;
            float mapAreaW = panelW - listW - 44f;
            float mapAreaH = panelH - 110f;

            GUI.Box(new Rect(mapAreaX, mapAreaY, mapAreaW, mapAreaH), string.Empty, _panelStyle);
            DrawInteractiveRegionalNodeOverlay(new Rect(mapAreaX + 12f, mapAreaY + 12f, mapAreaW - 24f, mapAreaH - 24f));

            float lx = mapAreaX + mapAreaW + 12f;
            GUI.Label(new Rect(lx, mapAreaY, listW, 24f), "SET TRUCK-LEGAL DESTINATION:", _bigBannerStyle);

            float ly = mapAreaY + 28f;
            if (_selectableLandmarks != null)
            {
                for (int i = 0; i < _selectableLandmarks.Count && ly + 30f < mapAreaY + mapAreaH; i++)
                {
                    RoadGraphNode node = _selectableLandmarks[i];
                    bool isDest = _gps.DestinationNodeId == node.Id;
                    string tag = node.IsFuelStop ? "[FUEL] " : string.Empty;
                    if (GUI.Button(new Rect(lx, ly, listW, 28f), $"{tag}{node.DisplayName}", isDest ? _greenBtnStyle : _btnStyle))
                    {
                        _gps.SetDestination(node.Id);
                    }
                    ly += 31f;
                }
            }
        }

        private void DrawInteractiveRegionalNodeOverlay(Rect bounds)
        {
            // Determine world bounds for active zoom preset
            float minX, maxX, minZ, maxZ;
            switch (_zoomPreset)
            {
                case RegionalMapZoomPreset.HarborCityCore:
                    minX = -260f; maxX = 220f; minZ = -60f; maxZ = 560f;
                    break;
                case RegionalMapZoomPreset.GreaterHarborMetro:
                    minX = -1400f; maxX = 2100f; minZ = -1100f; maxZ = 1350f;
                    break;
                case RegionalMapZoomPreset.FullTwinMetroCorridor:
                default:
                    minX = -1600f; maxX = 17400f; minZ = -1200f; maxZ = 12400f;
                    break;
            }

            TruckGpsRoadGraph graph = _gps.RoadGraph;
            if (graph == null) return;

            // Plot key landmarks & clickable waypoints directly on the regional map canvas
            foreach (RoadGraphNode node in graph.Nodes.Values)
            {
                if (node.X < minX || node.X > maxX || node.Z < minZ || node.Z > maxZ) continue;
                float nx = Mathf.InverseLerp(minX, maxX, node.X);
                float nz = 1f - Mathf.InverseLerp(minZ, maxZ, node.Z);

                float px = bounds.x + nx * bounds.width;
                float py = bounds.y + nz * bounds.height;

                bool isDest = _gps.DestinationNodeId == node.Id;
                bool isOnRoute = IsNodeOnActiveRoute(node.Id);

                GUIStyle st = isDest ? _greenBtnStyle : (isOnRoute ? _goldBtnStyle : (node.IsFuelStop ? _redBtnStyle : _btnStyle));
                float dotW = node.IsDepotOrLandmark ? 128f : 14f;
                float dotH = node.IsDepotOrLandmark ? 22f : 14f;
                string caption = node.IsDepotOrLandmark ? ShortenLabel(node.DisplayName, 18) : string.Empty;

                if (GUI.Button(new Rect(px - dotW * 0.5f, py - dotH * 0.5f, dotW, dotH), caption, st))
                {
                    _gps.SetDestination(node.Id);
                }
            }

            // Plot live Player Truck Marker
            Vector3 p = _truck.transform.position;
            if (p.x >= minX && p.x <= maxX && p.z >= minZ && p.z <= maxZ)
            {
                float pnx = Mathf.InverseLerp(minX, maxX, p.x);
                float pnz = 1f - Mathf.InverseLerp(minZ, maxZ, p.z);
                float px = bounds.x + pnx * bounds.width;
                float py = bounds.y + pnz * bounds.height;
                GUI.Box(new Rect(px - 32f, py - 12f, 64f, 24f), "★ YOU", _greenBtnStyle);
            }

            // Active Route Legend at bottom of map canvas
            GpsRoutePlan route = _gps.ActiveRoute;
            string routeInfo = (route != null && route.Success)
                ? $"ACTIVE TRUCK ROUTE: {FormatDistanceUs(route.TotalDistanceMeters)}  •  ETA {route.EstimatedTravelMinutes:0.0} min  •  {route.Steps.Count} Waypoints  •  Avoided {route.RestrictedSegmentsAvoided} Low-Bridge/Weight Hazards"
                : "Click any city depot, rural extraction zone, or fuel stop to calculate a truck-legal route.";
            GUI.Box(new Rect(bounds.x, bounds.y + bounds.height - 28f, bounds.width, 28f), routeInfo, _panelStyle);
        }

        private bool IsNodeOnActiveRoute(string nodeId)
        {
            GpsRoutePlan route = _gps.ActiveRoute;
            if (route == null || !route.Success) return false;
            for (int i = 0; i < route.Steps.Count; i++)
            {
                if (route.Steps[i].NodeId == nodeId) return true;
            }
            return false;
        }

        private static string GetTurnArrow(TurnDirection turn)
        {
            switch (turn)
            {
                case TurnDirection.TurnLeft:
                case TurnDirection.SharpLeft: return "↰";
                case TurnDirection.SlightLeft: return "↖";
                case TurnDirection.TurnRight:
                case TurnDirection.SharpRight: return "↱";
                case TurnDirection.SlightRight: return "↗";
                case TurnDirection.ArriveAtDestination: return "🏁";
                default: return "⬆";
            }
        }

        private static string FormatDistanceUs(float meters)
        {
            float miles = meters * 0.000621371f;
            if (miles >= 0.25f) return $"{miles:0.0} mi";
            float feet = meters * 3.28084f;
            return $"{Mathf.Round(feet / 10f) * 10f:0} ft";
        }

        private static string ShortenLabel(string text, int maxLen)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLen) return text;
            return text.Substring(0, maxLen - 1) + "…";
        }

        private void EnsureStyles()
        {
            if (_panelStyle != null) return;

            _panelStyle = new GUIStyle(GUI.skin.box);
            _panelStyle.normal.background = MakeTex(new Color(0.05f, 0.07f, 0.10f, 0.92f));
            _panelStyle.normal.textColor = Color.white;
            _panelStyle.fontSize = 12;
            _panelStyle.fontStyle = FontStyle.Bold;

            _btnStyle = new GUIStyle(GUI.skin.button);
            _btnStyle.normal.background = MakeTex(new Color(0.15f, 0.19f, 0.25f, 0.94f));
            _btnStyle.normal.textColor = Color.white;
            _btnStyle.fontSize = 11;
            _btnStyle.fontStyle = FontStyle.Bold;

            _goldBtnStyle = new GUIStyle(_btnStyle);
            _goldBtnStyle.normal.background = MakeTex(new Color(0.86f, 0.50f, 0.08f, 0.96f));

            _greenBtnStyle = new GUIStyle(_btnStyle);
            _greenBtnStyle.normal.background = MakeTex(new Color(0.12f, 0.62f, 0.26f, 0.96f));

            _redBtnStyle = new GUIStyle(_btnStyle);
            _redBtnStyle.normal.background = MakeTex(new Color(0.76f, 0.14f, 0.14f, 0.96f));

            _labelStyle = new GUIStyle(GUI.skin.label);
            _labelStyle.normal.textColor = new Color(0.86f, 0.90f, 0.95f);
            _labelStyle.fontSize = 12;
            _labelStyle.fontStyle = FontStyle.Bold;
            _labelStyle.alignment = TextAnchor.MiddleCenter;

            _bigBannerStyle = new GUIStyle(_labelStyle);
            _bigBannerStyle.normal.textColor = Color.white;
            _bigBannerStyle.fontSize = 14;
        }

        private static Texture2D MakeTex(Color c)
        {
            Texture2D t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}
