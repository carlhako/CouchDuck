# Architecture

Goal: any feature or fix should need Claude to open only a few small files.

## Layers

```
Content (JSON)  numbers: weapons, ducks, levels, upgrades
      |
Core (plain C#) rules: waves, ammo, damage, points, shop, save
      |  events out, commands in
Game (Unity)    what you see, hear and hold: ducks, guns, couch, TV, effects
      |
Rig             VR rig (headset) or Mouse rig (testing without a headset)
```

- **Core does not know Unity exists.** The compiler enforces this, so rules can be tested in seconds without a headset.
- **Game decides nothing.** It tells Core "this shot hit duck 14" and shows whatever Core answers.
- **Features do not know each other.** Sound, feathers and score all listen for `DuckKilled`. Deleting one breaks nothing.

## Folders

```
CLAUDE.md                 short rules, loaded in every chat
docs/                     design, architecture, roadmap
.claude/skills/           step-by-step recipes, loaded only when used
tools/                    check, rebuild, model, shot, play, release, balance scripts
art/                      models/ (one script per model, kit.py has the building blocks), palette.py (all colours), make_model.py (runs in Blender),
                          and sounds.py for the sounds (the guns are in gun_sounds.py). They are mixed from the real sounds in
                          recordings/. recorded.py, synth.py and gun_synth.py have the building blocks.
                          voices.py makes the voice lines
Assets/CouchDuck/
  Content/                weapons.json ducks.json levels.json scoring.json shop.json controls.json upgrades.json specials.json looks.json critters.json achievements.json voice.json
  Core/                   Hunt.cs Events.cs Waves/ Weapons/ Ducks/ Critters/ Economy/ Stats/ Stars/ Achievements/ Voice/ Save/ Content/
  Game/                   Ducks/ Critters/ Weapons/ Tv/ Couch/ World/ Effects/ Audio/ Save/ Rig/ Boot/
  Editor/                 scene builder, prefab builder, content checker
  Models/ Audio/ Shaders/
  Materials/ Scenes/      written by the builders, never by hand
  Settings/               graphics quality
  Tests/
Assets/XR/ Assets/XRI/   settings files that Unity's VR packages insist on keeping here
```

Four assemblies: `CouchDuck.Core`, `.Game`, `.Editor`, `.Tests`. No more unless compile times hurt.

## How a shot flows
1. Rig reports the trigger. Weapon view calls `Hunt.Fire(player, weapon)`. `Hunt` is the only way into Core.
2. Core checks ammo, magazine and fire rate, then answers yes or no.
3. On yes, Game casts a ray for each pellet (`ShotSpread`) and calls `Hunt.HitDuck` for each duck one reached. Anything with a `DuckTarget` can be shot.
4. Core applies damage and emits `DuckHit`, then `DuckKilled` with points, combo, and whether the duck bursts or drops.
5. Effects, audio, vibration and the TV score each react on their own.

Events now: `ShotFired ShotLanded KillStreak DryFired WeaponPumped WeaponReloaded OutOfAmmo DuckSpawned DuckHit DuckKilled DuckEscaped DucksFled WaveStarted WaveEnded LevelStarted LevelEnded PointsChanged ItemBought UpgradeBought SpecialUnlocked CouchChanged SpecialWentOff DuckIgnited DuckFrozen DuckBlownUp DuckExploded ShotBounced BossDrivenOff SwarmFormed SwarmBroke BossHonk EggHatched CritterSpawned CritterKilled AchievementEarned StarEarned WeaponSplatted WeaponStuck WeaponCleaned WeaponStolen TheftFailed WeaponReturned`. Later: `DuckLanded`

Game states: `Lobby > LevelIntro > Wave > WaveResult > LevelResult > Lobby`
`Hunt.StartLevel` plays the waves in order with a rest in between. A missed pass mark ends the level.
`LevelScore` counts the points of one attempt. Only a passed level moves them into `Progress`, which is what gets saved.

## Eggs that jam a gun
A rotten egg is a small duck with `splats` in `ducks.json`, so aiming, aim help, specials and the shot counters work on it without extra code. A duck with `drop` lets them fall.
`Bombs` (Core) picks the gun when the egg is dropped, and `DuckSpawned` carries it as `Target`. `EggDrop` is its way there, an `IRoute` like `FlightPath`, and follows the gun when it moves.
When it arrives, the flock calls `Hunt.DuckGotAway` like for any duck. Core then jams the gun and says `WeaponSplatted` in place of `DuckEscaped`.
`ShakeGesture` watches the tip of a jammed gun and ends in `Hunt.Shake`. With the mouse, press R twice. `GunEgg` shows the egg, `EggSplats` does the slime, the noise and the vibration.

