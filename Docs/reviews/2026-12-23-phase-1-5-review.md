# Code review: phases 1–5

**Reviewed:** `main` at `0e987b3` (phases 1–4) and open PR #5 at `ea9f939` (phase 5)
**Date:** 2026-12-23
**Decision:** changes requested. Please hold PR #5 and all new features until fix PRs 1–4 below are merged.

The foundation is good. Simulation code is cleanly separated from Unity, naming is clear, and the drivetrain and routing code is easy to read and test. The problems are mostly in how the systems connect, and the fixes are yours to make.

Unless marked "PR #5", line numbers refer to `main`. Paths are relative to `Assets/_Project/Scripts/`.

## What was and wasn't tested

- **Simulation tests:** 20/20 pass on `main` and 24/24 on PR #5, using a project file the reviewer had to write.
- **Runtime compile:** passes against Unity 2021 reference assemblies, with renamed APIs adjusted and stand-ins for URP and the Input System. The editor scripts were not compiled.
- **Not tested:** nothing was run in the Unity editor or on a device. Items marked **(confirm in Unity)** come from reading the code. If one turns out to be wrong, say so and show what you saw.

## Fix PRs, in order

Send one small PR per section. Don't combine them.

### PR 1: Make a fresh clone work

- [ ] **1.1 Commit a real Unity project.** The repo has no `.meta` files, scene or URP asset, and `ProjectSettings/` holds only `ProjectVersion.txt`. Open the project in the Unity version you target, then commit all of these.
- [ ] **1.2 Assign the URP asset** in the project settings. Without it, URP materials will probably render pink. **(confirm in Unity)**
- [ ] **1.3 Make sure shaders reach the Android build.** They are only looked up with `Shader.Find`, so the build may strip them. Reference them from committed materials or add them to Always Included Shaders. **(confirm on a device build)**
- [ ] **1.4 Commit the test project.** `.gitignore` excludes `*.csproj`, so the README's test command fails on a fresh clone. Add an exception for the file under `Tests/`.
- [ ] **1.5 Run the simulation tests in CI** on every PR.

**Done when:** someone else can clone the repo, press Play and run the README's test command without creating any files.

### PR 2: Make the game drivable

- [ ] **2.1 Close the hole in the ground.** `Runtime/World/WorldSectorStreamer.cs:109` skips the whole HQ sector (X and Z from -500 to 500). The hand-built ground at `Runtime/Bootstrap/VerticalSliceBootstrap.cs:188` only covers X -350 to 350 and Z -220 to 580. Trucks can fall through the uncovered strips.
- [ ] **2.2 Add a safety net** that recovers a truck that falls below the world.
- [ ] **2.3 Support multitouch.** Steering and pedals use `GUI.RepeatButton` (`Runtime/UI/TabletHudController.cs:271` and `:310`), so a player can't hold steer and gas together. Track each finger separately. The on-foot controls in `Runtime/HQ/HqDispatchAndShopUi.cs` have the same problem.

**Done when:** you can drive out of the HQ sector in every direction without falling, and a tablet recording shows steering and gas held together.

### PR 3: Fix the delivery loop

- [ ] **3.1 Require a pickup.** A contract currently starts with the loaded trailer already attached, wherever the truck is. Add explicit states, such as assigned, loaded and delivered.
- [ ] **3.2 Require the trailer at delivery.** `Runtime/Gameplay/DockBayTrigger.cs:46` falls back to checking the tractor when no trailer is attached, so a player can uncouple, park the tractor and get full pay. Only straight trucks should use that fallback.
- [ ] **3.3 Stop instant repeat payouts.** `JobSessionController.cs:170` starts the next contract while the truck is still parked. `storm_01` and `farm_01` use the same dock, so the second can pay out immediately. Cycling with NEXT LOAD can repeat this.
- [ ] **3.4 Give each contract explicit pickup and dock IDs.** `PickDockBayForContract` (`JobSessionController.cs:115`) picks the first dock of a matching difficulty, so several loads finish somewhere other than their description says. For example, `timber_01` says "Cascade Sawmill" but completes at the timber landing.

**Done when:** tests prove that none of these pay out: no pickup, no trailer, wrong dock, or staying parked after a delivery.

### PR 4: Fix money, fuel and physics wiring

- [ ] **4.1 Pay the docking bonus.** `JobSessionController.cs:161` changes only the displayed total. On a clean `reefer_01` delivery in dry weather, the toast says $4,680 but cash rises by $4,140.
- [ ] **4.2 Stop rounding fuel up every frame.** See `Simulation/VocationalContractModels.cs:379`. At $4.19/gal, 400 L costs $443 in one purchase but $565 when pumped at 60 fps. Carry the fractional cost forward so the price doesn't depend on frame rate.
- [ ] **4.3 Keep fuel and air when the truck is customized.** Every shop change, even paint, rebuilds the drivetrain (`Runtime/Vehicle/TruckController.cs:144`), which refills both.
- [ ] **4.4 Handle a player who can't afford the wrecker.** `TabletHudController.cs:469` ignores the result of `TrySpendCash`, so recovery is free below $850. Either refuse it or record a debt, but don't leave the player stuck.
- [ ] **4.5 Apply brake fade.** `BrakeEffectivenessMultiplier` is calculated but never used, so overheated brakes still work fully.
- [ ] **4.6 Limit the Jake brake to the drive wheels.** Its torque is added to the service brake total (`Simulation/DrivetrainSimulation.cs:323`), then spread over all tractor wheels (`TruckController.cs:332`) and passed to the trailer (`Runtime/Vehicle/TrailerHitchController.cs:201`).
- [ ] **4.7 Use the real cargo height for rollover risk.** `SetCargoCenterOfGravity` is never called, so every load uses 1.95 m.
- [ ] **4.8 Allow trailer-only repairs at the fuel stop.** `TabletHudController.cs:435` checks only tractor damage. The HQ shop already handles this correctly.

