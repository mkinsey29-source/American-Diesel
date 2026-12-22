using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;
using AmericanDiesel.Runtime.Input;
using AmericanDiesel.Runtime.CameraSystem;
using AmericanDiesel.Runtime.UI;
using AmericanDiesel.Runtime.Gameplay;
using AmericanDiesel.Runtime.Traffic;
using AmericanDiesel.Runtime.Character;
using AmericanDiesel.Runtime.HQ;
using AmericanDiesel.Runtime.Navigation;

namespace AmericanDiesel.Runtime.Bootstrap
{
    /// <summary>
    /// Pacific Northwest Cascade County Vertical Slice & Phase 5 Steam Regional GPS Bootstrap.
    /// Builds the Company HQ (Walk-In Dispatch Office, 2-Bay Drive-In Customization Shop,
    /// Outdoor Fleet Parking Yard), AASHTO-scaled Harbor City boulevards with 4-way signals
    /// and AI traffic, 4 detailed rural backcountry zones, 24x20 km twin-metro regional streamer,
    /// full commercial Truck GPS Navigation (in-cab dash screen + [M] Steam Regional Map),
    /// first-person on-foot walking, and a fully equipped Road/Vocational semi-truck.
    /// </summary>
    public class VerticalSliceBootstrap : MonoBehaviour
    {
        [SerializeField] private bool startInVocationalRig = false;
        [SerializeField] private TruckCameraMode startingCameraMode = TruckCameraMode.CabFirstPerson;

        private bool _built;

        private void Start()
        {
            if (!_built) BuildVerticalSliceRuntime();
        }

