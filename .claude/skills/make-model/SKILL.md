---
name: make-model
description: Make a 3D model for CouchDuck with a Blender script, or change the shape or colours of one. Use for any work in art/models or art/palette.py, and whenever grey boxes in a builder get replaced by a real model.
---

# Make a model

A model is a Python script, `art/models/<id>.py`. `tools/model.ps1 <id>` runs it in Blender, saves `Assets/CouchDuck/Models/<id>.fbx`
and takes a picture. Never edit or read the `.fbx`. Blender's own window is never needed.

## Only changing a shape or colour?
Edit the script, run `tools/model.ps1 <id>`, look at `tools/out/<id>.png`, then steps 4 to 6.
A colour that several models share: change its value in `art/palette.py`, then `tools/model.ps1 -All`.

## Steps
1. **Script.** Copy the closest one in `art/models/`. It has a `KIND`, which sets the triangle limit (`LIMITS` in `art/make_model.py`),
   and `build(model)`. The building blocks are in `art/kit.py`: `box ball pillow tube body plate`, `skin` for any other shape, `ground` for land you only see from above, `sign` for a flat picture such as a logo (shapes in `art/drawing.py`, dripping letters in `art/lettering.py`), `lump branch skirt spire blade tuft` in `art/plants.py` for what grows, `lean` to tilt a part when it is finished, and `mirror` for the other side.
   - Same measurements as the builders in `Assets/CouchDuck/Editor/`: metres, X right, Y up, Z forward. When replacing grey boxes, start from their numbers.
   - Everything is placed from the origin of the whole model, also inside a part. A gun's origin is its grip.
   - Anything that moves in the game is its own `model.part(name, at=...)`. `at` is the point it turns around. Everything else goes in one part, because every part costs drawing time.
2. **Colours** come from `art/palette.py` by name. New ones go at the end, never in between: models remember the place, not the name.
   Things that glow are not in the model. The builder adds them with `BuildParts.Glow`. Only a model that glows all over, like `muzzle_flash`, is a model of its own.
3. **Make it and look at it.** `tools/model.ps1 <id>`, then read `tools/out/<id>.png`. Six views: front at an angle, side, front, back at an angle,
   above, below. Fix what looks wrong before going on. It should be funny, readable from far away, and never look like a Nintendo duck or dog.
4. **Put it in the game.** `BuildParts.Model("<id>", parent)` in the builder gives you the model, `.Find("<part>")` a part of it.
   Remove the grey boxes, and the materials that nothing uses any more.
5. **Rebuild and check.** `tools/rebuild.ps1`, then `tools/check.ps1`. `ModelTests` covers the new model by itself: straight, small enough, colours on the palette.
6. **Look at it in the game** with `tools/shot.ps1`. The light there is different from the picture.
7. Commit the script, the `.fbx`, `palette.png` if it changed, their `.meta` files, the materials and the scene.
   Making a model again without changing it gives exactly the same file, so an `.fbx` you did not expect in `git status` means something changed.

## If the kit cannot make the shape
Add a building block to `art/kit.py`, one that other models could use too. Keep it in the game's measurements: only `to_blender` knows
that Blender's axes are different. Then run `tools/model.ps1 -All` and check with git that the other models did not change.

## Finish
End with what the owner should look at in the headset: does it look right up close and from the couch, and is it still easy to see and hit?
