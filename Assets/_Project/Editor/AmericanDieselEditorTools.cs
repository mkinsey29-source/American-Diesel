#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Bootstrap;
using AmericanDiesel.Runtime.Data;
using AmericanDiesel.Runtime.Rendering;

namespace AmericanDiesel.Editor
{
    /// <summary>
    /// One-click Unity Editor setup utilities for American Diesel:
    /// 0. Creates and assigns the URP asset + Android shader keep-alive catalog and Always Included Shaders.
    /// 1. Generates and saves the playable Phase 1 Vertical Slice scene.
    /// 2. Configures Android Tablet PlayerSettings (Vulkan, ARM64, IL2CPP, Landscape, ASTC, 60 FPS).
    /// 3. Generates ScriptableObject data assets for all Highway & Vocational trucks and contracts.
    /// </summary>
    public static class AmericanDieselEditorTools
    {
        private const string SettingsDir = "Assets/_Project/Settings";
        private const string RendererDataPath = "Assets/_Project/Settings/AmericanDiesel_UniversalRenderer.asset";
        private const string UrpAssetPath = "Assets/_Project/Settings/AmericanDiesel_URPAsset.asset";
        private const string ResourcesDir = "Assets/_Project/Resources";
        private const string ShaderCatalogPath = "Assets/_Project/Resources/AmericanDieselShaderCatalog.asset";
        private const string KeepAliveMatDir = "Assets/_Project/Materials/ShaderKeepAlive";

        [MenuItem("American Diesel/0. Setup URP Pipeline Asset & Shader Catalog", false, 0)]
        public static void SetupUrpAndShaderCatalog()
        {
            Directory.CreateDirectory(SettingsDir);
            Directory.CreateDirectory(ResourcesDir);
            Directory.CreateDirectory(KeepAliveMatDir);

            // 1. Create or load UniversalRendererData and UniversalRenderPipelineAsset
            UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererDataPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, RendererDataPath);
            }

            UniversalRenderPipelineAsset urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (urpAsset == null)
            {
                urpAsset = UniversalRenderPipelineAsset.Create(rendererData);
                urpAsset.renderScale = 1.0f;
                urpAsset.msaaSampleCount = 2;
                urpAsset.shadowDistance = 120f;
                AssetDatabase.CreateAsset(urpAsset, UrpAssetPath);
            }

            // 2. Assign URP asset to GraphicsSettings and every QualitySettings level
            GraphicsSettings.defaultRenderPipeline = urpAsset;
            int previousQuality = QualitySettings.GetQualityLevel();
            int qualityCount = QualitySettings.names != null ? QualitySettings.names.Length : 0;
            for (int i = 0; i < qualityCount; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urpAsset;
            }
            if (qualityCount > 0)
            {
                QualitySettings.SetQualityLevel(previousQuality, false);
            }

            // 3. Create or update Resources/AmericanDieselShaderCatalog.asset and keep-alive materials
            RuntimeShaderCatalogAsset catalog = AssetDatabase.LoadAssetAtPath<RuntimeShaderCatalogAsset>(ShaderCatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<RuntimeShaderCatalogAsset>();
                AssetDatabase.CreateAsset(catalog, ShaderCatalogPath);
            }

            catalog.UrpLit = Shader.Find(RenderPipelineShaderPolicy.UrpLitShaderName);
            catalog.UrpUnlit = Shader.Find(RenderPipelineShaderPolicy.UrpUnlitShaderName);
            catalog.BuiltInStandard = Shader.Find(RenderPipelineShaderPolicy.BuiltInStandardShaderName);
            catalog.BuiltInUnlitColor = Shader.Find(RenderPipelineShaderPolicy.BuiltInUnlitColorShaderName);
            catalog.BuiltInUnlitTexture = Shader.Find(RenderPipelineShaderPolicy.BuiltInUnlitTextureShaderName);

            List<Material> keepAliveMaterials = new List<Material>();
            AddKeepAliveMaterial(keepAliveMaterials, "KeepAlive_URP_Lit.mat", catalog.UrpLit);
            AddKeepAliveMaterial(keepAliveMaterials, "KeepAlive_URP_Unlit.mat", catalog.UrpUnlit);
            AddKeepAliveMaterial(keepAliveMaterials, "KeepAlive_Standard.mat", catalog.BuiltInStandard);
            AddKeepAliveMaterial(keepAliveMaterials, "KeepAlive_Unlit_Color.mat", catalog.BuiltInUnlitColor);
            AddKeepAliveMaterial(keepAliveMaterials, "KeepAlive_Unlit_Texture.mat", catalog.BuiltInUnlitTexture);
            catalog.KeepAliveMaterials = keepAliveMaterials.ToArray();
            EditorUtility.SetDirty(catalog);

