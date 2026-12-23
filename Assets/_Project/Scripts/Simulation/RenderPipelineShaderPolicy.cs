namespace AmericanDiesel.Simulation
{
    /// <summary>
    /// Pure C# shader selection policy that keeps runtime material creation consistent
    /// with the active render pipeline (URP vs. Built-in RP) so URP shaders are never
    /// bound while Built-in Render Pipeline is active (which renders pink in Unity).
    /// Also defines the exact list of shaders that must be retained in Android builds.
    /// </summary>
    public static class RenderPipelineShaderPolicy
    {
        public const string UrpLitShaderName = "Universal Render Pipeline/Lit";
        public const string UrpUnlitShaderName = "Universal Render Pipeline/Unlit";
        public const string BuiltInStandardShaderName = "Standard";
        public const string BuiltInUnlitColorShaderName = "Unlit/Color";
        public const string BuiltInUnlitTextureShaderName = "Unlit/Texture";

        public static readonly string[] RequiredAlwaysIncludedShaderNames = new[]
        {
            UrpLitShaderName,
            UrpUnlitShaderName,
            BuiltInStandardShaderName,
            BuiltInUnlitColorShaderName,
            BuiltInUnlitTextureShaderName
        };

        public static string SelectLitShaderName(bool isScriptableRenderPipelineActive)
        {
            return isScriptableRenderPipelineActive ? UrpLitShaderName : BuiltInStandardShaderName;
        }

        public static string SelectUnlitColorShaderName(bool isScriptableRenderPipelineActive)
        {
            return isScriptableRenderPipelineActive ? UrpUnlitShaderName : BuiltInUnlitColorShaderName;
        }

        public static string SelectUnlitTextureShaderName(bool isScriptableRenderPipelineActive)
        {
            return isScriptableRenderPipelineActive ? UrpUnlitShaderName : BuiltInUnlitTextureShaderName;
        }
    }
}
