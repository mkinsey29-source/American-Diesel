using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.World
{
    public class SurfaceZone : MonoBehaviour
    {
        [SerializeField] private TerrainSurfaceType surfaceType = TerrainSurfaceType.Asphalt;
        [Range(0f, 1f)]
        [SerializeField] private float mudDepth = 0.0f;

        public TerrainSurfaceType SurfaceType => surfaceType;
        public float MudDepth => mudDepth;

        public void Configure(TerrainSurfaceType type, float depth = 0f)
        {
            surfaceType = type;
            mudDepth = Mathf.Clamp01(depth);
        }
    }
}
