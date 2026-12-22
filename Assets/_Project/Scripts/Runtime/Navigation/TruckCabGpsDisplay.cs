using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;

namespace AmericanDiesel.Runtime.Navigation
{
    /// <summary>
    /// Renders a live heading-up 2D Commercial Truck GPS Navigation Texture (256x256)
    /// directly onto the physical 3D mounted GPS screen inside the truck cab dashboard
    /// AND shares that exact texture with the HUD corner minimap at near-zero GPU overhead!
    /// </summary>
    public class TruckCabGpsDisplay : MonoBehaviour
    {
        [SerializeField] private TruckController playerTruck;
        [SerializeField] private GpsNavigationController gpsController;
        [SerializeField] private Renderer inCabScreenRenderer;
        [SerializeField] private float viewRadiusMeters = 360f;
        [SerializeField] private float refreshHz = 10f;

        private const int TexSize = 256;
        private Texture2D _gpsTexture;
        private Color32[] _pixels;
        private Color32[] _clearBuffer;
        private float _nextRedrawTime;
        private List<RoadGraphEdge> _cachedEdges;

        public Texture2D LiveGpsTexture => _gpsTexture;

        public void Configure(TruckController truck, GpsNavigationController gps, Renderer dashScreenMesh)
        {
            playerTruck = truck;
            gpsController = gps;
            inCabScreenRenderer = dashScreenMesh;
            InitializeTexture();
        }

        public void SetZoomRadiusMeters(float radiusMeters)
        {
            viewRadiusMeters = Mathf.Clamp(radiusMeters, 140f, 3200f);
        }

        private void Awake()
        {
            InitializeTexture();
        }

