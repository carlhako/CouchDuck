using System;
using System.Collections.Generic;
using CouchDuck.Core.Content;
using CouchDuck.Core.Waves;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core
{
    /// <summary>The front door to the rules. Game sends commands in here and shows whatever comes out of Events.</summary>
    public sealed class Hunt
    {
        readonly GameContent content;
        readonly List<Weapon> weapons = new List<Weapon>();
        Wave wave;
        double now;
        int ducksSoFar;

        public EventBus Events { get; } = new EventBus();
        public bool InWave => wave != null;

        public Hunt(GameContent content) => this.content = content;

        /// <summary>Puts a gun on the couch. Its Id is what every other command and event uses.</summary>
        public Weapon AddWeapon(string type)
        {
            var weapon = new Weapon(weapons.Count, content.Weapon(type));
            weapons.Add(weapon);
            return weapon;
        }

        public void StartWave(WaveDef def, int seed)
        {
            if (InWave) throw new InvalidOperationException("The last wave is still going");
            wave = new Wave(def, content.Duck(def.duck), seed, Events, () => ducksSoFar++);
            foreach (var weapon in weapons) weapon.Refill();
            Events.Publish(new WaveStarted(def.count, def.passMark));
        }

        /// <summary>Call once a frame.</summary>
        public void Tick(double seconds)
        {
            now += seconds;
            wave?.Tick(seconds);
        }

        /// <summary>True if the gun went off. Only then should Game look for ducks in the line of fire.</summary>
        public bool Fire(PlayerId player, int weaponId)
        {
            var weapon = weapons[weaponId];
            var result = weapon.PullTrigger(now);
            if (result == TriggerResult.Fired) Events.Publish(new ShotFired(player, weaponId, weapon.Type));
            if (result == TriggerResult.Empty) Events.Publish(new DryFired(player, weaponId, weapon.Type));
            return result == TriggerResult.Fired;
        }

        /// <summary>False if the magazine is already full or there is nothing left to load.</summary>
        public bool Reload(PlayerId player, int weaponId)
        {
            var weapon = weapons[weaponId];
            if (!weapon.Reload())
            {
                if (weapon.Loaded < weapon.Magazine) Events.Publish(new OutOfAmmo(player, weaponId, weapon.Type));
                return false;
            }

            Events.Publish(new WeaponReloaded(player, weaponId, weapon.Type));
            return true;
        }

        /// <summary>The gun went back to its slot. Between waves that refills it, so there is always something to play with.</summary>
        public void PutAway(int weaponId)
        {
            if (!InWave) weapons[weaponId].Refill();
        }

        /// <summary>One bullet or pellet reached a duck. False if that duck is already dead or gone.</summary>
        public bool HitDuck(PlayerId player, int weaponId, int duckId)
        {
            if (wave == null || !wave.Hit(player, weapons[weaponId], duckId)) return false;
            EndWaveIfOver();
            return true;
        }

        /// <summary>A duck reached the end of its flight path. False if it was already dead or gone.</summary>
        public bool DuckGotAway(int duckId)
        {
            if (wave == null || !wave.Escape(duckId)) return false;
            EndWaveIfOver();
            return true;
        }

        void EndWaveIfOver()
        {
            if (wave == null || !wave.Over) return;
            var result = wave.Result();
            // Cleared first, so a listener may start the next wave straight away.
            wave = null;
            Events.Publish(result);
        }
    }
}
