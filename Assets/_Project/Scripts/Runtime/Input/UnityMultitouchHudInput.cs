using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Input
{
    /// <summary>
    /// Tracks every active touch finger independently (via UnityEngine.Input.touches, with mouse
    /// fallback for desktop/Editor testing) so IMGUI tablet controls like STEER + GAS or
    /// on-foot WALK + LOOK can be held simultaneously without GUI.RepeatButton hot-control locks.
    /// </summary>
    public static class UnityMultitouchHudInput
    {
        private static readonly List<TouchPoint2D> _framePoints = new List<TouchPoint2D>(10);
        private static int _lastSampledFrame = -1;

        public static IReadOnlyList<TouchPoint2D> GetActiveGuiPointers()
        {
            int frame = Time.frameCount;
            if (_lastSampledFrame == frame)
            {
                return _framePoints;
            }

            _lastSampledFrame = frame;
            _framePoints.Clear();

            float screenH = Screen.height;
            int touchCount = UnityEngine.Input.touchCount;
            if (touchCount > 0)
            {
                for (int i = 0; i < touchCount; i++)
                {
                    Touch t = UnityEngine.Input.GetTouch(i);
                    bool active = t.phase == TouchPhase.Began ||
                                  t.phase == TouchPhase.Moved ||
                                  t.phase == TouchPhase.Stationary;
                    if (!active) continue;

                    _framePoints.Add(new TouchPoint2D
                    {
                        FingerId = t.fingerId,
                        GuiX = t.position.x,
                        GuiY = MultitouchZoneEvaluator.ScreenToGuiY(t.position.y, screenH),
                        IsActive = true
                    });
                }
            }
            else if (UnityEngine.Input.GetMouseButton(0))
            {
                Vector3 mouse = UnityEngine.Input.mousePosition;
                _framePoints.Add(new TouchPoint2D
                {
                    FingerId = -1,
                    GuiX = mouse.x,
                    GuiY = MultitouchZoneEvaluator.ScreenToGuiY(mouse.y, screenH),
                    IsActive = true
                });
            }

            return _framePoints;
        }

        public static bool IsRectHeld(Rect guiRect)
        {
            var zone = new TouchRect2D(guiRect.x, guiRect.y, guiRect.width, guiRect.height);
            return MultitouchZoneEvaluator.IsAnyTouchInside(zone, GetActiveGuiPointers());
        }

        /// <summary>
        /// Draws a multitouch-capable hold control using GUI.Box and returns true whenever
        /// any active finger (or left mouse button when no touches exist) is inside the rect.
        /// </summary>
        public static bool DrawMultitouchHoldButton(Rect rect, string label, GUIStyle idleStyle, GUIStyle activeStyle)
        {
            bool held = IsRectHeld(rect);
            GUI.Box(rect, label, held && activeStyle != null ? activeStyle : idleStyle);
            return held;
        }
    }
}
