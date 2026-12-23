using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Gameplay;

namespace AmericanDiesel.Runtime.World
{
    public sealed class RuralBackcountryBuildResult
    {
        public DockBayTrigger[] RuralDocks;
        public Transform[] SafeRecoveryTurnouts;
    }

    /// <summary>
    /// Constructs 4 detailed Pacific Northwest rural extraction zones directly connected to Harbor City:
    /// 1. Cascade Timber Sawmill & Log Yard (East off Z=218)
    /// 2. Timber Ridge Logging Mountains: Off-Camber Mud Washout, Narrow Plank Creek Bridge, Deep Mud Bog & Winch Pines (North Z=215..520)
    /// 3. Redrock Open-Pit Quarry & Banked Mountain Switchbacks (Northeast X=+50..+210, Z=255..410)
    /// 4. River Valley Farms, Flooded Creek Ford & Twin Grain Silos (West X=-95..-225, Z=152..275)
    /// </summary>
    public static class RuralBackcountryBuilder
    {
        public static RuralBackcountryBuildResult BuildPacificNorthwestRuralZones(Transform worldParent, Shader lit)
        {
            GameObject root = new GameObject("PacificNorthwest_RuralBackcountry");
            root.transform.SetParent(worldParent, false);

            Material gravelMat = MakeMat(lit, new Color(0.45f, 0.42f, 0.38f), 0.0f, 0.14f);
            Material dirtMat = MakeMat(lit, new Color(0.32f, 0.22f, 0.14f), 0.0f, 0.12f);
            Material mudMat = MakeMat(lit, new Color(0.18f, 0.12f, 0.07f), 0.06f, 0.62f);
            Material rockMat = MakeMat(lit, new Color(0.46f, 0.37f, 0.30f), 0.02f, 0.18f);
            Material woodPlankMat = MakeMat(lit, new Color(0.44f, 0.29f, 0.16f), 0.0f, 0.16f);
            Material creekWaterMat = MakeMat(lit, new Color(0.10f, 0.34f, 0.44f), 0.15f, 0.88f);
            Material barnRedMat = MakeMat(lit, new Color(0.64f, 0.14f, 0.12f), 0.05f, 0.28f);
            Material siloMetalMat = MakeMat(lit, new Color(0.76f, 0.78f, 0.80f), 0.78f, 0.68f);
            Material trunkMat = MakeMat(lit, new Color(0.25f, 0.15f, 0.09f), 0f, 0.10f);
            Material pineMat = MakeMat(lit, new Color(0.07f, 0.22f, 0.11f), 0f, 0.12f);

            List<DockBayTrigger> docks = new List<DockBayTrigger>();
            List<Transform> turnouts = new List<Transform>();

            // Safe Turnout #0: Top of Harbor City Boulevard before rural hills
            turnouts.Add(CreateTurnout(root.transform, "Turnout_NorthBlvdExit", new Vector3(3.66f, 0.2f, 206f), Quaternion.identity));

            // =========================================================================
            // ZONE 1: CASCADE TIMBER SAWMILL & LUMBER YARD (East Branch off Z=218)
            // =========================================================================
            GameObject sawmillRoad = CreateBlock("Sawmill_GravelAccessRoad", root.transform, new Vector3(44f, 0.04f, 218f), new Vector3(68f, 0.24f, 14f), gravelMat, true);
            sawmillRoad.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.12f);

            GameObject sawmillYard = CreateBlock("CascadeSawmill_MainYard", root.transform, new Vector3(96f, 0.04f, 218f), new Vector3(52f, 0.24f, 44f), gravelMat, true);
            sawmillYard.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.15f);

            CreateBlock("Sawmill_MainMillShed", root.transform, new Vector3(114f, 5.2f, 230f), new Vector3(18f, 10.4f, 18f), barnRedMat, true);
            CreateBlock("Sawmill_SawdustHopper", root.transform, new Vector3(116f, 6.2f, 206f), new Vector3(6.5f, 12.4f, 6.5f), siloMetalMat, true);
            CreateBlock("Sawmill_StackedLogsDeck", root.transform, new Vector3(84f, 1.5f, 234f), new Vector3(16f, 3.0f, 6.5f), woodPlankMat, true);

            docks.Add(BuildRuralDockBay(root.transform, BuiltDockIds.CascadeSawmill, "Cascade Timber Sawmill Lumber Dock", DockDifficulty.StandardSightSide90,
                new Vector3(98f, 0.20f, 214f), Quaternion.Euler(0f, -90f, 0f), 15.0f, 4.2f, lit));
            turnouts.Add(CreateTurnout(root.transform, "Turnout_SawmillYard", new Vector3(80f, 0.2f, 214f), Quaternion.Euler(0f, -90f, 0f)));

