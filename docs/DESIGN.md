# Game design

**Pitch:** You are on a comfy couch in the middle of a marsh. The sky fills with ridiculous ducks. Shoot enough
of them with the ammo you have, bank the points, buy something louder.

**Tone:** chaotic and silly. Ducks tumble down or burst into feathers, with cartoony, over the top blood. It can be switched off in the settings.

Items marked (proposed) were filled in by Claude and can be changed freely. All numbers are starting points for playtesting.

## Core loop
1. **Lobby.** Sit on the couch. An old TV in front shows levels and the shop. Shoot a button to press it, or point an empty hand
   at it and pull the trigger. A dot shows where you point, only on the TV and never in the sky.
   During a level it shows the wave, your hits against the pass mark, and your points.
2. **Load up.** Pick what goes where on the couch, by hand or on the TV under Guns.
3. **Play a level.** 3 to 5 waves. Ammo refills at the start of each wave.
4. **Result.** Hit every pass mark to unlock the next level.
5. **Spend points.** Everything you buy is permanent.

## Waves
- Each wave has a duck count, a pass mark and a spawn pattern: how many go up together, and how often. Every so many ducks can be another kind, like a balloon duck in each group of mallards (proposed). Example, level 1 wave 1: 10 ducks, hit 6 to pass.
- A wave ends when every duck is dead or gone. After a short rest the next one starts by itself.
- Every gun empty: remaining ducks speed off and no more come, so nobody sits waiting. It also tells you that you blew it.
- Missed pass mark: the level fails and restarts from wave 1. A failed level pays nothing: points are only banked when every wave is passed.
- Hitting every duck in a wave gives a "Perfect" bonus of 100 points (proposed).

## Levels in v1: 15 (proposed)
The TV shows one chapter at a time, with a tab for each and how many of its levels you passed. It opens where you go on.

One marsh, on the shore of a lake with trees around it, three looks. Changing light and weather is cheap; new places can come later.

| Chapter | Levels | Feel | Ends with |
|---|---|---|---|
| Dawn | 1 to 5 | Learn the guns, clear sky | Boss: Duck Blimp |
| Sunset | 6 to 10 | Big flocks, long shadows | Boss: The Flock, hundreds moving as one shape |
| Night storm | 11 to 15 | Lightning, glowing eggs | Boss: Mother Goose |

One idea per level. The six that came last, all of it proposed:

| Level | Idea |
|---|---|
| 8. Migration | Big flocks: 6, 8 and then 10 ducks at once, the last time with a balloon duck among every five |
| 9. Odd couple | A slow duck and a fast one always come together: a bucket duck and a teal, or a balloon duck and a teal |
| 11. Downpour | One duck after the other, without a pause |
| 12. Fast food | Nearly all teals, faster every wave |
| 13. Iron rain | Mostly bucket ducks. In the third wave balloon ducks can blow them up for you |
| 14. Egg hunt | The eggs of Mother Goose, before you meet her. Shoot them in 4 seconds, or three teals hatch that do not count for the pass mark |

`tools/balance.ps1` shows how hard each level is for one pistol, for a new player who gets there, and with everything.

## Ducks (proposed)

