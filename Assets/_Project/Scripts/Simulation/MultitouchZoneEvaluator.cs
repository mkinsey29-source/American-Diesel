using System.Collections.Generic;

namespace AmericanDiesel.Simulation
{
    public struct TouchPoint2D
    {
        public int FingerId;
        public float GuiX;
        public float GuiY;
        public bool IsActive;
    }

    public struct TouchRect2D
    {
        public float X;
        public float Y;
        public float Width;
        public float Height;

        public TouchRect2D(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public bool Contains(float px, float py)
        {
            return px >= X && px <= (X + Width) &&
                   py >= Y && py <= (Y + Height);
        }
    }

    /// <summary>
    /// Pure C# multitouch hit-tester supporting simultaneous independent finger holds
    /// (e.g., left thumb steering while right thumb presses GAS/BRAKE/SPIKE, or walking
    /// forward on foot while looking left/right on Android tablets).
    /// </summary>
    public static class MultitouchZoneEvaluator
    {
        /// <summary>
        /// Converts Unity bottom-left screen Y into IMGUI top-left GUI Y.
        /// </summary>
        public static float ScreenToGuiY(float screenY, float screenHeight)
        {
            return screenHeight - screenY;
        }

        public static bool IsAnyTouchInside(TouchRect2D rect, IReadOnlyList<TouchPoint2D> activePoints)
        {
            if (activePoints == null || activePoints.Count == 0) return false;
            for (int i = 0; i < activePoints.Count; i++)
            {
                TouchPoint2D pt = activePoints[i];
                if (!pt.IsActive) continue;
                if (rect.Contains(pt.GuiX, pt.GuiY))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool[] EvaluateZones(IReadOnlyList<TouchRect2D> zones, IReadOnlyList<TouchPoint2D> activePoints)
        {
            if (zones == null) return new bool[0];
            bool[] results = new bool[zones.Count];
            for (int i = 0; i < zones.Count; i++)
            {
                results[i] = IsAnyTouchInside(zones[i], activePoints);
            }
            return results;
        }
    }
}
