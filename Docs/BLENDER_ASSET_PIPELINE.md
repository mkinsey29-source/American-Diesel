# Blender 3D Truck, Cockpit & World Asset Pipeline — American Diesel

This guide defines the exact modeling, scale, naming, LOD, and material standards so any **Blender 4.x** truck exterior, first-person American semi-truck cockpit, trailer, or regional building `.fbx` / `.glb` drops directly into **American Diesel** on both **Steam PC** and **Android Tablets**.

---

## 1. World Scale & Orientation (Mandatory)
- **Units:** Metric (`1.0 Blender unit = 1.0 Unity meter`).
- **Forward Axis:** `+Z` forward, `+Y` up, `+X` right (export FBX with `Apply Transform`, `-Z Forward / Y Up` converted cleanly to Unity `+Z Forward`).
- **Real American Truck Dimensions:**
  - Cab width: `2.44 m` (96 in) | Standard trailer width: `2.59 m` (102 in) | Standard height: `4.05–4.11 m` (13'6").
  - Wheel tire outer radius: `0.53 m` (`22.5"` heavy steer/drive rims).

---

## 2. Required Empty Socket Hierarchy (Auto-Detected by Unity Validator)

Place empty `Plain Axes` transforms in Blender with these exact names so `American Diesel > 4. Validate Selected Blender Truck / Cockpit Prefab` wires your model automatically:

### Exterior Chassis Sockets
| Blender Empty Name | Purpose in Unity |
| :--- | :--- |
| `Socket_FifthWheel` | Exact kingpin pivot point on tractor frame rails (`TrailerHitchController`) |
| `Socket_CenterOfMass` | Physics center of mass (`~0.70 m` above road) |
| `Socket_Bumper` | Swappable Road (20" Texas Drop / Gullwing / Street Box) or Vocational (Steel Tow-Pin / Bullbar / Winch) bumper mount |
| `Socket_Stacks` | Swappable 8" Bullhauler / Miter-Cut / Curved / Work exhaust stack mount |
| `Socket_Visor` | Bow-Tie / 14" Drop Visor mount |
| `Socket_Sleeper` | Swappable Day Cab / Short Bunk / Flat-Top / High-Roof Aero Sleeper mount |
| `Socket_HeadacheRack` | Dedicated Vocational headache rack, work floods & chain rack mount |
| `Socket_StrobeBar` | Roof amber LED strobe bar mount |
| `Socket_VocationalUpfit` | Straight-truck 16-yd Quarry Dump Body or Self-Loader Log Bunk frame mount |
| `Wheel_FL`, `Wheel_FR`, `Wheel_RL1`, `Wheel_RR1`, `Wheel_RL2`, `Wheel_RR2` | Exact center hubs of the 6 tractor wheel visual meshes |

### First-Person Cockpit & Live Mirror Sockets
| Blender Empty / Mesh Name | Purpose in Unity |
| :--- | :--- |
| `Socket_CabEyeAnchor` | Driver eye position inside cab looking through windshield & gauges |
| `Socket_HoodCamAnchor` | Long-hood exterior camera mount |
| `Socket_SteeringWheel` | Steering column hub (rotates around local `Z` ±450°) |
| `Socket_NeedleSpeedo` | Analog speedometer needle pivot (sweeps `120°` → `-120°`) |
| `Socket_NeedleRpm` | Analog tachometer needle pivot |
| `Socket_NeedleFuel` | Analog diesel fuel gauge needle pivot |
| `Socket_LeftMirrorCam` / `LeftMirrorGlass` | Driver-side live RenderTexture mirror camera + glass plane |
| `Socket_RightMirrorCam` / `RightMirrorGlass` | Passenger-side live RenderTexture mirror camera + glass plane |
| `Socket_WiperL` / `Socket_WiperR` | Windshield wiper arm pivots |
| `Socket_CabDoorInteract` | Outside driver step anchor where walking player taps `ENTER CAB` |

---

## 3. Triangle & Texture Budgets (Steam PC + Android Tablet Shared LODs)

| LOD Level | Hero Truck Exterior | First-Person Cockpit | Active Distance |
| :--- | :--- | :--- | :--- |
| **LOD0 (Hero / Photo Mode / Steam Ultra)** | 45,000–75,000 tris | 25,000–40,000 tris | 0–25 m & Photo Mode |
| **LOD1 (Android Tablet Gameplay / Mid)** | 22,000–35,000 tris | 15,000–22,000 tris | 25–70 m |
| **LOD2 (AI Fleet / Distant)** | 6,000–10,000 tris | Culled | 70–220 m |

- **Materials (URP Lit):**
  - **Candy/Metallic Truck Paint:** `_Metallic = 0.35`, `_Smoothness = 0.88–0.94`, enable **Coat Mask** (`ClearCoat`) in URP Complex Lit for Photo Mode!
  - **Show Chrome (Stacks, Texas Bumper, Grille):** `_BaseColor = #EAEFF5`, `_Metallic = 0.96`, `_Smoothness = 0.96`.
  - **Murdered-Out Stealth / Vocational Steel:** `_BaseColor = #141517`, `_Metallic = 0.48`, `_Smoothness = 0.45–0.60`.
  - **Texture Compression:** ASTC `4x4` on Android, BC7 on Steam PC.
