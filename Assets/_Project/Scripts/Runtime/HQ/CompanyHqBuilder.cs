using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.World;
using AmericanDiesel.Runtime.Character;

namespace AmericanDiesel.Runtime.HQ
{
    public sealed class CompanyHqReferences
    {
        public Transform Root;
        public Transform PlayerTruckSpawnPoint;
        public Transform ShopBayDriveInCenter;
        public Transform OfficeInteriorAnchor;
        public HqInteractableTerminal DispatchDeskTerminal;
        public HqInteractableTerminal ShopConsoleTerminal;
        public HqInteractableTerminal YardBoardTerminal;
    }

    /// <summary>
    /// Constructs the physical Company HQ Compound:
    /// - Outdoor Concrete/Gravel Fleet Parking Yard with numbered stalls & parked company rig
    /// - Drive-In 2-Bay Customization & Repair Shop (5.2m tall roll-up doors for sleepers & lifted vocational rigs)
    /// - Walk-In Dispatch Office Building with interior floor, dispatch desk, and wall map board
    /// Designed so you can park outside, pull straight into the shop, OR step out of the cab and walk around on foot!
    /// </summary>
    public static class CompanyHqBuilder
    {
        public static CompanyHqReferences BuildCompanyHqCompound(Transform worldParent, Vector3 originPos, Shader litShader)
        {
            GameObject root = new GameObject("CompanyHQ_DispatchAndShopYard");
            root.transform.SetParent(worldParent, false);
            root.transform.position = originPos;

            Material yardConcrete = MakeMat(litShader, new Color(0.50f, 0.51f, 0.52f), 0.02f, 0.22f);
            Material shopFloorMat = MakeMat(litShader, new Color(0.32f, 0.34f, 0.36f), 0.08f, 0.45f);
            Material wallMetalMat = MakeMat(litShader, new Color(0.24f, 0.28f, 0.33f), 0.35f, 0.40f);
            Material trimRedMat = MakeMat(litShader, new Color(0.76f, 0.14f, 0.14f), 0.25f, 0.55f);
            Material officeWallMat = MakeMat(litShader, new Color(0.84f, 0.85f, 0.86f), 0.05f, 0.30f);
            Material woodDeskMat = MakeMat(litShader, new Color(0.42f, 0.25f, 0.13f), 0.05f, 0.45f);
            Material lineYellowMat = MakeMat(litShader, new Color(0.95f, 0.76f, 0.08f), 0.05f, 0.30f);
            Material screenGlowMat = MakeMat(litShader, new Color(0.12f, 0.65f, 0.92f), 0.10f, 0.85f);

            // 1. Outdoor Fleet Parking Yard Pad (72m wide x 60m deep)
            GameObject yardPad = CreateBlock("HQ_OutdoorFleetYardPad", root.transform, new Vector3(0f, 0.02f, 0f), new Vector3(72f, 0.2f, 60f), yardConcrete, true);
            yardPad.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);

            // Painted Outdoor Tractor Parking Stalls (6 numbered stalls along South-West yard edge)
            for (int i = 0; i <= 6; i++)
            {
                float x = -28f + i * 5.2f;
                CreateBlock($"YardStallLine_{i}", root.transform, new Vector3(x, 0.13f, -18f), new Vector3(0.22f, 0.02f, 12.5f), lineYellowMat, false);
            }

            // Outdoor Yard Status Board (walk up on foot to check parked rigs & fleet status!)
            CreateBlock("YardStatusBoardPost", root.transform, new Vector3(-6f, 1.4f, -6f), new Vector3(2.8f, 2.2f, 0.25f), wallMetalMat, true);
            GameObject yardScreen = CreateBlock("YardStatusScreen", root.transform, new Vector3(-6f, 1.65f, -5.84f), new Vector3(2.4f, 1.3f, 0.06f), screenGlowMat, false);
            HqInteractableTerminal yardTerminal = yardScreen.AddComponent<HqInteractableTerminal>();
            yardTerminal.Configure(HqTerminalType.YardFleetBoard, "Check Outdoor Fleet Yard & Parked Rigs");

