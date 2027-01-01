# Roadmap

One item per chat. Each milestone ends with something to try in the headset. Do not start the next until it passes.

## M0 Foundations
- [x] Confirm the owner is happy to delete the tutorial template (robot, stars, tutorials), then remove it. Do this before the first commit so it never enters history
- [x] Git: Unity `.gitignore`, Git LFS for models, images and audio, MIT `LICENSE`, `README.md`, `CREDITS.md`
- [x] Test git identity and GitHub sign-in on this PC, create the repo, push
- [x] Install the Unity CLI and check it can control the open editor
- [x] Add OpenXR, XR Interaction Toolkit and the Test Framework. Folders and four assemblies
- [x] `tools/check.ps1`, `tools/shot.ps1`, blocked-file settings for Claude Code
- [x] Scene builder makes a grey box couch, ground and sky. VR rig and Mouse rig

**Try it:** sit on a grey couch in VR, see your controllers move, recentre works. Code is on GitHub.

## M1 Is it fun?
- [x] Core: events, weapon ammo and reload, duck health, one wave
- [x] Pistol: grab, shoot, vibration, flick reload, returns to its slot
- [x] Mallard with simple flight paths and a feather burst
- [x] Placeholder sounds
- [x] Skill: add-duck

**Try it:** shoot 10 grey ducks. If it is not fun yet, tune here until it is. Everything after this only adds to it.

## M2 The full loop
- [x] Levels, waves, pass marks, ammo per wave, fail and retry
- [x] Points, combos, save file
- [x] TV with level select, shop and results. During a level it shows the wave (2 of 3), ducks hit against the pass mark, and points so far: by sound alone the owner could not tell a passed wave from a finished level
- [x] Three test levels. Skill: add-level

**Try it:** clear a level, buy the second pistol, quit, restart, still own it.

## M3 The arsenal
- [x] Drop or burst: the pistol drops ducks out of the sky, stronger guns blow them up. A setting per weapon, see DESIGN
- [x] Two-handed holding and four couch slots: armrests and side holsters. Two hands get their first headset try with the shotgun, the pistol needs only one
- [x] Shotgun, pumped by hand. Skill: add-weapon
- [x] Rifle: automatic, wild in one hand, steady in two
- [x] Sniper with scope
- [x] Eight couch slots, and any gun can be put in any slot by hand
- [x] Upgrade tracks: damage, magazine, ammo and handling, bought on the TV
- [x] Specials: one for each finished gun

**Try it:** every gun feels different and worth its price.

## M4 Looks and sound
- [x] Install Blender, script pipeline, palette. Skill: make-model
- [x] Couch, ducks, guns, TV. The other duck types get their models in M6. The TV has the look of an old tube, with scanlines and a glow
- [x] Headshots: a hit on the head counts as one, and a killing headshot blows the duck up with any gun, for a few extra points. See DESIGN
- [x] Blood and gore: a red puff and drops on a normal hit, a big splat with flying bits and a wet sound on a headshot. The bits stay on the ground until the next level starts
- [x] Final gun sounds: real recordings, and shots that echo over the marsh
- [x] Final sounds for the ducks, waves, TV and specials: real recordings too. A horn starts a wave, a bugle says you passed, and the ducks laugh when you fail
- [x] Muzzle flash: fire from the barrel, a different shape for each gun
- [x] Gun smoke: a puff with every shot, and a wisp out of the hot barrel after the last one
- [x] Feathers: in the colours of the duck, they rock down like leaves and stay on the ground until the next level starts
- [x] Tracers: a glowing streak from the barrel to the target, with its own look for each gun
- [x] Special effects: a bouncing streak, an explosion with a wave as wide as its reach, burning ducks that turn black, and ducks in blocks of ice

**Try it:** it looks like a real game and holds 90 fps with 60 ducks.
Measured with `tools/speed.ps1` on the RTX 4060, in the editor with the pixels of a headset: 60 ducks take about 3.5 ms of the 11 ms a frame may take. Shooting into big flocks with a finished shotgun or rifle takes 5 to 6 ms, and 8 to 9 ms in the frames with a shot. Only the very first shot is slower. Not measured in the headset yet.