| Duck | Health | Points | Behaviour |
|---|---|---|---|
| Mallard | 1 | 10 | Steady flight |
| Teal | 1 | 20 | Small, fast, zigzags: it swerves up to one side and down to the other, and leans into the turns |
| Bucket duck | 3 | 30 | Slow, with a metal bucket on its head. A shot on the bucket clangs and is an ordinary hit, never a headshot |
| Balloon duck | 1 | 25 | Slow and round, it swallowed a balloon. Explodes when it dies and takes the ducks near it along |
| Duck Blimp | 10 | 250 each time | The first boss, an airship nine metres long. See Bosses |
| The Flock | 240 | 400 each time | The second boss, 300 small dark birds that fly as one. See Bosses |
| Leader | 1 | 40 | Holds The Flock together. Dressed as the head of a marching band, with a light around it. Only comes with that boss |
| Mother Goose | 12 | 600 each time | The third boss, a goose of six metres in a bonnet. See Bosses |
| Egg | 1 | 20 | Has wings and glows. Explodes when it dies, or three teals hatch from it after 4 seconds. Comes in level 14, and with Mother Goose |
| Bomber | 2 | 40 | A pilot with goggles and a red scarf. Drops two rotten eggs at the couch, the first after 2.5 seconds. Only in nightmares |
| Rotten egg | 1 | 5 | Green, glows and whistles. Flies to one of your guns and jams it. Does not count for the pass mark |
| Thief | 2 | 50 | Grey, in a striped jersey, a black mask and a flat cap, with long legs and open claws. Steals a gun off the couch. Only in nightmares |
| Golden duck | 1 | 150 | Rare, very fast, not counted in the pass mark. Slim, with a crown and long tail feathers. Little bells ring in its quack |

Leaving: a duck that got past you flies on to 60 to 70 metres and shrinks away over the last 15. That keeps it in view for about 7 seconds after it passed,
so there is time to find it in the scope of the sniper rifle. The owner asked for this. It was 45 metres and 5 seconds, and they shrank away in half a second.

Explosion of a balloon duck: every duck within 8 m gets 3 damage, enough for a bucket duck. The blast needs 0.15 seconds to get there, so balloon ducks near each other
go off one after the other. Everything it kills bursts, and counts for the pass mark, the points and the combo of whoever shot the first one (proposed).

Golden duck: a surprise on top of the ducks of a wave, never in place of one. About once in every three times you play a level, one comes along at a random
moment in a random wave, one per level at most. It pays and it counts for the combo, but not for the pass mark or the "Perfect" bonus, so missing it costs nothing
but the bullets. Hitting it rings bells and drops coins. It is gone in 5 to 6 seconds at full speed (proposed).

A duck that survives a hit wobbles and quacks at once, so you know that you got it (proposed).

## Bosses
A boss wave has no pass mark: the boss goes down, or the level fails. Other ducks come out of it while it is up. They pay and count for the combo, but not for passing,
so they are a temptation that costs bullets. When the boss is beaten no more ducks come, but you can still shoot the ones in the air. No "Perfect" bonus and no golden duck in a boss level (proposed).
The TV marks boss levels with "Boss" in the list, and says in which wave the boss comes, and "Boss!" in the rest before it. Without that the owner could not find it.

**Duck Blimp** (`dawn-5`), all of it proposed: an airship in the shape of a rubber duck, with a captain in a very bad mood. It crosses the marsh once per wave, in about 25 seconds.
- Somebody painted three targets on each side. Only a shot on a target hurts, everything else bounces off with a boing. So a shotgun does not finish it in one go, and a careful pistol can win.
- 10 hits on the targets beat it, with more damage per bullet it takes fewer. That fits in the 24 rounds of one pistol. Explosions and fire need no target.
- Every hit leaves a hole that air comes out of, so you can see how far you are. The TV counts along.
- The first time it only flees, trailing smoke. In the next wave it is back, faster, with plasters on the hull and a bandage around its head.
- The second time it burns, blows up bit by bit, sinks nose first into the lake and floats there upside down until the next level starts. The explosion takes ducks within 12 m along.
- It never bleeds.
- Ducks come out in threes every 4 seconds, and in fours every 3.5 seconds the second time. The owner beat it easily with fully upgraded guns and asked for more ducks than the first version had (8 and then 15 in all).

