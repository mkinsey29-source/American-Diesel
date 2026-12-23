# Red long-hood sleeper: code-built truck test

An unbranded truck modeled entirely in Python with Blender's `bpy`. No downloaded models or textures.

- `red_truck.glb`: the exported model. About 128k triangles, metres, with six separate wheels whose origins sit on their hubs.
- `red.py`: the truck. `lib.py` and `truck.py`: shared shape helpers, tyres and generated textures.
- `solve_photos.py`: solves camera positions and truck dimensions from points marked on the reference photos. Results are in `red/ba3.json`.
- `trace.py`: turns photo pixels into positions on the truck.

Rebuild: `pip install bpy pillow numpy scipy`, then `python export.py` from this folder.

Status: visual test only. Not imported into Unity, and there are no collision shapes, simpler distance versions (LODs) or cab interior yet. It sits outside `Assets/` so it does not affect the game.