        public void BuildVerticalSliceRuntime()
        {
            if (_built) return;
            _built = true;

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            // 1. Directional Sun (Pacific Northwest Coastal Daylight)
            Light sun = FindFirstObjectByType<Light>();
            if (sun == null)
            {
                GameObject sunGo = new GameObject("Directional Sun");
                sun = sunGo.AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.transform.rotation = Quaternion.Euler(40f, -32f, 0f);
                sun.shadows = LightShadows.Soft;
            }

            // 2. Build AASHTO-Scaled Pacific Northwest Harbor City + 4 Detailed Rural Backcountry Zones
            List<Material> wettableAsphalt = new List<Material>();
            DockBayTrigger[] dockBays;
            TrafficLightIntersection[] signals;
            Vector3[][] cityTrafficLoops;
            Transform[] safeRecoveryTurnouts;
            BuildPacificNorthwestWorld(urpLit, wettableAsphalt, out dockBays, out signals, out cityTrafficLoops, out safeRecoveryTurnouts);

            // 2B. Build Physical Company HQ Compound (Outdoor Fleet Yard, Drive-In Shop Bays, Walk-In Dispatch Office)
            GameObject hqWorldAnchor = new GameObject("CompanyHQ_CompoundAnchor");
            CompanyHqReferences hqRefs = CompanyHqBuilder.BuildCompanyHqCompound(hqWorldAnchor.transform, new Vector3(-50f, 0f, -8f), urpLit);

            // 3. Build Playable American Truck spawned in HQ Yard facing the exit onto Harbor City Boulevard!
            TruckController truck;
            TruckDamageController damageCtrl;
            ModularTruckAssembler assembler;
            TruckMirrorRig mirrorRig;
            Transform cabEyeAnchor;
            Transform hoodCamAnchor;
            Renderer inCabGpsScreenRenderer;
            Vector3 truckSpawn = hqRefs.PlayerTruckSpawnPoint != null ? hqRefs.PlayerTruckSpawnPoint.position : new Vector3(3.66f, 1.35f, 8f);
            BuildPlayerTruck(
                urpLit,
                truckSpawn,
                out truck,
                out damageCtrl,
                out assembler,
                out mirrorRig,
                out cabEyeAnchor,
                out hoodCamAnchor,
                out inCabGpsScreenRenderer);

            // Attach an on-foot cab door interactable so the walking driver can climb right back in!
            GameObject cabDoorSpot = new GameObject("Socket_CabDoorInteract");
            cabDoorSpot.transform.SetParent(truck.transform, false);
            cabDoorSpot.transform.localPosition = new Vector3(-1.55f, 1.25f, 0.35f);
            cabDoorSpot.AddComponent<HqInteractableTerminal>().Configure(HqTerminalType.TruckCabDoor, "Enter Truck Cab");

            // 4. Build Articulated Multi-Variant Semi-Trailer (with visual Landing Gear legs for physical coupling!)
            TrailerHitchController trailer = BuildMultiVariantTrailer(urpLit, truckSpawn + new Vector3(0f, 0f, -13f));
            damageCtrl.BindTrailer(trailer);

            // 5. Dynamic Pacific Northwest Weather + Rain Particles
            GameObject weatherGo = new GameObject("WeatherManager");
            WeatherManager weather = weatherGo.AddComponent<WeatherManager>();
            ParticleSystem rainPs = BuildRainParticleSystem();
            weather.BindReferences(sun, rainPs, truck.transform, wettableAsphalt.ToArray());

            // 6. Camera Rig + Ultra Photorealistic Photo Mode + Heavy Diesel Audio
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

            // 7. Job Session Controller with All 7 Urban & Rural Docks
            GameObject jobGo = new GameObject("JobSessionController");
            JobSessionController jobs = jobGo.AddComponent<JobSessionController>();

            List<TruckBuildConfig> initialList = startInVocationalRig
                ? TruckCatalog.GetVocationalPresets()
                : TruckCatalog.GetHighwayPresets();
            assembler.ApplyBuild(initialList[0], truck);
            jobs.BindSession(truck, trailer, dockBays, damageCtrl);

            // 8. On-Foot Walking Driver + Cab Entry/Exit + HQ Dispatch & Drive-In Shop UI
            GameObject driverGo = new GameObject("OnFootDriverCharacter");
            FirstPersonDriverController walkingDriver = driverGo.AddComponent<FirstPersonDriverController>();

            GameObject uiGo = new GameObject("AndroidTabletAndSteamSystems");
            TabletInputManager inputMgr = uiGo.AddComponent<TabletInputManager>();
            inputMgr.BindTruck(truck);

            TruckRolloverAndWinchController rolloverWinch = truck.gameObject.AddComponent<TruckRolloverAndWinchController>();
            rolloverWinch.Configure(trailer, inputMgr, safeRecoveryTurnouts);

            CabEntryExitController cabEntryExit = uiGo.AddComponent<CabEntryExitController>();
            cabEntryExit.Configure(truck, walkingDriver, camRig, inputMgr, mainCam);

            HqDispatchAndShopUi hqUi = uiGo.AddComponent<HqDispatchAndShopUi>();
            hqUi.Bind(truck, assembler, damageCtrl, jobs, cabEntryExit, hqRefs);

            // 9. Regional 24x20 km Sector Streamer + Full Steam PC Commercial Truck GPS Navigation!
            GameObject streamerGo = new GameObject("RegionalWorldSectorStreamer");
            WorldSectorStreamer sectorStreamer = streamerGo.AddComponent<WorldSectorStreamer>();
            sectorStreamer.Initialize(truck.transform);

            GpsNavigationController gpsNav = uiGo.AddComponent<GpsNavigationController>();
            gpsNav.Bind(truck, jobs);

            TruckCabGpsDisplay cabGpsDisplay = truck.gameObject.AddComponent<TruckCabGpsDisplay>();
            cabGpsDisplay.Configure(truck, gpsNav, inCabGpsScreenRenderer);

            GpsMapHudController gpsMapHud = uiGo.AddComponent<GpsMapHudController>();
            gpsMapHud.Bind(truck, gpsNav, cabGpsDisplay, cabEntryExit, hqUi);

            TabletHudController hud = uiGo.AddComponent<TabletHudController>();
            hud.BindSystems(truck, trailer, assembler, mirrorRig, inputMgr, camRig, jobs, photoStudio, dieselAudio, damageCtrl, cabEntryExit, hqUi, sectorStreamer, rolloverWinch, gpsNav, gpsMapHud);

            // 10. Spawn Harbor City AI Traffic Fleet (obeys 4-way lights & yields for wide turns/backing!)
            GameObject trafficGo = new GameObject("HarborCityTrafficManager");
            CityTrafficManager trafficMgr = trafficGo.AddComponent<CityTrafficManager>();
            trafficMgr.SpawnCityTrafficFleet(urpLit, signals, cityTrafficLoops);

            // 11. Spawn Live Automated Company Fleet Rig (your custom Peterman 389 hauling a 53' Reefer!)
            SpawnSampleAutomatedCompanyRig(urpLit);
        }