## Ducks that steal a gun
A duck with `steals` in `ducks.json`. `Thieves` (Core) picks the gun when it comes up, and `DuckSpawned` carries it as `Target`. -1 means there is none to get, and then it flies like any duck.
It has two ways, both an `IRoute`: `Swoop` to the slot, and `Getaway` out again. At the end of the first one the flock calls `Hunt.DuckGotAway` like for an egg. Core answers with `WeaponStolen` or `TheftFailed`, and the duck goes on.
The second time it really got away. `WeaponReturned` comes when it is shot, or when the wave is over. Meanwhile `Weapon.Away` is true, and the gun does nothing, also not for its twins.
`StolenGuns` hangs the gun under the duck and plays the sounds. The gun never becomes a child of the duck, because ice and soot paint everything in there.

## What happened in a game
`PlayLog` writes every level, wave and boss to the log of the game, `AppData/LocalLow/CouchDuck/CouchDuck/Player.log`. Look there first when the owner saw something odd: search for `CouchDuck:`.
`CouchDuck.exe -mouse -level dawn-5 -wave 2` starts the built game right in that wave (`TestStart`). `tools/headset.ps1` does that for every boss after every build, to see that they come up outside the editor too.

The end of every wave and level also says for each gun how many shots, hits, ducks and headshots there were.

## Stats and achievements
`ShotCounter` (Core) counts for the wave, the level and ever, in one `ShotStats` each: `Hunt.Shots.Wave`, `.Level` and `Hunt.Progress.Shots`. Shots and kills it gets from events.
Hits only from `Hunt.HitDuck`, `HitFallingDuck` and `HitCritter`, because only those are bullets: a `DuckHit` can also be fire or an explosion, long after the shot. It publishes `ShotLanded` once per shot.
`Referee` (Core) listens to events and moves the achievements on. It knows the kinds in `AchievementDef`, not the single ones, so another achievement is only a line in `achievements.json`. A new kind needs a line in `Referee`.
Both subscribe when the `Hunt` is made, before anybody else, so the numbers are up to date for everyone who hears of a `WaveEnded` or `LevelEnded`.
`AchievementBook` holds how far they are, in the save. What was earned is kept apart, so a higher goal never takes one away.
`TvRecords` writes both pages, with a `TvPage.Table`. `AchievementRules` checks that the words fit.

## Stars
`aimMark` and `challenge` in `levels.json` are the second and third star of a level. The first one is passing it, so that is only in `passedLevels` of the save.
`StarJudge` (Core) counts for the challenge while a level goes on, and hands out stars when it is passed: `StarEarned`, right before the others hear of the `LevelEnded`. It knows the kinds in `ChallengeDef`, not the single ones,
so another challenge is only a line in `levels.json`. A new kind needs a line in `StarJudge` and maybe one in `StarRules`. `StarBook` holds who has what, in the save.
`TvLevels.Level` shows them before a level starts. `TvStars` writes the words and draws the stars as shapes, because the font of the TV has no letter for them.
`tools/balance.ps1` says how often the bot gets each star. It does not know the challenges, so it never tries to.

## Nightmares
`levels.json` has a second list, `nightmares`. Each one is a whole level with its own waves and stars, and `nightmareOf` says which normal level it belongs to. Its id is that one with `-nightmare` behind it.
`GameContent.Levels` are only the normal ones, `Nightmares` the others, and `AllLevels` both: use that for anything that has to be true for every level. `Hunt.IsOpen` opens all nightmares of a chapter when its last normal level is passed.
Everything else treats them like any level. Only `TvLevels` has a list of their own, and `TvPage.Nightmare` makes the TV red, see `.nightmare` in `Tv.tss`. `NightmareRules` checks that they belong together.