## M5 Scenery
The marsh becomes a real place: a lake in front of the couch, with everything around it modeled in Blender.
- [x] The lake: water, a shoreline, and the bank the couch stands on. Ducks that fall in splash and float on their backs, and so do the bits and feathers (proposed)
- [x] Trees: oak, birch, pine, willow and a dead one, close ones in detail and simple ones far away (proposed)
- [x] Grass, flowers, reeds, bushes, lily pads, rocks and logs, spread out by the scene builder. Nothing tall in front of the couch, so ducks are never hidden for long (proposed)
- [x] The far view: hills and a tree line all the way around, so no edge of the world shows (proposed)
- [x] Plants sway a little in the wind, done in a shader like the wings (proposed)
- [x] Three lighting and weather looks: dawn, sunset, night storm
- [x] Little animals on the land: a rabbit and a squirrel that run around all the time, also between levels. 10 points for each one you shoot. See DESIGN

**Try it:** look all around from the couch. It feels like sitting by a lake, and still holds 90 fps with 60 ducks in all three looks.

## M6 Content
- [x] Teal: small, fast and zigzags. It flies in the new level `dawn-4`, "Small fry"
- [x] Bucket duck: takes 3 hits, and the bucket stops headshots. It flies in the new level `sunset-1`, "Hard hats"
- [x] Balloon duck: explodes and takes the ducks near it along, also in a chain. A wave can mix two kinds of ducks now. It flies in the new level `sunset-2`, "Big bang"
- [x] Golden duck: rare and very fast, on top of the other ducks. It shows up in about one of three tries, in every level. It has no level of its own
- [x] First boss: the Duck Blimp. Only hits on its targets count, it flees once and comes back with plasters. It is the new level `dawn-5`, "Duck Blimp"
- [x] Second boss: The Flock, 300 birds moving as one shape. Shoot a glowing leader to break it apart. It is the new level `sunset-5`, "The Flock". Measured like the 60 ducks in M4, the birds take about 0.3 ms per frame
- [ ] Find out why the TV sometimes stays empty for a whole run. Seen in two pictures made in mouse mode, once in the editor and once in the built game, with no error in the log. 16 more starts of the built game were all fine.
  Looked at again on 2026-12-31, cause still not found. In the pictures the background of the page is there and only the text is missing, both times in The Flock's level.
  52 more starts of the built game (alone, in groups, on one core, as a fresh copy, up to 30 seconds) and 2,592 rebuilds of the screen in the editor were all fine.
  Ruled out: the glass shader, the picture being blurred away, Unity clearing the font as unused, and a font file that cannot be read (that one writes errors in the log).
  Good to know: until 0.9.0 the TV had no font of its own, it read Arial from Windows at every start.
  Since then `TvWatch` looks for text on the TV once a second. If there is none it writes what it knows in the log and tries to bring it back.
  When it happens again, search `Player.log` for `CouchDuck: the TV`: the cure that helped tells where to look. Only faked faults were seen so far
  One cause was found and fixed on 2027-01-01, see the next point. It is not proven to be this one: it was only seen with errors in the log. Tick this when the TV stayed fine for a good while
- [x] The TV could break while the game starts. Unity has one list of style names without a lock. The main thread filled it from `Tv.tss` while the loading thread added the name of `UIDocument`.
  A build with a probe in that list showed them collide in 7 of 7 starts. It rarely did damage, once in 17 starts, but then UI Toolkit was broken until the next start. `TvStart` now adds that name before the scene loads: no collision in 6 of 6 starts
- [x] Broken letters on the TV. The owner saw it in two versions, 0.9.0 was one: every second letter was missing (those with an even number) and the others all had the same width.
  It was never caught in a test, not in 20 starts of 0.9.0. Likely cause: Unity draws letters when they are first needed, with lists that have no lock. Since 0.9.1 `TvFont` draws them all in advance, so that no longer happens in the game.
  Not proven, so if it comes back, it is something else