        private void BuildPacificNorthwestWorld(
            Shader lit,
            List<Material> wettableAsphalt,
            out DockBayTrigger[] dockBays,
            out TrafficLightIntersection[] intersections,
            out Vector3[][] trafficLoops,
            out Transform[] safeRecoveryTurnouts)
        {
            GameObject worldRoot = new GameObject("CascadeCounty_PacificNorthwest");

            Material asphaltMat = CreateMat(lit, new Color(0.16f, 0.17f, 0.19f), 0.05f, 0.24f);
            wettableAsphalt.Add(asphaltMat);
            Material concreteMat = CreateMat(lit, new Color(0.58f, 0.59f, 0.60f), 0.02f, 0.22f);
            Material curbMat = CreateMat(lit, new Color(0.72f, 0.72f, 0.70f), 0.02f, 0.20f);
            Material laneYellowMat = CreateMat(lit, new Color(0.92f, 0.72f, 0.12f), 0.05f, 0.30f);
            Material gravelMat = CreateMat(lit, new Color(0.44f, 0.41f, 0.37f), 0.0f, 0.14f);
            Material dirtMat = CreateMat(lit, new Color(0.32f, 0.22f, 0.14f), 0.0f, 0.12f);
            Material mudMat = CreateMat(lit, new Color(0.19f, 0.13f, 0.08f), 0.06f, 0.60f);
            Material grassMat = CreateMat(lit, new Color(0.14f, 0.28f, 0.14f), 0.0f, 0.12f);
            Material buildingMat = CreateMat(lit, new Color(0.56f, 0.60f, 0.64f), 0.05f, 0.28f);
            Material retailBrickMat = CreateMat(lit, new Color(0.58f, 0.26f, 0.20f), 0.04f, 0.22f);
            Material fuelCanopyMat = CreateMat(lit, new Color(0.84f, 0.16f, 0.14f), 0.15f, 0.50f);
            Material bollardMat = CreateMat(lit, new Color(0.95f, 0.76f, 0.06f), 0.2f, 0.45f);

            // Base PNW Valley Terrain
            GameObject valley = CreateBlock("PNW_ValleyGround", worldRoot.transform, new Vector3(0f, -0.58f, 180f), new Vector3(700f, 1f, 800f), grassMat);
            valley.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.LooseDirt, 0.3f);

            // === AASHTO-SCALED 4-LANE HARBOR CITY BOULEVARD (14.64m roadbed + 2.44m shoulders = 19.5m!) ===
            float blvdW = RoadScaleStandards.FourLaneBoulevardWidthMeters + RoadScaleStandards.RoadShoulderWidthMeters * 2f;
            GameObject mainBlvd = CreateBlock("HarborCity_4LaneBoulevard", worldRoot.transform, new Vector3(0f, 0f, 95f), new Vector3(blvdW, 0.2f, 240f), asphaltMat);
            mainBlvd.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);
            // Center double-yellow divider line
            CreateBlock("CenterDoubleYellow", worldRoot.transform, new Vector3(0f, 0.11f, 95f), new Vector3(0.32f, 0.02f, 236f), laneYellowMat, false);