## The voice
`voice.json` has a list of moments, each with its lines, how often he says one, and how important it is. `Announcer` (Core) turns events into moments, `Speaker` (Core) decides what gets said and when, `VoiceSounds` (Game) only plays it.
Another line, or a boss with its own lines, is only text in `voice.json`. A new kind of moment needs a name in `MomentDef` and a line in `Announcer`. `VoiceRules` finds mistakes.
The sounds are `Audio/voice_<id>.wav`. `python art/voices.py --check` makes the ones that are new or changed, and reports where it heard other words than you wrote. Then rebuild. `art/voices_made.json` remembers what each was made from.
It costs about a fifth of a cent per line and needs a key for OpenRouter in the environment variable `OPENROUTER_API_KEY`, which must never end up in this public repo. The voice and how he acts are at the top of `voices.py`, `mood` says how one moment is acted.
Adding or changing a line, its acting or the whole voice: follow the skill `add-voice`, which also says how the voice was made and where the key goes.
What he said is in the log: search for `CouchDuck: voice`.

## The balance bot
`tools/balance.ps1` runs `Editor/Balance` in the editor, without playing the scene. `BotGame` plays one level with a real `Hunt`, the real `FlightPath` and `Crowd`, and the hit
shapes out of the scene. `BotSky` and `BotGun` do again what `DuckFlock`, `DuckSpecials`, `Explosions`, `CrowdBoss`, `Gun` and `ShotCaster` do in the scene, so change them together.
`BotPlayer` decides what to shoot at, and has to learn every boss with rules of its own. It only holds the kind of gun it shoots with, so thieves can get the others. `BotSkill` says how good it is, set by the logged games of the owner.
`BotCareer` plays from the first level to the last and buys guns on the way, for the prices.
`-Level nightmare` shows how hard the nightmares are with everything, `-Level nightmare-new` what somebody earns there who just beat the boss of that chapter.

## The TV
`Tv` picks the page and starts levels. `TvLevels` (list, level, result), `TvGuns` (guns, shop, upgrades) and `TvScoreboard` (during a level) write a `TvPage`,
which is only text and buttons, so tests can read it. `TvScreen` puts it on a texture with UI Toolkit, at most once per frame, and `TvLayout` changes only the words if the rest stays the same. The looks are in `Tv.tss`.
Guns and empty hands (`HandPointer`) press buttons through `ShotPanel`. Anything with one can be pointed at and pressed.
The levels page shows one chapter at a time. A chapter is all levels with the same look, and its tab is called like the `name` of that look.
`TvBuilder` places the glass, `art/models/tv.py` has everything around it. Both have the tilt and the size of the glass, `SceneTests` checks that they match.
`TvWatch` looks for the title in the picture once a second, because the TV was empty for a whole run twice and nobody knows why. `TvHealth` picks what to try: a new page, a new screen, a new font.
`TvFont` draws all letters of the TV in advance, and `Tv.tss` takes the standard text generator, the only one that can use them. The other one draws letters during the game and sometimes damages them.
A new kind of letter on the TV has to be in `TvFont.Letters`. To draw them again, delete both `Settings/TV font*.asset` and rebuild.
Every build compares the TV at each boss with the pictures in `tools/tv/`, see `Test-Tv` in `tools/unity.ps1`.
`TvStart` makes `UIDocument` register its style name before the scene loads, because Unity's list of those names breaks when two threads add to it. Anything else from UI Toolkit in the scene with a name of its own needs the same.
It needs every page to have a title in the top left corner, and no button there. It is all in the log.
`Shaders/TvGlass.shader` makes the picture look like an old tube: scanlines, glow and dark edges. It never bends the picture, or buttons would not be where you point.

