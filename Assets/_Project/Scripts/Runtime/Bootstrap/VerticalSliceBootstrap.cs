using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;
using AmericanDiesel.Runtime.Input;
using AmericanDiesel.Runtime.CameraSystem;
using AmericanDiesel.Runtime.UI;
using AmericanDiesel.Runtime.Gameplay;

namespace AmericanDiesel.Runtime.Bootstrap
{
    /// <summary>
    /// Procedural Phase 1 Vertical Slice builder for American Diesel.
    /// Drop this on an empty GameObject (or click "American Diesel > 1. Create Phase 1 Vertical Slice Scene")
    /// and press Play to immediately drive a Road or Vocational truck with first-person cab dash,
    /// live working side mirrors, multi-axle trailers, diesel fueling stop, and a City-to-Timber-Ridge mud grade.
    /// </summary>
    public class VerticalSliceBootstrap : MonoBehaviour
    {
        [SerializeField] private bool startInVocationalRig = true;
        [SerializeField] private TruckCameraMode startingCameraMode = TruckCameraMode.CabFirstPerson;

        private bool _built;

        private void Start()
        {
            if (!_built)
            {
                BuildVerticalSliceRuntime();
            }
        }

        public void BuildVerticalSliceRuntime()
        {
            if (_built) return;
            _built = true;

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            // 1. Lighting & Weather
            Light sun = FindFirstObjectByType<Light>();
            if (sun == null)
            {
                GameObject sunGo = new GameObject("Directional Sun");
                sun = sunGo.AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
                sun.shadows = LightShadows.Soft;
            }

            // 2. Build Compact City-to-Rural Vertical Slice World
            List<Material> wettableAsphalt = new List<Material>();
            Transform deliveryBeacon;
            BuildCityToTimberWorld(urpLit, wettableAsphalt, out deliveryBeacon);

            // 3. Build Playable American Truck (with Cab Interior, Live Side Mirrors, and Road+Vocational Modular Parts)
            TruckController truck;
            ModularTruckAssembler assembler;
            TruckMirrorRig mirrorRig;
            Transform cabEyeAnchor;
            Transform hoodCamAnchor;
            BuildPlayerTruck(urpLit, new Vector3(0f, 1.3f, 0f), out truck, out assembler, out mirrorRig, out cabEyeAnchor, out hoodCamAnchor);

            // 4. Build Articulated Multi-Variant Semi-Trailer
            TrailerHitchController trailer = BuildMultiVariantTrailer(urpLit, new Vector3(0f, 1.3f, -12f));

            // 5. Weather Manager + Rain Particle System
            GameObject weatherGo = new GameObject("WeatherManager");
            WeatherManager weather = weatherGo.AddComponent<WeatherManager>();
            ParticleSystem rainPs = BuildRainParticleSystem();
            weather.BindReferences(sun, rainPs, truck.transform, wettableAsphalt.ToArray());

            // 6. Camera Rig + Photorealistic Photo Mode Studio + Diesel Engine Audio
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                mainCam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            PhotoModeStudioController photoStudio = mainCam.gameObject.AddComponent<PhotoModeStudioController>();
            photoStudio.Configure(mainCam, truck, mirrorRig, sun);

            TruckCameraRig camRig = mainCam.gameObject.AddComponent<TruckCameraRig>();
            camRig.Configure(mainCam, truck, mirrorRig, cabEyeAnchor, hoodCamAnchor, photoStudio);
            camRig.SetCameraMode(startingCameraMode);

            AmericanDiesel.Runtime.Audio.DieselEngineAudioController dieselAudio =
                truck.gameObject.AddComponent<AmericanDiesel.Runtime.Audio.DieselEngineAudioController>();
            dieselAudio.BindTruck(truck);

            // 7. Job Session Controller
            GameObject jobGo = new GameObject("JobSessionController");
            JobSessionController jobs = jobGo.AddComponent<JobSessionController>();

            List<TruckBuildConfig> initialList = startInVocationalRig
                ? TruckCatalog.GetVocationalPresets()
                : TruckCatalog.GetHighwayPresets();
            assembler.ApplyBuild(initialList[0], truck);

            jobs.BindSession(truck, trailer, deliveryBeacon);

            // 8. Input Manager & Tablet Landscape HUD
            GameObject uiGo = new GameObject("AndroidTabletSystems");
            TabletInputManager inputMgr = uiGo.AddComponent<TabletInputManager>();
            inputMgr.BindTruck(truck);

            TabletHudController hud = uiGo.AddComponent<TabletHudController>();
            hud.BindSystems(truck, trailer, assembler, mirrorRig, inputMgr, camRig, jobs, photoStudio, dieselAudio);

            // 9. Spawn a Live Automated Company Fleet Truck cruising Harbor City Cross Street!
            SpawnSampleAutomatedCompanyRig(urpLit);
        }

