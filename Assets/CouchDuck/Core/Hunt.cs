using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Content;
using CouchDuck.Core.Critters;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Stats;
using CouchDuck.Core.Waves;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core
{
    /// <summary>The front door to the rules. Game sends commands in here and shows whatever comes out of Events.</summary>
    public sealed class Hunt
    {
        readonly GameContent content;
        readonly List<Weapon> weapons = new List<Weapon>();
        readonly FallingDucks falling;
        readonly Wildlife wildlife;
        readonly StarJudge stars;
        readonly Bombs bombs;
        readonly Thieves thieves;
        LevelRun level;
        Wave wave;
        double now;
        int ducksSoFar;

        public EventBus Events { get; } = new EventBus();
        public Progress Progress { get; }
        public Upgrades Upgrades { get; }
        public ShotCounter Shots { get; }
        /// <summary>From the first wave to the last, including the rests in between.</summary>
        public bool InLevel => level != null;
        public bool InWave => wave != null;

        /// <param name="wildSeed">Decides which little animals come out, and when.</param>
        public Hunt(GameContent content, SaveData save, int wildSeed = 0)
        {
            this.content = content;
            falling = new FallingDucks(Events, content.Duck);
            wildlife = new Wildlife(content.Wildlife, wildSeed, Events);
            bombs = new Bombs(() => weapons.Where(gun => OnCouch(gun) && !gun.Away), Events);
            thieves = new Thieves(() => weapons.Where(OnCouch), Events);
            Progress = new Progress(save);
            Upgrades = new Upgrades(content, Progress);
            FillCouch(save.couch ?? Array.Empty<string>());
            // For a gun that was finished before it had a special.
            foreach (var weapon in content.Weapons) UnlockSpecial(weapon.id);
            // All of these only listen. They come before anyone outside, so the numbers are there when others hear of it.
            Shots = new ShotCounter(Progress.Shots, Events);
            new Referee(content, Progress, Shots, Events);
            stars = new StarJudge(Progress.Stars, Shots, Events);
        }

        /// <summary>Makes the gun of a shop item usable. Its Id is what every other command and event uses.</summary>
        public Weapon AddWeapon(string item)
        {
            var type = content.Item(item).weapon;
            var pile = weapons.Find(w => w.Type == type)?.Pile ?? new AmmoPile(OnCouch);
            var weapon = new Weapon(weapons.Count, item, Upgrades.Stats(type), Upgrades.Special(type), pile);
            weapons.Add(weapon);
            return weapon;
        }

        public bool Owns(string item) => content.Item(item).price == 0 || Progress.HasBought(item);

        /// <summary>False if it is already yours, too expensive, or a level is going on.</summary>
        public bool Buy(string item)
        {
            var price = content.Item(item).price;
            if (InLevel || Owns(item) || Progress.Points < price) return false;
            Progress.Buy(item, price);
            // You want to try what you just paid for, so on a full couch it takes the place of another gun.
            if (!Progress.Couch.PutInEmpty(content.Item(item))) Progress.Couch.Put(item, content.Item(item).slot);
            ShareAmmo();
            Events.Publish(new ItemBought(item));
            Events.Publish(new CouchChanged());
            Events.Publish(new PointsChanged(Progress.Points));
            return true;
        }

        /// <summary>One step better, for every gun of this kind. False if there is no reason to, it is too expensive, or a level is going on.</summary>
        public bool Upgrade(string weaponType, string track)
        {
            var upgrade = content.Upgrade(weaponType, track);
            if (InLevel || !content.Shop.Any(i => i.weapon == weaponType && Owns(i.id))) return false;
            if (Upgrades.Finished(upgrade) || !Upgrades.Helps(upgrade) || Progress.Points < Upgrades.Price(upgrade)) return false;
            Progress.Upgrade(weaponType, track, Upgrades.Steps(upgrade) + 1, Upgrades.Price(upgrade));
            var unlocked = UnlockSpecial(weaponType);
            foreach (var weapon in weapons.Where(w => w.Type == weaponType)) weapon.Upgrade(Upgrades.Stats(weaponType), Upgrades.Special(weaponType));
            Events.Publish(new UpgradeBought(weaponType, track));
            if (unlocked) Events.Publish(new SpecialUnlocked(weaponType));
            Events.Publish(new PointsChanged(Progress.Points));
            return true;
        }

        /// <summary>
        /// Puts a gun in a slot. The gun that was there swaps places with it, or leaves the couch.
        /// False if it is not yours or already there. During a level guns may trade places, but none may join from home.
        /// </summary>
        public bool PutOnCouch(string item, string slot)
        {
            if (!Owns(item) || Progress.Couch.In(slot) == item || (InLevel && !Progress.Couch.Has(item))) return false;
            Progress.Couch.Put(item, slot);
            ShareAmmo();
            Events.Publish(new CouchChanged());
            return true;
        }

        /// <summary>The first level is always open. Passing a level opens the next. Passing the last one of a chapter opens all nightmares of that chapter.</summary>
        public bool IsOpen(string level)
        {
            var nightmare = content.Nightmares.FirstOrDefault(l => l.id == level);
            if (nightmare != null) return Progress.HasPassed(level) || Progress.HasPassed(content.Levels.Last(l => l.look == nightmare.look).id);
            var index = content.Levels.ToList().FindIndex(l => l.id == level);
            return index == 0 || Progress.HasPassed(level) || (index > 0 && Progress.HasPassed(content.Levels[index - 1].id));
        }

        /// <summary>Plays the waves in order. A missed pass mark ends the level, and trying again means starting it again.</summary>
        public void StartLevel(LevelDef def, int seed)
        {
            if (InLevel) throw new InvalidOperationException("The last level is still going");
            level = new LevelRun(def, content.Scoring, seed);
            stars.Begin(def);
            foreach (var weapon in weapons) weapon.Clean();
            Events.Publish(new LevelStarted(def.id, level.WaveCount));
            StartNextWave();
        }

        /// <summary>Call once a frame.</summary>
        public void Tick(double seconds)
        {
            now += seconds;
            wildlife.Tick(seconds);
            if (InWave) TickWave(seconds);
            else if (InLevel && level.Rest(seconds)) StartNextWave();
        }

        /// <summary>True if the gun went off. Only then should Game look for ducks in the line of fire.</summary>
        /// <param name="held">The trigger is still down from before. Safe to call every frame, only automatic guns fire again.</param>
        public bool Fire(PlayerId player, int weaponId, bool held = false)
        {
            var weapon = weapons[weaponId];
            var result = weapon.PullTrigger(now, held);
            if (result == TriggerResult.Fired) Events.Publish(new ShotFired(player, weaponId, weapon.Type));
            if (result == TriggerResult.Empty || result == TriggerResult.NotPumped) Events.Publish(new DryFired(player, weaponId, weapon.Type));
            if (result == TriggerResult.Jammed) Events.Publish(new WeaponStuck(player, weaponId, weapon.Type));
            return result == TriggerResult.Fired;
        }

        /// <summary>The pump went back and forth. False if the gun had no need for it.</summary>
        public bool Pump(PlayerId player, int weaponId)
        {
            var weapon = weapons[weaponId];
            if (!weapon.Pump()) return false;
            Events.Publish(new WeaponPumped(player, weaponId, weapon.Type));
            return true;
        }

        /// <summary>Somebody shook the gun well. False if there is no egg on it.</summary>
        public bool Shake(PlayerId player, int weaponId)
        {
            var weapon = weapons[weaponId];
            if (!weapon.Clean()) return false;
            Events.Publish(new WeaponCleaned(player, weaponId, weapon.Type));
            return true;
        }

        /// <summary>False if the magazine is already full, there is nothing left to load, or the gun is jammed.</summary>
        public bool Reload(PlayerId player, int weaponId)
        {
            var weapon = weapons[weaponId];
            if (weapon.Jammed || weapon.Away) return false;
            if (!weapon.Reload())
            {
                if (weapon.Loaded < weapon.Magazine) Events.Publish(new OutOfAmmo(player, weaponId, weapon.Type));
                return false;
            }

            Events.Publish(new WeaponReloaded(player, weaponId, weapon.Type));
            return true;
        }

        /// <summary>A hand took the gun, so its twins can no longer use what is loaded in it.</summary>
        public void PickUp(PlayerId player, int weaponId)
        {
            weapons[weaponId].InHand = true;
            Events.Publish(new WeaponTaken(player, weaponId, weapons[weaponId].Type));
        }

        /// <summary>The gun went back to its slot. Between waves that refills it, so there is always something to play with.</summary>
        public void PutAway(int weaponId)
        {
            weapons[weaponId].InHand = false;
            if (!InWave) weapons[weaponId].Refill();
        }

        /// <summary>One bullet or pellet reached a duck. False if that duck is already dead or gone.</summary>
        /// <param name="head">
        /// It hit the head. If that kills the duck, it bursts whatever the gun, and pays extra. Not for a duck with a hard head.
        /// For an airship: it hit one of its targets. Anywhere else the shot bounces off. For a boss that honks: it only hurts during the honk.
        /// </param>
        public bool HitDuck(PlayerId player, int weaponId, int duckId, bool head = false)
        {
            if (wave == null || !wave.Shoot(player, weapons[weaponId], duckId, head, now)) return false;
            Shots.Reached(player, weapons[weaponId]);
            EndWaveIfOver();
            return true;
        }

        /// <summary>A bullet or pellet reached a dropped duck on its way down. False if it has landed or is blown up already.</summary>
        public bool HitFallingDuck(PlayerId player, int weaponId, int duckId)
        {
            if (!falling.Shoot(player, weaponId, duckId)) return false;
            Shots.Reached(player, weapons[weaponId]);
            return true;
        }

        /// <summary>A dropped duck hit the ground. From now on it is left in peace.</summary>
        public void DuckLanded(int duckId) => falling.Land(duckId);

        /// <summary>One bullet or pellet reached a little animal. Pays at once, in a level or not. False if it is already dead or gone.</summary>
        public bool HitCritter(PlayerId player, int weaponId, int critterId)
        {
            var critter = wildlife.Remove(critterId);
            if (critter == null) return false;
            Shots.Reached(player, weapons[weaponId]);
            Progress.Earn(critter.points);
            Events.Publish(new CritterKilled(player, weaponId, critterId, critter.id, critter.points, weapons[weaponId].Bursts));
            Events.Publish(new PointsChanged(Progress.Points));
            return true;
        }

        /// <summary>A little animal is back in its hole. False if it was already dead or gone.</summary>
        public bool CritterLeft(int critterId) => wildlife.Remove(critterId) != null;

        /// <summary>The answer to SpecialWentOff: this duck was close enough. False if it is dead or gone, or already burns.</summary>
        public bool SpecialReached(PlayerId player, int weaponId, int duckId)
        {
            if (wave == null || !wave.Reach(player, weapons[weaponId], duckId, now)) return false;
            EndWaveIfOver();
            return true;
        }

        /// <summary>The answer to DuckExploded: this duck was close enough. The blast hits it a moment later. False if it is dead or gone.</summary>
        public bool BlastReached(DuckExploded blast, int duckId) =>
            wave != null && wave.BlastReached(blast, weapons[blast.Weapon], duckId, now);

        /// <summary>A duck reached the end of its flight path, or an egg or a thief its gun. A thief then goes on, and calls this again when it is out of sight. False if it was already dead or gone.</summary>
        public bool DuckGotAway(int duckId)
        {
            if (wave == null || !wave.Escape(duckId)) return false;
            EndWaveIfOver();
            return true;
        }

        // Puts everything back where it was. Whatever has no place yet takes an empty slot, so a new player finds the free gun.
        void FillCouch(string[] saved)
        {
            foreach (var (item, slot) in saved.Zip(ItemDef.Slots, (item, slot) => (item, slot)))
                if (content.Shop.Any(i => i.id == item) && Owns(item) && !Progress.Couch.Has(item)) Progress.Couch.Put(item, slot);
            foreach (var item in content.Shop)
                if (Owns(item.id) && !Progress.Couch.Has(item.id)) Progress.Couch.PutInEmpty(item);
        }

        bool OnCouch(Weapon weapon) => Progress.Couch.Has(weapon.Item);

        // Another gun on the couch brings its own rounds. During a level they only trade places, and nobody gets new ones.
        void ShareAmmo()
        {
            if (InLevel) return;
            foreach (var weapon in weapons) weapon.Pile.Refill();
        }

        /// <summary>True if that was new.</summary>
        bool UnlockSpecial(string weapon) =>
            content.Special(weapon) != null && Upgrades.NothingLeft(weapon) && Progress.UnlockSpecial(weapon);

        void StartNextWave()
        {
            var def = level.NextWave(out var seed);
            wave = new Wave(def, level.Bonus, level.BossReturns, content.Duck, seed, level.Score, bombs, thieves, Events, () => ducksSoFar++);
            foreach (var weapon in weapons) weapon.Refill();
            Events.Publish(new WaveStarted(level.WaveNumber, level.WaveCount, wave.DuckCount, wave.PassMark, def.HasBoss ? def.boss : null));
        }

        void TickWave(double seconds)
        {
            // Checked here and not in Fire, so the very last bullet still gets to hit something.
            // Guns that stayed at home or that a thief has do not count.
            if (weapons.TrueForAll(weapon => weapon.Spent || weapon.Away || !OnCouch(weapon))) wave.Flee();
            // A listener may already have cleared the sky.
            wave?.Tick(seconds, now);
            EndWaveIfOver();
        }

        void EndWaveIfOver()
        {
            if (wave == null || !wave.Over) return;
            var result = wave.Finish();
            wave = null;
            thieves.EndWave();
            Events.Publish(result);

            if (result.Passed && !level.OnLastWave)
            {
                level.StartRest();
                return;
            }

            var firstPass = result.Passed && Progress.PassLevel(level.Id, level.Score.Points);
            var ended = new LevelEnded(level.Id, result.Passed, level.Score.Points, firstPass);
            // Cleared first, so a listener may start the next level straight away.
            level = null;
            Events.Publish(ended);
            if (ended.Passed) Events.Publish(new PointsChanged(Progress.Points));
        }
    }
}