## Guns on the couch
Every item in `shop.json` is a gun in the scene. `Loadout` (Core) knows which ones are in the slots, `Hunt.PutOnCouch` changes it,
and `Armoury` switches the guns on or off to match. Ammo in a gun that is not on the couch never counts.
`AmmoPile` (Core) holds the spare rounds that guns of one kind share. `Hunt.PickUp` and `Hunt.PutAway` tell it which guns are held: a gun may also load what is in a twin that nobody holds.
`Armoury` also decides which hand holds what, and calls `PutOnCouch` when you let go of a gun near a slot (`placeReach` in `controls.json`). A gun with a `Foregrip` can take a second hand, and `TwoHandHold` does the aiming math.
`CouchBuilder` places the slots, `art/models/couch.py` the stands and holsters you see. Move one and you must move the other, `SceneTests` checks it.
The foregrip point sits on the gun itself, not on the kicking model.
`SlideMotion` says how far the top of a gun is open after a shot, `GunFeedback` moves it. `ShellEjector` is on every gun: it throws a shell along a `ShellFlight` when the top is all the way back, or when `PumpAction` says the pump is.
`ReloadSpin` is only on the pistols: it turns the model once around the trigger finger after a reload, as far as `SpinMotion` says. `FlickWay` remembers the last moments of the gesture to tell a flick down from a flick up. The aim does not turn along.
`MuzzleFlash` is on every gun: it shows one part of `art/models/muzzle_flash.py`, named after the weapon, on the kicking model. `FlashMotion` says how big it is after a shot.
`GunSmoke` is on every gun, made by `SmokeBuilder`. `BarrelHeat` says how long the barrel smokes after the last shot. `Shaders/Smoke.shader` draws the puffs as see-through balls with soft edges.
`Tracer` draws a streak for every bullet, `TracerFlight` says where its front and back are, and `TracerBuilder` (Editor) makes the lines. How it looks is set per gun in `GunBuilder`.
Fire, smoke and tracers are on a layer that the scope does not show.
`SideShells` is only on the shotgun: it shows the loaded rounds, without the one in the chamber, as shells in the strap on its side, one part called `Side shell` and one called `Loop` in the model for each.
`AmmoCounter` is on every gun. Its digits are bars built by `CounterBuilder`, so there is no font. It has two digits per number, and `ContentRules` keeps ammo below 100.
`WildAim` turns a gun that is fired on and on with one hand, by `wildDegrees` in `weapons.json`. It turns the whole gun, so bullets follow the barrel.
`HeavyAim` makes a gun drift in one hand, by `swayDegrees`. `piercing` guns use `ShotCaster.CastThrough`, which returns every duck in line.
`Scope` is only on guns with `zoom`. The tube is in the model, `ScopeBuilder` adds the glass. Its camera sits at the muzzle, so the crosshair is always true, and `ScopeOptics` works out how wide it looks.
`PumpAction` is only on guns with a pump. It watches the distance between the hands and tells Core when the pump went back and forth. It also opens and closes the bolt, and shows the fired shell in the opening.

## Upgrades
`upgrades.json` says per weapon and track what each step costs and which numbers in `weapons.json` it changes. `Hunt.Upgrade` buys a step,
and `Upgrades` (Core) adds everything up. Always read a gun's numbers from `Weapon.Stats`, never from `Content.Weapon`, or its upgrades are missing.
`UpgradeRules` tries every mix of finished tracks, so no upgrade can make an impossible gun.

## Specials
Core knows the rules but not where ducks are. So a hit with an unlocked special publishes `SpecialWentOff`, `DuckSpecials` (Game) finds the ducks
in reach and answers with `Hunt.SpecialReached` for each, and Core decides what that does to them. `Fires` (Core) keeps time for burning ducks.
`BounceEffect`, `BlastEffect`, `FireEffect` and `FreezeEffect` only show it, each is a `SpecialEffect` for one kind, and `SpecialSounds` plays the sounds.
`SpecialsBuilder` makes their particles from the pieces in `art/models/specials.py`. `Shockwaves` draws the growing waves with `Shaders/Shell.shader`, which also draws the ice.
`DuckView` knows whether a duck is in ice, on fire or black from soot, and `DuckFlock.IceBroke` says when the ice is gone. The four kinds are in `SpecialDef`, and any gun can have any kind through `specials.json`.

## Ducks that explode
A duck with `blastReach` in `ducks.json` publishes `DuckExploded` when it dies. It works like a special: `Explosions` (Game) finds the ducks in reach and answers with `Hunt.BlastReached` for each.
`Blasts` (Core) hits them `blastSeconds` later, which makes a chain go off one by one. `Explosions` borrows the looks of `BlastEffect` and adds scraps of balloon and the sound `duck_bang`.

