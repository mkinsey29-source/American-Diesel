# American Diesel — Game Design Document & Technical Architecture

> **Engine:** Unity 6 LTS (Universal Render Pipeline — URP)  
> **Target Platform:** Android Tablets (10"–14.6" landscape, Android 10+ / API 29+, Vulkan + OpenGL ES 3)  
> **Genre:** Sim-Cade American Highway, Heavy Haul & Severe-Duty Vocational Truck Simulator  

---

## 1. Core Design Pillars

1. **Authentic Road vs. Severe-Duty Vocational Separation:** Highway semi-trucks (classic long-noses and modern aero sleepers) and purpose-built severe-duty vocational trucks are strictly distinct classes with realistic, class-appropriate customization rules—you never bolt slammed chrome show-bumpers onto a mountain logging rig or mount a 16-yard quarry dump bed onto a lowered highway show-truck.
2. **Compact, Dense GTA-Style Open World (Cascade County — 4 km × 4 km):** Harbor City's port, retail stores, and distribution warehouses sit minutes away from Timber Ridge's steep muddy logging roads, Redrock Open-Pit Quarry, and River Valley farms.
3. **Heavy Weight, Downhill Control & Trailer Physics:** Gross Combination Weight (80,000–160,000+ lbs), grade resistance, thermal service-brake fade, Jake Brake compression braking, jackknife articulation dynamics, and the real-world Trailer Trolley/Spike Brake.
4. **First-Person Cab Immersion & Live Mirrors:** Fully customizable American truck dashboards (woodgrain classic, modern brushed, rugged vocational switch banks) with live RenderTexture left/right side mirrors so players can drive entirely from inside the cab.
5. **Engine Sound & Ultra Photorealistic Photo Mode:** Distinct heavy diesel sound families (CAT C15, Detroit Series 60, Cummins X15, PACCAR MX-13), straight-pipe stack acoustics, turbo whistle, air brakes, plus a dedicated Photo Studio mode that pauses simulation to push supersampled URP graphics and real-time chrome reflection probes far beyond 60 FPS gameplay limits.

---

## 2. Truck Roster & Customization System

### A. Highway / On-Road Trucks (`TruckDutyClass.HighwayRoad`)
- **Classic Long-Nose & Modern Heavy Highway:** `Kenway W900L`, `Kenway W990`, `Peterman 389`, `Peterman 589`, `WestStar 49X Highway`, `FreightMaster Classic XL`, `FreightMaster Coronado`.
- **Modern Aerodynamic Cruisers:** `FreightMaster Cascadia Aero`, `Kenway T680 Aero`, `Peterman 579 Aero`, `WestStar 57X Aero`.
- **Allowed Road Customizations:** Flat-Top / Mid-Roof / High-Roof Aero sleepers, 244"–295" stretched show wheelbases, Highway Standard or Lowered Show stance, Show Chrome vs. Murdered-Out Stealth packages, 8" Bullhauler / Miter-Cut / Flat-Top / Curved stacks or under-frame weed-burner, 20" Texas Square Chrome Drop / Gullwing / Color-Matched Street Box / Aero bumpers, Bow-Tie & 14" Monster Drop visors, Dual External Chrome Vortox Air Cleaners (with LED bars), Watermelon glass cab lights, chicken frame lights, chrome half-fenders, aero fairings, and multi-stripe / two-tone / stealth-flat paint.

### B. Dedicated Severe-Duty Vocational Trucks (`TruckDutyClass.SevereVocational`)
- **Vocational Chassis Lineup:** `WestStar 49X Vocational`, `Kenway T880 Vocational`, `Kenway W900B Vocational`, `Peterman 567 Vocational`, `FreightMaster 122SD`.
- **Allowed Vocational Customizations & Upfits (Work-Spec ONLY):** Day Cab or Short Bunk, High-Clearance or Lifted Forestry Off-Road suspension (never slammed), 6×4 Lock / 6×6 AWD / 8×6 Tri-Drive + Steerable Lift Axles, Heavy Steel Tow-Pin / Brush-Guard Bullbar / Heavy Recovery Winch bumpers, Aluminum/Steel Headache Racks with chain hangers & rear work floodlights, Roof Amber LED Strobe Bars, Forestry Brush Cages, Dust Snorkel Pre-Cleaners, Steel Quarter Fenders, Tire Chains, and Straight-Truck Upfits (**16-Yard Quarry Dump Body**, **Self-Loader Knuckleboom Log Truck**).

---

## 3. Trailers, Oversize Heavy Haul & Realistic Depots

