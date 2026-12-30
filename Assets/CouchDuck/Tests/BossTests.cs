using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Waves;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>
    /// Waves with a boss. Here it is the zeppelin, an airship with 3 health that pays 50. One plain duck comes out of it every second.
    /// The gun has 5 rounds a wave, 3 of them loaded.
    /// </summary>
    public class BossTests
    {
        static readonly PlayerId Me = new PlayerId(1);

        GameContent content;
        Hunt hunt;
        EventLog log;
        int gun;

        [SetUp]
        public void SetUp()
        {
            content = TestContent.Make();
            hunt = new Hunt(content, new SaveData());
            gun = hunt.AddWeapon("gun").Id;
            log = new EventLog(hunt.Events);
        }

        static WaveDef BossWave(int others = 4)
        {
            var wave = TestContent.Wave("plain", others, 0);
            wave.boss = "zeppelin";
            return wave;
        }

        /// <summary>Starts the level and lets the boss come up.</summary>
        int Start(params WaveDef[] waves)
        {
            hunt.StartLevel(TestContent.Level(waves), 1);
            hunt.Tick(0);
            return Boss;
        }

        int Boss => log.Of<DuckSpawned>().Last(d => d.DuckType == "zeppelin").Duck;
        int[] Others => log.Of<DuckSpawned>().Where(d => d.DuckType == "plain").Select(d => d.Duck).ToArray();

        void HitTarget(int times)
        {
            for (var i = 0; i < times; i++) hunt.HitDuck(Me, gun, Boss, head: true);
        }

        [Test]
        public void The_boss_comes_first_and_the_others_come_out_of_it()
        {
            var boss = Start(BossWave());
            Assert.That(log.Of<DuckSpawned>().Single().From, Is.EqualTo(-1));
            hunt.Tick(0.9);
            Assert.That(Others, Is.Empty);
            for (var i = 0; i < 10; i++) hunt.Tick(1);
            Assert.That(log.Of<DuckSpawned>().Skip(1).Select(d => (d.DuckType, d.From)), Is.EqualTo(Enumerable.Repeat(("plain", boss), 4)));
        }

        [Test]
        public void Ducks_of_an_ordinary_wave_fly_in_by_themselves()
        {
            hunt.StartLevel(TestContent.Level(TestContent.Wave("plain", 2, 1)), 1);
            hunt.Tick(5);
            Assert.That(log.Of<DuckSpawned>().Select(d => d.From), Is.EqualTo(new[] { -1, -1 }));
            Assert.That(log.Of<WaveStarted>().Single().Boss, Is.Null);
        }

        [Test]
        public void A_shot_only_hurts_on_a_target()
        {
            var boss = Start(BossWave());
            for (var i = 0; i < 20; i++) Assert.That(hunt.HitDuck(Me, gun, boss), Is.True);
            Assert.That(log.Of<DuckHit>(), Is.Empty);
            Assert.That(log.Of<ShotBounced>(), Has.Count.EqualTo(20));

            HitTarget(1);
            var hit = log.Of<DuckHit>().Single();
            Assert.That((hit.HealthLeft, hit.Head, hit.Clang), Is.EqualTo((2, false, false)));
        }

        [Test]
        public void Taking_it_down_passes_the_wave_and_no_more_ducks_come()
        {
            Start(BossWave());
            hunt.Tick(1);
            HitTarget(3);
            var kill = log.Of<DuckKilled>().Single();
            Assert.That((kill.Points, kill.Headshot, kill.Counts), Is.EqualTo((50, false, true)));
            hunt.Tick(100);
            Assert.That(Others, Has.Length.EqualTo(1), "the one that was out already");
            Assert.That(log.Of<WaveEnded>(), Is.Empty, "and you can still shoot that one");

            hunt.HitDuck(Me, gun, Others[0]);
            var end = log.Of<WaveEnded>().Single();
            Assert.That((end.Killed, end.PassMark, end.PerfectBonus, end.Boss, end.Passed), Is.EqualTo((1, 1, 0, "zeppelin", true)));
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.True);
        }

        [Test]
        public void The_others_pay_but_do_not_help_you_pass()
        {
            var boss = Start(BossWave(2));
            hunt.Tick(1);
            hunt.Tick(1);
            foreach (var duck in Others) hunt.HitDuck(Me, gun, duck);
            Assert.That(log.Of<DuckKilled>().Select(k => (k.Points, k.Bonus, k.Counts)), Is.EqualTo(new[] { (10, false, false), (20, false, false) }));
            Assert.That(log.Of<WaveEnded>(), Is.Empty, "the boss is still up");
            hunt.DuckGotAway(boss);
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.False);
        }

        [Test]
        public void Nobody_comes_out_of_a_boss_that_got_away()
        {
            hunt.DuckGotAway(Start(BossWave()));
            hunt.Tick(100);
            Assert.That(Others, Is.Empty);
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.False);
        }

        [Test]
        public void A_boss_that_comes_again_is_only_driven_off()
        {
            var first = Start(BossWave(), TestContent.Wave("plain", 1, 1), BossWave());
            HitTarget(3);
            var off = log.Of<BossDrivenOff>().Single();
            Assert.That((off.Player, off.Duck, off.DuckType, off.Points), Is.EqualTo((Me, first, "zeppelin", 50)));
            Assert.That(log.Of<DuckKilled>(), Is.Empty);
            Assert.That(log.Of<WaveEnded>().Single().Passed, Is.True);
            Assert.That(hunt.HitDuck(Me, gun, first, head: true), Is.False);

            hunt.Tick(2);
            hunt.Tick(0);
            hunt.HitDuck(Me, gun, Others[0]);
            hunt.Tick(2);
            hunt.Tick(0);
            Assert.That(Boss, Is.Not.EqualTo(first));
            HitTarget(3);
            Assert.That(log.Of<BossDrivenOff>(), Has.Count.EqualTo(1));
            Assert.That(log.Of<DuckKilled>().Last().DuckType, Is.EqualTo("zeppelin"));
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.True);
        }

        [Test]
        public void Points_for_driving_it_off_are_banked_with_the_level()
        {
            Start(BossWave(), BossWave());
            HitTarget(3);
            hunt.Tick(2);
            hunt.Tick(0);
            HitTarget(3);
            // The second one was more than two seconds later in the game, or the combo would double it.
            Assert.That(log.Of<LevelEnded>().Single().Points, Is.EqualTo(hunt.Progress.Points).And.GreaterThanOrEqualTo(100));
        }

        [Test]
        public void It_comes_down_in_one_piece_whatever_the_gun_and_nothing_tears_it_apart()
        {
            hunt = new Hunt(content, new SaveData { ownedItems = new[] { "cannon" } });
            var cannon = hunt.AddWeapon("cannon").Id;
            log = new EventLog(hunt.Events);
            var boss = Start(BossWave());
            hunt.HitDuck(Me, cannon, boss, head: true);
            Assert.That(log.Of<DuckKilled>().Single().Burst, Is.False);
            Assert.That(hunt.HitFallingDuck(Me, cannon, boss), Is.False);
            Assert.That(log.Of<DuckBlownUp>(), Is.Empty);
        }

        [Test]
        public void An_explosion_does_not_need_a_target()
        {
            var wave = BossWave();
            wave.duck = "bomb";
            var boss = Start(wave);
            hunt.Events.Subscribe<DuckExploded>(blast => hunt.BlastReached(blast, boss));
            hunt.Tick(1);
            hunt.HitDuck(Me, gun, log.Of<DuckSpawned>().Last().Duck);
            hunt.Tick(0.3);
            Assert.That(log.Of<DuckKilled>().Last().Duck, Is.EqualTo(boss));
        }

        [Test]
        public void With_every_gun_empty_it_flees_with_the_rest()
        {
            Start(BossWave(50));
            for (var shot = 0; shot < 5; shot++)
            {
                hunt.Reload(Me, gun);
                hunt.Fire(Me, gun);
                hunt.Tick(0.5);
            }

            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
            var came = Others.Length;
            hunt.Tick(100);
            Assert.That(Others, Has.Length.EqualTo(came));
        }

        [Test]
        public void Mistakes_with_a_boss_are_caught()
        {
            content.Levels[0].waves[0] = BossWave();
            Assert.That(ContentRules.Problems(content), Is.Empty);
            content.Levels[0].waves[0].passMark = 2;
            content.Levels[1].waves[0] = BossWave();
            content.Levels[1].waves[0].boss = "zepelin";
            content.Levels[2].waves[0] = BossWave();
            content.Duck("zeppelin").health = 100;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "level one wave 1: passMark must be left out, only the boss counts", "level one wave 1: too little ammo to reach the pass mark",
                "level two wave 1: there is no duck called 'zepelin'", "level three wave 1: too little ammo to reach the pass mark",
            }));
        }
    }
}