## Bosses
`boss` in a wave of `levels.json` names a duck that has to go down. `Wave` (Core) sends it up first, only counts that one, and stops sending others once it is gone. `DuckSpawned.From` says which boss a duck comes out of,
and `FlightPath` then starts at its `Hatch`. If the same boss comes again in a later wave (`LevelRun.BossReturns`), Core publishes `BossDrivenOff` instead of `DuckKilled`, and `DuckFlock` keeps it as `Retreating` until it is out of sight.
`DuckKilled.Counts` tells the scoreboard what helps you pass.
A duck with `airship` in `ducks.json` is only hurt on its targets. `DuckTarget.IsHeadshot` answers for a target like for a head, Core decides what it means, and `ShotBounced` is a shot that did nothing.
`AirshipBuilder` places the targets, `art/models/blimp.py` paints them, `AirshipTests` checks that they match. `Airship` has the propeller, plasters and holes of one ship, `AirshipEffects` shows and plays everything else.
`DuckView.Bulk` says how many times longer than a duck it is. Flames, feathers, splashes and the way it falls grow along with it.
A duck with `swarm` in `ducks.json` is hundreds of birds. To Core it is one duck, and its health is how many birds it can lose. `Swarm` (Core) has the rules: together, apart, who leads it, and how many birds a shot costs.
The pictures are made of letters in `ducks.json`: `#` is where birds are, `@` is where a leader is, and a letter is twice as high as wide.
`CrowdShape` turns one into places in the air, in such an order that fewer birds still show all of it. `Crowd` moves the birds, `CrowdBodies` lets the dead ones fall, `CrowdDrawer` draws all of them with instancing, so none of them is a GameObject.
`CrowdBoss` connects that to the events, `CrowdBuilder` builds it. `LeaderPlaces` knows which leader has which place, by the number of the duck because a `DuckView` is used again, `DuckView.Follow` lets it fly there, and `HitPlace` is where a hit shows. `ShotCaster` asks `Crowd.Meets` which bird a bullet gets to, after all other living ducks.
A boss that is more than a duck with a lot of health has its own `IBossRules` (Core): `Swarm` for one with `swarm`, `Honker` for one with `honk` in `ducks.json`. `Wave` asks them what a shot costs and which specials get through.
`Honker` goes round: quiet, a breath, a honk. Only a hit on the head during the honk counts. `Goose` turns the head to you and opens the beak, `GooseEffects` shows and plays everything else, `GooseBuilder` builds both.
When she goes down, `Weather.StrikeAt` lights up the world and `Bolt` draws the lightning. Both follow `FlashMotion`, so it stays soft.
A duck with `hatch` in `ducks.json` is an egg: when its time is up, `Wave` takes it away, publishes `EggHatched` and sends up what was in it, with the egg as `DuckSpawned.From`. Those ducks never count for the pass mark.

## The bonus duck
`bonusDuck` and `bonusChance` in `levels.json` add a rare duck on top of a level. `LevelRun` (Core) decides whether it comes and in which wave, `Wave` decides when, never after the last group.
Any kind can be one: that it does not count is a matter of how it came, not of the kind. `DuckKilled.Bonus` tells the scoreboard to leave it out, and `BonusSounds` to play the coins.

## Headshots and blood
A dropped duck can be shot again until it lands: `ShotCaster` looks for living ducks first, then for falling ones, and `Gun` calls `Hunt.HitFallingDuck`. `FallingDucks` (Core) knows which ones still fall, `DuckFlock` tells it with `Hunt.DuckLanded`.
`DuckTarget` knows where the head of a duck is, `DuckBuilder` sets it, and `SceneTests` checks that it matches the model. `Gun` passes on whether a hit went through it, Core decides what that means.
A duck with `hardHead` in `ducks.json` cannot get a headshot: `DuckHit.Clang` is true instead of `Head`, `Clangs` shows sparks and plays the sound, and `Gore` leaves out the blood.
`Gore` listens for `DuckHit`, `DuckKilled` and `DuckBlownUp` and shows the blood. Nothing else needs it, so switching it off gives a game without blood.
`FlyingBits` throws the pieces from `art/models/bits.py`. They are objects and not particles, because they stay: each `Bit` falls along a `Tumble`, like a dropped duck, and is cleared on `LevelStarted`.
`Feathers` throws the feathers, out of a model called `<duck>_feathers` for every kind of duck. `FeatherFall` says where each one is, `FeatherPile` keeps them, and a particle system only draws them.
`BurstParts` (Editor) makes the particle systems of the blood, the feathers, the smoke and the specials.

## The lake
`art/models/lake.py` has all of the land, also under the water, and the water itself. The couch and the TV stand on flat ground at height 0, `LakeTests` checks that.
`Lake` (Game/World) says for any place how high the land is and whether there is water, by asking the model. `Tumble.Onto` and `FeatherFall.Onto` use it, so whatever falls
ends up on what you see. The empty shells do not: they never get further than the flat part. `Lake.WaterHeight` is also in the model, move them together.
`Shaders/Water.shader` draws the water. It is flat, only its reflection has waves. The colours it mirrors come from the look, see below.
`Splashes` listens for ducks and bits that fall in. `Ripples` tells the shader where the rings are, 16 at most. `LakeBuilder` puts it all in the scene.

