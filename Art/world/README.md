# Cascade County: code-built world test

The 16 x 16 km region from `RegionalCorridorMap.cs`, generated in Python with Blender's `bpy`. Sector positions, place names and lane widths come from the game code. Pictures are in `renders/`.

- `terra.py`: terrain, coast, river, highway routes, ramps and overpasses.
- `plan.py`: street plan. Hand-drawn main roads, then each district is split into blocks at its own angle.
- `kit.py`: mesh batching, instancing and materials. `things.py`: trees, vehicles, cranes, ship, houses.
- `world.py`: both cities, countryside and cameras. `label.py`: draws the labelled map.

Run: `pip install bpy numpy scipy pillow shapely`, put `kloofendal_48d_partly_cloudy_puresky.hdr` (free, CC0, from Poly Haven) in `tex/`, then
`SC=.5 SP=12 python world.py -- test city street inter down top` (run `region`, `exit`, `ridge` and `quarry` separately).

Roads: I-5, the I-105 loop to the port, US 30, state routes 9 and 14, city main roads, side streets and logging roads. The highway numbers and the I-105, US 30, SR 9 and SR 14 routes are new here and are not in the game code. The coast, city shapes and some routes were also redrawn, so they no longer match `RegionalCorridorMap.cs` exactly.

Known gaps: I-105 ramps only connect one way onto I-5, trees are too round, and shop fronts are plain. `renders/ridge.jpg` predates this layout.

Status: visual test only. These are offline Blender renders, not Unity screenshots. Nothing is exported to Unity, and there are no colliders, distance versions (LODs) or tablet testing. It sits outside `Assets/`, so it does not affect the game.