**The Flock** (`sunset-5`), all of it proposed: 300 small dark birds that make one big picture in the sky, a duck, a fist or a skull, and change to another one every 9 seconds. It takes about 45 seconds to cross the marsh.
- While they are together every shot takes one bird, whatever gun it is. It leaves a hole, and then they close up, so the picture gets smaller and smaller.
- Three leaders with a bright light around them hold it together. They fly in small circles in front of it. Shoot one and the flock flies apart for 5 seconds. Then a bullet takes 15 birds, and a shotgun 4 for every pellet.
- One break costs them 60 birds at most, and then they pull together again, however good your gun is. New leaders come up for the ones you shot.
- With 240 birds gone it is beaten. That is 4 leaders and 16 good shots, which fits in the 24 rounds of one pistol. The TV counts down how many are left.
- Specials and explosions reach neither the flock nor its leaders, or finished guns would win by themselves. The Duck Blimp was too easy that way.
- An ordinary duck in front of or behind the crowd gets the bullet first, and so do the leaders, so you never lose a good shot to the crowd.
- Dead birds rain down and lie in the marsh until the next level starts.
- The first time what is left of it flees. In the next wave all 300 are back, a bit faster and with more ducks around them. The second time the rest fly home.

**Mother Goose** (`storm-5`, "The Goose" on the TV, because her full name does not fit on the button), all of it proposed: a granny the size of a truck, with a bonnet, tiny glasses, a shawl and a basket full of eggs. She flies slowly against the storm, about 50 seconds across the marsh.
- Her feathers are so thick that bullets get stuck in them. They only knock feathers out.
- About every 7 seconds she takes a deep breath, turns her head to you and honks for 2.4 seconds. Her throat glows then, and only a shot into the open beak hurts. So this one is about timing: reload while she is quiet.
- Every shot counts as one hit, whatever gun it is. After 4 hits in one honk she snaps her beak shut. 12 hits beat her, so that takes three honks at least, and she has four to six. It fits in the 24 rounds of one pistol.
- Everything that comes out of her basket is an egg. Shoot it at once, within 8 m of her, and the explosion does 2 hits to her, also while she is quiet. Leave it alone and three teals hatch.
- Specials do nothing to her, like with The Flock. They do work on the eggs.
- The first time she flees, squawking. In the next wave she is back with a black eye and plasters, a bit faster, and the eggs come in pairs.
- The second time lightning strikes her. She falls in the lake, black and smoking, and floats there until the next level starts.

Combo: kills within 2 seconds of each other raise a multiplier, up to 5x. Combos multiply points, never the pass mark. A bell climbs one note with every step.

## Little animals
Rabbits and squirrels run around on the land, all the time: during a wave, in the rest after it, and when no level is going on. The owner asked for that.
- One shot kills, with any gun, and pays 10 points. They go straight to the bank, also when you fail the level or are not playing one. No combo and no headshots (proposed).
- They have nothing to do with the pass mark, and a bullet that can hit a duck always takes the duck. The bullets they cost you are gone, though.
- They pop out of the ground, hop from place to place, sit up and look around in between, and dig themselves in again after a while. At most 4 at a time, a new one every 3 to 8 seconds (proposed).
- They stay between 7 and 20 metres away, spread evenly over the land, never behind you, and out of the water. The owner found 4 to 15 metres too close, and wanted them 30% smaller: `size` in `critters.json`.
- A shot one squeaks like a dog toy, flies up and lies on its back until the next level starts. Guns that burst ducks burst them too (proposed). Specials do nothing to them (proposed).

## Weapons
Each kind of weapon has its own ammo, so bringing more weapons means more ammo. Guns of the same kind share theirs: two pistols
have one pile of spare rounds, and what is loaded in the one on the couch counts too. You never have to swap guns to go on shooting.
The couch has eight slots: one on each armrest,
and three holsters on the outside of each, at the front, middle and back. Each pistol takes one slot.
A new gun goes in an empty slot. On a full couch it takes the place of another gun, which you can bring back on the TV (proposed).

| Weapon | Price | Damage | Magazine | Ammo per wave | Handling |
|---|---|---|---|---|---|
| Pistol | Free | 1 | 8 | 24 | One hand |
| Second pistol | 500 | 1 | 8 | 24 | One in each hand |
| Shotgun | 6,000 | 1 x 8 pellets | 4 | 16 | Pump by hand after each shot |
| Rifle | 12,000 | 1 | 30 | 90 | Automatic. Second hand steadies it, wild with one hand |
| Sniper rifle | 20,000 | 5 | 5 | 15 | Two hands, working scope, passes through ducks in a line |