- [x] Third boss: Mother Goose. Only shots into her open beak while she honks count, or an egg that explodes next to her. She flees once and comes back with a black eye. It is the new level `storm-5`, "The Goose". Her fight takes about 4 ms per frame, measured like the 60 ducks in M4
- [x] 15 levels, on the TV one chapter at a time. New are `sunset-3`, `sunset-4` and `storm-1` to `storm-4`, see the list in DESIGN. `dawn-2` and `dawn-3` have the look `dawn` again
- [x] Balance bot: `tools/balance.ps1` plays every level by the real rules in under a minute. It aims about like the owner
- [ ] Tune the levels and prices with it. What it found first, not changed yet: "Rush hour" and "Migration" take a new player about 10 tries, "Egg hunt" fails half the time
  even with everything, "The Goose" can be beaten with one pistol, and the rifle and the sniper rifle only come near or after the end of the game.
  The bot earns only about half of what the owner got in The Flock, so guns come sooner for a real player

**Try it:** play all 15 levels start to finish.

## M7 Stats and achievements
The owner asked for this, before M6 was finished.
- [x] Count shots, hits and ducks for each gun, and show them on the TV and in the log at the end of each wave and level
- [x] Player stats: a page on the TV with how well you shoot with each gun, kept in the save file
- [x] Achievements: a list on the TV with how far you are, and a sound when you get one. See DESIGN

**Try it:** play a level with two different guns, then look at Stats and at Achievements on the TV.

## M8 Voices
One gruff, cocky action hero voice, made with AI, comments on how you shoot. See DESIGN.
- [x] Find an AI voice generator whose licence lets us put the sound files in a public repo. It is Gemini through OpenRouter, and the owner picked the voice Alnilam out of six
- [x] Write the lines, and a script that generates them all again when one changes. Log the voice in CREDITS
- [x] Kill streaks: kills in a row without a miss are called out, "Double kill!", "Triple kill!" and up
- [x] Lines for the bosses, headshots and other things that happen, and some about how much he hates ducks when the game starts. The owner asked for these
- [x] Trash talk: sweary one-liners like "Fuck these ducks!", above all when you fail. Never two lines at once, and not the same one again soon
- [x] 59 more lines, and some for when you take another kind of gun. The owner liked the first ones and asked for these

**Try it:** play a few levels. The voice makes you laugh, and does not get on your nerves.

## M9 Harder and longer
Planned on 2027-01-01, and begun the same day because the owner said so. Something to do with finished guns, and reasons to play a level again. Rules in DESIGN under "Replay".
The normal levels and bosses stay as they are for the testers, so everything harder goes in here.
- [x] Stars: up to three per level, for passing, for accuracy and for a challenge of that level, like "pistols only". Shown on the TV and kept in the save file.
  The marks for accuracy are a bit above what the owner hit in the logged games of 2027-01-01, or what the bot does where there was no game
- [x] Nightmare mode: beat a chapter to unlock a harder version of its levels, with faster ducks, nastier mixes and higher pass marks. The balance bot plays them too
  Built on 2027-01-01, not tried in the headset yet. With everything the bot passes 25 to 70% of them
- [x] Bomber: a duck that drops eggs at the couch. Shoot them in the air, or they splat on a gun and jam it until you shake it clean
  Built on 2027-01-01, not tried in the headset yet. It comes in the nightmares of levels 3, 8 and 11
- [x] Thief: a duck that grabs a gun off the couch. Shoot it before it gets away, or that gun is gone for the wave
  Built on 2027-01-02, not tried in the headset yet. It comes in the nightmares of levels 2, 9 and 13
- [ ] Nightmare bosses: each of the three gets a new trick. Made to be hard with fully upgraded guns
- [ ] Endless mode: waves get harder until you fail, with your best score on the TV
- [ ] Long-range mode: tiny ducks far away and wind, made for the sniper rifle

**Try it:** with every gun finished, lose a nightmare level, and want to try again at once.

## M10 Release 1.0
- [ ] Settings: handedness, seat height, aim help, volume, blood on or off, voice on, clean or off
- [ ] Short tutorial in level 1
- [x] Windows build script: `tools/release.ps1`. Made early, for a beta test by a friend
- [ ] GitHub Release for 1.0, README with video. 0.1.0, 0.9.0, 0.9.1 and 0.10.0 are out as test versions

**Try it:** a friend downloads and plays it without help.

## After 1.0, in this order
- [ ] **Power-ups:** ducks carry them, shoot to collect
- [ ] **The dog:** fetches landed ducks that carry a power-up
- [ ] **Two players on one couch:** pick the networking package at this point

## Ideas, not promised
New places, passthrough, more weapons, leaderboards.
