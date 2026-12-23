using UnityEngine;
using UnityEngine.Rendering;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Rendering
{
    /// <summary>
    /// Central runtime shader resolver for all procedural materials.
    /// Prefers serialized references from Resources/AmericanDieselShaderCatalog (preserving
    /// shaders in Android builds) and checks GraphicsSettings.currentRenderPipeline before
    /// selecting URP shaders so materials never render pink if Built-in RP is active.
    /// </summary>
    public static class RuntimeShaderLibrary
    {
        public const string CatalogResourceName = "AmericanDieselShaderCatalog";

        private static RuntimeShaderCatalogAsset _cachedCatalog;
        private static bool _catalogLoadAttempted;

        public static bool IsScriptableRenderPipelineActive => GraphicsSettings.currentRenderPipeline != null;

        public static Shader GetLitShader()
        {
            RuntimeShaderCatalogAsset catalog = GetCatalog();
            bool srp = IsScriptableRenderPipelineActive;

            if (srp)
            {
                if (catalog != null && catalog.UrpLit != null) return catalog.UrpLit;
                Shader found = Shader.Find(RenderPipelineShaderPolicy.SelectLitShaderName(true));
                if (found != null) return found;
            }

            if (catalog != null && catalog.BuiltInStandard != null) return catalog.BuiltInStandard;
            return Shader.Find(RenderPipelineShaderPolicy.SelectLitShaderName(false))
                ?? Shader.Find(RenderPipelineShaderPolicy.UrpLitShaderName);
        }

        public static Shader GetUnlitColorShader()
        {
            RuntimeShaderCatalogAsset catalog = GetCatalog();
            bool srp = IsScriptableRenderPipelineActive;

            if (srp)
            {
                if (catalog != null && catalog.UrpUnlit != null) return catalog.UrpUnlit;
                Shader found = Shader.Find(RenderPipelineShaderPolicy.SelectUnlitColorShaderName(true));
                if (found != null) return found;
            }

            if (catalog != null && catalog.BuiltInUnlitColor != null) return catalog.BuiltInUnlitColor;
            return Shader.Find(RenderPipelineShaderPolicy.SelectUnlitColorShaderName(false))
                ?? Shader.Find(RenderPipelineShaderPolicy.UrpUnlitShaderName);
        }

        public static Shader GetUnlitTextureShader()
        {
            RuntimeShaderCatalogAsset catalog = GetCatalog();
            bool srp = IsScriptableRenderPipelineActive;

            if (srp)
            {
                if (catalog != null && catalog.UrpUnlit != null) return catalog.UrpUnlit;
                Shader found = Shader.Find(RenderPipelineShaderPolicy.SelectUnlitTextureShaderName(true));
                if (found != null) return found;
            }

            if (catalog != null && catalog.BuiltInUnlitTexture != null) return catalog.BuiltInUnlitTexture;
            return Shader.Find(RenderPipelineShaderPolicy.SelectUnlitTextureShaderName(false))
                ?? Shader.Find(RenderPipelineShaderPolicy.UrpUnlitShaderName);
        }

        private static RuntimeShaderCatalogAsset GetCatalog()
        {
            if (!_catalogLoadAttempted)
            {
                _catalogLoadAttempted = true;
                _cachedCatalog = Resources.Load<RuntimeShaderCatalogAsset>(CatalogResourceName);
            }
            return _cachedCatalog;
        }
    }
}
