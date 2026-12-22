using UnityEngine;

namespace AmericanDiesel.Runtime.Vehicle
{
    /// <summary>
    /// Drives live Driver-Side and Passenger-Side truck mirrors using tablet-optimized
    /// RenderTextures (horizontally flipped like real glass, throttled at 30 Hz for smooth 60 FPS Android performance).
    /// Enables 100% first-person cab driving, reversing, and wide-turn heavy-haul tracking.
    /// </summary>
    public class TruckMirrorRig : MonoBehaviour
    {
        [Header("Mirror Cameras & Glass Meshes")]
        [SerializeField] private Camera leftMirrorCamera;
        [SerializeField] private Camera rightMirrorCamera;
        [SerializeField] private Renderer leftMirrorGlassRenderer;
        [SerializeField] private Renderer rightMirrorGlassRenderer;

        [Header("Android Tablet Performance")]
        [SerializeField] private int textureWidth = 256;
        [SerializeField] private int textureHeight = 512;
        [SerializeField] private float mirrorRefreshHz = 30f;

        private RenderTexture _leftMirrorRt;
        private RenderTexture _rightMirrorRt;
        private float _nextRenderTime;
        private bool _mirrorsActive = true;

        public RenderTexture LeftMirrorTexture => _leftMirrorRt;
        public RenderTexture RightMirrorTexture => _rightMirrorRt;

        public void ConfigureRuntimeMirrors(
            Camera leftCam,
            Camera rightCam,
            Renderer leftGlass,
            Renderer rightGlass)
        {
            leftMirrorCamera = leftCam;
            rightMirrorCamera = rightCam;
            leftMirrorGlassRenderer = leftGlass;
            rightMirrorGlassRenderer = rightGlass;
            InitializeRenderTextures();
        }

        public void SetMirrorsActive(bool active)
        {
            _mirrorsActive = active;
        }

        private void Awake()
        {
            if (leftMirrorCamera != null && rightMirrorCamera != null)
            {
                InitializeRenderTextures();
            }
        }

        private void InitializeRenderTextures()
        {
            ReleaseTextures();

            _leftMirrorRt = new RenderTexture(textureWidth, textureHeight, 16, RenderTextureFormat.Default)
            {
                name = "AmericanDiesel_LeftMirrorRT",
                antiAliasing = 1
            };
            _rightMirrorRt = new RenderTexture(textureWidth, textureHeight, 16, RenderTextureFormat.Default)
            {
                name = "AmericanDiesel_RightMirrorRT",
                antiAliasing = 1
            };

            SetupMirrorCamera(leftMirrorCamera, _leftMirrorRt);
            SetupMirrorCamera(rightMirrorCamera, _rightMirrorRt);

            ApplyMirrorMaterial(leftMirrorGlassRenderer, _leftMirrorRt);
            ApplyMirrorMaterial(rightMirrorGlassRenderer, _rightMirrorRt);
        }

        private static void SetupMirrorCamera(Camera cam, RenderTexture rt)
        {
            if (cam == null) return;
            cam.targetTexture = rt;
            cam.fieldOfView = 42f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 240f;
            cam.enabled = false; // Rendered manually at throttled Hz for mobile GPU savings
        }

        private static void ApplyMirrorMaterial(Renderer glassRenderer, RenderTexture rt)
        {
            if (glassRenderer == null || rt == null) return;
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null) unlit = Shader.Find("Unlit/Texture");
            Material mat = new Material(unlit);
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", rt);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", rt);
            // Flip horizontal UV (-1, 1) so the mirror reflects accurately like real side glass
            mat.mainTextureScale = new Vector2(-1f, 1f);
            mat.mainTextureOffset = new Vector2(1f, 0f);
            glassRenderer.sharedMaterial = mat;
        }

        private void LateUpdate()
        {
            if (!_mirrorsActive) return;
            if (Time.unscaledTime < _nextRenderTime) return;

            _nextRenderTime = Time.unscaledTime + (1f / Mathf.Max(10f, mirrorRefreshHz));

            if (leftMirrorCamera != null && _leftMirrorRt != null)
            {
                leftMirrorCamera.Render();
            }
            if (rightMirrorCamera != null && _rightMirrorRt != null)
            {
                rightMirrorCamera.Render();
            }
        }

        private void OnDestroy()
        {
            ReleaseTextures();
        }

        private void ReleaseTextures()
        {
            if (_leftMirrorRt != null)
            {
                _leftMirrorRt.Release();
                Destroy(_leftMirrorRt);
                _leftMirrorRt = null;
            }
            if (_rightMirrorRt != null)
            {
                _rightMirrorRt.Release();
                Destroy(_rightMirrorRt);
                _rightMirrorRt = null;
            }
        }
    }
}
