---
name: add-weapon
description: Add a new gun to CouchDuck, or change how one shoots, kicks, sounds, looks or what it costs. Use for any work on weapons.json, or a weapon in docs/DESIGN.md that is not in the game yet.
---

# Add a weapon

The id ties everything together: lower case, one word, for example `rifle`. Look up damage, magazine, ammo, price and
handling in the Weapons table of `docs/DESIGN.md`. If it is not there, agree it with the owner and add a row first.

## Only tuning an existing gun?
Edit `weapons.json`, `shop.json` or `upgrades.json` in `Assets/CouchDuck/Content/`, run `tools/check.ps1`, done. Changing `pellets` needs a
rebuild too, because every pellet has its own tracer. Dips, flicks, pumping and aim help are the same for all guns and
live in `controls.json`.

## Steps
1. **Numbers.** Add an entry to `Assets/CouchDuck/Content/weapons.json`. Every field is explained in
   `Core/Weapons/WeaponDef.cs`. Write all of them down, a missing one silently becomes 0.
2. **Shop.** Add an entry to `Assets/CouchDuck/Content/shop.json` with the price and the slot it goes to when bought.
   Then its four tracks in `upgrades.json`, one line each. A finished track costs about half the gun. And its
   special in `specials.json`, one of the kinds in `SpecialDef`. A test fails if one is missing.
3. **Sounds.** In `art/gun_sounds.py` add `<id>_fire`, `<id>_dry`, `<id>_reload` and `<id>_empty`, plus `<id>_pump_back` and
   `<id>_pump_forward` for a pump gun. List them in `GUN_SOUNDS` with their loudness. The building blocks are in
   `art/gun_synth.py`, the real shots in `art/recordings/`, whose README says where to get more. Run `python art/sounds.py`. Existing files must not change.
   Give the hero something to say about it: a `bought` and some `taken` lines in `voice.json`, then `python art/voices.py --check`.
4. **Looks.** In `Assets/CouchDuck/Editor/GunBuilder.cs` add `Build<Name>` next to `BuildShotgun` and a `case` in `Build`.
   `Begin` gives you the handle, `Finish` adds everything a gun does. The origin is the grip, barrel along +Z.
   - Two hands: pass `Finish` a `Foregrip`, a child of the root and not of the model, because the model kicks.
   - Show that it is empty: pass `Finish` a sliding top, or add a `ReloadLight` like the shotgun and rifle have.
   - Ammo counter: call `CounterBuilder.Add` with the back of the gun, on a sliding top if that would cover it.
   - Muzzle flash: add a part called `<id>` to `art/models/muzzle_flash.py`, and leave out the flames that would cover the sights.
   - Tracer: pass `Finish` its colour, how long you see it, its width at the barrel and how much wider it gets with every metre.
   - Smoke: call `SmokeBuilder.Add`. More than about ten puffs straight ahead hide what you aim at.
   - Keep it short and without a long stock: it must fit a holster and not poke the player.
   - Before the file passes 250 lines, split it.
   - Achievements: add a "pro" one for it to `achievements.json`, and raise the goals of `full-couch` and `show-off`. A test reminds you.
5. **Rebuild and check.** `tools/rebuild.ps1`, then `tools/check.ps1`. The tests cover the new gun by themselves:
   spelling, impossible numbers, that it waits in a slot, and that it has all its sounds.
6. **Look at it** in the running game with `tools/shot.ps1`. The mouse run has its own save, `save-mouse.json` in
   `AppData/LocalLow/CouchDuck/CouchDuck`: put the gun in `ownedItems` and `couch` for the test, and put the file back after.
   Never touch `save.json`, that is the owner's progress. Mouse: left click fires, right click pumps and held down it steadies the gun, R reloads, E lets go, F holds it up to the eye.
7. Commit, including the new `.wav`, the `.meta` files, the materials and the scene.

## If it does something new
A gun that only differs in numbers, looks and sound needs no other code. Pumping, firing while the trigger is held (`automatic`)
being hard to hold with one hand (`wildDegrees` when firing, `swayDegrees` always) and flying on through ducks (`piercing`) are numbers too.
A scope needs `zoom`, and `ScopeBuilder.Add` in its `Build<Name>`. Otherwise:

| New behaviour | Where |
|---|---|
| Rules: when it may fire, what a shot uses up, what a hit does | `Core/Weapons/`, with tests first. Add a field to `WeaponDef`, check it in `ContentRules`, announce it with an event |
| Where bullets go: spread, passing through ducks | `ShotSpread` and `ShotCaster` in `Game/Weapons/`, called from `Gun.Fire` |
| A new kind of special | `SpecialDef.Kinds` and `Wave.Reach` in Core, a sound called `special_<kind>`, the looks in a new `SpecialEffect` and `SpecialsBuilder` |
| Something you do with your hands | A plain class like `PumpGesture` with tests, a component like `PumpAction` that only that gun gets, and a way to act it out in `MouseRig` |

Never write `if (type == "rifle")`. Give it a field in `weapons.json` that any gun could use.

## Finish
End with what the owner should try in the headset: does it feel different from the other guns, and is it worth its price?