            // =========================================================================
            // ZONE 2: TIMBER RIDGE — OFF-CAMBER MUD, NARROW PLANK BRIDGE & WINCH BOG
            // =========================================================================
            // Segment A: Steep 10% Climbing Gravel Haul Road (Z = 212..294, rises 0 -> 8.2m)
            GameObject timberClimb = CreateBlock("TimberRidge_10PctGravelGrade", root.transform, new Vector3(0f, 4.1f, 253f), new Vector3(15f, 0.4f, 84f), gravelMat, true);
            timberClimb.transform.rotation = Quaternion.Euler(-5.6f, 0f, 0f);
            timberClimb.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.22f);

            // Segment B: OFF-CAMBER MUD WASHOUT (Tilted laterally 8.5° & -7.5° to test rollover balance!)
            GameObject camber1 = CreateBlock("TimberRidge_OffCamberMud_LeftTilt", root.transform, new Vector3(0f, 8.15f, 318f), new Vector3(14f, 0.45f, 48f), mudMat, true);
            camber1.transform.rotation = Quaternion.Euler(0f, 0f, 8.2f);
            camber1.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.MudTrack, 0.85f);

            GameObject camber2 = CreateBlock("TimberRidge_OffCamberMud_RightTilt", root.transform, new Vector3(0f, 8.15f, 364f), new Vector3(14f, 0.45f, 46f), mudMat, true);
            camber2.transform.rotation = Quaternion.Euler(0f, 0f, -7.8f);
            camber2.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.MudTrack, 0.90f);

            // Segment C: NARROW PLANK TIMBER CREEK BRIDGE (4.4m wide — stay straight in your mirrors!)
            CreateBlock("MountainCreek_WaterChannel", root.transform, new Vector3(0f, 5.2f, 404f), new Vector3(95f, 0.4f, 26f), creekWaterMat, false);
            GameObject timberBridge = CreateBlock("TimberRidge_NarrowPlankBridge", root.transform, new Vector3(0f, 8.25f, 404f), new Vector3(4.5f, 0.45f, 36f), woodPlankMat, true);
            timberBridge.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.1f);
            // Low wooden bridge guard logs on left & right edge
            CreateBlock("BridgeGuardLog_L", root.transform, new Vector3(-2.15f, 8.62f, 404f), new Vector3(0.28f, 0.34f, 36f), trunkMat, true);
            CreateBlock("BridgeGuardLog_R", root.transform, new Vector3( 2.15f, 8.62f, 404f), new Vector3(0.28f, 0.34f, 36f), trunkMat, true);

            // Segment D: DEEP LOGGING MUD BOG WITH STURDY WINCH PINE TREES (Z = 422..474)
            GameObject deepBog = CreateBlock("TimberRidge_DeepLoggingBog", root.transform, new Vector3(0f, 8.2f, 448f), new Vector3(15f, 0.45f, 54f), mudMat, true);
            deepBog.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.MudTrack, 0.96f);

            // Segment E: UPPER TIMBER RIDGE CLEAR-CUT LANDING PAD (Z = 475..555)
            GameObject upperLanding = CreateBlock("TimberRidge_UpperClearCutLanding", root.transform, new Vector3(0f, 8.3f, 515f), new Vector3(54f, 0.45f, 82f), dirtMat, true);
            upperLanding.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.LooseDirt, 0.35f);

            docks.Add(BuildRuralDockBay(root.transform, BuiltDockIds.TimberRidgeLanding, "Timber Ridge Upper Clear-Cut Landing", DockDifficulty.EasyPullThrough,
                new Vector3(0f, 8.62f, 524f), Quaternion.identity, 16.5f, 5.0f, lit));
            turnouts.Add(CreateTurnout(root.transform, "Turnout_TimberBeforeBridge", new Vector3(0f, 8.6f, 384f), Quaternion.identity));
            turnouts.Add(CreateTurnout(root.transform, "Turnout_TimberUpperLanding", new Vector3(0f, 8.6f, 490f), Quaternion.identity));

            // Sturdy Douglas Fir Winch Trees along Timber Ridge Mud Washouts & Deep Bog
            float[] winchZ = new float[] { 305f, 338f, 372f, 430f, 456f, 476f };
            for (int i = 0; i < winchZ.Length; i++)
            {
                float side = (i % 2 == 0) ? -9.5f : 9.5f;
                SpawnWinchPineTree(root.transform, $"TimberWinchPine_{i}", new Vector3(side, 8.2f, winchZ[i]), trunkMat, pineMat);
            }

            // =========================================================================
            // ZONE 3: REDROCK OPEN-PIT QUARRY & ROCKY MOUNTAIN SWITCHBACK (Northeast)
            // =========================================================================
            // Eastbound rocky climb leaving Timber Ridge base at Z=292 -> X=+135
            GameObject quarryLeg1 = CreateBlock("Redrock_RockyHaulClimbLeg1", root.transform, new Vector3(68f, 11.2f, 292f), new Vector3(124f, 0.45f, 13.5f), rockMat, true);
            quarryLeg1.transform.rotation = Quaternion.Euler(0f, 0f, 3.2f); // Climbing Eastbound!
            quarryLeg1.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.30f);

            // Banked 180-degree Mountain Hairpin Switchback Pad at X=+138, Z=315 (with outer boulder barrier & winch bollard!)
            GameObject switchbackPad = CreateBlock("Redrock_HairpinSwitchbackPad", root.transform, new Vector3(138f, 14.5f, 314f), new Vector3(34f, 0.5f, 48f), rockMat, true);
            switchbackPad.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.25f);
            CreateBlock("QuarrySwitchback_BoulderBarrier", root.transform, new Vector3(154f, 16.0f, 314f), new Vector3(2.8f, 2.5f, 44f), rockMat, true);
            SpawnWinchBollard(root.transform, "QuarrySwitchback_WinchBollard", new Vector3(148f, 14.8f, 332f), "Quarry Rock Anchor Bollard", rockMat);

            // Steep Upper Quarry Ramp heading North-West into Open-Pit Crusher Bench (Z=338..410)
            GameObject quarryLeg2 = CreateBlock("Redrock_UpperPitClimbLeg2", root.transform, new Vector3(138f, 17.6f, 372f), new Vector3(14f, 0.45f, 70f), rockMat, true);
            quarryLeg2.transform.rotation = Quaternion.Euler(-5.0f, 0f, 0f);
            quarryLeg2.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.LooseDirt, 0.40f);

            // Upper Quarry Pit Loading Bench & Rock Crusher Tower
            GameObject quarryPit = CreateBlock("Redrock_UpperQuarryBench", root.transform, new Vector3(138f, 20.6f, 434f), new Vector3(58f, 0.5f, 58f), rockMat, true);
            quarryPit.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.20f);
            CreateBlock("Redrock_CrusherHopperTower", root.transform, new Vector3(158f, 26.2f, 448f), new Vector3(14f, 11.2f, 14f), siloMetalMat, true);

            docks.Add(BuildRuralDockBay(root.transform, BuiltDockIds.RedrockQuarryBench, "Redrock Quarry Upper Crusher Bench", DockDifficulty.HeavyHaulOversizePad,
                new Vector3(132f, 20.95f, 438f), Quaternion.identity, 20.0f, 4.8f, lit));
            turnouts.Add(CreateTurnout(root.transform, "Turnout_QuarrySwitchback", new Vector3(136f, 14.9f, 314f), Quaternion.identity));
            turnouts.Add(CreateTurnout(root.transform, "Turnout_QuarryUpperBench", new Vector3(122f, 21.0f, 422f), Quaternion.identity));

            // =========================================================================
            // ZONE 4: RIVER VALLEY FARMS, FLOODED CREEK FORD & GRAIN SILOS (West)
            // =========================================================================
            // Dirt Farm Lane heading West from Industrial Cross Ave (X=-95..-165, Z=152)
            GameObject farmLane1 = CreateBlock("RiverValley_FarmDirtLane", root.transform, new Vector3(-124f, 0.04f, 152f), new Vector3(62f, 0.24f, 11f), dirtMat, true);
            farmLane1.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.LooseDirt, 0.35f);

            // FLOODED RIVER CREEK FORD (Rushing water + submerged gravel bed + bank winch pilings!)
            CreateBlock("RiverValley_FloodedCreekWater", root.transform, new Vector3(-172f, 0.26f, 152f), new Vector3(36f, 0.30f, 90f), creekWaterMat, false);
            GameObject fordBed = CreateBlock("RiverValley_SubmergedFordBed", root.transform, new Vector3(-172f, -0.18f, 152f), new Vector3(38f, 0.25f, 12f), mudMat, true);
            fordBed.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.RiverFord, 0.75f);
            SpawnWinchBollard(root.transform, "RiverFord_WestBankPiling", new Vector3(-194f, 0.1f, 158f), "River Ford Steel Piling", trunkMat);
            SpawnWinchBollard(root.transform, "RiverFord_EastBankPiling", new Vector3(-150f, 0.1f, 146f), "River Ford Steel Piling", trunkMat);

            // Farm Yard, Twin Galvanized Grain Silos & Timber Barn (X=-225, Z=152)
            GameObject farmYard = CreateBlock("RiverValley_FarmGrainYard", root.transform, new Vector3(-224f, 0.04f, 152f), new Vector3(68f, 0.24f, 52f), dirtMat, true);
            farmYard.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.LooseDirt, 0.22f);

            CreateBlock("RiverValley_TimberBarn", root.transform, new Vector3(-244f, 4.8f, 168f), new Vector3(18f, 9.6f, 14f), barnRedMat, true);
            CreateBlock("RiverValley_GrainSilo_1", root.transform, new Vector3(-244f, 7.5f, 142f), new Vector3(7.2f, 15f, 7.2f), siloMetalMat, true);
            CreateBlock("RiverValley_GrainSilo_2", root.transform, new Vector3(-234f, 7.5f, 142f), new Vector3(7.2f, 15f, 7.2f), siloMetalMat, true);

            docks.Add(BuildRuralDockBay(root.transform, BuiltDockIds.RiverValleySilos, "River Valley Grain Silos Loading Bay", DockDifficulty.StandardSightSide90,
                new Vector3(-224f, 0.20f, 152f), Quaternion.Euler(0f, 90f, 0f), 15.0f, 4.4f, lit));
            turnouts.Add(CreateTurnout(root.transform, "Turnout_RiverValleyFarmYard", new Vector3(-206f, 0.2f, 152f), Quaternion.Euler(0f, 90f, 0f)));

            return new RuralBackcountryBuildResult
            {
                RuralDocks = docks.ToArray(),
                SafeRecoveryTurnouts = turnouts.ToArray()
            };
        }

        private static void SpawnWinchPineTree(Transform parent, string name, Vector3 groundPos, Material trunkMat, Material pineMat)
        {
            GameObject tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.position = groundPos;
            CreateBlock("Trunk", tree.transform, new Vector3(0f, 4.0f, 0f), new Vector3(0.85f, 8.0f, 0.85f), trunkMat, true);
            CreateBlock("Canopy", tree.transform, new Vector3(0f, 10.2f, 0f), new Vector3(5.2f, 8.0f, 5.2f), pineMat, false);
            tree.AddComponent<WinchAnchorPoint>().Configure("Sturdy Douglas Fir Winch Tree", 1.2f);
        }

        private static void SpawnWinchBollard(Transform parent, string name, Vector3 groundPos, string label, Material mat)
        {
            GameObject bollard = new GameObject(name);
            bollard.transform.SetParent(parent, false);
            bollard.transform.position = groundPos;
            CreateBlock("AnchorPost", bollard.transform, new Vector3(0f, 0.9f, 0f), new Vector3(0.65f, 1.8f, 0.65f), mat, true);
            bollard.AddComponent<WinchAnchorPoint>().Configure(label, 1.1f);
        }

        private static Transform CreateTurnout(Transform parent, string name, Vector3 pos, Quaternion rot)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = rot;
            return go.transform;
        }

        private static DockBayTrigger BuildRuralDockBay(
            Transform parent, string dockId, string depotName, DockDifficulty difficulty,
            Vector3 centerPos, Quaternion rot, float len, float width, Shader lit)
        {
            GameObject root = new GameObject($"RuralDock_{depotName}");
            root.transform.SetParent(parent, false);
            root.transform.position = centerPos;
            root.transform.rotation = rot;

            Material railMat = MakeMat(lit, Color.yellow, 0.1f, 0.5f);
            Renderer l = CreateBlock("GuideRail_L", root.transform, new Vector3(-width * 0.5f, 0.08f, 0f), new Vector3(0.24f, 0.14f, len), railMat, false).GetComponent<Renderer>();
            Renderer r = CreateBlock("GuideRail_R", root.transform, new Vector3( width * 0.5f, 0.08f, 0f), new Vector3(0.24f, 0.14f, len), railMat, false).GetComponent<Renderer>();
            Renderer stop = CreateBlock("StopLine", root.transform, new Vector3(0f, 0.08f, -len * 0.5f), new Vector3(width, 0.16f, 0.35f), railMat, false).GetComponent<Renderer>();

            DockBayTrigger dock = root.AddComponent<DockBayTrigger>();
            dock.Configure(dockId, depotName, difficulty, new Renderer[] { l, r, stop });
            return dock;
        }

        private static GameObject CreateBlock(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool withCollider)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!withCollider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        private static Material MakeMat(Shader shader, Color c, float metallic, float smoothness)
        {
            Material m = new Material(shader);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            return m;
        }
    }
}
