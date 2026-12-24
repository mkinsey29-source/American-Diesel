# Rig kit: trucks, trailers and loads from shared parts

Every vehicle here is assembled in Python with Blender's `bpy` from one set of small parts. A detail made once shows up on every truck, trailer and load that uses it. No downloaded models. Names and logos are invented.

| File | What it holds |
|---|---|
| `parts.py` | Materials and small parts: lug nuts (hex, spike, tube), tyres with tread and lettering, marker and tail lights, latches, hinges, rivets, chain, binders, winches, air lines, mud flaps, reflective tape |
| `longnose.py` | The tractor. One slot per option: grille, bumper, headlights, visor, sleeper, stacks, air cleaners, fenders, tanks, axles, stripes |
| `trailers.py` | Step-deck, lowboy, dry van, reefer, polished show reefer, fuel tanker. Loads: farm tractors, large tank, steel coils |
| `cars.py` | Sedan, SUV, pickup and police car with openings, interiors and trim |
| `yard.py` | Truck-shop yard used as the backdrop |
| `rigs.py`, `shot.py`, `lineup.py` | Cameras and renders |

A truck is a short list of options in `BUILDS` in `longnose.py`. Many of the names come from `TruckCustomizationModels.cs`, so a build in the game can mostly be matched by name. Options the game does not have yet are new here, for example `ExtendedFenders`, `LugStyle`, `SkirtLights`, `SleeperSkylights`, `StarsStripes`.

## Run

`pip install bpy numpy pillow shapely`, put `kloofendal_48d_partly_cloudy_puresky.hdr` (free, CC0, from Poly Haven) in `../red-truck/tex/`, then from this folder:

    python shot.py -- kenway fq nose crown
    python rigs.py -- stepdeck_tractors rq load
    python cars.py
    python lineup.py

`PC` sets size (100 = 1280x720), `SP` samples, `TH` threads.

## Status

Visual test only, sitting outside `Assets/`. These are offline Blender renders, not Unity screenshots. A truck is about 400k triangles and a loaded rig 600k to 800k, far too heavy for a tablet as it stands. Before use in the game it needs: lighter distance versions (LODs), small details baked into textures, dirt and wear baked too, colliders, separate wheel objects and an export step.
