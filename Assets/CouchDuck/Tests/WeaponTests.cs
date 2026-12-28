using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Save;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class WeaponTests
    {
        static readonly PlayerId Second = new PlayerId(1);

        Hunt hunt;
        Weapon gun;
        EventLog log;

        [SetUp]
        public void SetUp()
        {
            hunt = new Hunt(TestContent.Make(), new SaveData());
            gun = hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
        }

        bool FireWhenReady()
        {
            hunt.Tick(1);
            return hunt.Fire(Second, gun.Id);
        }

        [Test]
        public void Ammo_per_wave_includes_the_loaded_magazine() => AssertAmmo(3, 2);

        [Test]
        public void A_shot_uses_one_round_and_says_who_fired()
        {
            Assert.That(FireWhenReady(), Is.True);
            AssertAmmo(2, 2);
            var shot = log.Of<ShotFired>()[0];
            Assert.That((shot.Player, shot.Weapon, shot.WeaponType), Is.EqualTo((Second, gun.Id, "gun")));
        }

        [Test]
        public void An_empty_magazine_clicks_instead_of_firing()
        {
            for (var i = 0; i < 3; i++) FireWhenReady();
            Assert.That(FireWhenReady(), Is.False);
            Assert.That(log.Of<ShotFired>(), Has.Count.EqualTo(3));
            Assert.That(log.Of<DryFired>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void Cannot_fire_faster_than_the_fire_rate()
        {
            Assert.That(hunt.Fire(Second, gun.Id), Is.True);
            hunt.Tick(0.4);
            Assert.That(hunt.Fire(Second, gun.Id), Is.False);
            hunt.Tick(0.1);
            Assert.That(hunt.Fire(Second, gun.Id), Is.True);
            Assert.That(log.Of<DryFired>(), Is.Empty);
        }

        [Test]
        public void Each_gun_has_its_own_ammo_and_fire_rate()
        {
            var other = hunt.AddWeapon("gun");
            Assert.That(hunt.Fire(Second, gun.Id), Is.True);
            Assert.That(hunt.Fire(Second, other.Id), Is.True);
            Assert.That(other.Loaded, Is.EqualTo(2));
            AssertAmmo(2, 2);
        }

        [Test]
        public void Reloading_early_loses_no_rounds()
        {
            FireWhenReady();
            Assert.That(hunt.Reload(Second, gun.Id), Is.True);
            AssertAmmo(3, 1);
            Assert.That(log.Of<WeaponReloaded>()[0].Player, Is.EqualTo(Second));
        }

        [Test]
        public void Reload_loads_what_is_left_then_refuses()
        {
            for (var i = 0; i < 3; i++) FireWhenReady();
            Assert.That(hunt.Reload(Second, gun.Id), Is.True);
            AssertAmmo(2, 0);
            FireWhenReady();
            Assert.That(hunt.Reload(Second, gun.Id), Is.False);
            AssertAmmo(1, 0);
            Assert.That(log.Of<WeaponReloaded>(), Has.Count.EqualTo(1));
            Assert.That(log.Of<OutOfAmmo>().Single().Player, Is.EqualTo(Second));
        }

        [Test]
        public void A_full_magazine_does_not_reload()
        {
            Assert.That(hunt.Reload(Second, gun.Id), Is.False);
            Assert.That(log.Of<WeaponReloaded>(), Is.Empty);
            Assert.That(log.Of<OutOfAmmo>(), Is.Empty);
        }

        [Test]
        public void A_new_wave_refills_every_gun()
        {
            for (var i = 0; i < 3; i++) FireWhenReady();
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            AssertAmmo(3, 2);
        }

        [Test]
        public void Putting_a_gun_away_refills_it_only_between_waves()
        {
            FireWhenReady();
            hunt.PutAway(gun.Id);
            AssertAmmo(3, 2);

            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            FireWhenReady();
            hunt.PutAway(gun.Id);
            AssertAmmo(2, 2);
        }

        void UsePump() => Use(gun => gun.pump = true);
        void UseAutomatic() => Use(gun => gun.automatic = true);

        /// <summary>The same gun, but with something changed.</summary>
        void Use(System.Action<WeaponDef> change)
        {
            var content = TestContent.Make();
            change(content.Weapon("gun"));
            hunt = new Hunt(content, new SaveData());
            gun = hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
        }

        [Test]
        public void A_pump_gun_clicks_until_it_is_pumped()
        {
            UsePump();
            Assert.That(FireWhenReady(), Is.True);
            Assert.That(FireWhenReady(), Is.False);
            Assert.That(log.Of<DryFired>(), Has.Count.EqualTo(1));
            AssertAmmo(2, 2);
            Assert.That(hunt.Pump(Second, gun.Id), Is.True);
            Assert.That(log.Of<WeaponPumped>().Single().Player, Is.EqualTo(Second));
            Assert.That(FireWhenReady(), Is.True);
        }

        [Test]
        public void Pumping_without_need_does_nothing()
        {
            FireWhenReady();
            Assert.That(hunt.Pump(Second, gun.Id), Is.False);
            UsePump();
            Assert.That(hunt.Pump(Second, gun.Id), Is.False);
            AssertAmmo(3, 2);
            Assert.That(log.Of<WeaponPumped>(), Is.Empty);
        }

        // Otherwise a flick after every shot would save you the second hand.
        [Test]
        public void Reloading_is_no_substitute_for_pumping()
        {
            UsePump();
            FireWhenReady();
            hunt.Reload(Second, gun.Id);
            Assert.That(FireWhenReady(), Is.False);
            hunt.Pump(Second, gun.Id);
            Assert.That(FireWhenReady(), Is.True);
        }

        [Test]
        public void A_refilled_gun_is_ready_to_fire()
        {
            UsePump();
            FireWhenReady();
            hunt.PutAway(gun.Id);
            Assert.That(gun.NeedsPump, Is.False);
            Assert.That(FireWhenReady(), Is.True);
        }

        [Test]
        public void Holding_the_trigger_fires_an_ordinary_gun_only_once()
        {
            FireWhenReady();
            Assert.That(HoldFor(3), Is.EqualTo(0));
            Assert.That(log.Of<DryFired>(), Is.Empty);
        }

        // Two shots a second, checked twenty times a second.
        [Test]
        public void An_automatic_gun_keeps_firing_at_its_fire_rate()
        {
            UseAutomatic();
            Assert.That(hunt.Fire(Second, gun.Id), Is.True);
            Assert.That(HoldFor(0.9), Is.EqualTo(1));
            AssertAmmo(1, 2);
        }

        [Test]
        public void An_automatic_gun_that_runs_dry_clicks_once_per_pull()
        {
            UseAutomatic();
            Assert.That(HoldFor(5), Is.EqualTo(3));
            Assert.That(log.Of<DryFired>(), Has.Count.EqualTo(1));
            hunt.Fire(Second, gun.Id);
            HoldFor(1);
            Assert.That(log.Of<DryFired>(), Has.Count.EqualTo(2));
        }

        [Test]
        public void Reloading_with_the_trigger_held_fires_on()
        {
            UseAutomatic();
            HoldFor(5);
            hunt.Reload(Second, gun.Id);
            Assert.That(HoldFor(5), Is.EqualTo(2));
            Assert.That(log.Of<DryFired>(), Has.Count.EqualTo(2));
        }

        /// <returns>How many shots went off.</returns>
        int HoldFor(double seconds)
        {
            var shots = 0;
            for (var i = 0; i < seconds * 20; i++)
            {
                hunt.Tick(0.05);
                if (hunt.Fire(Second, gun.Id, held: true)) shots++;
            }

            return shots;
        }

        void AssertAmmo(int loaded, int reserve) =>
            Assert.That((gun.Loaded, gun.Reserve), Is.EqualTo((loaded, reserve)));
    }
}