**Done when:** each item has a test that fails before the fix and passes after it. If the logic is stuck in a Unity class, move it into the simulation layer.

### PR 5: Clean up smaller problems

- [ ] **5.1** Leave photo mode before exiting the cab (`Runtime/Character/CabEntryExitController.cs:61`). Otherwise time stays paused and the player can't walk. **(confirm in Unity)**
- [ ] **5.2** Reuse or destroy the two materials created for each streamed sector (`WorldSectorStreamer.cs:136` and `:153`).
- [ ] **5.3** Stop searching the whole scene for winch anchors on every physics step (`TruckRolloverAndWinchController.cs:164`). `FirstPersonDriverController.cs:122` does the same every frame while on foot. Use a registry.
- [ ] **5.4** Correct the README (see below).

## Existing PR #5 (GPS): after the fixes above

Update the branch from `main` first, then address these:

- [ ] **G1. Route to the dock where the load completes.** GPS has its own hard-coded contract map (`MapContractToRoadNodeId`), and it disagrees with the job system for three loads. Use the dock IDs from item 3.4 and delete the map.

  | Contract | GPS goes to | Load completes at |
  |---|---|---|
  | `quarry_01` | Quarry | Cold storage |
  | `farm_01` | Farm | Timber landing |
  | `sawmill_flatbed_01` | Sawmill | Harbor Market alley |

- [ ] **G2. Fix the farm route.** The creek ford limit is 45 tons, but the vocational rigs recommended for `farm_01` weigh 45.5 to 47.6 tons loaded, so none gets a route.
- [ ] **G3. Show the map on the in-cab screen.** `InitializeTexture` runs in `Awake` before the screen is assigned, then returns early when `Configure` calls it again.
- [ ] **G4. Refresh the route when the contract changes.** Loads picked at the dispatch desk, or started automatically after a delivery, keep the old route and weight limits.
- [ ] **G5. Don't route onto roads that don't exist.** The road graph extends far beyond the built roads. Before the ground fix, routes to the port, refinery and south beltway also cross about 285 m with no ground at all.
- [ ] **G6. Test every starter contract with every truck preset.** Each pair should have a route or a deliberate, documented refusal. This would have caught G2.

## README claims to correct

- **World size:** the "33 authored sectors", "92+ signalized intersections" and "140+ docks" in PR #5 are numbers in a data table. Each streamed sector is a ground slab and one road strip. The game builds 2 signalized intersections and 7 docks. Check the similar claims on `main` too.
- **Fleet income:** the game never calls the code that buys trucks, assigns drivers or pays out, and the yard board is fixed text. Describe this as planned.

## Earlier review comments

PRs #1–4 were merged with 12 automated comments, posted about three hours before the merges. Ten are still open and two are partly fixed. Reply to each one with the fix or your reason for disagreeing.

| Comment | Status | Item |
|---|---|---|
| [URP asset](https://github.com/mkinsey29-source/American-Diesel/pull/1#discussion_r5021083942) | Open | 1.2 |
| [Independent touch controls](https://github.com/mkinsey29-source/American-Diesel/pull/1#discussion_r5021083950) | Open | 2.3 |
| [Repeat payouts](https://github.com/mkinsey29-source/American-Diesel/pull/1#discussion_r5021083955) | Partly fixed | 3.3 |
| [Brake fade](https://github.com/mkinsey29-source/American-Diesel/pull/1#discussion_r5021083965) | Open | 4.5 |
| [Test project file](https://github.com/mkinsey29-source/American-Diesel/pull/1#discussion_r5021083974) | Open | 1.4 |
| [Docking bonus](https://github.com/mkinsey29-source/American-Diesel/pull/2#discussion_r5021310285) | Open | 4.1 |
| [Trailer-only repairs](https://github.com/mkinsey29-source/American-Diesel/pull/2#discussion_r5021310299) | Partly fixed | 4.8 |
| [Ground gap](https://github.com/mkinsey29-source/American-Diesel/pull/3#discussion_r5021437452) | Open | 2.1 |
| [Photo mode exit](https://github.com/mkinsey29-source/American-Diesel/pull/3#discussion_r5021437467) | Open | 5.1 |
| [Sector materials](https://github.com/mkinsey29-source/American-Diesel/pull/3#discussion_r5021437471) | Open | 5.2 |
| [Cargo height](https://github.com/mkinsey29-source/American-Diesel/pull/4#discussion_r5021536251) | Open | 4.7 |
| [Wrecker payment](https://github.com/mkinsey29-source/American-Diesel/pull/4#discussion_r5021536257) | Open | 4.4 |

The three comments on PR #5 are also valid: [in-cab screen](https://github.com/mkinsey29-source/American-Diesel/pull/5#discussion_r5024111192) (G3), [dock mismatch](https://github.com/mkinsey29-source/American-Diesel/pull/5#discussion_r5024111201) (G1) and [stale route](https://github.com/mkinsey29-source/American-Diesel/pull/5#discussion_r5024111205) (G4).

## What to include in each fix PR

1. The item numbers it covers.
2. The test output, plus how you confirmed the fix in Unity or on a tablet. If you couldn't check something, say so.
3. A short recording for anything the player can see or touch.
4. A reply to every review comment before asking for a merge.

## What to take from this

- **Test the connections as well as the formulas.** The simulation tests pass, but most of these bugs are where one system hands off to another.
- **Play the full loop before calling a phase done:** pick up, drive, dock, get paid, then start the next load.
- **Finish before expanding.** One contract that works from start to finish on a real tablet is worth more than another phase.

If an item is unclear or you disagree with it, ask before building around it.