## The trees
Each kind is a model with two parts: `Tree` in detail and `Simple` for far away. `art/plants.py` has the building blocks: lumps of leaves, bent branches and the skirts of a pine.
`TreeBuilder` plants them, always in the same places. A few close ones are picked by hand, the rest grow in groves by chance. You never move, so a tree is detailed or simple for good, there is no switching.
Only close ones throw shadows and stop bullets. No tree stands in front of where ducks fly: `TreeTests` flies every kind of duck and checks. A duck that flies wider than now needs other numbers in `TreeBuilder`.

## Grass and other small things
`grass reeds bushes lilies rocks logs` in `art/models/` are models where every part is a plant or a stone of its own.
`UndergrowthBuilder` has a list of rules: which parts, how far from the couch, on grass, at the shore or in the water, how many, and how big the patches are. Change a rule and rebuild, the others stay where they are.
The scene only remembers what stands where. `Undergrowth` (Game/World) melts it all into a few big shapes when the game starts, so 6,000 plants cost next to nothing. That is why models must stay readable in `ModelImport`.
In front of the couch nothing is as high as your eyes, and straight ahead there are no reeds, so the ducks stay in view. `UndergrowthTests` checks it. Bullets fly through all of it.

## The little animals
`Wildlife` (Core) sends them out all the time, waves or not, by the numbers in `critters.json`. `Hunt.HitCritter` pays straight into `Progress`, so `LevelScore` never sees those points.
`CritterPack` (Game/Critters) is to them what `DuckFlock` is to the ducks. `CritterPath` works out a whole life from one seed, and `CritterGround` says where they can run.
What is in their way comes from `UndergrowthBuilder` (trees, rocks, logs, bushes) and `CritterBuilder` (couch and TV), and is kept in the scene.
`ShotCaster` lets a bullet for a duck fly past them. Only when there is no duck does `Gun` ask for a `CritterTarget`.
A new animal: an entry in `critters.json`, a model with the parts `Body`, `Front legs` and `Back legs` that stands at height 0, and a line in `CritterBuilder`.

## The wind
`Shaders/Plants.shader` draws everything that grows and bends it. Gusts run over the land as long waves. How hard it blows is `wind` in the look.
`PlantSway` (Editor) has a line for every kind of plant: how far its top and its leaves go. `ModelImport` writes that into the model, so after changing a number there, raise the version in `ModelImport` and rebuild.
A new model for `Undergrowth` needs a line too, even if it stays still. The bullets do not know about the wind, and the plants that belong to the TV do not move.

## The far view
`art/models/hills.py` is a belt of forest where the land of the lake ends, and three rows of hills behind it. It uses the shoreline numbers from `lake.py`: change the lake, then make the hills again too.
`FarViewBuilder` puts it in the scene. The haze that makes the hills pale is Unity's fog, and part of the look. It begins behind the furthest ducks. Our own shaders (water, smoke) do not know about it, and need not: they are all closer than that.
`FarViewTests` looks around in every direction for gaps.

## Looks: time of day and weather
A look is one entry in `Content/looks.json` (`LookDef`, checked by `LookRules`), and a level names one with `look`. Another look needs no code and no rebuild.
`Weather` (Game/World) listens for `LevelStarted` and changes to that look in a few seconds. It stays until another level begins. `Look` is a look ready to show, or one in between two.
The sun never moves while it shines: the old one goes out, then the new one comes on. Shadows that race over the ground could make you dizzy.
`LookPaint` sets the light, the haze, and the numbers in `Shaders/Weather.hlsl`, which the sky, the water, the plants and the rain all read. A new shader that needs the wind or the sky includes that file.
`haze` should be close to `skyLow`, or the hills stand out from the sky. Rain is one mesh, made by `Rain` and moved by `Shaders/Rain.shader`.
Lightning is chance. `FlashMotion` keeps it soft and to two flickers, because fast flashing can make people ill: do not make it faster. `StormSounds` lets the thunder come later when it is further away.

## Something is bright purple
Then Unity cannot use its shader. Often the file is fine and only Unity's own copy is broken: `ShaderCare` (Editor) imports such a shader again every time the game starts, and `ShaderTests` finds one too.