The owner finds the sniper rifle hard to use on normal levels. So ducks now stay in view longer (see Leaving, under Ducks). Leave the gun itself as it is: a long-range mode comes in M9, see Replay.

- **Prices:** new guns are expensive on purpose, the owner wants a bit of a grind. With two pistols they earned about 1,300 points per
  passed level, so these take roughly 5, 9 and 15 passed levels (proposed). Price upgrades by the same yardstick.
- **Drop or burst:** `kill` in `weapons.json`, a setting per weapon, because damage alone cannot tell the pistol from a shotgun pellet.
  - Drop: the duck goes limp, tumbles down with a few loose feathers, lands with a thud, or a splash, and lies or floats on its back until the next level starts, so you can admire the mess you made. The owner asked for that. Pistol and rifle.
    Shoot it again before it lands and it blows up like a headshot, with every gun. That pays nothing extra, it already counted (proposed). It never catches a bullet
    meant for a living duck, also not one behind it. On the ground it is left in peace.
  - Burst: explodes into feathers in the air. Shotgun and sniper rifle (proposed).
  - A fully upgraded pistol could earn the burst (proposed).
- **Headshots:** a killing hit on the head always bursts the duck, whatever the gun, with the most blood, and pays 5 points extra, times the combo (proposed).
  It counts as one hit towards the pass mark, like any other. Aim help for the head is only 4 cm, `headHelpRadius` in `controls.json`, or every hit would be one (proposed).
  One shotgun pellet in the head is enough. A special that spreads to a duck is never a headshot.
- **Blood:** every hit gives a red puff and some drops, a burst gives more. A headshot is a big splat with a wet sound, and the beak, two eyes, a bone,
  lumps of meat, both wings and both feet fly off. They fall and stay on the ground or float until the next level starts, like the dropped ducks. The owner asked for that.
- **The lake:** it begins about 5 metres in front of the couch, just behind the TV, so nearly every duck you shoot falls in. It makes a crown of drops, spray, white foam and rings
  that run over the water, goes under, pops up again and floats there, slowly turning. Bits only make a small splash. The water is calm, reflects the sky, and creeps up and down the beach (proposed).
- **Tracers:** a glowing streak with a white hot middle, from the barrel to where the bullet stopped. The hit is still instant. Yellow for the pistol, orange-red for the rifle,
  a thin pale one for every shotgun pellet, and a white one that hangs in the air longest for the sniper rifle (proposed).
- **Feathers:** in the colours of the duck. A burst throws out a cloud of them, a dropped duck loses a trail on its way down and a few when it lands.
  They rock down slowly like leaves and stay on the ground or the water until the next level starts, like the blood bits. The empty shells are cleared then too.
- **Reload:** dip the gun down and flick it up. The same gesture works for every weapon.
  The pistol then spins once around your trigger finger, the way you flicked: down and away if the dip was the faster half, otherwise up and towards you. It is only for show: you can shoot right away, which ends the spin.
- **Empty:** you can see it on every gun. The top of the pistol and the bolt of both rifles stay open, and all but the pistol blink orange on top. A click alone was
  not enough: the owner thought the shotgun had run out.
- **Ammo counter:** a small screen on the back of every gun shows the shots left in the magazine, big, and the rounds it can still load, small: `6/16`.
  The big number turns orange for the last quarter of the magazine and red at zero.
- **Side shells:** the strap on the left of the shotgun shows the shells that wait to be pumped in. The one in the chamber is not there: a full 7 is 1 in the
  chamber and 6 on the side. Each pump takes one, from the front, and a reload puts them back. The strap grows with the magazine upgrade.
- **Pump:** after a shot the second hand pulls the front of the shotgun back and pushes it forward. Until then the bolt
  stands open with the fired red shell in it, and the trigger only clicks. Pulling back throws that shell out to the right, pushing forward closes the bolt. Reloading does not pump it, or nobody would need the second hand (proposed).