        private void SpawnSampleAutomatedCompanyRig(Shader lit)
        {
            GameObject aiRoot = new GameObject("AutomatedCompanyFleet_Peterman389");
            Material redPaint = CreateMat(lit, new Color(0.66f, 0.08f, 0.11f), 0.35f, 0.88f);
            Material chrome = CreateMat(lit, new Color(0.92f, 0.94f, 0.97f), 0.96f, 0.96f);
            Material whiteTrailer = CreateMat(lit, new Color(0.93f, 0.94f, 0.96f), 0.10f, 0.65f);

            CreateBlock("AI_LongHood", aiRoot.transform, new Vector3(0f, 1.5f, 2.3f), new Vector3(1.85f, 1.15f, 2.3f), redPaint, false);
            CreateBlock("AI_CabSleeper", aiRoot.transform, new Vector3(0f, 2.0f, -0.3f), new Vector3(2.35f, 2.0f, 3.2f), redPaint, false);
            CreateBlock("AI_ChromeGrilleBumper", aiRoot.transform, new Vector3(0f, 1.2f, 3.55f), new Vector3(2.35f, 1.2f, 0.35f), chrome, false);
            CreateBlock("AI_ReeferTrailer", aiRoot.transform, new Vector3(0f, 2.4f, -9.8f), new Vector3(2.55f, 2.85f, 13.0f), whiteTrailer, false);

            var fleetRecord = new OwnedFleetTruck
            {
                FleetId = "RIG-002",
                BuildConfig = TruckCatalog.GetHighwayPresets()[5],
                Status = FleetTruckStatus.AutomatedOnRoute,
                AssignedDriverName = "Company Driver Mike",
                ActiveOriginDepotId = "port_pier4",
                ActiveDestinationDepotId = "warehouse_cold_01",
                AssignedTrailer = TrailerType.Reefer53,
                RoutePayoutUsd = 3600
            };

            AutomatedFleetTruckAgent agent = aiRoot.AddComponent<AutomatedFleetTruckAgent>();
            agent.InitializeAgent(fleetRecord, new Vector3[]
            {
                new Vector3(-48f, 0.2f, 65f),
                new Vector3( 48f, 0.2f, 65f)
            }, speedMps: 11.5f);
        }

        private void BuildCityToTimberWorld(Shader lit, List<Material> wettableAsphalt, out Transform deliveryBeacon)
        {
            GameObject worldRoot = new GameObject("CascadeCounty_VerticalSliceWorld");

            Material asphaltMat = CreateMat(lit, new Color(0.18f, 0.19f, 0.21f), 0.05f, 0.22f);
            wettableAsphalt.Add(asphaltMat);
            Material gravelMat = CreateMat(lit, new Color(0.46f, 0.43f, 0.39f), 0.0f, 0.14f);
            Material dirtMat = CreateMat(lit, new Color(0.36f, 0.25f, 0.16f), 0.0f, 0.12f);
            Material mudMat = CreateMat(lit, new Color(0.21f, 0.14f, 0.09f), 0.05f, 0.55f);
            Material grassMat = CreateMat(lit, new Color(0.18f, 0.31f, 0.16f), 0.0f, 0.12f);
            Material buildingMat = CreateMat(lit, new Color(0.62f, 0.65f, 0.69f), 0.05f, 0.25f);
            Material fuelCanopyMat = CreateMat(lit, new Color(0.84f, 0.18f, 0.14f), 0.15f, 0.50f);

            // Base Rural Valley Ground
            GameObject valley = CreateBlock("ValleyTerrainBase", worldRoot.transform, new Vector3(0f, -0.55f, 160f), new Vector3(500f, 1f, 650f), grassMat);
            valley.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.LooseDirt, 0.3f);

            // Zone 1: Harbor City Main Boulevard & Tight Warehouse Intersection (Asphalt)
            GameObject cityRoad = CreateBlock("HarborCity_AsphaltBoulevard", worldRoot.transform, new Vector3(0f, 0f, 55f), new Vector3(22f, 0.2f, 160f), asphaltMat);
            cityRoad.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);

