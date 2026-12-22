using UnityEngine;

namespace AmericanDiesel.Runtime.World
{
    /// <summary>
    /// Sturdy rural winch anchor placed on Douglas Fir trees, quarry rock bollards,
    /// and river-ford bridge pilings so vocational trucks can attach a hydraulic winch cable.
    /// </summary>
    public class WinchAnchorPoint : MonoBehaviour
    {
        [SerializeField] private string anchorLabel = "Sturdy Douglas Fir Tree";
        [SerializeField] private float hookHeightOffset = 1.15f;

        public string AnchorLabel => anchorLabel;
        public Vector3 HookWorldPosition => transform.position + Vector3.up * hookHeightOffset;

        public void Configure(string label, float heightOffset = 1.15f)
        {
            anchorLabel = label;
            hookHeightOffset = heightOffset;
        }
    }
}