## Content
- JSON because Claude can read and edit it cheaply, changes are easy to review, and players can mod it.
- Names connect things: id `shotgun` uses `shotgun.fbx`, `shotgun.prefab` and `shotgun_fire.wav`.
- A test loads every file and fails on typos, missing models or impossible waves (pass mark above the duck count, too little ammo).
- One modifier system, `StatChange`, changes weapon stats. Upgrades use it now, power-ups use it later.

## Scenes and prefabs
Unity's scene and prefab files are huge and easy to break as text. Editor scripts generate them from code instead.
One scene for the whole game. Lobby and levels only change lighting, weather and what is active.

## VR
- Unity OpenXR and XR Interaction Toolkit. No Meta SDK, so it also works on other PC VR headsets and keeps licensing simple.
- The Mouse rig plays the full game on a flat screen. Claude uses it for screenshots and checks. Left click fires, right click pumps and held down it steadies the gun like a second hand, R reloads and pressed twice shakes a jammed gun clean, E drops or takes the gun, F holds it up to the eye or lowers it.
- Target 90 fps on an RTX 4060, about 11 ms per frame, with 60 ducks on screen.
- Wing flapping happens in a small shader, not with skeletons. It is fast, and Blender models need no rigging.
- Ducks, feathers and tracers are pooled and reused.
- The sniper scope is a second camera that only runs while the scope is near your eye.

## Models from Blender
- Each model is a Python script in `art/models/`. `tools/model.ps1 <id>` builds it, exports `Models/<id>.fbx` and renders a preview to `tools/out/`.
- Scripts use the game's measurements and axes. `to_blender` in `art/kit.py` is the only place that knows Blender's are different.
- `ModelImport` (Editor) sets the import settings, `BuildParts.Model` puts a model in the scene with the shared `Palette` material.
- Two colours in the same spot flicker in the headset. `art/flicker.py` finds them, and then `model.ps1` refuses the model.
- Parts that move, like wings, are separate objects in the model, with their origin at the hinge.
- Scripts are repeatable, diff well, and changing "longer barrel" is a one-line edit.
- The official Blender connector is optional, for looking at and nudging a model live. It needs Blender 5.1 or newer.
- All models share one small colour palette texture, `Models/palette.png`, made by `art/palette.py`. Limits per kind are in `art/make_model.py`: duck 800 triangles, bird of a swarm 160, boss 5,000, gun 4,000, couch 5,000, land 6,000, far view 12,000.

## Save file
`save.json` in `AppData/LocalLow/CouchDuck/CouchDuck`, with a version number. Written to a temporary file first, with one backup, so a crash cannot wipe progress.
A damaged file is kept as `.broken`. `PointsChanged` (every purchase), `CouchChanged`, `WaveEnded` and `AchievementEarned` trigger a save. `BackgroundSaver` writes it beside the game, so the picture never waits for the disk, and closing the game waits for the last one. Mouse test runs use `save-mouse.json`, so they never touch real progress.

## Ready for later, without building it now
- **Multiplayer:** Core owns all game state, spawns come from a seed, events carry `PlayerId`, and the couch has two seat positions. No networking package until that milestone.
- **Dog and power-ups:** ducks have an optional `carries` field, `DuckLanded` already gives a position, and power-ups reuse the modifier system.

## Keeping token use down
1. `CLAUDE.md` stays under 80 lines. Everything else loads only when needed.
2. Unity is driven by its command line tool, not an always-loaded MCP server.
3. Check scripts print PASS or a few error lines, never full logs.
4. Claude Code is blocked from reading generated and binary files (set up in M0).
5. One roadmap item per chat. Clear the chat between items.
6. Repeated jobs become skills after the second time.
7. Use a smaller model for content and tuning, a larger one for new systems and hard bugs.

## Bug fixes
Reproduce it with a failing test in Core, or a screenshot if it is visual. Fix it. Keep the test.

## Decisions
| Decision | Why |
|---|---|
| Unity 6.7 LTS | Already installed, long-term support, good command line control for Claude |
| PC VR only | Owner's choice. Core and Content would carry over to a Quest build |
| OpenXR, no Meta SDK | Works on more headsets, fewer licence questions. Costs us Meta's own AI testing tool |
| Instant-hit bullets | Simple, feels fair with controllers. No need to lead targets |
| Code-generated scenes | Owner does not use the editor, and Claude edits code far better than scene files |