| Depot Type | Realistic Freight & Allowed Trailers |
| :--- | :--- |
| **City Retail / Grocery / Hardware Stores** | Tight urban docks — 53' Dry Vans, 53' Reefers, regional box/flatbed deliveries (no oversize heavy haul or log trailers) |
| **Distribution Warehouses & Cold Storage** | Wide dock aprons — 53' Dry Vans & 53' Reefers |
| **Container Port & Rail Intermodal** | Dry Vans, Reefers, 48' Flatbeds, Tri-Axle Lowboys, & **85-Ton Multi-Axle Heavy Haul RGNs** |
| **Steel & Building Materials Yards** | 48' Heavy Flatbeds & Tri-Axle Lowboys |
| **Heavy Equipment Dealer Yards** | Tri-Axle Lowboys & **Multi-Axle Heavy Haul RGNs (Jeep Dolly + Booster Axle + Oversize Banners)** |
| **Timber Ridge Logging Landings** | Vocational Log Bunk Trailers, Self-Loader Log Trucks, Forestry Equipment Lowboys, Emergency Fuel Tankers |
| **Cascade Sawmill** | Receives Vocational Log Trucks; ships finished lumber on 48' Flatbeds |
| **Redrock Open-Pit Quarry & Batch Plants** | 16-Yd Dump Trucks, Frameless End-Dump Trailers, Heavy Haul Mining Equipment RGNs |
| **Diesel Truck Stops & Fuel Refineries** | Fuel Tanker deliveries + pull-in **Diesel Fueling Islands** for player trucks |

---

## 4. Launch Rollout Strategy & Live Automated Company Fleet

### Focused Launch Core + Modular Add-On Progression (`ReleaseTier`)
To keep initial art production sharp and Android APK size lean, **American Diesel** focuses Day-1 resources on the highest-impact flagship trucks and unlocks deeper classics and vocational beasts as players earn cash or install modular expansion packs (each bringing its own era-specific customization parts):
- **Core Launch Headliners:** **Kenway W900L** (classic chrome flagship), **Peterman 389** (customizer legend), **Kenway T680 Aero** (modern aerodynamic cruiser), and **Kenway T880 / WestStar 49X Vocational** (dedicated logging & quarry workhorses—starting from a humble Day Cab and unlocking sleepers, engines, stacks, and heavy upfits as your bankroll grows).
- **Classic & Vintage Add-On Tier:** Older-model **Kenway W900 Vintage (CAT 3406E / C15 engine & classic square-dash styling)**, **FreightMaster Classic XL**, and **FreightMaster Coronado**.
- **Modern Flagship & Heavy Vocational Add-On Tiers:** **WestStar 49X Highway**, **Kenway W990**, **Peterman 589**, **Peterman 579 Aero**, **FreightMaster Cascadia Aero**, **Kenway W900B Self-Loader Logger**, **Peterman 567 Tri-Drive Heavy Haul**, and **FreightMaster 122SD 6×6 Recovery**.

### Live Visible Automated Company Fleet (`FleetAutomationManager` + `AutomatedFleetTruckAgent`)
Unlike traditional truck sims where hired drivers are invisible spreadsheets, **American Diesel** puts your growing fleet directly into the compact 4 km × 4 km open world:
- Start with **1 self-driven truck** just like a real owner-operator.
- As your company grows and you buy & customize additional Road or Vocational trucks, assign an **Automated Company Driver** to any rig in your yard on a realistic depot-to-depot route.
- **See Your Own Builds Driving Live:** Your automated rigs spawn physically in Cascade County wearing your exact custom paint, stacks, bumpers, and trailer—rolling past you on Harbor City Boulevard or meeting you at the Sawmill while generating live company profit!

---

## 5. Phased Roadmap

- **Phase 1 (Implemented in Repo):** Pure C# Simulation Core + Unit Tests, Unity 6 URP Android Tablet project scaffold, procedural City-to-Timber-Ridge Vertical Slice (including a live automated company truck), Road & Vocational modular truck assembler, multi-variant trailers (Dry Van, Reefer, Log Bunk, End-Dump, Tanker, Multi-Axle Heavy Haul), Fueling Station, First-Person Cab Dash + Live Side Mirrors, Downhill Brake Fade & Trailer Spike Brake, Multi-Family Diesel Engine Audio, Ultra Photorealistic Photo Mode, and 1-Click Unity Editor setup tools.
- **Phase 2 (Art & Audio Production):** Replace procedural blockout meshes with Blender-modeled high-detail LOD0/LOD1/LOD2 trucks & interiors, studio-recorded multi-RPM CAT/Detroit/Cummins/PACCAR `.wav` sound packs, and custom URP clearcoat/mud-splatter shaders.
- **Phase 3 (Cascade County Full 4 km × 4 km Map):** Author full terrain & road spline network (Harbor City, Port, Sawmill, Timber Ridge, Redrock Quarry, River Valley Farms), AI city/highway traffic, and chunked Addressables streaming for locked 60 FPS on Android tablets.
- **Phase 4 (Career, Garage & Android Store Release):** Interactive 3D Rig Shop garage UI, multi-truck fleet management, full contract board, tablet profiling (Snapdragon 8-series / Tensor / Dimensity), and Google Play `.aab` release.