- **Automatic:** the rifle fires for as long as you hold the trigger, and clicks once when it runs dry.
- **Wild:** keep firing the rifle with one hand and the barrel climbs and wanders, up to 6 degrees, and the bullets go where it points.
  The first shot is always true, so short taps work. A second hand stops it completely (proposed).
- **Heavy:** in one hand the sniper rifle drifts around, up to 3 degrees, firing or not. A second hand holds it still (proposed).
- **Scope:** bring it to your eye and the glass shows the sky 3 times bigger. The bullet goes where the crosshair is. The closer your eye,
  the more you see. Away from your eye the glass is dark (proposed).
- **Piercing:** a sniper bullet flies on through every duck in its way, and each one counts for the combo.
- **Pellets:** one flies exactly where you aim, the rest spread evenly around it. A duck in the edge of the pattern still counts.
- **Two hands:** one hand on the grip, the other squeezes near the front of the gun and steers the barrel. Opening the grip hand sends the gun home.
- **Moving guns:** let go of a gun close to a slot (15 cm) and that is its place from now on, also after a restart. If another gun lives
  there, the two trade places (proposed). It works during a level too. The hand feels a small tick when a gun is close enough to a new slot.
- **Letting go** anywhere else returns the gun to its last slot, so nothing is ever lost on the floor. Between waves this also refills it (proposed).
- **Aim help:** shots are instant and slightly wider than a real bullet. Strength is a setting.
- **Shooting feedback:** controller vibration, gun kick, muzzle flash, tracer. The top of the pistol, or the bolt of the rifle and the sniper rifle, slams back and an empty shell flies out to the right. The view itself never shakes.
- **Muzzle flash:** cartoon fire, white hot at the barrel and orange at the tips, a bit different with every shot. Small for the pistol, a cross for the rifle, a ball of fire for the shotgun, and out to both sides for the sniper rifle. It leaves the way over the sights mostly clear.
- **Gun smoke:** every shot leaves a puff that is gone within a second. When you stop firing, a thin wisp curls out of the barrel, longer after more shots. A light breeze takes it to the right.

### Upgrades
Four tracks per weapon, three steps each: damage, magazine, ammo, handling. Bought on the TV under Upgrades, for guns you own.
An upgrade counts for every gun of that kind, so both pistols get better (proposed). All amounts are proposed too:

| Weapon | Prices of the steps | Damage | Magazine | Ammo per wave | Handling, per step |
|---|---|---|---|---|---|
| Pistol | 300, 600, 1,100 | 1 to 4 | 8 to 14 | 24 to 42 | Hits 5 cm wider |
| Shotgun | 500, 1,000, 1,500 | 1 to 4 per pellet | 4 to 7 | 16 to 28 | Hits 5 cm wider |
| Rifle | 1,000, 2,000, 3,000 | 1 to 4 | 30 to 60 | 90 to 126 | Hits 3 cm wider, and a quarter less wild |
| Sniper rifle | 2,000, 3,000, 5,000 | 5 to 11 | 5 to 8 | 15 to 24 | Hits 3 cm wider, and about a quarter less drift |

- **Prices:** one finished track costs half of what the gun did. The pistol was free, so its tracks cost 2,000.
- **Damage** is only for sale while a duck in some level survives one bullet. Until then the TV says "No tough ducks yet",
  because nobody should pay for nothing. It opens by itself when such a duck is added to a level.

### Specials
A finished weapon unlocks one special for free, and it always works from then on. Finished means that everything for sale is bought, so
damage does not count while it is closed. A special is never taken away, also not when damage opens later. The owner tried them in the headset and they feel right, so keep these numbers.
The explosion did as much damage as one pellet at first. Then a bucket duck could fly out of the fireball, and the owner asked for 3.
If pellets are upgraded beyond that, the explosion does as much as a pellet.
The freeze shot was not unlocked yet. The owner checked it off for now and will raise it if its numbers feel wrong:

| Weapon | Special | What happens |
|---|---|---|
| Pistol | Ricochet | The bullet bounces on to the nearest duck within 8 m |
| Shotgun | Explosive pellets | Every duck within 6 m gets 3 damage, and so does the one you hit |
| Rifle | Fire rounds | Every duck within 8 m catches fire and is hit after 0.7 seconds. If that kills it, the fire jumps on from there |
| Sniper rifle | Freeze shot | Every duck within 15 m flies at 15% of its speed for 4 seconds |

- **Looks (proposed):** Ricochet has a star and sparks at both ducks and a streak between them. Explosive pellets make a ball of fire, smoke, and a
  see-through wave that grows exactly as far as the blast reaches. Fire leaps from duck to duck, and a burning duck trails flames and smoke, turns black, and
  steams when it lands. A freeze shot puts every duck it gets in a block of ice with icicles, which splinters when it melts, lands or is blown up.
- A special needs a hit, a miss does nothing. Its kills count for the pass mark and the combo.
- **Reach:** ducks fly far apart. In the test levels a hit has another duck within 4 m less than half the time, and within 8 m 30 to 80% of the time.

## Stats
The owner asked for this. The game counts, for each kind of gun: shots, how many of them hit, ducks, and headshots.
- **After a wave** the TV says how many shots you needed and how many percent hit. After a level it says shots, ducks and percent for the whole level, also when you failed.
- **Stats page**, from the levels page: a line for each gun you own, and one for all of them together. It counts for ever, failed levels included.
- **A hit** is a shot that reaches anything: a duck, a falling duck, a little animal, or a boss it bounces off (proposed). One pellet is enough, and a shot that gets three ducks is still one hit.
  What a special or an explosion does afterwards adds ducks, never hits. So a good shotgun can have more ducks than shots.
- Only shots during a wave count, so buttons on the TV and shooting around in the rest cost you nothing (proposed). Percent is rounded down: 100% means not one miss.
- Counting started on 2026-12-31. What was shot before that is not in it.

## Achievements
23 of them, all proposed, in four groups with a tab each: Aim, Ducks, Guns and Levels. They are in `achievements.json`, the TV shows how far you are with each one.
- A new one plays the sound of a special being unlocked, at once. Its name comes on the TV in the next rest and at the end of the level, never during a wave.
- They pay nothing (proposed), so they do not change how long the guns take to earn.
- What you already have counts at once: levels passed, guns, specials. Everything else starts at zero.
- Everyone on the couch works on the same list, but accuracy and shots in a row are looked at for each player.

## Replay
This is M9. The owner picked all of these, the details are proposed. The stars and nightmare mode are built so far.

**Stars:** up to three per level, and nightmare levels have their own.
- One for passing, one for accuracy, one for a challenge of that level, like "pistols only" or "no reload in wave 1". Each can be earned in a different try, but only in one that passes.
- The TV shows the stars in the list of levels. Choosing a level opens a page that says what each star asks for, with the button that starts it. The result says which stars are new, or what is still missing. The accuracy is the one from Stats, with a mark per level.
- Levels you already passed have their first star at once. The other two start at zero, because the save file does not know how well you shot in each level.
- A challenge never needs a gun that a new player cannot have yet.
- They pay nothing (proposed), so they do not change how long the guns take to earn. A new one plays the sound of an achievement.

| Level | Shots that hit | Challenge |
|---|---|---|
| 1. First light | 65% | Hit every duck in one wave |
| 2. Double up | 65% | No reload in wave 1 |
| 3. Rush hour | 55% | 10 shots in a row without a miss |
| 4. Small fry | 45% | Kill 5 ducks with a headshot |
| 5. Duck Blimp | 80% | Hit every duck in wave 1 |
| 6. Hard hats | 60% | No reload in wave 1 |
| 7. Big bang | 60% | Kill 4 ducks with one shot |
| 8. Migration | 60% | Pistols only |
| 9. Odd couple | 50% | Shoot 18 teals |
| 10. The Flock | 60% | Hit every duck in wave 1 |
| 11. Downpour | 55% | 15 shots in a row without a miss |
| 12. Fast food | 45% | Kill 6 ducks with a headshot |
| 13. Iron rain | 60% | Kill 3 ducks with one shot |
| 14. Egg hunt | 50% | Let no more than 5 eggs hatch |
| 15. The Goose | 70% | Pistols only |