        private void InitializeTexture()
        {
            if (_gpsTexture != null) return;

            _gpsTexture = new Texture2D(TexSize, TexSize, TextureFormat.RGBA32, false)
            {
                name = "AmericanDiesel_CabGpsTexture",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            _pixels = new Color32[TexSize * TexSize];
            _clearBuffer = new Color32[TexSize * TexSize];
            Color32 bg = new Color32(14, 21, 30, 255);
            for (int i = 0; i < _clearBuffer.Length; i++) _clearBuffer[i] = bg;

            if (inCabScreenRenderer != null)
            {
                Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
                Material mat = new Material(unlit);
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", _gpsTexture);
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", _gpsTexture);
                inCabScreenRenderer.sharedMaterial = mat;
            }
        }

        private void Update()
        {
            if (playerTruck == null || gpsController == null || gpsController.RoadGraph == null || _gpsTexture == null) return;
            if (Time.unscaledTime < _nextRedrawTime) return;
            _nextRedrawTime = Time.unscaledTime + (1f / Mathf.Max(2f, refreshHz));

            if (_cachedEdges == null) _cachedEdges = gpsController.RoadGraph.GetAllUniqueEdges();

            RedrawGpsTexture();
        }

        private void RedrawGpsTexture()
        {
            System.Array.Copy(_clearBuffer, _pixels, _pixels.Length);

            Vector3 pos = playerTruck.transform.position;
            float headingRad = playerTruck.transform.eulerAngles.y * Mathf.Deg2Rad;
            float cosH = Mathf.Cos(headingRad);
            float sinH = Mathf.Sin(headingRad);
            float scale = (TexSize * 0.48f) / Mathf.Max(80f, viewRadiusMeters);
            float half = TexSize * 0.5f;

            TruckGpsRoadGraph graph = gpsController.RoadGraph;

            // 1. Draw all road graph segments (color-coded by road class & truck restrictions!)
            Color32 freewayCol = new Color32(45, 130, 215, 255);
            Color32 roadCol = new Color32(110, 124, 140, 255);
            Color32 dirtCol = new Color32(132, 92, 54, 255);
            Color32 hazardCol = new Color32(220, 48, 48, 255);

            for (int i = 0; i < _cachedEdges.Count; i++)
            {
                RoadGraphEdge e = _cachedEdges[i];
                if (!graph.Nodes.TryGetValue(e.FromNodeId, out RoadGraphNode a) ||
                    !graph.Nodes.TryGetValue(e.ToNodeId, out RoadGraphNode b)) continue;

                WorldToHeadingUpPixel(a.X, a.Z, pos.x, pos.z, cosH, sinH, scale, half, out int ax, out int ay);
                WorldToHeadingUpPixel(b.X, b.Z, pos.x, pos.z, cosH, sinH, scale, half, out int bx, out int by);

                Color32 col = roadCol;
                if (e.BridgeClearanceMeters < 4.15f || e.WeightLimitTons < 45f) col = hazardCol;
                else if (e.RoadClass == RoadSegmentClass.InterstateFreeway || e.RoadClass == RoadSegmentClass.CityBeltway) col = freewayCol;
                else if (e.RoadClass == RoadSegmentClass.UnpavedGravelHaul || e.RoadClass == RoadSegmentClass.TimberMudTrack) col = dirtCol;

                DrawThickLine(ax, ay, bx, by, col, thickness: 2);
            }

            // 2. Draw active Truck-Legal Route Polyline in glowing GPS Gold/Orange!
            GpsRoutePlan route = gpsController.ActiveRoute;
            if (route != null && route.Success && route.Steps.Count > 1)
            {
                Color32 routeCol = new Color32(255, 178, 24, 255);
                for (int i = Mathf.Max(0, gpsController.CurrentStepIndex); i < route.Steps.Count - 1; i++)
                {
                    GpsRouteStep a = route.Steps[i];
                    GpsRouteStep b = route.Steps[i + 1];
                    WorldToHeadingUpPixel(a.WorldX, a.WorldZ, pos.x, pos.z, cosH, sinH, scale, half, out int ax, out int ay);
                    WorldToHeadingUpPixel(b.WorldX, b.WorldZ, pos.x, pos.z, cosH, sinH, scale, half, out int bx, out int by);
                    DrawThickLine(ax, ay, bx, by, routeCol, thickness: 4);
                }

                // Destination Beacon Dot (Bright Green)
                GpsRouteStep dest = route.Steps[route.Steps.Count - 1];
                WorldToHeadingUpPixel(dest.WorldX, dest.WorldZ, pos.x, pos.z, cosH, sinH, scale, half, out int dx, out int dy);
                DrawFilledCircle(dx, dy, 6, new Color32(36, 236, 98, 255));
            }

            // 3. Draw Centered Player Truck Heading Arrow (pointing UP in heading-up GPS view)
            int cx = TexSize / 2;
            int cy = TexSize / 2;
            Color32 arrowCol = new Color32(255, 255, 255, 255);
            DrawThickLine(cx, cy + 10, cx - 7, cy - 8, arrowCol, 2);
            DrawThickLine(cx, cy + 10, cx + 7, cy - 8, arrowCol, 2);
            DrawThickLine(cx - 7, cy - 8, cx + 7, cy - 8, arrowCol, 2);

            _gpsTexture.SetPixels32(_pixels);
            _gpsTexture.Apply(false);
        }

        private static void WorldToHeadingUpPixel(
            float wx, float wz, float px, float pz,
            float cosH, float sinH, float scale, float half,
            out int outX, out int outY)
        {
            float dx = wx - px;
            float dz = wz - pz;
            // Rotate into truck's local forward (+Y on texture = forward, +X on texture = right)
            float localRight = dx * cosH - dz * sinH;
            float localFwd = dx * sinH + dz * cosH;
            outX = Mathf.RoundToInt(half + localRight * scale);
            outY = Mathf.RoundToInt(half + localFwd * scale);
        }

        private void DrawThickLine(int x0, int y0, int x1, int y1, Color32 col, int thickness)
        {
            // Fast bounding reject
            if ((x0 < -20 && x1 < -20) || (x0 >= TexSize + 20 && x1 >= TexSize + 20) ||
                (y0 < -20 && y1 < -20) || (y0 >= TexSize + 20 && y1 >= TexSize + 20))
            {
                return;
            }

            int dx = Mathf.Abs(x1 - x0);
            int dy = Mathf.Abs(y1 - y0);
            int steps = Mathf.Max(dx, dy);
            if (steps == 0)
            {
                StampPixel(x0, y0, col, thickness);
                return;
            }

            float xInc = (x1 - x0) / (float)steps;
            float yInc = (y1 - y0) / (float)steps;
            float fx = x0;
            float fy = y0;
            for (int s = 0; s <= steps; s++)
            {
                StampPixel(Mathf.RoundToInt(fx), Mathf.RoundToInt(fy), col, thickness);
                fx += xInc;
                fy += yInc;
            }
        }

        private void StampPixel(int x, int y, Color32 col, int thickness)
        {
            int r = thickness / 2;
            for (int ox = -r; ox <= r; ox++)
            {
                int px = x + ox;
                if (px < 0 || px >= TexSize) continue;
                for (int oy = -r; oy <= r; oy++)
                {
                    int py = y + oy;
                    if (py < 0 || py >= TexSize) continue;
                    _pixels[py * TexSize + px] = col;
                }
            }
        }

        private void DrawFilledCircle(int cx, int cy, int radius, Color32 col)
        {
            int r2 = radius * radius;
            for (int ox = -radius; ox <= radius; ox++)
            {
                int px = cx + ox;
                if (px < 0 || px >= TexSize) continue;
                for (int oy = -radius; oy <= radius; oy++)
                {
                    int py = cy + oy;
                    if (py < 0 || py >= TexSize || ox * ox + oy * oy > r2) continue;
                    _pixels[py * TexSize + px] = col;
                }
            }
        }
    }
}
