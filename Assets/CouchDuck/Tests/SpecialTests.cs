using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>The test gun does 1 damage. It is finished with two magazine steps, as long as no duck needs more damage.</summary>
    public class SpecialTests
    {
        static readonly PlayerId Me = new PlayerId(1);

        GameContent content;
        Hunt hunt;
        Weapon gun;
        EventLog log;

        [SetUp]
        public void SetUp() => content = TestContent.Make();

        void Load(SaveData save)
        {
            hunt = new Hunt(content, save);
            gun = hunt.AddWeapon("gun");
            log = new EventLog(hunt.Events);
        }

        /// <summary>Starts a wave with the special unlocked and every duck in the air.</summary>
        int[] Start(string kind, string duck, int count)
        {
            content.Special("gun").kind = kind;
            Load(new SaveData { specials = new[] { "gun" } });
            hunt.StartLevel(TestContent.Level(TestContent.Wave(duck, count, 1)), 1);
            for (var i = 0; i < count; i++) hunt.Tick(1);
            return log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
        }

        int[] Killed => log.Of<DuckKilled>().Select(k => k.Duck).ToArray();

        [Test]
        public void Finishing_a_gun_unlocks_its_special()
        {
            Load(new SaveData { points = 100 });
            hunt.Upgrade("gun", "magazine");
            Assert.That((gun.Special, log.Of<SpecialUnlocked>().Count), Is.EqualTo(((SpecialDef)null, 0)));
            hunt.Upgrade("gun", "magazine");
            Assert.That(gun.Special.name, Is.EqualTo("Bang"));
            Assert.That(log.Of<SpecialUnlocked>().Single().WeaponType, Is.EqualTo("gun"));
        }

        [Test]
        public void A_special_is_kept_when_there_is_more_to_upgrade_later()
        {
            Load(new SaveData { points = 100 });
            hunt.Upgrade("gun", "magazine");
            hunt.Upgrade("gun", "magazine");
            content.Levels[0].waves[0].duck = "tough";
            Load(hunt.Progress.ToSave());
            Assert.That(hunt.Upgrades.NothingLeft("gun"), Is.False);
            Assert.That(gun.Special, Is.Not.Null);
        }

        [Test]
        public void A_gun_finished_before_specials_existed_gets_it_too()
        {
            Load(new SaveData { upgrades = new[] { new SavedUpgrade { weapon = "gun", track = "magazine", steps = 2 } } });
            Assert.That(gun.Special, Is.Not.Null);
        }

        [Test]
        public void Without_a_special_nothing_goes_off()
        {
            Load(new SaveData());
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 2, 1)), 1);
            hunt.Tick(1);
            hunt.Tick(1);
            var ducks = log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
            hunt.HitDuck(Me, gun.Id, ducks[0]);
            Assert.That(log.Of<SpecialWentOff>(), Is.Empty);
            Assert.That(hunt.SpecialReached(Me, gun.Id, ducks[1]), Is.False);
        }

        [TestCase("bounce")]
        [TestCase("blast")]
        public void It_hits_the_ducks_it_reaches_but_goes_off_only_once(string kind)
        {
            var ducks = Start(kind, "plain", 3);
            hunt.HitDuck(Me, gun.Id, ducks[0]);
            Assert.That((log.Of<SpecialWentOff>().Single().Duck, log.Of<SpecialWentOff>().Single().Player), Is.EqualTo((ducks[0], Me)));
            Assert.That(hunt.SpecialReached(Me, gun.Id, ducks[1]), Is.True);
            Assert.That(hunt.SpecialReached(Me, gun.Id, ducks[1]), Is.False);
            Assert.That(Killed, Is.EqualTo(new[] { ducks[0], ducks[1] }));
            Assert.That(log.Of<DuckKilled>()[1].Combo, Is.EqualTo(2));
            Assert.That(log.Of<SpecialWentOff>(), Has.Count.EqualTo(1));
        }

        // Found by the owner: one pellet set off the explosion, and the bucket duck in the middle of it flew on.
        [Test]
        public void A_strong_blast_kills_tough_ducks_and_the_one_it_starts_on()
        {
            content.Special("gun").damage = 3;
            var ducks = Start("blast", "tough", 3);
            hunt.HitDuck(Me, gun.Id, ducks[0]);
            hunt.SpecialReached(Me, gun.Id, ducks[1]);
            Assert.That(Killed, Is.EqualTo(new[] { ducks[0], ducks[1] }));
            Assert.That(log.Of<SpecialWentOff>().Select(s => s.Duck), Is.EqualTo(new[] { ducks[0] }));
        }

        [Test]
        public void A_blast_is_never_weaker_than_the_bullet()
        {
            content.Weapon("gun").damage = 3;
            content.Special("gun").damage = 2;
            var ducks = Start("blast", "tough", 2);
            hunt.SpecialReached(Me, gun.Id, ducks[1]);
            Assert.That(Killed, Is.EqualTo(new[] { ducks[1] }));
        }

        [Test]
        public void A_bounce_does_not_hit_the_first_duck_twice()
        {
            var duck = Start("bounce", "tough", 1)[0];
            hunt.HitDuck(Me, gun.Id, duck);
            Assert.That(log.Of<DuckHit>().Select(h => h.HealthLeft), Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void The_shotgun_blast_kills_a_bucket_duck()
        {
            var real = TestContent.Real();
            Assert.That(real.Special("shotgun").damage, Is.GreaterThanOrEqualTo(real.Duck("bucket").health));
        }

        // The answer comes while the first hit is still being handled, just like in the game.
        [Test]
        public void A_blast_may_end_the_level()
        {
            var ducks = Start("blast", "plain", 2);
            hunt.Events.Subscribe<SpecialWentOff>(_ => hunt.SpecialReached(Me, gun.Id, ducks[1]));
            Assert.That(hunt.HitDuck(Me, gun.Id, ducks[0]), Is.True);
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.True);
        }

        [Test]
        public void Fire_kills_after_a_while_and_passes_itself_on()
        {
            var ducks = Start("fire", "plain", 3);
            hunt.HitDuck(Me, gun.Id, ducks[0]);
            Assert.That(hunt.SpecialReached(Me, gun.Id, ducks[1]), Is.True);
            Assert.That(hunt.SpecialReached(Me, gun.Id, ducks[1]), Is.False, "it already burns");
            hunt.Tick(0.9);
            Assert.That(Killed, Has.Length.EqualTo(1));

            hunt.Events.Subscribe<SpecialWentOff>(_ => hunt.SpecialReached(Me, gun.Id, ducks[2]));
            hunt.Tick(0.2);
            Assert.That(Killed, Is.EqualTo(new[] { ducks[0], ducks[1] }));
            Assert.That(log.Of<DuckKilled>()[1].Player, Is.EqualTo(Me));
            Assert.That(log.Of<DuckIgnited>().Select(d => d.Duck), Is.EqualTo(new[] { ducks[1], ducks[2] }));
            hunt.Tick(1.1);
            Assert.That(log.Of<LevelEnded>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void A_tough_duck_burns_until_it_is_dead()
        {
            var duck = Start("fire", "tough", 1)[0];
            hunt.HitDuck(Me, gun.Id, duck);
            hunt.Tick(1.1);
            Assert.That(log.Of<DuckHit>().Last().HealthLeft, Is.EqualTo(1));
            Assert.That(log.Of<SpecialWentOff>(), Has.Count.EqualTo(1));
            hunt.Tick(1.1);
            Assert.That(Killed, Has.Length.EqualTo(1));
            Assert.That(log.Of<SpecialWentOff>(), Has.Count.EqualTo(2));
        }

        [Test]
        public void A_burning_duck_that_gets_away_is_gone()
        {
            var ducks = Start("fire", "plain", 3);
            hunt.HitDuck(Me, gun.Id, ducks[0]);
            hunt.SpecialReached(Me, gun.Id, ducks[1]);
            hunt.DuckGotAway(ducks[1]);
            hunt.Tick(2);
            Assert.That(Killed, Has.Length.EqualTo(1));
        }

        [Test]
        public void Freezing_slows_a_duck_and_does_not_hurt_it()
        {
            var ducks = Start("freeze", "tough", 2);
            hunt.HitDuck(Me, gun.Id, ducks[0]);
            hunt.SpecialReached(Me, gun.Id, ducks[1]);
            Assert.That(log.Of<DuckFrozen>().Select(f => (f.Duck, f.Seconds, f.SlowTo)),
                Is.EqualTo(new[] { (ducks[0], 1f, 0.5f), (ducks[1], 1f, 0.5f) }));
            Assert.That(log.Of<DuckHit>().Select(h => h.Duck), Is.EqualTo(new[] { ducks[0] }));
        }

        [Test]
        public void Mistakes_in_a_special_are_caught()
        {
            var special = content.Special("gun");
            special.kind = "freeze";
            special.slowTo = 0f;
            special.reach = 0f;
            Assert.That(ContentRules.Problems(content), Is.EquivalentTo(new[]
            {
                "special gun: reach must be above 0",
                "special gun: slowTo must be between 0 and 1, or the duck never leaves",
            }));
        }
    }
}