**Nightmare mode:** beat the boss of a chapter and its five levels can be played in a harder version.
- Faster ducks, more of them, nastier mixes and higher pass marks. The normal levels do not change.
- The sixth button in the list of levels goes there. The TV is red then, also while you play, and "Wake up" brings you back. All five open at once, and each has its own three stars.
- It is made for finished guns. The balance bot passes 90 to 100% of most normal levels with them, and 25 to 70% of the nightmares. A new player who just beat the first boss never passes one.
- There is no extra pay. More ducks already pay up to two and a half times as much when you pass, but with the lost games it is about the same per minute as the normal level, so it does not spoil the prices.
- They do not count for the achievement "Couch potato".

| Nightmare | What is nastier | Shots that hit | Challenge |
|---|---|---|---|
| 1. First light | Pairs, and teals among the mallards | 60% | Hit every duck in one wave |
| 2. Double up | Every second duck is a teal, and thieves in wave 3 | 60% | 15 shots in a row without a miss |
| 3. Rush hour | The same rush with teals in it, and bombers in wave 3 | 60% | Kill 6 ducks with a headshot |
| 4. Small fry | Bucket ducks between the teals | 50% | Shoot 30 teals |
| 5. Duck Blimp | Teals and bucket ducks come out of it, and it is in a hurry | 70% | Pistols only |
| 6. Hard hats | More buckets, and teals around them | 60% | No reload in wave 1 |
| 7. Big bang | Teals carry the balloon ducks along | 60% | Kill 5 ducks with one shot |
| 8. Migration | Flocks of 7, 8 and 10, with bombers in the second wave. The last one is teals with balloon ducks | 60% | Hit every duck in one wave |
| 9. Odd couple | The same couples, in fours, and thieves among the buckets in wave 3 | 55% | Kill 6 ducks with a headshot |
| 10. The Flock | Bucket ducks and teals in front of the flock | 65% | Pistols only |
| 11. Downpour | Bombers in wave 2, and more teals and bucket ducks in wave 3 | 55% | 20 shots in a row without a miss |
| 12. Fast food | More teals, and all of them faster | 50% | Pistols only |
| 13. Iron rain | Four waves of buckets with fast company, thieves in the first one | 60% | Kill 4 ducks with one shot |
| 14. Egg hunt | More eggs, and bucket ducks between them in wave 3 | 55% | Let no more than 3 eggs hatch |
| 15. The Goose | Teals and bucket ducks between the eggs | 70% | Hit every duck in wave 1 |

- For now the bosses are only faster, with more ducks. Not built yet: each gets a new trick. The targets of the Duck Blimp open and close. The Flock has false leaders, and shooting one makes the birds close up. Mother Goose sometimes takes a deep breath and does not honk.

**Ducks that fight back:** the first ducks that do something to you. They come in nightmare levels and in endless mode, not in the normal levels.
- **Bomber:** drops eggs at the couch. Shoot an egg in the air and it is gone. Otherwise it splats on a gun, in your hand or on the couch, and that gun is jammed until you shake it clean. Its eggs look different from those of Mother Goose, which hatch.
  - An egg goes for a gun that is clean and that no other egg is after, if there is one. You can see which one it flies to.
  - A jammed gun does not shoot or reload, the trigger only squelches. Four quick strokes up and down clean it, and the egg gets smaller with every stroke.
  - The egg stays on into the next wave, and a new level starts with clean guns. A frozen bomber drops nothing, and nothing falls once the ducks flee.
