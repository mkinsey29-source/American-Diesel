# Cascade County: code-built world test

The 16 x 16 km region from `RegionalCorridorMap.cs`, generated in Python with Blender's `bpy`. Sector positions, place names and lane widths come from the game code. Pictures are in `renders/`.

- `terra.py`: terrain, coast, river and road routes.
- `kit.py`: mesh batching, instancing and materials. `things.py`: trees, vehicles, cranes, ship, houses.
- `world.py`: both cities, countryside and cameras. `label.py`: draws the labelled map.

Run: `pip install bpy numpy scipy pillow`, put `kloofendal_48d_partly_cloudy_puresky.hdr` (free, CC0, from Poly Haven) in `tex/`, then
`SC=.5 SP=12 python world.py -- test city street port docks` (also `ridge` and `region`, run separately).

Status: visual test only. These are offline Blender renders, not Unity screenshots. Nothing is exported to Unity, and there are no colliders, distance versions (LODs) or tablet testing. It sits outside `Assets/`, so it does not affect the game.
