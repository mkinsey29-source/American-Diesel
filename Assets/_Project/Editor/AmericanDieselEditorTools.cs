#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Bootstrap;
using AmericanDiesel.Runtime.Data;

namespace AmericanDiesel.Editor
{
    /// <summary>
    /// One-click Unity Editor setup utilities for American Diesel:
    /// 1. Generates and saves the playable Phase 1 Vertical Slice scene.
    /// 2. Configures Android Tablet PlayerSettings (Vulkan, ARM64, IL2CPP, Landscape, ASTC, 60 FPS).
    /// 3. Generates ScriptableObject data assets for all Highway & Vocational trucks and contracts.
    /// </summary>
    public static class AmericanDieselEditorTools
    {
        [MenuItem("American Diesel/1. Create Phase 1 Vertical Slice Scene", false, 1)]
        public static void CreateVerticalSliceScene()
        {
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
