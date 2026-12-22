#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmericanDiesel.Editor
{
    /// <summary>
    /// Unity Editor tools for validating Blender 3D truck & cockpit .fbx/.glb imports
    /// against American Diesel socket standards, plus configuring Steam PC Standalone builds.
    /// </summary>
    public static class BlenderAssetPipelineTools
    {
        private static readonly string[] RequiredExteriorSockets = new string[]
        {
            "Socket_FifthWheel",
            "Socket_CenterOfMass",
            "Socket_Bumper",
            "Socket_Stacks",
            "Socket_CabDoorInteract",
            "Wheel_FL", "Wheel_FR", "Wheel_RL1", "Wheel_RR1", "Wheel_RL2", "Wheel_RR2"
        };

        private static readonly string[] RequiredCockpitSockets = new string[]
        {
            "Socket_CabEyeAnchor",
            "Socket_SteeringWheel",
            "Socket_NeedleSpeedo",
            "Socket_NeedleRpm",
            "Socket_NeedleFuel",
            "Socket_LeftMirrorCam",
            "Socket_RightMirrorCam"
        };

        [MenuItem("American Diesel/4. Validate & Auto-Socket Selected Blender Truck", false, 4)]
        public static void ValidateSelectedBlenderTruck()
        {
            GameObject selected = Selection.activeGameObject;
            if (selected == null)
            {
                Debug.LogWarning("[American Diesel] Select a truck or cockpit GameObject in the Hierarchy first.");
                return;
            }

            int totalTris = 0;
            MeshFilter[] filters = selected.GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < filters.Length; i++)
            {
                if (filters[i].sharedMesh != null)
                {
                    totalTris += filters[i].sharedMesh.triangles.Length / 3;
                }
            }

            List<string> createdSockets = new List<string>();
            EnsureSockets(selected.transform, RequiredExteriorSockets, createdSockets);
            EnsureSockets(selected.transform, RequiredCockpitSockets, createdSockets);

            string budgetNote = totalTris <= 45000 ? "ANDROID + STEAM READY" :
                                totalTris <= 80000 ? "STEAM HERO READY (add LOD1 for Android)" :
                                "OVER BUDGET — add LOD1/LOD2 decimation in Blender";

            Debug.Log(
                $"[American Diesel] Validated '{selected.name}': {totalTris:N0} tris ({budgetNote}). " +
                $"Auto-created {createdSockets.Count} missing socket placeholders: {string.Join(", ", createdSockets)}");
        }

        [MenuItem("American Diesel/5. Configure Steam PC Build Settings", false, 5)]
        public static void ConfigureSteamPcBuildSettings()
        {
            PlayerSettings.companyName = "AmericanDieselStudios";
            PlayerSettings.productName = "American Diesel";
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;

            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
            Time.fixedDeltaTime = 0.02f;

            Debug.Log("[American Diesel] Configured Steam PC Standalone build settings (1080p FullScreenWindow, IL2CPP, 50Hz fixed physics).");
        }

        private static void EnsureSockets(Transform root, string[] socketNames, List<string> created)
        {
            for (int i = 0; i < socketNames.Length; i++)
            {
                string name = socketNames[i];
                if (FindRecursive(root, name) == null)
                {
                    GameObject socket = new GameObject(name);
                    socket.transform.SetParent(root, false);
                    created.Add(name);
                }
            }
        }

        private static Transform FindRecursive(Transform parent, string targetName)
        {
            if (parent.name == targetName) return parent;
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform found = FindRecursive(parent.GetChild(i), targetName);
                if (found != null) return found;
            }
            return null;
        }
    }
}
#endif
