# American Diesel — Truck Simulator (Unity 6 URP: Steam PC & Android Tablets)

**American Diesel** is an American highway, heavy-haul, and severe-duty vocational truck simulator built in **Unity 6 (Universal Render Pipeline)** targeting **Steam PC** and **Android tablets** (10"–14.6" landscape, Vulkan + OpenGL ES 3).

---

## What Is Built Today (Phases 1–4 Vertical Slice + Fixes)

- **Realistic Road vs. Severe-Duty Vocational Separation ([`TruckCustomizationModels.cs`](Assets/_Project/Scripts/Simulation/TruckCustomizationModels.cs)):**
  - Lore-friendly classic long-noses, aero highway cruisers, and high-clearance severe-duty vocational presets (W900L, W990, T680, T880, W900B, Peterman 389/589/579/567, WestStar 49X/57X, FreightMaster Classic XL/Coronado/Cascadia/122SD, plus unlockable Vintage CAT W900 tier metadata).
  - Strict customization guardrails prevent show-chrome drop bumpers or lowered stances on vocational trucks and dump/forestry cages on highway trucks.
- **Playable Harbor City Core & 4 Rural Backcountry Zones ([`VerticalSliceBootstrap.cs`](Assets/_Project/Scripts/Runtime/Bootstrap/VerticalSliceBootstrap.cs), [`RuralBackcountryBuilder.cs`](Assets/_Project/Scripts/Runtime/World/RuralBackcountryBuilder.cs)):**
  - **Built today in the playable scene:** **2 working 4-way signalized intersections**, **7 explicit 3D loading docks** (Harbor Market Tight Alley, Harbor Cold-Storage Bay 2, IronWorks Heavy RGN Pad, Cascade Sawmill, Timber Ridge Upper Clear-Cut Landing, Redrock Quarry Crusher Bench, River Valley Grain Silos), **1 pull-in Diesel Truck Stop**, and lane-aware AI traffic loops.
  - **4 rural backcountry zones** connected directly north, east, and west of Harbor City: Cascade Timber Sawmill, Timber Ridge (10% climb, off-camber mud washouts, 4.5 m narrow plank creek bridge, deep mud bog with winch pines), Redrock Quarry (climb + 180° hairpin switchback + crusher bench), and River Valley Farms (flooded creek ford + twin grain silos).
  - **1 km Sector Streamer ([`WorldSectorStreamer.cs`](Assets/_Project/Scripts/Runtime/World/WorldSectorStreamer.cs)):** Streams lightweight procedural ground slabs and a highway corridor strip around the handcrafted HQ core sector using Steam PC vs. Android Tablet quality profiles.
- **Heavy Diesel Drivetrain, Braking & Off-Road Physics ([`DrivetrainSimulation.cs`](Assets/_Project/Scripts/Simulation/DrivetrainSimulation.cs), [`TruckController.cs`](Assets/_Project/Scripts/Runtime/Vehicle/TruckController.cs), [`DownhillStabilitySimulation.cs`](Assets/_Project/Scripts/Simulation/DownhillStabilitySimulation.cs)):**
  - Detroit DT12 Automated (skip-shifting + Gear Hold) vs. Eaton 10-, 13-, and 18-Speed Manuals with strict per-gear 2,100 RPM governor caps.
  - **3-Stage Jake Brake** applied strictly to tractor rear drive wheels (never steer or trailer wheels), dual-circuit **Air Brake PSI** (`< 60 PSI` warning, `< 30 PSI` spring-brake lockout), downhill **Thermal Brake Fade** reducing service brake torque, and **Trailer Trolley / Spike Brake**.
  - Surface traction (`Asphalt`, `PackedGravel`, `LooseDirt`, `MudTrack`, `RiverFord`), ground-clearance bottoming out, `DIFF` lock, `AWD 6x6`, tire chains, high-CoG rollover risk using active contract cargo height, 3D hydraulic recovery winch (`HOLD WINCH` / `V`), and Heavy Wrecker recovery ($850 with debt tracking below $850).
