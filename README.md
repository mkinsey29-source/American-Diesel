# American Diesel — Android Tablet Truck Simulator (Unity 6 URP)

**American Diesel** is a sim-cade American highway & severe-duty vocational truck simulator built in **Unity (Universal Render Pipeline)** specifically for **Android tablets** (10"–14.6" landscape, Vulkan + OpenGL ES 3).

Drive iconic American long-nose show rigs, modern aerodynamic highway sleepers, and dedicated high-clearance vocational workhorses across **Cascade County**—a dense, GTA-style open world where Harbor City's port, tight retail docks, and distribution warehouses transition directly into Timber Ridge's rain-soaked muddy logging grades and Redrock Quarry.

---

## Key Features Implemented (Phase 1 Foundation + Vertical Slice)

- **Realistic Road vs. Severe-Duty Vocational Separation ([`TruckCustomizationModels.cs`](Assets/_Project/Scripts/Simulation/TruckCustomizationModels.cs)):**
  - **Classic Long-Nose & Heavy Highway Rigs:** Lore-friendly builds inspired by the **Kenworth W900L & W990**, **Peterbilt 389 & 589**, **Western Star 49X**, **Freightliner Classic XL**, and **Freightliner Coronado**—with deep customization (8" bullhauler/miter/flat-top stacks, 20" Texas chrome drop bumpers, bow-tie/14" drop visors, Vortox dual chrome air cleaners, stretched show wheelbases, watermelon cab lights, lowered show stance, stealth blacked-out vs. show chrome packages, two-tone & retro stripe paint).
  - **Modern Aerodynamic Highway Cruisers:** Inspired by the **Freightliner Cascadia**, **Kenworth T680**, **Peterbilt 579**, and **Western Star 57X** with roof fairings and full aero side skirts.
  - **Dedicated Severe-Duty Vocational Fleet:** Purpose-built high-clearance rigs inspired by the **Western Star 49X Vocational**, **Kenworth T880**, **Kenworth W900B**, **Peterbilt 567**, and **Freightliner 122SD** with realistic work-spec add-ons ONLY (heavy steel tow-pin bumpers, brush-guard bullbars, recovery winch bumpers, headache racks, amber LED strobe bars, forestry brush cages, dust snorkel pre-cleaners, 16-yard quarry dump beds, self-loader log bunks, 6×6 & 8×6 tri-drive, tire chains—never slammed show-chrome lowriders).
- **Multi-Axle Heavy Haul & Realistic Trailer Lineup ([`TrailerHitchController.cs`](Assets/_Project/Scripts/Runtime/Vehicle/TrailerHitchController.cs)):**
  - 53' Dry Vans, 53' Refrigerated Reefers (with front cooling unit), 48' Flatbeds, Log Bunk Trailers, Quarry End-Dumps, Fuel Tankers, Tri-Axle Lowboys, and **85-Ton Multi-Axle Heavy Haul RGNs (Jeep Dolly + Extra-Long Deck + Rear Booster Axle + Oversize Load Banners)** that genuinely demand wide swings through town intersections.
- **Realistic World Depots ([`WorldDepotCatalog.cs`](Assets/_Project/Scripts/Simulation/WorldDepotCatalog.cs)):**
  - Retail grocery/hardware docks accept realistic store deliveries (Dry Van / Reefer), while distribution warehouses, steel/lumber flatbed yards, heavy equipment yards, sawmills, logging landings, and quarries dispatch authentic freight and heavy machinery.
- **Heavy Diesel Physics, Off-Road Mud & Downhill Stability ([`TruckController.cs`](Assets/_Project/Scripts/Runtime/Vehicle/TruckController.cs), [`DownhillStabilitySimulation.cs`](Assets/_Project/Scripts/Simulation/DownhillStabilitySimulation.cs)):**
  - Gross Combination Weight (GCW) acceleration & hill-climb load, dynamic surface traction (`Asphalt`, `PackedGravel`, `LooseDirt`, `MudTrack`, `RiverFord`) blended with rain wetness, ground-clearance bottoming-out penalties if you take a lowered show rig into mud, `DIFF` lock, `AWD 6x6`, `L` Low-Range crawler, tire chains, downhill **Thermal Brake Fade**, **Jake Brake**, and the **Trailer Trolley / Spike Brake** to straighten a swinging trailer.
- **First-Person Cab Interior & Live Working Side Mirrors ([`TruckCabInteriorController.cs`](Assets/_Project/Scripts/Runtime/Vehicle/TruckCabInteriorController.cs), [`TruckMirrorRig.cs`](Assets/_Project/Scripts/Runtime/Vehicle/TruckMirrorRig.cs)):**
  - Authentic truck dash (animated steering wheel, analog speedo/tach/fuel needles, warning lamps, windshield wipers, and class-specific woodgrain/brushed/work-spec trim) plus live horizontally-flipped **RenderTexture Left & Right Side Mirrors** so you can drive 100% inside the cab.
- **Diesel Truck-Stop Fueling ([`FuelStationZone.cs`](Assets/_Project/Scripts/Runtime/World/FuelStationZone.cs)):**
  - Pull into a diesel fueling lane, stop, and hold **PUMP DIESEL** to refuel and pay per gallon.
- **Heavy Diesel Engine Audio ([`DieselEngineAudioController.cs`](Assets/_Project/Scripts/Runtime/Audio/DieselEngineAudioController.cs)):**
  - Distinct CAT C15, Detroit Series 60, Cummins X15, and PACCAR MX-13 acoustic profiles, straight-pipe vs. weed-burner stack gain, spooling turbo whistle, Jake Brake exhaust bark, air-brake release hiss, and dual-trumpet air horn (with procedural synthesis fallback ready immediately on Press Play).
- **Ultra Photorealistic Photo Mode ([`PhotoModeStudioController.cs`](Assets/_Project/Scripts/Runtime/Camera/PhotoModeStudioController.cs)):**
  - Pauses physics & mirrors to push URP `renderScale` up to `1.65x`, tight high-res shadows, LOD0 bias, a live **512px Hero Chrome ReflectionProbe bake**, Golden Hour sun elevation/azimuth sliders, telephoto focal length (FOV), weather sheen toggle, and 2× supersampled HD PNG screenshot export.
- **Live Visible Automated Company Fleet & Modular Rollout ([`FleetAutomationModels.cs`](Assets/_Project/Scripts/Simulation/FleetAutomationModels.cs), [`AutomatedFleetTruckAgent.cs`](Assets/_Project/Scripts/Runtime/Gameplay/AutomatedFleetTruckAgent.cs)):**
  - Free-to-Play Google Play ready rollout: Core Launch headliners (W900L, Peterman 389, T680 Aero, T880/49X Vocational) + unlockable Vintage CAT-powered W900 and expansion packs. Start with one self-driven truck, grow your company, and watch your own custom-built automated rigs physically drive routes across Cascade County earning live profit!
- **AASHTO-Scaled Pacific Northwest City, 4-Way Signals & AI Traffic ([`RoadScaleStandards.cs`](Assets/_Project/Scripts/Simulation/RoadScaleStandards.cs), [`TrafficLightIntersection.cs`](Assets/_Project/Scripts/Runtime/Traffic/TrafficLightIntersection.cs), [`AiTrafficVehicle.cs`](Assets/_Project/Scripts/Runtime/Traffic/AiTrafficVehicle.cs)):**
  - Real 3.66 m US lanes (14.64 m 4-lane Harbor City Boulevard + shoulders + raised curbs), 2 working 4-way traffic light intersections, and lane-aware AI cars/pickups/box vans that obey red lights and yield when you swing an 85-ton RGN wide or back into an urban dock.
- **Per-Transmission Shifting, Air Brakes & Physical 5th-Wheel Coupling ([`DrivetrainSimulation.cs`](Assets/_Project/Scripts/Simulation/DrivetrainSimulation.cs), [`TrailerHitchController.cs`](Assets/_Project/Scripts/Runtime/Vehicle/TrailerHitchController.cs)):**
  - Authentic **Detroit DT12 Automated** (skip-shifting + Gear Hold) vs. **Eaton Fuller 10-, 13-, and 18-Speed Manuals** (`+ / -` shift with strict per-gear 2,100 RPM governor speed caps even at full throttle), **3-Stage Jake Brake**, dual-circuit **Air Brake PSI** (`< 60 PSI` buzzer, `< 30 PSI` spring-brake lockout until rebuilt above 65 PSI), and physical fifth-wheel kingpin coupling with animated landing gear legs.
- **6-Zone Damage Model & Precision Dock Backing ([`TruckDamageController.cs`](Assets/_Project/Scripts/Runtime/Vehicle/TruckDamageController.cs), [`DockBayTrigger.cs`](Assets/_Project/Scripts/Runtime/Gameplay/DockBayTrigger.cs)):**
  - Live bumper/engine/underbody-RGN-deck/tire/trailer/cargo damage with haptic + HUD callouts for curb scrubs, pole clips, and excessive corner G-force, paired with micro-creep backing controls and 4 realistic 3D loading docks (Tight Urban Grocery Alley, Cold-Storage Standard 90°, IronWorks Oversize RGN Pad, and Timber Ridge Mud Landing).
- **Walkable Company HQ Yard, Drive-In Customization Shop & Dispatch Office ([`CompanyHqBuilder.cs`](Assets/_Project/Scripts/Runtime/HQ/CompanyHqBuilder.cs), [`FirstPersonDriverController.cs`](Assets/_Project/Scripts/Runtime/Character/FirstPersonDriverController.cs), [`HqDispatchAndShopUi.cs`](Assets/_Project/Scripts/Runtime/HQ/HqDispatchAndShopUi.cs)):**
  - Step out of the cab (`STEP OUT` / `F`) to walk around your outdoor fleet yard on foot, inspect your custom parked rigs up close, walk into the Dispatch Office to assign loads & monitor automated company trucks, or drive right into the 2-bay Customization Shop for live Road/Vocational upgrades and repairs.
- **Steam PC + Android Tablet 16×16 km Regional Sector Streaming & Blender 3D Pipeline ([`RegionalCorridorMap.cs`](Assets/_Project/Scripts/Simulation/RegionalCorridorMap.cs), [`WorldSectorStreamer.cs`](Assets/_Project/Scripts/Runtime/World/WorldSectorStreamer.cs), [`BLENDER_ASSET_PIPELINE.md`](Docs/BLENDER_ASSET_PIPELINE.md)):**
  - Twin-metro OKC-to-Tulsa-scale Pacific Northwest corridor blueprint (Harbor City Metro ↔ Rural Towns, Logging Mountains, Quarry & Farms ↔ Cascade Falls Metro — **41 signalized intersections & 68 docks** streamed in 1 km sectors) with shared Steam PC / Android Tablet quality profiles and a 1-click Blender truck & cockpit socket validator (`American Diesel > 4. Validate & Auto-Socket Selected Blender Truck`).
- **Pacific Northwest Rural Backcountry, Rollover Physics & Hydraulic Winch Recovery ([`RuralBackcountryBuilder.cs`](Assets/_Project/Scripts/Runtime/World/RuralBackcountryBuilder.cs), [`RolloverAndRecoverySimulation.cs`](Assets/_Project/Scripts/Simulation/RolloverAndRecoverySimulation.cs), [`TruckRolloverAndWinchController.cs`](Assets/_Project/Scripts/Runtime/Vehicle/TruckRolloverAndWinchController.cs)):**
  - 4 detailed rural extraction zones directly connected to Harbor City: **Cascade Timber Sawmill**, **Timber Ridge** (10% gravel climb, laterally tilted off-camber mud washouts, 4.5 m narrow plank creek bridge, deep mud bog lined with sturdy Douglas Fir winch trees), **Redrock Open-Pit Quarry** (rocky mountain climb + 180° hairpin switchback + crusher bench), and **River Valley Farms** (dirt farm lane + flooded creek ford with steel bank pilings + twin grain silos).
  - Live high-CoG rollover risk warnings, bogged-down detection, visible 3D hydraulic steel winch cable (`HOLD WINCH` / `V`), and roadside **Heavy Wrecker Recovery ($850)** to solid turnouts.
- **Commercial Truck GPS Navigation & Steam PC 24×20 km Twin-Metro Scale ([`TruckGpsRouter.cs`](Assets/_Project/Scripts/Simulation/TruckGpsRouter.cs), [`RegionalRoadNetworkCatalog.cs`](Assets/_Project/Scripts/Simulation/RegionalRoadNetworkCatalog.cs), [`TruckCabGpsDisplay.cs`](Assets/_Project/Scripts/Runtime/Navigation/TruckCabGpsDisplay.cs), [`GpsMapHudController.cs`](Assets/_Project/Scripts/Runtime/Navigation/GpsMapHudController.cs)):**
  - Full **Steam PC 24 × 20 km (480 sq km)** twin-metro blueprint (**12-sector Harbor City Metro** + **9-sector Cascade Falls Metro** + **12 rural sectors** = **33 authored sectors, 92+ signalized intersections, 140+ docks**).
  - Real truck-legal A* pathfinding enforcing **12'8" low-clearance railroad bridges**, **42-ton county bridge weight limits**, **oversize heavy-haul permits**, **RGN wide-swing turn advisories**, and automatic off-route recalculation—rendered live onto both the **physical 3D In-Cab Dashboard GPS Screen** and the **expandable `[M]` Full Regional Map**.

---

## Quick Start in Unity (PC / Mac → Android Tablet)

1. Install **Unity Hub** + **Unity 6 LTS (`6000.0.x`)** with the **Android Build Support** module (Android SDK, NDK, and OpenJDK).
2. Clone this repository and open the root folder (`American-Diesel`) in Unity Hub.
3. In the Unity top menu bar, run the 3 one-click setup tools:
   - `American Diesel > 1. Create Phase 1 Vertical Slice Scene`
   - `American Diesel > 2. Configure Android Tablet Build Settings`
   - `American Diesel > 3. Generate Default Truck & Contract Assets`
4. Press **Play** in the Editor (WASD / Arrows to drive, `J` Jake Brake, `K` Diff-Lock, `X` AWD 6×6, `B` Trailer Spike Brake, `P` Park, `H` Air Horn — or tap the on-screen Android tablet HUD controls!).
5. To deploy to your Android tablet: `File > Build Profiles > Android > Build and Run`.

---

## Running Simulation Unit Tests (No Unity Required)

```bash
dotnet run --project Tests/AmericanDiesel.Simulation.Tests/AmericanDiesel.Simulation.Tests.csproj
```

See [Docs/GAME_DESIGN_DOCUMENT.md](Docs/GAME_DESIGN_DOCUMENT.md) for the complete design blueprint and phased roadmap.