            // 2. Drive-In 2-Bay Customization & Repair Shop (North Side of Yard, Z = +16)
            // Floor & Rear/Side Walls + Roof — Front has TWO wide 5.2m tall drive-in openings!
            CreateBlock("Shop_EpoxyFloor", root.transform, new Vector3(-10f, 0.04f, 17f), new Vector3(26f, 0.2f, 20f), shopFloorMat, true);
            CreateBlock("Shop_BackWall", root.transform, new Vector3(-10f, 3.6f, 27f), new Vector3(26f, 7.2f, 0.45f), wallMetalMat, true);
            CreateBlock("Shop_WestWall", root.transform, new Vector3(-23f, 3.6f, 17f), new Vector3(0.45f, 7.2f, 20f), wallMetalMat, true);
            CreateBlock("Shop_EastDividerWall", root.transform, new Vector3(3f, 3.6f, 17f), new Vector3(0.45f, 7.2f, 20f), wallMetalMat, true);
            CreateBlock("Shop_Roof", root.transform, new Vector3(-10f, 7.25f, 17f), new Vector3(26.8f, 0.45f, 20.8f), trimRedMat, true);
            // Front header beam above the two 5.2m tall drive-in shop bays + center pillar
            CreateBlock("Shop_FrontHeader", root.transform, new Vector3(-10f, 6.2f, 7f), new Vector3(26f, 2.0f, 0.45f), trimRedMat, true);
            CreateBlock("Shop_CenterPillar", root.transform, new Vector3(-10f, 2.6f, 7f), new Vector3(1.1f, 5.2f, 0.55f), wallMetalMat, true);

            // Shop Interior Overhead Lighting
            GameObject shopLightGo = new GameObject("ShopBayOverheadLight");
            shopLightGo.transform.SetParent(root.transform, false);
            shopLightGo.transform.localPosition = new Vector3(-16.5f, 6.2f, 16.5f);
            Light shopLight = shopLightGo.AddComponent<Light>();
            shopLight.type = LightType.Point;
            shopLight.range = 28f;
            shopLight.intensity = 4.2f;

            // Shop Bay Floor Alignment Lines (Bay 1 = Customization Bay at X = -16.5, Z = +17)
            CreateBlock("ShopBay1_LineL", root.transform, new Vector3(-18.6f, 0.15f, 17f), new Vector3(0.18f, 0.02f, 15f), lineYellowMat, false);
            CreateBlock("ShopBay1_LineR", root.transform, new Vector3(-14.4f, 0.15f, 17f), new Vector3(0.18f, 0.02f, 15f), lineYellowMat, false);

            // Shop Customization Console Terminal (walk up inside the shop OR pull truck into Bay 1!)
            CreateBlock("ShopToolBench", root.transform, new Vector3(-21.2f, 0.65f, 17f), new Vector3(1.2f, 1.3f, 3.2f), trimRedMat, true);
            GameObject shopTerminalGo = CreateBlock("ShopCustomizationMonitor", root.transform, new Vector3(-20.9f, 1.65f, 17f), new Vector3(0.3f, 0.9f, 1.4f), screenGlowMat, false);
            HqInteractableTerminal shopTerminal = shopTerminalGo.AddComponent<HqInteractableTerminal>();
            shopTerminal.Configure(HqTerminalType.CustomizationShopBay, "Open Rig Shop Customization & Repair");

            // 3. Walk-In Company Dispatch Office Building (East of Shop, X = +12, Z = +16)
            // Wide open front doorway (3.6m wide) so the on-foot driver walks straight inside!
            CreateBlock("Office_Floor", root.transform, new Vector3(12f, 0.05f, 16f), new Vector3(18f, 0.2f, 16f), officeWallMat, true);
            CreateBlock("Office_BackWall", root.transform, new Vector3(12f, 2.3f, 24f), new Vector3(18f, 4.6f, 0.35f), officeWallMat, true);
            CreateBlock("Office_EastWall", root.transform, new Vector3(21f, 2.3f, 16f), new Vector3(0.35f, 4.6f, 16f), officeWallMat, true);
            CreateBlock("Office_FrontWallLeft", root.transform, new Vector3(6.2f, 2.3f, 8f), new Vector3(6.4f, 4.6f, 0.35f), officeWallMat, true);
            CreateBlock("Office_FrontWallRight", root.transform, new Vector3(17.8f, 2.3f, 8f), new Vector3(6.4f, 4.6f, 0.35f), officeWallMat, true);
            CreateBlock("Office_DoorHeader", root.transform, new Vector3(12f, 3.9f, 8f), new Vector3(5.2f, 1.4f, 0.35f), trimRedMat, true);
            CreateBlock("Office_Roof", root.transform, new Vector3(12f, 4.65f, 16f), new Vector3(18.6f, 0.35f, 16.6f), trimRedMat, true);

