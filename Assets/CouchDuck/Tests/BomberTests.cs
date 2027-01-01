using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The raider of the test content has two health. It drops a stinker after 2 seconds, and a second one 3 seconds later.</summary>
    public class BomberTests
    {
        static readonly PlayerId Me = new PlayerId(1);

        GameContent content;
        Hunt hunt;
        Weapon gun, cannon;
        EventLog log;

        [SetUp]
        public void SetUp()
        {
            content = TestContent.Make();
            Load(new SaveData { ownedItems = new[] { "cannon" } });
        }

        void Load(SaveData save)
        {
            hunt = new Hunt(content, save);
            gun = hunt.AddWeapon("gun");
            cannon = hunt.AddWeapon("cannon");
            log = new EventLog(hunt.Events);
        }

        /// <summary>Starts a wave of raiders and waits until every one of them has dropped its first egg.</summary>
        /// <returns>The eggs.</returns>
        DuckSpawned[] Bombed(int raiders = 1)
        {
            var wave = TestContent.Wave("raider", raiders, 1);
            wave.groupSize = raiders;
            hunt.StartLevel(TestContent.Level(wave, TestContent.Wave("plain", 1, 1)), 1);
            hunt.Tick(0.1);
            hunt.Tick(2);
            return Eggs();
        }

        DuckSpawned[] Eggs() => log.Of<DuckSpawned>().Where(d => d.DuckType == "stinker").ToArray();
        int Raider => log.Of<DuckSpawned>().First(d => d.DuckType == "raider").Duck;
        Weapon Gun(int id) => new[] { gun, cannon }.Single(weapon => weapon.Id == id);

        [Test]
        public void It_drops_its_eggs_on_time_and_then_has_none_left()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("raider", 1, 1)), 1);
            hunt.Tick(0.1);
            hunt.Tick(1.9);
            Assert.That(Eggs(), Is.Empty);
            hunt.Tick(0.1);
            var egg = Eggs().Single();
            Assert.That((egg.From, egg.Target), Is.EqualTo((Raider, gun.Id)).Or.EqualTo((Raider, cannon.Id)));
            hunt.Tick(2.9);
            Assert.That(Eggs(), Has.Length.EqualTo(1));
            hunt.Tick(0.2);
            for (var i = 0; i < 10; i++) hunt.Tick(1);
            Assert.That(Eggs(), Has.Length.EqualTo(2));
        }

        [Test]
        public void Nothing_else_flies_at_a_gun()
        {
            Bombed();
            Assert.That(log.Of<DuckSpawned>().First().Target, Is.EqualTo(-1));
        }

        [Test]
        public void A_dead_one_drops_nothing()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("raider", 2, 1)), 1);
            hunt.Tick(0.1);
            for (var i = 0; i < 2; i++) hunt.HitDuck(Me, gun.Id, Raider);
            hunt.Tick(2.5);
            Assert.That(Eggs().Select(egg => egg.From), Has.None.EqualTo(Raider));
        }

        [Test]
        public void An_egg_that_nobody_shoots_jams_its_gun()
        {
            var egg = Bombed().Single();
            hunt.DuckGotAway(egg.Duck);
            var splat = log.Of<WeaponSplatted>().Single();
            Assert.That((splat.Weapon, splat.Duck, splat.DuckType), Is.EqualTo((egg.Target, egg.Duck, "stinker")));
            Assert.That(Gun(egg.Target).Jammed, Is.True);
            Assert.That(new[] { gun, cannon }.Count(weapon => weapon.Jammed), Is.EqualTo(1));
            Assert.That(log.Of<DuckEscaped>(), Is.Empty);
            Assert.That(hunt.DuckGotAway(egg.Duck), Is.False);
        }

        [Test]
        public void An_egg_that_is_shot_is_gone_and_does_not_count()
        {
            var egg = Bombed().Single();
            hunt.HitDuck(Me, gun.Id, egg.Duck, head: true);
            var kill = log.Of<DuckKilled>().Single();
            Assert.That((kill.DuckType, kill.Burst, kill.Headshot, kill.Counts, kill.Points), Is.EqualTo(("stinker", true, false, false, 5)));
            Assert.That(hunt.DuckGotAway(egg.Duck), Is.False);
            Assert.That((gun.Jammed, cannon.Jammed), Is.EqualTo((false, false)));

            hunt.DuckGotAway(Raider);
            var end = log.Of<WaveEnded>().Single();
            Assert.That((end.Killed, end.DuckCount, end.Passed), Is.EqualTo((0, 1, false)));
        }

        [Test]
        public void The_wave_waits_for_an_egg_in_the_air()
        {
            var egg = Bombed().Single();
            for (var i = 0; i < 2; i++) hunt.HitDuck(Me, gun.Id, Raider);
            Assert.That(log.Of<WaveEnded>(), Is.Empty);
            hunt.DuckGotAway(egg.Duck);
            Assert.That(log.Of<WaveEnded>().Single().Passed, Is.True);
        }

        [Test]
        public void Two_eggs_never_go_for_the_same_gun_while_another_one_is_clean()
        {
            var eggs = Bombed(raiders: 2);
            Assert.That(eggs.Select(egg => egg.Target), Is.EquivalentTo(new[] { gun.Id, cannon.Id }));
            hunt.DuckGotAway(eggs[0].Duck);
            hunt.HitDuck(Me, gun.Id, eggs[1].Duck);
            // Now one is jammed and the other one is clean.
            hunt.Tick(3);
            Assert.That(Eggs()[2].Target, Is.EqualTo(eggs[1].Target));
        }

        [Test]
        public void A_gun_that_stayed_at_home_is_safe()
        {
            Load(new SaveData());
            Assert.That(Bombed(raiders: 3).Select(egg => egg.Target), Is.All.EqualTo(gun.Id));
        }

        [Test]
        public void A_jammed_gun_does_not_fire_or_reload_until_it_is_shaken()
        {
            Load(new SaveData());
            var egg = Bombed().Single();
            hunt.Fire(Me, gun.Id);
            hunt.Tick(0.6);
            hunt.DuckGotAway(egg.Duck);
            log.Clear();

            Assert.That(hunt.Fire(Me, gun.Id), Is.False);
            Assert.That(hunt.Reload(Me, gun.Id), Is.False);
            Assert.That(log.Of<WeaponStuck>().Single().Player, Is.EqualTo(Me));
            Assert.That((log.Of<DryFired>().Count, log.Of<OutOfAmmo>().Count), Is.EqualTo((0, 0)));

            Assert.That(hunt.Shake(Me, gun.Id), Is.True);
            Assert.That(log.Of<WeaponCleaned>().Single().Player, Is.EqualTo(Me));
            Assert.That(hunt.Shake(Me, gun.Id), Is.False);
            Assert.That(gun.Loaded, Is.EqualTo(2));
            Assert.That(hunt.Fire(Me, gun.Id), Is.True);
        }

        [Test]
        public void A_jammed_gun_is_not_empty_so_the_ducks_stay()
        {
            Load(new SaveData());
            var egg = Bombed().Single();
            hunt.DuckGotAway(egg.Duck);
            hunt.Tick(0.1);
            Assert.That(log.Of<DucksFled>(), Is.Empty);
        }

        [Test]
        public void The_egg_stays_on_the_gun_for_the_next_wave_but_not_for_the_next_level()
        {
            Load(new SaveData());
            var egg = Bombed().Single();
            hunt.DuckGotAway(egg.Duck);
            hunt.Shake(Me, gun.Id);
            hunt.Tick(3);
            hunt.DuckGotAway(Eggs().Last().Duck);
            for (var i = 0; i < 2; i++) hunt.HitDuck(Me, gun.Id, Raider);
            hunt.Tick(2.1);
            Assert.That((log.Of<WaveStarted>().Count, gun.Jammed), Is.EqualTo((2, true)));

            hunt.Tick(0.1);
            hunt.DuckGotAway(log.Of<DuckSpawned>().Last().Duck);
            Assert.That(hunt.InLevel, Is.False);
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 1, 1)), 1);
            Assert.That(gun.Jammed, Is.False);
        }

        [Test]
        public void In_a_block_of_ice_it_holds_on_to_its_eggs()
        {
            content.Special("gun").kind = SpecialDef.Freeze;
            content.Special("gun").seconds = 4f;
            Load(new SaveData { specials = new[] { "gun" } });
            hunt.StartLevel(TestContent.Level(TestContent.Wave("raider", 1, 1)), 1);
            hunt.Tick(1);
            hunt.HitDuck(Me, gun.Id, Raider);
            Assert.That(log.Of<DuckFrozen>(), Has.Count.EqualTo(1));
            hunt.Tick(3.5);
            Assert.That(Eggs(), Is.Empty);
            hunt.Tick(0.6);
            Assert.That(Eggs(), Has.Length.EqualTo(1));
        }

        [Test]
        public void Once_the_ducks_flee_nothing_falls_any_more()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("raider", 1, 1)), 1);
            hunt.Tick(0.1);
            while (!gun.Spent)
            {
                hunt.Fire(Me, gun.Id);
                hunt.Reload(Me, gun.Id);
                hunt.Tick(0.3);
                if (!cannon.Spent) hunt.Fire(Me, cannon.Id);
            }

            hunt.Tick(0.1);
            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
            var eggs = Eggs().Length;
            for (var i = 0; i < 10; i++) hunt.Tick(1);
            Assert.That(Eggs(), Has.Length.EqualTo(eggs));
        }

        [Test]
        public void Mistakes_with_a_bomber_or_its_egg_are_caught()
        {
            Assert.That(ContentRules.Problems(content), Is.Empty);
            content.Duck("raider").drop.duck = "plain";
            content.Duck("raider").drop.everySeconds = 0f;
            content.Duck("stinker").flight.fleeSpeed = 1f;
            content.Levels[0].waves[0].duck = "stinker";
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "duck raider: there is no duck called 'plain' with splats that it can drop",
                "duck raider: everySeconds must be above 0 to drop more than one",
                "duck stinker: fleeSpeed must be above speed",
                "level one: a 'stinker' needs a duck that drops it",
            }));
        }

        // The owner wants the normal levels to stay as they are for the testers.
        [Test]
        public void Ducks_that_fight_back_only_come_in_nightmares()
        {
            var real = TestContent.Real();
            bool FightsBack(string kind) => real.Duck(kind).Drops || real.Duck(kind).steals;
            Assert.That(real.Levels.Where(level => level.Kinds.Any(FightsBack)).Select(level => level.id), Is.Empty);
            Assert.That(real.Nightmares.Where(level => level.Kinds.Any(kind => real.Duck(kind).Drops)).Select(level => level.look).Distinct().Count(), Is.EqualTo(3));
            Assert.That(real.Nightmares.Where(level => level.Kinds.Any(kind => real.Duck(kind).steals)).Select(level => level.look).Distinct().Count(), Is.EqualTo(3));
        }
    }
}
