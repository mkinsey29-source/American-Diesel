using System.Collections.Generic;
using UnityEngine;

namespace AmericanDiesel.Runtime.World
{
    /// <summary>
    /// Sturdy rural winch anchor placed on Douglas Fir trees, quarry rock bollards,
    /// and river-ford bridge pilings so vocational trucks can attach a hydraulic winch cable.
    /// Registers itself in a static active list to avoid per-step scene scans.
    /// </summary>
    public class WinchAnchorPoint : MonoBehaviour
    {
        private static readonly List<WinchAnchorPoint> _activeAnchors = new List<WinchAnchorPoint>();

        [SerializeField] private string anchorLabel = "Sturdy Douglas Fir Tree";
        [SerializeField] private float hookHeightOffset = 1.15f;

        public static IReadOnlyList<WinchAnchorPoint> ActiveAnchors => _activeAnchors;

        public string AnchorLabel => anchorLabel;
        public Vector3 HookWorldPosition => transform.position + Vector3.up * hookHeightOffset;

        private void OnEnable()
        {
            if (!_activeAnchors.Contains(this))
            {
                _activeAnchors.Add(this);
            }
        }

        private void OnDisable()
        {
            _activeAnchors.Remove(this);
        }

        public void Configure(string label, float heightOffset = 1.15f)
        {
            anchorLabel = label;
            hookHeightOffset = heightOffset;
        }
    }
}