            GameObject crossStreet = CreateBlock("HarborCity_CrossStreet", worldRoot.transform, new Vector3(0f, 0.01f, 68f), new Vector3(110f, 0.2f, 18f), asphaltMat);
            crossStreet.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);

            // City Buildings & Retail / Warehouse Depots lining the intersection (creates realistic wide-turn challenge!)
            CreateBlock("Harbor_GroceryStore_Dock", worldRoot.transform, new Vector3(-22f, 5f, 44f), new Vector3(16f, 10f, 22f), buildingMat);
            CreateBlock("Harbor_ColdStorage_Warehouse", worldRoot.transform, new Vector3(26f, 6.5f, 38f), new Vector3(22f, 13f, 30f), buildingMat);
            CreateBlock("IronWorks_HeavyEquipmentYard", worldRoot.transform, new Vector3(-28f, 4f, 94f), new Vector3(22f, 8f, 26f), buildingMat);

            // Diesel Truck Stop Fueling Island (right side of Harbor City Boulevard)
            GameObject fuelPad = CreateBlock("HarborDieselStop_Pad", worldRoot.transform, new Vector3(18f, 0.02f, 92f), new Vector3(14f, 0.2f, 24f), asphaltMat);
            fuelPad.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);
            CreateBlock("FuelCanopyRoof", worldRoot.transform, new Vector3(18f, 5.8f, 92f), new Vector3(12f, 0.6f, 18f), fuelCanopyMat);
            CreateBlock("FuelPumpIsland", worldRoot.transform, new Vector3(22.5f, 1.1f, 92f), new Vector3(1.6f, 2.2f, 10f), CreateMat(lit, Color.white, 0.2f, 0.6f));

            GameObject fuelTriggerGo = new GameObject("FuelStationTrigger");
            fuelTriggerGo.transform.SetParent(worldRoot.transform);
            fuelTriggerGo.transform.position = new Vector3(17.5f, 1.8f, 92f);
            BoxCollider fuelCol = fuelTriggerGo.AddComponent<BoxCollider>();
            fuelCol.isTrigger = true;
            fuelCol.size = new Vector3(7.5f, 4f, 18f);
            fuelTriggerGo.AddComponent<FuelStationZone>().Configure("Harbor City Diesel Stop", 4.15f);

            // Zone 2: Industrial Sawmill Gravel Transition & Climbing Ramp (8% Grade!)
            GameObject gravelRamp = CreateBlock("Sawmill_GravelClimbGrade", worldRoot.transform, new Vector3(0f, 3.6f, 178f), new Vector3(16f, 0.4f, 90f), gravelMat);
            gravelRamp.transform.rotation = Quaternion.Euler(-4.8f, 0f, 0f);
            gravelRamp.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.2f);

            // Zone 3: Timber Ridge Muddy Logging Track (Deep Rutted Mud Pit!)
            GameObject mudPit = CreateBlock("TimberRidge_DeepMudTrack", worldRoot.transform, new Vector3(0f, 7.2f, 262f), new Vector3(15f, 0.4f, 82f), mudMat);
            mudPit.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.MudTrack, 0.85f);

            // Zone 4: Steep Rocky Logging Descent & Landing Pad
            GameObject dirtLanding = CreateBlock("TimberRidge_LoggingLanding", worldRoot.transform, new Vector3(0f, 7.2f, 340f), new Vector3(46f, 0.4f, 74f), dirtMat);
            dirtLanding.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.LooseDirt, 0.35f);

            // Pine Trees lining Timber Ridge rural track
            Material trunkMat = CreateMat(lit, new Color(0.28f, 0.17f, 0.10f), 0f, 0.1f);
            Material pineMat = CreateMat(lit, new Color(0.09f, 0.24f, 0.12f), 0f, 0.12f);
            for (int i = 0; i < 16; i++)
            {
                float z = 148f + i * 14f;
                float side = (i % 2 == 0) ? -14f : 14f;
                float yBase = z < 220f ? Mathf.Lerp(0f, 7.2f, (z - 135f) / 85f) : 7.2f;
                CreateBlock($"PineTrunk_{i}", worldRoot.transform, new Vector3(side, yBase + 3f, z), new Vector3(0.7f, 6f, 0.7f), trunkMat, withCollider: false);
                CreateBlock($"PineCanopy_{i}", worldRoot.transform, new Vector3(side, yBase + 8f, z), new Vector3(4.5f, 6.5f, 4.5f), pineMat, withCollider: false);
            }

            // Delivery Beacon at Timber Ridge Logging Landing
            GameObject beaconGo = CreateBlock("DeliveryZone_TimberLanding", worldRoot.transform, new Vector3(0f, 7.55f, 345f), new Vector3(12f, 0.3f, 18f),
                CreateMat(lit, new Color(0.15f, 0.82f, 0.28f), 0.1f, 0.6f), withCollider: false);
            deliveryBeacon = beaconGo.transform;
        }

        private void BuildPlayerTruck(
            Shader lit,
            Vector3 spawnPos,
            out TruckController truck,
            out ModularTruckAssembler assembler,
            out TruckMirrorRig mirrorRig,
            out Transform cabEyeAnchor,
            out Transform hoodCamAnchor)
        {
            GameObject root = new GameObject("PlayerSemiTruck");
            root.transform.position = spawnPos;

            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 10200f;

            // Main physics collider for chassis + cab
            BoxCollider chassisCol = root.AddComponent<BoxCollider>();
            chassisCol.center = new Vector3(0f, 1.35f, 0.3f);
            chassisCol.size = new Vector3(2.45f, 1.6f, 7.4f);

            Material darkFrameMat = CreateMat(lit, new Color(0.10f, 0.10f, 0.11f), 0.35f, 0.4f);
            Material glassMat = CreateMat(lit, new Color(0.08f, 0.14f, 0.18f), 0.2f, 0.92f);
            Material tireMat = CreateMat(lit, new Color(0.08f, 0.08f, 0.08f), 0.05f, 0.22f);
            Material redTowMat = CreateMat(lit, new Color(0.86f, 0.10f, 0.10f), 0.3f, 0.6f);
            Material amberMat = CreateMat(lit, new Color(1.0f, 0.68f, 0.05f), 0.2f, 0.85f);

            // Frame rails & fifth wheel
            CreateBlock("FrameRails", root.transform, new Vector3(0f, 0.85f, -0.2f), new Vector3(1.1f, 0.32f, 7.6f), darkFrameMat, withCollider: false);
            GameObject fifthWheelGo = CreateBlock("FifthWheelPivot", root.transform, new Vector3(0f, 1.18f, -2.25f), new Vector3(1.1f, 0.16f, 1.1f), darkFrameMat, withCollider: false);

            // Long-Nose Hood, Cab, Fenders (primary paint)
            List<Renderer> primaryR = new List<Renderer>();
            List<Renderer> accentR = new List<Renderer>();
            List<Renderer> trimR = new List<Renderer>();

            primaryR.Add(CreateBlock("LongNoseHood", root.transform, new Vector3(0f, 1.62f, 2.35f), new Vector3(1.85f, 1.18f, 2.35f), darkFrameMat, false).GetComponent<Renderer>());
            primaryR.Add(CreateBlock("MainCabRoofAndRear", root.transform, new Vector3(0f, 2.55f, 0.35f), new Vector3(2.36f, 0.22f, 1.85f), darkFrameMat, false).GetComponent<Renderer>());
            primaryR.Add(CreateBlock("MainCabBackWall", root.transform, new Vector3(0f, 1.80f, -0.52f), new Vector3(2.36f, 1.65f, 0.18f), darkFrameMat, false).GetComponent<Renderer>());
            primaryR.Add(CreateBlock("CabLeftDoor", root.transform, new Vector3(-1.14f, 1.55f, 0.35f), new Vector3(0.12f, 1.1f, 1.75f), darkFrameMat, false).GetComponent<Renderer>());
            primaryR.Add(CreateBlock("CabRightDoor", root.transform, new Vector3(1.14f, 1.55f, 0.35f), new Vector3(0.12f, 1.1f, 1.75f), darkFrameMat, false).GetComponent<Renderer>());
            primaryR.Add(CreateBlock("LeftFrontFender", root.transform, new Vector3(-1.05f, 1.28f, 2.45f), new Vector3(0.45f, 0.65f, 1.55f), darkFrameMat, false).GetComponent<Renderer>());
            primaryR.Add(CreateBlock("RightFrontFender", root.transform, new Vector3(1.05f, 1.28f, 2.45f), new Vector3(0.45f, 0.65f, 1.55f), darkFrameMat, false).GetComponent<Renderer>());

            // Accent side stripe panels
            accentR.Add(CreateBlock("HoodStripeLeft", root.transform, new Vector3(-0.94f, 1.65f, 2.35f), new Vector3(0.05f, 0.32f, 2.2f), darkFrameMat, false).GetComponent<Renderer>());
            accentR.Add(CreateBlock("HoodStripeRight", root.transform, new Vector3(0.94f, 1.65f, 2.35f), new Vector3(0.05f, 0.32f, 2.2f), darkFrameMat, false).GetComponent<Renderer>());

            // Iconic tall front radiator grille + side fuel tanks (trim material: Chrome vs Stealth Black vs Work Steel)
            trimR.Add(CreateBlock("RadiatorGrille", root.transform, new Vector3(0f, 1.62f, 3.56f), new Vector3(1.52f, 1.28f, 0.14f), darkFrameMat, false).GetComponent<Renderer>());
            trimR.Add(CreateBlock("FuelTankLeft", root.transform, new Vector3(-1.12f, 0.85f, -0.35f), new Vector3(0.58f, 0.58f, 2.15f), darkFrameMat, false).GetComponent<Renderer>());
            trimR.Add(CreateBlock("FuelTankRight", root.transform, new Vector3(1.12f, 0.85f, -0.35f), new Vector3(0.58f, 0.58f, 2.15f), darkFrameMat, false).GetComponent<Renderer>());

            // Road Truck Modular Parts
            GameObject highRoofSleeper = CreateBlock("HighRoofAeroSleeper", root.transform, new Vector3(0f, 2.32f, -1.25f), new Vector3(2.38f, 2.45f, 1.85f), darkFrameMat, false);
            primaryR.Add(highRoofSleeper.GetComponent<Renderer>());

            GameObject flatTopSleeper = CreateBlock("FlatTopSleeper", root.transform, new Vector3(0f, 1.85f, -1.25f), new Vector3(2.36f, 1.55f, 1.85f), darkFrameMat, false);
            primaryR.Add(flatTopSleeper.GetComponent<Renderer>());

            GameObject dropVisor = CreateBlock("BowTieDropVisor", root.transform, new Vector3(0f, 2.52f, 1.38f), new Vector3(2.34f, 0.32f, 0.42f), darkFrameMat, false);
            trimR.Add(dropVisor.GetComponent<Renderer>());

            GameObject chromeFenders = CreateBlock("ChromeHalfFenders", root.transform, new Vector3(0f, 1.32f, -2.55f), new Vector3(2.48f, 0.18f, 2.6f), darkFrameMat, false);
            trimR.Add(chromeFenders.GetComponent<Renderer>());

            GameObject cabSkirts = CreateBlock("LowerCabSkirts", root.transform, new Vector3(0f, 0.62f, -0.15f), new Vector3(2.44f, 0.22f, 2.8f), darkFrameMat, false);
            accentR.Add(cabSkirts.GetComponent<Renderer>());

            GameObject chromeDropBumper = CreateBlock("DeepChromeDropBumper", root.transform, new Vector3(0f, 0.62f, 3.75f), new Vector3(2.44f, 0.66f, 0.36f), darkFrameMat, false);
            trimR.Add(chromeDropBumper.GetComponent<Renderer>());

            GameObject streetBumper = CreateBlock("ColorMatchedStreetBoxBumper", root.transform, new Vector3(0f, 0.66f, 3.74f), new Vector3(2.44f, 0.62f, 0.38f), darkFrameMat, false);
            primaryR.Add(streetBumper.GetComponent<Renderer>());

            GameObject tallRoadStacks = new GameObject("TallMiterDualStacks");
            tallRoadStacks.transform.SetParent(root.transform, false);
            trimR.Add(CreateBlock("StackL", tallRoadStacks.transform, new Vector3(-1.26f, 2.45f, -0.45f), new Vector3(0.22f, 3.1f, 0.22f), darkFrameMat, false).GetComponent<Renderer>());
            trimR.Add(CreateBlock("StackR", tallRoadStacks.transform, new Vector3(1.26f, 2.45f, -0.45f), new Vector3(0.22f, 3.1f, 0.22f), darkFrameMat, false).GetComponent<Renderer>());

            // Dedicated Vocational Modular Parts
            GameObject steelTowPinBumper = new GameObject("HeavySteelTowPinBumper");
            steelTowPinBumper.transform.SetParent(root.transform, false);
            trimR.Add(CreateBlock("SteelBar", steelTowPinBumper.transform, new Vector3(0f, 0.96f, 3.78f), new Vector3(2.42f, 0.44f, 0.42f), darkFrameMat, false).GetComponent<Renderer>());
            CreateBlock("RedFrontTowPin", steelTowPinBumper.transform, new Vector3(0f, 0.96f, 4.04f), new Vector3(0.28f, 0.22f, 0.22f), redTowMat, false);

            GameObject bullbar = new GameObject("BrushGuardBullbar");
            bullbar.transform.SetParent(root.transform, false);
            trimR.Add(CreateBlock("BullbarBase", bullbar.transform, new Vector3(0f, 1.02f, 3.85f), new Vector3(2.48f, 0.42f, 0.45f), darkFrameMat, false).GetComponent<Renderer>());
            trimR.Add(CreateBlock("BullbarGuard", bullbar.transform, new Vector3(0f, 1.72f, 3.92f), new Vector3(2.25f, 1.05f, 0.16f), darkFrameMat, false).GetComponent<Renderer>());

            GameObject winchBumper = new GameObject("HeavyRecoveryWinchBumper");
            winchBumper.transform.SetParent(root.transform, false);
            trimR.Add(CreateBlock("WinchBumperBody", winchBumper.transform, new Vector3(0f, 0.98f, 3.84f), new Vector3(2.46f, 0.50f, 0.55f), darkFrameMat, false).GetComponent<Renderer>());
            CreateBlock("WinchDrum", winchBumper.transform, new Vector3(0f, 1.05f, 4.15f), new Vector3(0.75f, 0.30f, 0.28f), redTowMat, false);

            GameObject headacheRack = CreateBlock("VocationalHeadacheRack", root.transform, new Vector3(0f, 2.15f, -0.78f), new Vector3(2.38f, 2.05f, 0.26f), darkFrameMat, false);
            trimR.Add(headacheRack.GetComponent<Renderer>());

            GameObject strobeBar = CreateBlock("AmberStrobeLightbar", root.transform, new Vector3(0f, 2.78f, 0.25f), new Vector3(1.45f, 0.22f, 0.34f), amberMat, false);
            Light strobeLight = strobeBar.AddComponent<Light>();
            strobeLight.type = LightType.Point;
            strobeLight.color = new Color(1f, 0.62f, 0.04f);
            strobeLight.range = 14f;
            strobeLight.intensity = 2.8f;

            GameObject brushCage = CreateBlock("ForestryBrushCage", root.transform, new Vector3(0f, 2.70f, 1.15f), new Vector3(2.42f, 0.12f, 1.2f), darkFrameMat, false);
            trimR.Add(brushCage.GetComponent<Renderer>());

            GameObject dustSnorkel = CreateBlock("DustSnorkelPreCleaner", root.transform, new Vector3(1.18f, 2.08f, 1.48f), new Vector3(0.32f, 1.15f, 0.32f), darkFrameMat, false);
            trimR.Add(dustSnorkel.GetComponent<Renderer>());

            GameObject dumpBody = CreateBlock("QuarryDumpBody16Yd", root.transform, new Vector3(0f, 2.05f, -2.55f), new Vector3(2.42f, 1.55f, 4.35f), darkFrameMat, false);
            accentR.Add(dumpBody.GetComponent<Renderer>());

            GameObject selfLoaderBody = CreateBlock("SelfLoaderLogBunk", root.transform, new Vector3(0f, 1.85f, -2.55f), new Vector3(2.38f, 1.25f, 4.65f), CreateMat(lit, new Color(0.42f, 0.26f, 0.14f), 0f, 0.15f), false);

            GameObject workStacks = new GameObject("VocationalWorkStacks");
            workStacks.transform.SetParent(root.transform, false);
            trimR.Add(CreateBlock("WorkStackL", workStacks.transform, new Vector3(-1.24f, 2.35f, -0.58f), new Vector3(0.20f, 2.6f, 0.20f), darkFrameMat, false).GetComponent<Renderer>());
            trimR.Add(CreateBlock("WorkStackR", workStacks.transform, new Vector3(1.24f, 2.35f, -0.58f), new Vector3(0.20f, 2.6f, 0.20f), darkFrameMat, false).GetComponent<Renderer>());

            // Headlights
            Light[] headLights = new Light[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject hlGo = new GameObject(i == 0 ? "Headlight_L" : "Headlight_R");
                hlGo.transform.SetParent(root.transform, false);
                hlGo.transform.localPosition = new Vector3(i == 0 ? -0.95f : 0.95f, 1.15f, 3.62f);
                Light hl = hlGo.AddComponent<Light>();
                hl.type = LightType.Spot;
                hl.spotAngle = 62f;
                hl.range = 85f;
                hl.intensity = 6f;
                headLights[i] = hl;
            }

            // First-Person Cab Interior Dashboard (Gauges, Steering Wheel, Wipers)
            GameObject dashBase = CreateBlock("CabDashboard", root.transform, new Vector3(0f, 1.72f, 1.12f), new Vector3(2.15f, 0.42f, 0.56f), darkFrameMat, false);
            GameObject wheelHub = CreateBlock("InteriorSteeringWheel", root.transform, new Vector3(-0.52f, 1.88f, 0.85f), new Vector3(0.46f, 0.46f, 0.08f), darkFrameMat, false);
            GameObject speedNeedle = CreateBlock("DashSpeedNeedle", root.transform, new Vector3(-0.62f, 1.94f, 1.02f), new Vector3(0.02f, 0.14f, 0.02f), redTowMat, false);
            GameObject rpmNeedle = CreateBlock("DashRpmNeedle", root.transform, new Vector3(-0.42f, 1.94f, 1.02f), new Vector3(0.02f, 0.14f, 0.02f), redTowMat, false);
            GameObject fuelNeedle = CreateBlock("DashFuelNeedle", root.transform, new Vector3(-0.22f, 1.94f, 1.02f), new Vector3(0.02f, 0.11f, 0.02f), amberMat, false);
            GameObject wiperL = CreateBlock("WiperArm_L", root.transform, new Vector3(-0.45f, 2.02f, 1.32f), new Vector3(0.03f, 0.48f, 0.03f), darkFrameMat, false);
            GameObject wiperR = CreateBlock("WiperArm_R", root.transform, new Vector3(0.45f, 2.02f, 1.32f), new Vector3(0.03f, 0.48f, 0.03f), darkFrameMat, false);
            Renderer lowFuelLamp = CreateBlock("DashLowFuelLamp", root.transform, new Vector3(-0.12f, 1.95f, 0.98f), new Vector3(0.05f, 0.05f, 0.03f), darkFrameMat, false).GetComponent<Renderer>();
            Renderer diffLamp = CreateBlock("DashDiffLamp", root.transform, new Vector3(-0.04f, 1.95f, 0.98f), new Vector3(0.05f, 0.05f, 0.03f), darkFrameMat, false).GetComponent<Renderer>();
            Renderer jakeLamp = CreateBlock("DashJakeLamp", root.transform, new Vector3(0.04f, 1.95f, 0.98f), new Vector3(0.05f, 0.05f, 0.03f), darkFrameMat, false).GetComponent<Renderer>();

            // Physical Left & Right Side Mirrors with live RenderTexture Cameras!
            GameObject leftMirrorGlass = CreateBlock("LeftMirrorGlass", root.transform, new Vector3(-1.38f, 2.18f, 1.02f), new Vector3(0.24f, 0.48f, 0.04f), glassMat, false);
            leftMirrorGlass.transform.localRotation = Quaternion.Euler(0f, 18f, 0f);
            GameObject rightMirrorGlass = CreateBlock("RightMirrorGlass", root.transform, new Vector3(1.38f, 2.18f, 1.02f), new Vector3(0.24f, 0.48f, 0.04f), glassMat, false);
            rightMirrorGlass.transform.localRotation = Quaternion.Euler(0f, -18f, 0f);

            Camera leftMirrorCam = CreateMirrorCamera("LeftMirrorCamera", root.transform, new Vector3(-1.44f, 2.18f, 0.95f), Quaternion.Euler(4f, 174f, 0f));
            Camera rightMirrorCam = CreateMirrorCamera("RightMirrorCamera", root.transform, new Vector3(1.44f, 2.18f, 0.95f), Quaternion.Euler(4f, -174f, 0f));

            // Camera Anchors
            GameObject eyeGo = new GameObject("CabFirstPersonEyeAnchor");
            eyeGo.transform.SetParent(root.transform, false);
            eyeGo.transform.localPosition = new Vector3(-0.52f, 2.26f, 0.25f);
            cabEyeAnchor = eyeGo.transform;

            GameObject hoodGo = new GameObject("LongHoodCamAnchor");
            hoodGo.transform.SetParent(root.transform, false);
            hoodGo.transform.localPosition = new Vector3(0f, 2.38f, 1.40f);
            hoodCamAnchor = hoodGo.transform;

            GameObject comGo = new GameObject("CenterOfMass");
            comGo.transform.SetParent(root.transform, false);
            comGo.transform.localPosition = new Vector3(0f, 0.70f, 0.40f);

            // 6 Multi-Axle WheelColliders (2 Steer + 4 Tandem Drive)
            Vector3[] wheelPositions = new Vector3[]
            {
                new Vector3(-1.12f, 0.62f, 2.48f),  // Steer L
                new Vector3( 1.12f, 0.62f, 2.48f),  // Steer R
                new Vector3(-1.12f, 0.62f, -1.65f), // Rear Tandem 1 L
                new Vector3( 1.12f, 0.62f, -1.65f), // Rear Tandem 1 R
                new Vector3(-1.12f, 0.62f, -3.05f), // Rear Tandem 2 L
                new Vector3( 1.12f, 0.62f, -3.05f)  // Rear Tandem 2 R
            };

            TruckWheelSlot[] wheelSlots = new TruckWheelSlot[6];
            for (int i = 0; i < 6; i++)
            {
                GameObject wcGo = new GameObject($"WheelCollider_{i}");
                wcGo.transform.SetParent(root.transform, false);
                wcGo.transform.localPosition = wheelPositions[i];
                WheelCollider wc = wcGo.AddComponent<WheelCollider>();
                ConfigureHeavyWheelCollider(wc);

                GameObject visGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visGo.name = $"WheelVisual_{i}";
                Destroy(visGo.GetComponent<Collider>());
                visGo.transform.SetParent(root.transform, false);
                visGo.transform.localScale = new Vector3(1.06f, 0.24f, 1.06f);
                visGo.GetComponent<Renderer>().sharedMaterial = tireMat;

                GameObject pivot = new GameObject($"WheelVisualPivot_{i}");
                pivot.transform.SetParent(root.transform, false);
                visGo.transform.SetParent(pivot.transform, false);
                visGo.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

                wheelSlots[i] = new TruckWheelSlot
                {
                    Collider = wc,
                    VisualMesh = pivot.transform,
                    IsSteerAxle = i < 2,
                    IsRearDriveAxle = i >= 2,
                    IsLeftSide = (i % 2) == 0
                };
            }

            truck = root.AddComponent<TruckController>();
            truck.ConfigureRuntimeParts(wheelSlots, comGo.transform, fifthWheelGo.transform, headLights, new Light[] { strobeLight });

            TruckCabInteriorController interior = root.AddComponent<TruckCabInteriorController>();
            interior.ConfigureRuntimeCab(
                truck,
                wheelHub.transform,
                speedNeedle.transform,
                rpmNeedle.transform,
                fuelNeedle.transform,
                wiperL.transform,
                wiperR.transform,
                new Renderer[] { dashBase.GetComponent<Renderer>() },
                lowFuelLamp,
                diffLamp,
                jakeLamp);

            mirrorRig = root.AddComponent<TruckMirrorRig>();
            mirrorRig.ConfigureRuntimeMirrors(
                leftMirrorCam,
                rightMirrorCam,
                leftMirrorGlass.GetComponent<Renderer>(),
                rightMirrorGlass.GetComponent<Renderer>());

            assembler = root.AddComponent<ModularTruckAssembler>();
            assembler.BindAllModularParts(
                primaryR.ToArray(),
                accentR.ToArray(),
                trimR.ToArray(),
                highRoofSleeper,
                flatTopSleeper,
                dropVisor,
                chromeFenders,
                cabSkirts,
                chromeDropBumper,
                streetBumper,
                tallRoadStacks,
                steelTowPinBumper,
                bullbar,
                winchBumper,
                headacheRack,
                strobeBar,
                brushCage,
                dustSnorkel,
                dumpBody,
                selfLoaderBody,
                workStacks,
                interior);
        }

        private TrailerHitchController BuildMultiVariantTrailer(Shader lit, Vector3 spawnPos)
        {
            GameObject root = new GameObject("ActiveSemiTrailer");
            root.transform.position = spawnPos;

            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 6800f;

            BoxCollider deckCol = root.AddComponent<BoxCollider>();
            deckCol.center = new Vector3(0f, 1.35f, 0f);
            deckCol.size = new Vector3(2.45f, 0.7f, 13.5f);

            Material steelMat = CreateMat(lit, new Color(0.16f, 0.17f, 0.19f), 0.4f, 0.45f);
            Material whiteBoxMat = CreateMat(lit, new Color(0.92f, 0.93f, 0.95f), 0.1f, 0.65f);
            Material logMat = CreateMat(lit, new Color(0.42f, 0.25f, 0.13f), 0f, 0.15f);
            Material yellowEquipMat = CreateMat(lit, new Color(0.92f, 0.68f, 0.08f), 0.3f, 0.55f);
            Material bannerMat = CreateMat(lit, new Color(1.0f, 0.82f, 0.05f), 0.05f, 0.4f);
            Material tireMat = CreateMat(lit, new Color(0.08f, 0.08f, 0.08f), 0.05f, 0.22f);

            CreateBlock("TrailerMainDeck", root.transform, new Vector3(0f, 1.15f, 0f), new Vector3(2.48f, 0.34f, 13.6f), steelMat, false);

            GameObject dryVan = CreateBlock("DryVan53Body", root.transform, new Vector3(0f, 2.75f, 0f), new Vector3(2.55f, 2.85f, 13.5f), whiteBoxMat, false);
            GameObject reeferUnit = CreateBlock("ReeferCoolingUnit", root.transform, new Vector3(0f, 3.15f, 6.95f), new Vector3(1.85f, 1.45f, 0.55f), steelMat, false);

            GameObject logGroup = new GameObject("LogBunkCargo");
            logGroup.transform.SetParent(root.transform, false);
            for (int row = 0; row < 3; row++)
            {
                for (int col = -1; col <= 1; col++)
                {
                    CreateBlock($"DouglasFirLog_{row}_{col}", logGroup.transform,
                        new Vector3(col * 0.62f, 1.68f + row * 0.56f, 0f),
                        new Vector3(0.54f, 0.54f, 12.6f), logMat, false);
                }
            }

            GameObject endDump = CreateBlock("EndDumpBody", root.transform, new Vector3(0f, 2.25f, -0.4f), new Vector3(2.46f, 1.85f, 10.8f), steelMat, false);

            GameObject heavyDeck = new GameObject("HeavyHaulLowboyCargo");
            heavyDeck.transform.SetParent(root.transform, false);
            CreateBlock("MiningExcavatorBody", heavyDeck.transform, new Vector3(0f, 2.25f, -0.5f), new Vector3(2.85f, 1.95f, 5.4f), yellowEquipMat, false);
            CreateBlock("MiningExcavatorBoom", heavyDeck.transform, new Vector3(0f, 3.15f, 2.8f), new Vector3(0.65f, 0.65f, 4.5f), yellowEquipMat, false);

            GameObject oversizeBanners = CreateBlock("OversizeLoadBanner", root.transform, new Vector3(0f, 1.42f, -7.1f), new Vector3(2.40f, 0.45f, 0.12f), bannerMat, false);
            GameObject jeepAndBooster = new GameObject("HeavyHaulJeepAndBooster");
            jeepAndBooster.transform.SetParent(root.transform, false);
            CreateBlock("FrontJeepDollyFrame", jeepAndBooster.transform, new Vector3(0f, 1.10f, 8.2f), new Vector3(2.40f, 0.35f, 3.2f), steelMat, false);
            CreateBlock("RearBoosterAxleFrame", jeepAndBooster.transform, new Vector3(0f, 1.05f, -8.4f), new Vector3(2.40f, 0.35f, 2.8f), steelMat, false);

            GameObject tanker = CreateBlock("FuelTankerBarrel", root.transform, new Vector3(0f, 2.25f, 0f), new Vector3(2.25f, 2.05f, 12.2f), CreateMat(lit, new Color(0.84f, 0.87f, 0.90f), 0.92f, 0.90f), false);

            GameObject kingpinGo = new GameObject("KingpinAnchor");
            kingpinGo.transform.SetParent(root.transform, false);
            kingpinGo.transform.localPosition = new Vector3(0f, 1.20f, 5.4f);

            Vector3[] tWheelPos = new Vector3[]
            {
                new Vector3(-1.12f, 0.62f, -4.4f),
                new Vector3( 1.12f, 0.62f, -4.4f),
                new Vector3(-1.12f, 0.62f, -5.8f),
                new Vector3( 1.12f, 0.62f, -5.8f)
            };

            WheelCollider[] tWheels = new WheelCollider[4];
            Transform[] tVis = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                GameObject wcGo = new GameObject($"TrailerWheel_{i}");
                wcGo.transform.SetParent(root.transform, false);
                wcGo.transform.localPosition = tWheelPos[i];
                WheelCollider wc = wcGo.AddComponent<WheelCollider>();
                ConfigureHeavyWheelCollider(wc);
                tWheels[i] = wc;

                GameObject vis = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(vis.GetComponent<Collider>());
                vis.transform.localScale = new Vector3(1.02f, 0.24f, 1.02f);
                vis.GetComponent<Renderer>().sharedMaterial = tireMat;
                GameObject pivot = new GameObject($"TrailerWheelVis_{i}");
                pivot.transform.SetParent(root.transform, false);
                vis.transform.SetParent(pivot.transform, false);
                vis.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                tVis[i] = pivot.transform;
            }

            TrailerHitchController hitch = root.AddComponent<TrailerHitchController>();
            hitch.ConfigureRuntimeParts(
                kingpinGo.transform,
                tWheels,
                tVis,
                dryVan,
                reeferUnit,
                logGroup,
                endDump,
                heavyDeck,
                oversizeBanners,
                jeepAndBooster,
                tanker);
            return hitch;
        }

        private static Camera CreateMirrorCamera(string name, Transform parent, Vector3 localPos, Quaternion localRot)
        {
            GameObject camGo = new GameObject(name);
            camGo.transform.SetParent(parent, false);
            camGo.transform.localPosition = localPos;
            camGo.transform.localRotation = localRot;
            return camGo.AddComponent<Camera>();
        }

        private static ParticleSystem BuildRainParticleSystem()
        {
            GameObject rainGo = new GameObject("DynamicRainEmitter");
            ParticleSystem ps = rainGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 1.4f;
            main.startSpeed = 24f;
            main.startSize = 0.08f;
            main.maxParticles = 1600;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(45f, 1f, 45f);
            rainGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            ps.Stop();
            return ps;
        }

        private static void ConfigureHeavyWheelCollider(WheelCollider wc)
        {
            wc.mass = 95f;
            wc.radius = 0.53f;
            wc.suspensionDistance = 0.26f;
            JointSpring spring = wc.suspensionSpring;
            spring.spring = 95000f;
            spring.damper = 11500f;
            spring.targetPosition = 0.5f;
            wc.suspensionSpring = spring;
        }

        private static GameObject CreateBlock(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool withCollider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!withCollider) Destroy(go.GetComponent<Collider>());
            return go;
        }

        private static Material CreateMat(Shader shader, Color color, float metallic, float smoothness)
        {
            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            return mat;
        }
    }
}
