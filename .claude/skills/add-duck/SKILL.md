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
2. **Voice.** In `art/sounds.py` add the functions `<id>_quack_1(rng)` to `<id>_quack_4(rng)` and list them in `SOUNDS` with their loudness.
   `quack()` plays a real mallard: a higher speed sounds smaller. `art/recordings/README.md` says where to get other birds. Run `python art/sounds.py`. Existing files must not change.
   A boss also needs `boss_...` lines for the hero in `voice.json`, a test checks that. Then run `python art/voices.py --check`.
3. **Looks.** Make the model with the make-model skill, starting from `art/models/mallard.py`. It needs the parts `Body`, `Left wing`
   and `Right wing`, wings lying flat. Give it an outline you can tell from the other ducks at 20 metres.
   Its feathers are a second model, `<id>_feathers`: copy `art/models/mallard_feathers.py` and change the colours.
   Then add `BuildDuck(root, "<id>", hitRadius, hitLength, hitMiddle, head, headRadius)` to the array in `Build` in `Assets/CouchDuck/Editor/DuckBuilder.cs`.
4. **Put it in a wave.** Use the id as `duck` in `Assets/CouchDuck/Content/levels.json`. Skip this if no level needs it yet.
5. **Rebuild and check.** `tools/rebuild.ps1`, then `tools/check.ps1`. The tests cover the new duck by themselves:
   spelling, impossible waves, 300 flights staying in the front arc, and that it can be seen, heard, and hit where you see it.
6. **Look at it** in the running game before calling it done. It needs a wave, so use step 4 even if only for the test.
7. Commit, including the new `.wav`, `.fbx`, the `.meta` files and the scene.

## If it does something new
A duck that only differs in numbers, looks and sound needs no other code. Otherwise:

| New behaviour | Where |
|---|---|
| Explodes and hurts the ducks near it | `blastReach`, `blastDamage` and `blastSeconds` in `ducks.json`, no code. See the balloon duck |
| Comes rarely, on top of a wave, and does not count for the pass mark | `bonusDuck` and `bonusChance` in `levels.json`, no code. See the golden duck |
| Rules: carries something | Core, with tests first. Add a field to `DuckDef`, check it in `ContentRules`, announce it with an event |
| A boss: has to go down, ducks come out of it | `boss` in a wave of `levels.json`, no code. See `dawn-5` |
| A big machine that is only hurt on its targets | `airship` in `ducks.json`, targets and extra hit shapes in `Editor/AirshipBuilder.cs`. See the blimp |
| Hundreds of birds that fly as one | `swarm` in `ducks.json` with its pictures, looks and sounds in `Editor/CrowdBuilder.cs`. The model is one bird, `KIND = "swarm bird"`. See The Flock |
| Can only be hurt at the right moment | `honk` in `ducks.json`, looks and sounds in `Editor/GooseBuilder.cs`. See Mother Goose |
| Turns into other ducks if nobody shoots it | `hatch` in `ducks.json`, no code. See the egg |
| Drops something while it flies | `drop` in `ducks.json`, no code. See the bomber |
| Flies at a gun and jams it | `splats` in `ducks.json`, no code. Only a `drop` can bring it, never a wave. See the rotten egg |
| Steals a gun off the couch | `steals` in `ducks.json`, no code. Its feet should be where `Swoop.ClawsBelow` says. See the thief |
| Much bigger than a duck | `SetBulk` in the builder, and `growDistance` in its flight, or it pops up out of nowhere |
| A zigzag | `zigzagWidth`, `zigzagHeight` and `zigzagLength` in `ducks.json`, no code. See the teal |
| Something hard on its head, so no headshots | `hardHead` in `ducks.json`, no code. See the bucket duck |
| Another way of flying: a dive, a stop | A field in `FlightDef` and the curve in `Game/Ducks/FlightPath.cs`. It must still pass `FlightPathTests` |
| Reacts to being hit | `Game/Ducks/`, listening for `DuckHit`. Every duck that survives a hit already wobbles and quacks, `Clangs.cs` is an example |

Never write `if (type == "teal")`. Give it a field in `ducks.json` that any duck could use.

## Finish
End with what the owner should try in the headset: can they tell it from the others, hear it coming, and hit it?
