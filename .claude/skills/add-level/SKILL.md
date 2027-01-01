---
name: add-level
description: Add a level to CouchDuck, or make one easier, harder, longer or different. Use for any work on levels.json, waves, pass marks or spawn patterns.
---

# Add a level

A level is one entry in `Assets/CouchDuck/Content/levels.json`. The TV shows levels in file order, and passing one opens
the next. Check the chapter in the Levels table of `docs/DESIGN.md` for the feel it should have.

## Only tuning an existing level?
Edit the numbers, run `tools/check.ps1`, done. No rebuild needed. Never change the `id`: saved games remember passed levels by it.

## Fields
| Field | Meaning |
|---|---|
| `id` | `<chapter>-<number>`, for example `dawn-4` |
| `name` | On the TV. Up to about 10 letters, or it spills out of its button |
| `look` | Time of day and weather, an id from `looks.json`. It is also the chapter: `dawn`, `sunset` or `storm`. The TV has a tab for each, named after `name` in `looks.json` |
| `restSeconds` | Pause between waves. 4 feels right |
| `bonusDuck`, `bonusChance` | A rare duck on top of the others, in one wave at most. `"golden"` and `0.33` in every normal level. Leave both out for none |
| `aimMark` | The second star: percent of all shots that have to hit. About 60 for mallards, 50 for teals and eggs, 75 for a boss that is easy to hit |
| `challenge` | The third star. `task` is what the TV says, at most 34 letters, `kind` is one from `ChallengeDef`, and `goal` how much of it. `wave` is optional. Never one that needs a gun a new player cannot have yet |
| `duck` | An id from `ducks.json`. For a new kind use the add-duck skill first |
| `guest`, `guestEvery` | Leave out for one kind of duck. `"guest": "balloon", "guestEvery": 3` makes every third duck a balloon duck |
| `boss` | Leave out for an ordinary wave. The duck that has to go down. `duck`, `count` and so on are then the ducks that come out of it, and `passMark` is left out. Twice the same boss in a level: the first time it flees |
| `count`, `passMark` | Ducks in the wave, and how many to hit |
| `groupSize`, `secondsBetweenGroups` | 1 is one by one. A bigger group needs a longer gap |
| `duckSpeed` | 1 is the duck's own speed. 0.75 is gentle, above 1.2 is untested |

## Nightmares
The harder versions are in the second list of the same file, `nightmares`, in the same order as the levels. They have the same fields, and `nightmareOf` with the id of the normal level. Same `look`, same bosses.
- Tests check that each wave has more ducks, a higher pass mark and more speed than the one it comes from, and that the whole level asks for a bigger share. So a harder normal level may need a harder nightmare.
- They are for finished guns. `tools/balance.ps1 -Level nightmare` should say 30 to 70% passed. Trust it less for bosses, it is too good at those.
- Speeds up to 1.35 are fine, and 1.6 for the blimp. Mother Goose must stay at 1.25 or below, or she does not honk often enough.
- No pistol-only player has to pass them, but the challenge still needs only the free gun.

## Making it feel right
- One idea per level (pairs, a rush, big groups), in 3 to 5 waves that each get a bit harder.
- Level 1 is the yardstick: 10 ducks, hit 6, one every 1.5 seconds, speeds 0.75 to 1. The owner passes it with one pistol.
- Pass marks around 60% of the ducks. A perfect wave should be possible but rare.
- A pistol has 24 rounds a wave and 8 in the magazine. Chapter 1 must be passable with only that, so keep the pass mark
  under about 15 there. `check` only catches waves that are impossible with everything in the shop.
- Combos need kills within 2 seconds of each other, so long gaps between groups also mean fewer points.

## Steps
1. Write the entry. Put it in the right place in the list, because the order is what unlocks. Raise the goal of `couch-potato` in `achievements.json` too.
2. `tools/check.ps1`. It catches misspelled fields and ducks, pass marks above the duck count and too little ammo.
   Then `tools/balance.ps1 -Level <id>`, and once without `-Level` to compare it with the levels around it.
3. The TV fits 6 levels per chapter (2 rows of 3). Every chapter has 5, with the boss at the end, and the sixth place is the button to the nightmares. Putting a new one in the middle locks the levels after it
   for people who have not passed it yet, unless they passed the one right before.
4. `tools/shot.ps1` and look at the levels page: the name must fit its button.
5. Commit.

## If it needs something new
A spawn pattern the fields cannot describe goes in Core: a field in `WaveDef`, used in `Wave.cs`, checked in `ContentRules`, with
tests first. Never write `if (level == "dawn-4")`.

## Finish
End with what the owner should try in the headset: is it harder than the one before, is it fair with one pistol, and is it fun?
