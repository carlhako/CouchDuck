---
name: add-duck
description: Add a new duck type to CouchDuck, or change how one flies, looks, sounds or how tough it is. Use for any work on ducks.json or a duck in docs/DESIGN.md that is not in the game yet.
---

# Add a duck

The id ties everything together: lower case, one word, for example `teal`. Look up health, points and behaviour in the
Ducks table of `docs/DESIGN.md`. If the duck is not there, agree it with the owner and add a row first.

## Only tuning an existing duck?
Edit `Assets/CouchDuck/Content/ducks.json`, run `tools/check.ps1`, done. No rebuild needed.
To make one wave easier or harder, change `duckSpeed` for that wave in `levels.json` instead.

## Steps
1. **Numbers.** Copy the mallard entry in `Assets/CouchDuck/Content/ducks.json` and change it. Every field is
   explained in `Core/Ducks/FlightDef.cs`. The mallard flies at 9 m/s, which players found slightly hard.
2. **Voice.** In `art/sounds.py` add a function `<id>_quack(rng)` and list it in `SOUNDS` with its loudness.
   `voice()` makes quacks: higher pitch sounds smaller. Run `python art/sounds.py`. Existing files must not change.
3. **Looks.** In `Assets/CouchDuck/Editor/DuckBuilder.cs` add `Build<Name>` next to `BuildMallard`. Make the body
   from boxes, nose along +Z, then end with `return Finish(root, "<id>", hitRadius, hitLength, wing, wingTip)`.
   Add it to the array in `Build`. Give it an outline you can tell from the other ducks at 20 metres.
   Before the file passes 250 lines, split it.
4. **Put it in a wave.** Use the id as `duck` in `Assets/CouchDuck/Content/levels.json`. Skip this if no level needs it yet.
5. **Rebuild and check.** `tools/rebuild.ps1`, then `tools/check.ps1`. The tests cover the new duck by themselves:
   spelling, impossible waves, 300 flights staying in the front arc, and that it can be seen, shot and heard.
6. **Look at it** in the running game before calling it done. It needs a wave, so use step 4 even if only for the test.
7. Commit, including the new `.wav`, the `.meta` files, the materials and the scene.

## If it does something new
A duck that only differs in numbers, looks and sound needs no other code. Otherwise:

| New behaviour | Where |
|---|---|
| Rules: explodes, not counted in the pass mark, carries something | Core, with tests first. Add a field to `DuckDef`, check it in `ContentRules`, announce it with an event |
| Another way of flying: zigzag, dive | A field in `FlightDef` and the curve in `Game/Ducks/FlightPath.cs`. It must still pass `FlightPathTests` |
| Reacts to being hit: clang, wobble | `Game/Ducks/`, listening for `DuckHit` |

Never write `if (type == "teal")`. Give it a field in `ducks.json` that any duck could use.

## Finish
End with what the owner should try in the headset: can they tell it from the others, hear it coming, and hit it?