            // Interior Dispatch Desk & Wall Regional Map Screen
            CreateBlock("Office_DispatchCounter", root.transform, new Vector3(12f, 0.58f, 18.5f), new Vector3(6.4f, 1.15f, 1.4f), woodDeskMat, true);
            CreateBlock("Office_WallRegionalMapBoard", root.transform, new Vector3(12f, 2.4f, 23.6f), new Vector3(7.2f, 2.4f, 0.12f), screenGlowMat, false);

            GameObject dispatchMonitor = CreateBlock("Office_DispatchDeskTerminal", root.transform, new Vector3(12f, 1.55f, 18.4f), new Vector3(1.6f, 0.75f, 0.25f), screenGlowMat, false);
            HqInteractableTerminal dispatchTerminal = dispatchMonitor.AddComponent<HqInteractableTerminal>();
            dispatchTerminal.Configure(HqTerminalType.DispatchDesk, "Open Company Dispatch & Fleet Center");

            GameObject officeLightGo = new GameObject("OfficeInteriorLight");
            officeLightGo.transform.SetParent(root.transform, false);
            officeLightGo.transform.localPosition = new Vector3(12f, 3.8f, 16f);
            Light officeLight = officeLightGo.AddComponent<Light>();
            officeLight.type = LightType.Point;
            officeLight.range = 20f;
            officeLight.intensity = 3.2f;

            // Parked Showcase Company Truck in Yard Stall #2 (walk around it on foot!)
            BuildStaticParkedYardRig(root.transform, new Vector3(-20.2f, 0.15f, -18f), litShader);

            // Key Anchor Transforms
            GameObject spawnAnchor = new GameObject("HQ_PlayerRigSpawn");
            spawnAnchor.transform.SetParent(root.transform, false);
            spawnAnchor.transform.localPosition = new Vector3(16f, 1.3f, -14f);

            GameObject shopCenter = new GameObject("HQ_ShopBay1Center");
            shopCenter.transform.SetParent(root.transform, false);
            shopCenter.transform.localPosition = new Vector3(-16.5f, 0.2f, 17f);

            GameObject officeAnchor = new GameObject("HQ_OfficeInteriorAnchor");
            officeAnchor.transform.SetParent(root.transform, false);
            officeAnchor.transform.localPosition = new Vector3(12f, 0.2f, 14f);

            return new CompanyHqReferences
            {
                Root = root.transform,
                PlayerTruckSpawnPoint = spawnAnchor.transform,
                ShopBayDriveInCenter = shopCenter.transform,
                OfficeInteriorAnchor = officeAnchor.transform,
                DispatchDeskTerminal = dispatchTerminal,
                ShopConsoleTerminal = shopTerminal,
                YardBoardTerminal = yardTerminal
            };
        }

        private static void BuildStaticParkedYardRig(Transform parent, Vector3 localPos, Shader lit)
        {
            GameObject rig = new GameObject("ParkedFleetRig_KenwayW990Blue");
            rig.transform.SetParent(parent, false);
            rig.transform.localPosition = localPos;

            Material blueMat = MakeMat(lit, new Color(0.07f, 0.26f, 0.55f), 0.35f, 0.88f);
            Material chromeMat = MakeMat(lit, new Color(0.92f, 0.94f, 0.97f), 0.96f, 0.95f);

            CreateBlock("ParkedHood", rig.transform, new Vector3(0f, 1.55f, 2.3f), new Vector3(1.85f, 1.15f, 2.35f), blueMat, true);
            CreateBlock("ParkedSleeperCab", rig.transform, new Vector3(0f, 2.15f, -0.4f), new Vector3(2.38f, 2.35f, 3.3f), blueMat, true);
            CreateBlock("ParkedChromeBumper", rig.transform, new Vector3(0f, 0.65f, 3.65f), new Vector3(2.42f, 0.65f, 0.36f), chromeMat, true);
            CreateBlock("ParkedChromeStackL", rig.transform, new Vector3(-1.26f, 2.5f, -0.45f), new Vector3(0.22f, 3.2f, 0.22f), chromeMat, false);
            CreateBlock("ParkedChromeStackR", rig.transform, new Vector3( 1.26f, 2.5f, -0.45f), new Vector3(0.22f, 3.2f, 0.22f), chromeMat, false);

            GameObject doorSpot = new GameObject("ParkedRigCabDoor");
            doorSpot.transform.SetParent(rig.transform, false);
            doorSpot.transform.localPosition = new Vector3(-1.65f, 1.2f, 0.5f);
            doorSpot.AddComponent<HqInteractableTerminal>().Configure(
                HqTerminalType.YardFleetBoard,
                "Inspect Parked Kenway W990 Blue Show Rig",
                "RIG-PARKED-W990");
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