            // Cross Arterial 1 (Downtown Market & Cold-Storage Avenue at Z = 72)
            GameObject cross1 = CreateBlock("HarborCity_MarketCrossAve", worldRoot.transform, new Vector3(0f, 0.01f, 72f), new Vector3(190f, 0.2f, blvdW), asphaltMat);
            cross1.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);

            // Cross Arterial 2 (Industrial Heavy-Haul Avenue at Z = 152)
            GameObject cross2 = CreateBlock("HarborCity_IndustrialCrossAve", worldRoot.transform, new Vector3(0f, 0.01f, 152f), new Vector3(190f, 0.2f, blvdW), asphaltMat);
            cross2.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);

            // Raised Concrete Curbs along downtown block edges (real collision feedback if you cut corners!)
            CreateBlock("CityCurb_SW", worldRoot.transform, new Vector3(-11.2f, 0.16f, 26f), new Vector3(1.2f, 0.32f, 64f), curbMat, true);
            CreateBlock("CityCurb_SE", worldRoot.transform, new Vector3( 11.2f, 0.16f, 26f), new Vector3(1.2f, 0.32f, 64f), curbMat, true);
            CreateBlock("CityCurb_MidW", worldRoot.transform, new Vector3(-11.2f, 0.16f, 112f), new Vector3(1.2f, 0.32f, 48f), curbMat, true);

            // === 2 WORKING 4-WAY TRAFFIC SIGNAL INTERSECTIONS ===
            TrafficLightIntersection sig1 = BuildTrafficIntersection(worldRoot.transform, "Intersection_MarketBlvd", new Vector3(0f, 0f, 72f), lit);
            TrafficLightIntersection sig2 = BuildTrafficIntersection(worldRoot.transform, "Intersection_IndustrialAve", new Vector3(0f, 0f, 152f), lit);
            intersections = new TrafficLightIntersection[] { sig1, sig2 };

            // === DOCK 1: HARBOR MARKET GROCERY — TIGHT URBAN ALLEY DOCK (West of Z=42) ===
            GameObject groceryApron = CreateBlock("HarborMarket_TightAlleyApron", worldRoot.transform, new Vector3(-31f, 0.02f, 42f), new Vector3(36f, 0.2f, 26f), concreteMat);
            groceryApron.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);
            CreateBlock("HarborMarket_StoreBuilding", worldRoot.transform, new Vector3(-52f, 5.2f, 42f), new Vector3(14f, 10.4f, 28f), retailBrickMat, true);
            // Realistic tight urban obstacles (dumpster + yellow bollards framing the alley bay!)
            CreateBlock("AlleyBollard_North", worldRoot.transform, new Vector3(-43.8f, 0.7f, 44.6f), new Vector3(0.45f, 1.4f, 0.45f), bollardMat, true);
            CreateBlock("AlleyBollard_South", worldRoot.transform, new Vector3(-43.8f, 0.7f, 39.4f), new Vector3(0.45f, 1.4f, 0.45f), bollardMat, true);
            CreateBlock("AlleyDumpster_Obstacle", worldRoot.transform, new Vector3(-42.5f, 1.1f, 50.5f), new Vector3(3.4f, 2.2f, 4.2f), CreateMat(lit, new Color(0.14f, 0.34f, 0.20f), 0.2f, 0.3f), true);
            DockBayTrigger dockTightAlley = BuildDockBay(worldRoot.transform, "Harbor Market Tight Alley Dock", DockDifficulty.TightUrbanAlleyDock,
                new Vector3(-37.5f, 0.14f, 42f), Quaternion.Euler(0f, 90f, 0f), 14.5f, RoadScaleStandards.StandardDockBayWidthMeters, lit);

            // === DOCK 2: HARBOR COLD-STORAGE WAREHOUSE — STANDARD 90° SIGHT-SIDE DOCK (East of Z=42) ===
            GameObject warehouseApron = CreateBlock("ColdStorage_ConcreteApron", worldRoot.transform, new Vector3(38f, 0.02f, 40f), new Vector3(48f, 0.2f, 38f), concreteMat);
            warehouseApron.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);
            CreateBlock("ColdStorage_WarehouseBuilding", worldRoot.transform, new Vector3(66f, 6.5f, 40f), new Vector3(16f, 13f, 40f), buildingMat, true);
            // Parked neighboring reefer trailer beside Bay 2 for authentic mirror sight-side backing!
            CreateBlock("ParkedNeighborTrailer_Bay1", worldRoot.transform, new Vector3(50.5f, 2.2f, 48.5f), new Vector3(13.5f, 3.8f, 2.6f), CreateMat(lit, new Color(0.90f, 0.91f, 0.93f), 0.1f, 0.6f), true);
            DockBayTrigger dockWarehouse90 = BuildDockBay(worldRoot.transform, "Harbor Cold-Storage Dock Bay 2", DockDifficulty.StandardSightSide90,
                new Vector3(50.5f, 0.14f, 40f), Quaternion.Euler(0f, -90f, 0f), 14.5f, RoadScaleStandards.StandardDockBayWidthMeters, lit);

            // === DIESEL TRUCK STOP & RIG SHOP REPAIR BAY (East of Blvd at Z=112) ===
            GameObject fuelPad = CreateBlock("HarborDieselStop_Pad", worldRoot.transform, new Vector3(24f, 0.02f, 112f), new Vector3(24f, 0.2f, 32f), asphaltMat);
            fuelPad.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.Asphalt, 0f);
            CreateBlock("FuelCanopyRoof", worldRoot.transform, new Vector3(24f, 6.0f, 112f), new Vector3(14f, 0.65f, 22f), fuelCanopyMat, false);
            CreateBlock("FuelPumpIsland", worldRoot.transform, new Vector3(29.5f, 1.1f, 112f), new Vector3(1.6f, 2.2f, 12f), CreateMat(lit, Color.white, 0.2f, 0.6f), true);
            GameObject fuelTriggerGo = new GameObject("FuelStationTrigger");
            fuelTriggerGo.transform.SetParent(worldRoot.transform);
            fuelTriggerGo.transform.position = new Vector3(23.5f, 1.8f, 112f);
            BoxCollider fuelCol = fuelTriggerGo.AddComponent<BoxCollider>();
            fuelCol.isTrigger = true;
            fuelCol.size = new Vector3(8.5f, 4f, 20f);
            fuelTriggerGo.AddComponent<FuelStationZone>().Configure("Harbor City PNW Diesel Stop", 4.19f);

            // === DOCK 3: IRONWORKS HEAVY EQUIPMENT YARD — OVERSIZE MULTI-AXLE RGN PAD (West of Blvd at Z=112) ===
            GameObject heavyPad = CreateBlock("IronWorks_HeavyEquipmentYardPad", worldRoot.transform, new Vector3(-42f, 0.02f, 112f), new Vector3(58f, 0.2f, 42f), gravelMat);
            heavyPad.AddComponent<SurfaceZone>().Configure(TerrainSurfaceType.PackedGravel, 0.1f);
            CreateBlock("IronWorks_EquipmentShop", worldRoot.transform, new Vector3(-68f, 5f, 112f), new Vector3(12f, 10f, 34f), buildingMat, true);
            DockBayTrigger dockHeavyHaul = BuildDockBay(worldRoot.transform, "IronWorks Oversize RGN Staging Pad", DockDifficulty.HeavyHaulOversizePad,
                new Vector3(-44f, 0.14f, 112f), Quaternion.Euler(0f, 90f, 0f), 22.0f, 4.6f, lit);

            // === 4 DETAILED PACIFIC NORTHWEST RURAL BACKCOUNTRY ZONES ===
            // (Cascade Sawmill, Timber Ridge Off-Camber Mud & Narrow Plank Bridge, Redrock Quarry Switchbacks, River Valley Flooded Creek Ford)
            RuralBackcountryBuildResult rural = RuralBackcountryBuilder.BuildPacificNorthwestRuralZones(worldRoot.transform, lit);
            safeRecoveryTurnouts = rural.SafeRecoveryTurnouts;

            List<DockBayTrigger> combinedDocks = new List<DockBayTrigger> { dockTightAlley, dockWarehouse90, dockHeavyHaul };
            if (rural.RuralDocks != null) combinedDocks.AddRange(rural.RuralDocks);
            dockBays = combinedDocks.ToArray();

            // Realistic Multi-Lane City AI Traffic Loops aligned to 3.66m US lanes!
            trafficLoops = new Vector3[][]
            {
                // Southbound outer lane on Harbor City Boulevard (x = -5.49m)
                new Vector3[] { new Vector3(-5.49f, 0.15f, 200f), new Vector3(-5.49f, 0.15f, -15f), new Vector3(5.49f, 0.15f, -15f), new Vector3(5.49f, 0.15f, 200f) },
                // East-West Market Cross Avenue loop (z = 68.34m eastbound / z = 75.66m westbound)
                new Vector3[] { new Vector3(-84f, 0.15f, 68.34f), new Vector3(84f, 0.15f, 68.34f), new Vector3(84f, 0.15f, 75.66f), new Vector3(-84f, 0.15f, 75.66f) },
                // East-West Industrial Cross Avenue loop (z = 148.34m / 155.66m)
                new Vector3[] { new Vector3(-84f, 0.15f, 148.34f), new Vector3(84f, 0.15f, 148.34f), new Vector3(84f, 0.15f, 155.66f), new Vector3(-84f, 0.15f, 155.66f) }
            };
        }

        private TrafficLightIntersection BuildTrafficIntersection(Transform parent, string name, Vector3 centerPos, Shader lit)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = centerPos;

            Material poleMat = CreateMat(lit, new Color(0.22f, 0.24f, 0.26f), 0.7f, 0.5f);
            float corner = 11.8f; // Gives generous AASHTO turning clearance, while punishing sloppy tight cuts!

            // 4 corner signal poles with overhead mast arms (real collider poles!)
            Vector3[] corners = new Vector3[]
            {
                new Vector3(-corner, 0f, -corner),
                new Vector3( corner, 0f, -corner),
                new Vector3(-corner, 0f,  corner),
                new Vector3( corner, 0f,  corner)
            };

            List<Renderer> nsLamps = new List<Renderer>();
            List<Renderer> ewLamps = new List<Renderer>();

            for (int i = 0; i < 4; i++)
            {
                CreateBlock($"TrafficSignalPole_{i}", root.transform, corners[i] + Vector3.up * 3.8f, new Vector3(0.42f, 7.6f, 0.42f), poleMat, true);
            }

            // Overhead signal indicator heads clearly visible from inside the cab
            nsLamps.Add(CreateBlock("SignalHead_NS_North", root.transform, new Vector3(3.6f, 6.8f, corner), new Vector3(1.1f, 1.4f, 0.4f), poleMat, false).GetComponent<Renderer>());
            nsLamps.Add(CreateBlock("SignalHead_NS_South", root.transform, new Vector3(-3.6f, 6.8f, -corner), new Vector3(1.1f, 1.4f, 0.4f), poleMat, false).GetComponent<Renderer>());
            ewLamps.Add(CreateBlock("SignalHead_EW_East", root.transform, new Vector3(corner, 6.8f, -3.6f), new Vector3(0.4f, 1.4f, 1.1f), poleMat, false).GetComponent<Renderer>());
            ewLamps.Add(CreateBlock("SignalHead_EW_West", root.transform, new Vector3(-corner, 6.8f, 3.6f), new Vector3(0.4f, 1.4f, 1.1f), poleMat, false).GetComponent<Renderer>());

            TrafficLightIntersection sig = root.AddComponent<TrafficLightIntersection>();
            sig.ConfigureLamps(nsLamps.ToArray(), ewLamps.ToArray(), stopRadius: 17f);
            return sig;
        }

        private DockBayTrigger BuildDockBay(
            Transform parent,
            string depotName,
            DockDifficulty difficulty,
            Vector3 centerPos,
            Quaternion rot,
            float lengthMeters,
            float widthMeters,
            Shader lit)
        {
            GameObject root = new GameObject($"DockBay_{depotName}");
            root.transform.SetParent(parent, false);
            root.transform.position = centerPos;
            root.transform.rotation = rot;

            Material railMat = CreateMat(lit, Color.yellow, 0.1f, 0.5f);
            Renderer leftRail = CreateBlock("GuideRail_Left", root.transform, new Vector3(-widthMeters * 0.5f, 0.08f, 0f), new Vector3(0.24f, 0.14f, lengthMeters), railMat, false).GetComponent<Renderer>();
            Renderer rightRail = CreateBlock("GuideRail_Right", root.transform, new Vector3(widthMeters * 0.5f, 0.08f, 0f), new Vector3(0.24f, 0.14f, lengthMeters), railMat, false).GetComponent<Renderer>();
            Renderer stopPlate = CreateBlock("DockStopLine", root.transform, new Vector3(0f, 0.08f, -lengthMeters * 0.5f), new Vector3(widthMeters, 0.16f, 0.35f), railMat, false).GetComponent<Renderer>();

            DockBayTrigger dock = root.AddComponent<DockBayTrigger>();
            dock.Configure(depotName, difficulty, new Renderer[] { leftRail, rightRail, stopPlate });
            return dock;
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
                BuildConfig = TruckCatalog.GetHighwayPresets()[6],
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
                new Vector3(-76f, 0.2f, 148.34f),
                new Vector3( 76f, 0.2f, 148.34f)
            }, speedMps: 10.5f);
        }

        private void BuildPlayerTruck(
            Shader lit,
            Vector3 spawnPos,
            out TruckController truck,
            out TruckDamageController damageCtrl,
            out ModularTruckAssembler assembler,
            out TruckMirrorRig mirrorRig,
            out Transform cabEyeAnchor,
            out Transform hoodCamAnchor,
            out Renderer inCabGpsScreenRenderer)
        {
            GameObject root = new GameObject("PlayerSemiTruck");
            root.transform.position = spawnPos;

            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 10200f;

            BoxCollider chassisCol = root.AddComponent<BoxCollider>();
            chassisCol.center = new Vector3(0f, 1.35f, 0.3f);
            chassisCol.size = new Vector3(2.45f, 1.6f, 7.4f);

            Material darkFrameMat = CreateMat(lit, new Color(0.10f, 0.10f, 0.11f), 0.35f, 0.4f);
            Material glassMat = CreateMat(lit, new Color(0.08f, 0.14f, 0.18f), 0.2f, 0.92f);
            Material tireMat = CreateMat(lit, new Color(0.08f, 0.08f, 0.08f), 0.05f, 0.22f);
            Material redTowMat = CreateMat(lit, new Color(0.86f, 0.10f, 0.10f), 0.3f, 0.6f);
            Material amberMat = CreateMat(lit, new Color(1.0f, 0.68f, 0.05f), 0.2f, 0.85f);

            CreateBlock("FrameRails", root.transform, new Vector3(0f, 0.85f, -0.2f), new Vector3(1.1f, 0.32f, 7.6f), darkFrameMat, false);
            GameObject fifthWheelGo = CreateBlock("FifthWheelPivot", root.transform, new Vector3(0f, 1.18f, -2.25f), new Vector3(1.1f, 0.16f, 1.1f), darkFrameMat, false);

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

            accentR.Add(CreateBlock("HoodStripeLeft", root.transform, new Vector3(-0.94f, 1.65f, 2.35f), new Vector3(0.05f, 0.32f, 2.2f), darkFrameMat, false).GetComponent<Renderer>());
            accentR.Add(CreateBlock("HoodStripeRight", root.transform, new Vector3(0.94f, 1.65f, 2.35f), new Vector3(0.05f, 0.32f, 2.2f), darkFrameMat, false).GetComponent<Renderer>());

            trimR.Add(CreateBlock("RadiatorGrille", root.transform, new Vector3(0f, 1.62f, 3.56f), new Vector3(1.52f, 1.28f, 0.14f), darkFrameMat, false).GetComponent<Renderer>());
            trimR.Add(CreateBlock("FuelTankLeft", root.transform, new Vector3(-1.12f, 0.85f, -0.35f), new Vector3(0.58f, 0.58f, 2.15f), darkFrameMat, false).GetComponent<Renderer>());
            trimR.Add(CreateBlock("FuelTankRight", root.transform, new Vector3(1.12f, 0.85f, -0.35f), new Vector3(0.58f, 0.58f, 2.15f), darkFrameMat, false).GetComponent<Renderer>());

            // Road Modular Parts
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

            // Vocational Modular Parts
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

            // First-Person Cab Interior Dashboard & Live Mirrors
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

            // Mounted Physical 3D In-Cab Truck GPS Screen (center dash, angled slightly toward driver!)
            GameObject gpsFrame = CreateBlock("InCabGpsMonitorFrame", root.transform, new Vector3(0.24f, 1.98f, 1.04f), new Vector3(0.32f, 0.24f, 0.04f), darkFrameMat, false);
            gpsFrame.transform.localRotation = Quaternion.Euler(8f, -18f, 0f);
            GameObject gpsScreen = GameObject.CreatePrimitive(PrimitiveType.Quad);
            gpsScreen.name = "InCabDashGpsScreen";
            Destroy(gpsScreen.GetComponent<Collider>());
            gpsScreen.transform.SetParent(gpsFrame.transform, false);
            gpsScreen.transform.localPosition = new Vector3(0f, 0f, -0.55f);
            gpsScreen.transform.localScale = new Vector3(0.90f, 0.88f, 1f);
            inCabGpsScreenRenderer = gpsScreen.GetComponent<Renderer>();

            GameObject leftMirrorGlass = CreateBlock("LeftMirrorGlass", root.transform, new Vector3(-1.38f, 2.18f, 1.02f), new Vector3(0.24f, 0.48f, 0.04f), glassMat, false);
            leftMirrorGlass.transform.localRotation = Quaternion.Euler(0f, 18f, 0f);
            GameObject rightMirrorGlass = CreateBlock("RightMirrorGlass", root.transform, new Vector3(1.38f, 2.18f, 1.02f), new Vector3(0.24f, 0.48f, 0.04f), glassMat, false);
            rightMirrorGlass.transform.localRotation = Quaternion.Euler(0f, -18f, 0f);

            Camera leftMirrorCam = CreateMirrorCamera("LeftMirrorCamera", root.transform, new Vector3(-1.44f, 2.18f, 0.95f), Quaternion.Euler(4f, 174f, 0f));
            Camera rightMirrorCam = CreateMirrorCamera("RightMirrorCamera", root.transform, new Vector3(1.44f, 2.18f, 0.95f), Quaternion.Euler(4f, -174f, 0f));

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

            Vector3[] wheelPositions = new Vector3[]
            {
                new Vector3(-1.12f, 0.62f, 2.48f),
                new Vector3( 1.12f, 0.62f, 2.48f),
                new Vector3(-1.12f, 0.62f, -1.65f),
                new Vector3( 1.12f, 0.62f, -1.65f),
                new Vector3(-1.12f, 0.62f, -3.05f),
                new Vector3( 1.12f, 0.62f, -3.05f)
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
            damageCtrl = root.AddComponent<TruckDamageController>();

            TruckCabInteriorController interior = root.AddComponent<TruckCabInteriorController>();
            interior.ConfigureRuntimeCab(
                truck, wheelHub.transform, speedNeedle.transform, rpmNeedle.transform, fuelNeedle.transform,
                wiperL.transform, wiperR.transform, new Renderer[] { dashBase.GetComponent<Renderer>() },
                lowFuelLamp, diffLamp, jakeLamp);

            mirrorRig = root.AddComponent<TruckMirrorRig>();
            mirrorRig.ConfigureRuntimeMirrors(leftMirrorCam, rightMirrorCam, leftMirrorGlass.GetComponent<Renderer>(), rightMirrorGlass.GetComponent<Renderer>());

            assembler = root.AddComponent<ModularTruckAssembler>();
            assembler.BindAllModularParts(
                primaryR.ToArray(), accentR.ToArray(), trimR.ToArray(),
                highRoofSleeper, flatTopSleeper, dropVisor, chromeFenders, cabSkirts,
                chromeDropBumper, streetBumper, tallRoadStacks,
                steelTowPinBumper, bullbar, winchBumper, headacheRack, strobeBar,
                brushCage, dustSnorkel, dumpBody, selfLoaderBody, workStacks, interior);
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

            // Physical Trailer Landing Gear Legs (lower when uncoupled, crank up when coupled!)
            GameObject landingGear = new GameObject("TrailerLandingGearLegs");
            landingGear.transform.SetParent(root.transform, false);
            CreateBlock("LandingLeg_L", landingGear.transform, new Vector3(-0.88f, 0.55f, 3.6f), new Vector3(0.18f, 1.1f, 0.22f), steelMat, true);
            CreateBlock("LandingLeg_R", landingGear.transform, new Vector3( 0.88f, 0.55f, 3.6f), new Vector3(0.18f, 1.1f, 0.22f), steelMat, true);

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
            CreateBlock("HeavyGenerator_Excavator", heavyDeck.transform, new Vector3(0f, 2.25f, -0.5f), new Vector3(2.85f, 1.95f, 5.4f), yellowEquipMat, false);
            CreateBlock("HeavyBoomArm", heavyDeck.transform, new Vector3(0f, 3.15f, 2.8f), new Vector3(0.65f, 0.65f, 4.5f), yellowEquipMat, false);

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
                kingpinGo.transform, tWheels, tVis,
                dryVan, reeferUnit, logGroup, endDump, heavyDeck, oversizeBanners, jeepAndBooster, tanker, landingGear);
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
