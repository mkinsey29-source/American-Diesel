using UnityEngine;

namespace AmericanDiesel.Runtime.Rendering
{
    /// <summary>
    /// Serialized shader and keep-alive material catalog stored under Resources/.
    /// Direct asset references ensure Unity's Android IL2CPP / Vulkan build pipeline
    /// does not strip shaders that are also constructed procedurally at runtime.
    /// </summary>
    [CreateAssetMenu(fileName = "AmericanDieselShaderCatalog", menuName = "American Diesel/Shader Catalog")]
    public class RuntimeShaderCatalogAsset : ScriptableObject
    {
        public Shader UrpLit;
        public Shader UrpUnlit;
        public Shader BuiltInStandard;
        public Shader BuiltInUnlitColor;
        public Shader BuiltInUnlitTexture;
        public Material[] KeepAliveMaterials;
    }
}