- **Thief:** grabs a gun off the couch and flies away with it. Shoot it before it gets away and the gun goes back to its slot. Otherwise that gun is gone until the wave ends, with the rounds in it.
  - It flies to a slot, flaps over it for half a second while it turns around, and hangs the gun under its feet. You see from the couch which gun it has.
  - Take the gun in your hand before it is there, and it leaves with nothing.
  - It wants a gun with rounds in it, and two thieves never go for the same one. If there is none to get, it only flies past. Once the ducks flee, it stops for nothing.
  - It is small at the couch and grows on the way out, like the eggs the other way round, so it never fills your view.
  - It counts for the pass mark like any duck.
- The thief never takes a gun you hold, and never your last one with rounds in it, so you can always go on shooting. A jammed gun does not count as empty.
- You hear and see both coming, from the front like every duck. An egg never splats on your face or hides the view.

**Endless mode:** one wave after the other, each harder than the last, until you miss a pass mark. Opens when you beat the first chapter.
- Ammo refills with every wave, like in a level. The best score and the wave you reached are on the TV and in the save file.
- It always ends with a failed wave, so the rule that a failed level pays nothing cannot count here: the waves you passed are paid.

**Long-range mode:** tiny ducks far away, for the sniper rifle only. Opens when you own one.
- Wind pushes the bullet to the side, more the further it goes. The shot is still instant. You see the wind before you shoot, by a flag and the plants.
- How far away the ducks can be depends on what you can still see through the scope in the headset, so try that first.
- The sniper rifle itself and the normal levels stay as they are.

## Comfort and controls
- Seated only. No movement or turning by stick.
- Ducks stay within about 80 degrees left or right of centre, and never fly straight overhead.
- Hold a button to recentre, so the virtual couch lines up with your real one. Seat height is adjustable.
- Left-handed play supported from the start.

## Voice
A gruff, cocky action hero who hates ducks and swears in nearly every line. An AI voice called Alnilam, picked by the owner out of six. 202 lines, all in `voice.json`. The owner finds the first 143 great. The newer lines and all numbers are proposed.
- **Our own character:** in the style of 90s shooters, but never a copy of a real actor's voice, and no clips or catchphrases from another game. A wink at one in our own words is fine, the owner asked for that: "I'm gonna rip your beak off and shit in your nest!"
- **When the game starts** he grumbles about ducks, after 4 seconds, unless you start a level before that.
- **Kill streaks:** kills in a row without a missed shot: 2, 3, 4, 5, 7, 10, 15, 20, 30 and 50. "Double kill!" only comes about one time in three, or you hear it all day, from 5 on he always says it. A miss starts the count again.
  A shot that hits anything is not a miss, so one shotgun pellet is enough. This is not the combo, which goes by time and multiplies points. A streak pays nothing extra.
- **During a wave** he also comments on headshots, six misses in a row, empty guns, the golden duck, a shot on a bucket, explosions, falling ducks you shoot again, hatched eggs, rabbits and squirrels.
  These are short, come only some of the time, and only after he has been quiet for a few seconds.
- **Around a wave:** when a level starts, when you pass a wave, hit every duck, pass the level, or fail. He always has something to say when you fail.
- **Bosses:** each has its own lines for when it comes, comes back, flees, is beaten and beats you. Hits on the targets of the blimp and in the beak of Mother Goose get one too, and he tells you when The Flock breaks apart and when Mother Goose takes a breath.
- **The TV:** a new gun, an upgrade, a special.
- **Taking a gun** of another kind than the one you held last, most of the time. The rifle has DF47 on its side: "Shit yeah! The Duck Fucker forty-seven!" Not when you pick up the same gun or its twin again.
- He never says two things at once, the more important one wins, and a line only comes back when the others for that moment had their turn.
- **Settings:** on, clean (no swearing) or off (proposed). Not there yet, it comes in M10.

## Later layers
1. **Power-ups.** Some ducks carry one: slow motion, infinite ammo, giant ducks, feather nuke.
2. **The dog.** Runs out, collects ducks that landed with a power-up, and brings them to you. Our own original character.
3. **Multiplayer.** A second player on the other end of the couch, sharing the pass mark.

Not in v1: these three, passthrough, standalone Quest build, online leaderboards.