- **Explicit Pickup-to-Delivery Contract Loop, Fueling & 6-Zone Damage ([`VocationalContractModels.cs`](Assets/_Project/Scripts/Simulation/VocationalContractModels.cs), [`JobSessionController.cs`](Assets/_Project/Scripts/Runtime/Gameplay/JobSessionController.cs), [`TruckDamageSimulation.cs`](Assets/_Project/Scripts/Simulation/TruckDamageSimulation.cs)):**
  - Explicit `AssignedAwaitingPickup → LoadedEnRoute → Delivered` lifecycle with exact `BuiltDockIds` matching, required trailer coupling on trailer loads, docking difficulty bonuses credited to cash, frame-rate-independent diesel pumping, and tractor/trailer repair at both HQ Shop and the Diesel Stop.
- **First-Person Cab, Live Mirrors, Multitouch HUD, Photo Mode & Walkable HQ ([`TabletHudController.cs`](Assets/_Project/Scripts/Runtime/UI/TabletHudController.cs), [`CabEntryExitController.cs`](Assets/_Project/Scripts/Runtime/Character/CabEntryExitController.cs), [`CompanyHqBuilder.cs`](Assets/_Project/Scripts/Runtime/HQ/CompanyHqBuilder.cs)):**
  - First-person cab interior with horizontally-flipped RenderTexture side mirrors, independent multitouch driving & on-foot touch controls, diesel engine audio synthesizer, photorealistic Photo Mode studio, and walkable Company HQ yard / 2-bay drive-in shop / dispatch office.
- **Blender 3D Pipeline ([`BLENDER_ASSET_PIPELINE.md`](Docs/BLENDER_ASSET_PIPELINE.md)):**
  - 1-click Unity Editor validator (`American Diesel > 4. Validate & Auto-Socket Selected Blender Truck`) for replacing primitive placeholder meshes with Blender FBX/GLB assets.

---

## Planned / In-Progress Systems (Data Blueprints & Simulation Models Only)

- **Full Regional Corridor Buildout (`RegionalCorridorMap.cs`):** The twin-metro Harbor City ↔ Cascade Falls sector table (and its larger signal/dock totals) is a **data blueprint** for future authored sectors; today's playable scene builds 2 signalized intersections, 7 docks, and 1 diesel stop surrounded by procedural ground-slab / highway-strip sectors.
- **Automated Company Fleet Economy (`FleetAutomationModels.cs`, `AutomatedFleetTruckAgent.cs`):** Fleet purchasing, driver assignment, and automated profit logic are unit-tested in `Simulation/`, and the scene includes one sample visual company rig plus a static Yard Fleet Board preview; full in-game fleet buying, driver dispatching, and live automated fleet payouts are **planned** for a later phase.

---

## Quick Start in Unity (PC / Mac → Android Tablet)

1. Install **Unity Hub** + **Unity 6 LTS (`6000.0.32f1`)** with the **Android Build Support** module (Android SDK, NDK, and OpenJDK).
2. Clone this repository and open the root folder (`American-Diesel`) in Unity Hub.
3. In the Unity top menu bar, run the setup utilities:
   - `American Diesel > 0. Setup URP Pipeline Asset & Shader Catalog`
   - `American Diesel > 1. Create Phase 1 Vertical Slice Scene`
   - `American Diesel > 2. Configure Android Tablet Build Settings`
   - `American Diesel > 3. Generate Default Truck & Contract Assets`
4. Press **Play** in the Editor (WASD / Arrows to drive, `J` Jake Brake, `K` Diff-Lock, `X` AWD 6×6, `B` Trailer Spike Brake, `P` Park, `H` Air Horn, `F` Exit/Enter Cab, `V` Winch — or use the multitouch tablet HUD controls).
5. To deploy to an Android tablet: `File > Build Profiles > Android > Build and Run`.

---

## Running Simulation Unit Tests (No Unity Required)

```bash
dotnet run --project Tests/AmericanDiesel.Simulation.Tests/AmericanDiesel.Simulation.Tests.csproj
```

See [Docs/GAME_DESIGN_DOCUMENT.md](Docs/GAME_DESIGN_DOCUMENT.md) for the broader design vision and roadmap.