            // 4. Register required shaders in ProjectSettings/GraphicsSettings -> Always Included Shaders
            RegisterAlwaysIncludedShaders(RenderPipelineShaderPolicy.RequiredAlwaysIncludedShaderNames);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[American Diesel] Configured URP asset, assigned Graphics/Quality pipeline settings, saved Resources shader catalog, and registered Always Included Shaders.");
        }

        [MenuItem("American Diesel/1. Create Phase 1 Vertical Slice Scene", false, 1)]
        public static void CreateVerticalSliceScene()
        {
            if (GraphicsSettings.defaultRenderPipeline == null ||
                AssetDatabase.LoadAssetAtPath<RuntimeShaderCatalogAsset>(ShaderCatalogPath) == null)
            {
                SetupUrpAndShaderCatalog();
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject bootstrapGo = new GameObject("AmericanDiesel_VerticalSliceBootstrap");
            bootstrapGo.AddComponent<VerticalSliceBootstrap>();

            string scenesDir = "Assets/_Project/Scenes";
            if (!Directory.Exists(scenesDir))
            {
                Directory.CreateDirectory(scenesDir);
            }

            string scenePath = Path.Combine(scenesDir, "CascadeCounty_VerticalSlice.unity");
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.Refresh();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };

            Debug.Log($"[American Diesel] Saved playable Phase 1 scene at {scenePath}. Press Play to drive!");
        }

        [MenuItem("American Diesel/2. Configure Android Tablet Build Settings", false, 2)]
        public static void ConfigureAndroidTabletSettings()
        {
            PlayerSettings.companyName = "AmericanDieselStudios";
            PlayerSettings.productName = "American Diesel";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.americandiesel.trucksim");

            // Android Tablet Landscape-Only Orientation
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // Modern 64-bit Android Tablet Compilation (IL2CPP + ARM64)
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29; // Android 10+
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            // Graphics: Vulkan primary with OpenGL ES 3 fallback for broad tablet support
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
            {
                GraphicsDeviceType.Vulkan,
                GraphicsDeviceType.OpenGLES3
            });

            // Physics & Frame Rate Tuning
            Time.fixedDeltaTime = 0.02f;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;

            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            Debug.Log("[American Diesel] Configured Android Tablet PlayerSettings (Vulkan/GLES3, IL2CPP ARM64, Landscape, ASTC, API 29+).");
        }

        [MenuItem("American Diesel/3. Generate Default Truck & Contract Assets", false, 3)]
        public static void GenerateDefaultDataAssets()
        {
            string trucksDir = "Assets/_Project/Data/Trucks";
            string contractsDir = "Assets/_Project/Data/Contracts";
            Directory.CreateDirectory(trucksDir);
            Directory.CreateDirectory(contractsDir);

            foreach (TruckBuildConfig preset in TruckCatalog.GetAllSignaturePresets())
            {
                TruckPresetAsset asset = ScriptableObject.CreateInstance<TruckPresetAsset>();
                asset.Config = preset;
                string safeName = MakeSafeFilename(preset.PresetName);
                AssetDatabase.CreateAsset(asset, Path.Combine(trucksDir, $"{safeName}.asset"));
            }

            foreach (VocationalContract contract in ContractEconomyManager.CreateStarterContracts())
            {
                VocationalContractAsset asset = ScriptableObject.CreateInstance<VocationalContractAsset>();
                asset.Contract = contract;
                string safeName = MakeSafeFilename(contract.Id + "_" + contract.Title);
                AssetDatabase.CreateAsset(asset, Path.Combine(contractsDir, $"{safeName}.asset"));
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[American Diesel] Generated Highway & Vocational TruckPresetAssets and VocationalContractAssets in Assets/_Project/Data/.");
        }

        private static void AddKeepAliveMaterial(List<Material> targetList, string fileName, Shader shader)
        {
            if (shader == null) return;
            string matPath = Path.Combine(KeepAliveMatDir, fileName);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
                EditorUtility.SetDirty(mat);
            }
            targetList.Add(mat);
        }

        private static void RegisterAlwaysIncludedShaders(string[] shaderNames)
        {
            if (shaderNames == null || shaderNames.Length == 0) return;
            UnityEngine.Object graphicsSettingsObj = GraphicsSettings.GetGraphicsSettings();
            if (graphicsSettingsObj == null) return;

            SerializedObject serializedGraphics = new SerializedObject(graphicsSettingsObj);
            serializedGraphics.Update();
            SerializedProperty arrayProp = serializedGraphics.FindProperty("m_AlwaysIncludedShaders");
            if (arrayProp == null || !arrayProp.isArray) return;

            for (int s = 0; s < shaderNames.Length; s++)
            {
                Shader shader = Shader.Find(shaderNames[s]);
                if (shader == null) continue;

                bool alreadyPresent = false;
                for (int i = 0; i < arrayProp.arraySize; i++)
                {
                    if (arrayProp.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                    {
                        alreadyPresent = true;
                        break;
                    }
                }

                if (!alreadyPresent)
                {
                    int insertIndex = arrayProp.arraySize;
                    arrayProp.InsertArrayElementAtIndex(insertIndex);
                    arrayProp.GetArrayElementAtIndex(insertIndex).objectReferenceValue = shader;
                }
            }

            serializedGraphics.ApplyModifiedProperties();
        }

        private static string MakeSafeFilename(string raw)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                raw = raw.Replace(c, '_');
            }
            return raw.Replace(' ', '_').Replace("—", "").Replace("__", "_");
        }
    }
}
#endif
