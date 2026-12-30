using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Waves;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>
    /// A boss that is a swarm. Here it is the cloud: 14 birds that has to lose 10, with two guides that lead it. It breaks apart for 3 seconds
    /// or 5 birds. A bullet takes 3 of them then, a pellet 2. It changes shape every 6 seconds.
    /// </summary>
    public class SwarmTests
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
            Begin(new SaveData());
        }

        void Begin(SaveData save)
        {
            hunt = new Hunt(content, save);
            gun = hunt.AddWeapon("gun").Id;
            log = new EventLog(hunt.Events);
        }

        static WaveDef CloudWave()
        {
            // The others take their time, so they stay out of these tests.
            var wave = TestContent.Wave("plain", 1, 0);
            (wave.boss, wave.secondsBetweenGroups) = ("cloud", 1000f);
            return wave;
        }

        int Start(params WaveDef[] waves)
        {
            hunt.StartLevel(TestContent.Level(waves.Length > 0 ? waves : new[] { CloudWave() }), 1);
            hunt.Tick(0);
            return Cloud;
        }

        int Cloud => log.Of<DuckSpawned>().Last(d => d.DuckType == "cloud").Duck;
        int[] Guides => log.Of<DuckSpawned>().Where(d => d.Leads).Select(d => d.Duck).ToArray();
        int Left => log.Of<DuckHit>().Last(h => h.DuckType == "cloud").HealthLeft;

        /// <summary>Hits it this often, each time with another shot.</summary>
        void Shoot(int times)
        {
            for (var i = 0; i < times; i++)
            {
                hunt.HitDuck(Me, gun, Cloud);
                hunt.Tick(0.01);
            }
        }

        [Test]
        public void It_comes_up_in_a_shape_with_its_leaders()
        {
            var cloud = Start();
            Assert.That(log.Of<SwarmFormed>().Single().Duck, Is.EqualTo(cloud));
            Assert.That(log.Of<DuckSpawned>().Select(d => (d.DuckType, d.From, d.Leads)),
                Is.EqualTo(new[] { ("cloud", -1, false), ("guide", cloud, true), ("guide", cloud, true) }));
        }

        [Test]
        public void It_takes_turns_with_its_shapes_and_keeps_its_leaders()
        {
            Start();
            hunt.Tick(5.9);
            Assert.That(log.Of<SwarmFormed>(), Has.Count.EqualTo(1));
            hunt.Tick(0.2);
            hunt.Tick(6);
            var shapes = log.Of<SwarmFormed>().Select(f => f.Shape).ToArray();
            Assert.That(shapes, Is.EqualTo(new[] { "box", "line", "box" }).Or.EqualTo(new[] { "line", "box", "line" }));
            Assert.That(Guides, Has.Length.EqualTo(2));
        }

        [Test]
        public void Together_a_shot_takes_one_bird_however_many_pellets_it_has()
        {
            Start();
            for (var pellet = 0; pellet < 8; pellet++) Assert.That(hunt.HitDuck(Me, gun, Cloud, head: true), Is.True);
            Assert.That(log.Of<DuckHit>().Select(h => (h.HealthLeft, h.Head)), Is.EqualTo(new[] { (9, false) }));
            hunt.Tick(0.01);
            Shoot(2);
            Assert.That(Left, Is.EqualTo(7));
        }

        [Test]
        public void Without_a_leader_it_breaks_apart_and_a_bullet_takes_a_lot()
        {
            var cloud = Start();
            hunt.HitDuck(Me, gun, Guides[0]);
            var broke = log.Of<SwarmBroke>().Single();
            Assert.That((broke.Player, broke.Duck, broke.Seconds), Is.EqualTo((Me, cloud, 3f)));
            Assert.That(log.Order.Last(), Is.EqualTo(typeof(SwarmBroke)), "after the DuckKilled of the leader");
            hunt.Tick(0.1);
            hunt.HitDuck(Me, gun, cloud);
            Assert.That(Left, Is.EqualTo(7));
        }

        [Test]
        public void While_it_is_apart_every_pellet_counts()
        {
            content.Weapon("gun").pellets = 2;
            Begin(new SaveData());
            Start();
            hunt.HitDuck(Me, gun, Guides[0]);
            hunt.HitDuck(Me, gun, Cloud);
            hunt.HitDuck(Me, gun, Cloud);
            Assert.That(Left, Is.EqualTo(6));
        }

        [Test]
        public void It_closes_up_after_a_while_with_a_new_leader()
        {
            Start();
            hunt.HitDuck(Me, gun, Guides[0]);
            hunt.Tick(2.9);
            Assert.That(log.Of<SwarmFormed>(), Has.Count.EqualTo(1));
            hunt.Tick(0.2);
            Assert.That(log.Of<SwarmFormed>(), Has.Count.EqualTo(2));
            Assert.That(Guides, Has.Length.EqualTo(3));
            Shoot(1);
            Assert.That(Left, Is.EqualTo(9));
        }

        [Test]
        public void One_break_costs_it_only_so_many_birds_and_then_it_closes_up_at_once()
        {
            Start();
            hunt.HitDuck(Me, gun, Guides[0]);
            for (var i = 0; i < 9; i++) hunt.HitDuck(Me, gun, Cloud);
            Assert.That(Left, Is.EqualTo(5));
            hunt.Tick(0.01);
            Assert.That(log.Of<SwarmFormed>(), Has.Count.EqualTo(2));
        }

        [Test]
        public void Another_leader_pays_while_it_is_apart_but_does_not_keep_it_apart()
        {
            Start();
            hunt.HitDuck(Me, gun, Guides[0]);
            hunt.Tick(2);
            hunt.HitDuck(Me, gun, Guides[1]);
            Assert.That(log.Of<DuckKilled>(), Has.Count.EqualTo(2));
            Assert.That(log.Of<SwarmBroke>(), Has.Count.EqualTo(1));
            hunt.Tick(1.1);
            Assert.That(log.Of<SwarmFormed>(), Has.Count.EqualTo(2));
            Assert.That(Guides, Has.Length.EqualTo(4));
        }

        [Test]
        public void It_is_beaten_once_it_lost_enough_and_its_leaders_are_ordinary_ducks_then()
        {
            Start();
            Shoot(10);
            var kill = log.Of<DuckKilled>().Single();
            Assert.That((kill.DuckType, kill.Points, kill.Burst, kill.Counts), Is.EqualTo(("cloud", 200, true, true)));
            hunt.Tick(20);
            Assert.That(log.Of<SwarmFormed>(), Has.Count.EqualTo(1), "no more shapes");
            Assert.That(log.Of<WaveEnded>(), Is.Empty);

            hunt.HitDuck(Me, gun, Guides[0]);
            Assert.That(log.Of<SwarmBroke>(), Is.Empty);
            hunt.DuckGotAway(Guides[1]);
            Assert.That(log.Of<LevelEnded>().Single().Passed, Is.True);
        }

        [Test]
        public void It_can_be_driven_off_first_like_any_boss()
        {
            Start(CloudWave(), CloudWave());
            Shoot(10);
            Assert.That(log.Of<BossDrivenOff>().Single().Points, Is.EqualTo(200));
            Assert.That(log.Of<DuckKilled>(), Is.Empty);
        }

        [Test]
        public void One_that_flees_forms_no_more_shapes()
        {
            Start();
            for (var shot = 0; shot < 5; shot++)
            {
                hunt.Reload(Me, gun);
                hunt.Fire(Me, gun);
                hunt.Tick(0.5);
            }

            Assert.That(log.Of<DucksFled>(), Has.Count.EqualTo(1));
            hunt.Tick(100);
            Assert.That(log.Of<SwarmFormed>(), Has.Count.EqualTo(1));
        }

        [Test]
        public void A_leader_that_flies_away_gets_replaced_and_breaks_nothing()
        {
            Start();
            var before = Guides.Length;
            foreach (var guide in Guides) hunt.DuckGotAway(guide);
            Assert.That(log.Of<SwarmBroke>(), Is.Empty);
            hunt.Tick(content.Duck("cloud").swarm.shapeSeconds);
            Assert.That(Guides, Has.Length.EqualTo(2 * before));
        }

        [Test]
        public void A_special_goes_off_once_a_shot_and_reaches_neither_the_swarm_nor_a_leader()
        {
            Begin(new SaveData { specials = new[] { "gun" } });
            var cloud = Start();
            hunt.HitDuck(Me, gun, cloud);
            hunt.HitDuck(Me, gun, cloud);
            Assert.That(log.Of<SpecialWentOff>().Select(s => s.Duck), Is.EqualTo(new[] { cloud }));
            Assert.That(hunt.SpecialReached(Me, gun, cloud), Is.False);
            Assert.That(hunt.SpecialReached(Me, gun, Guides[0]), Is.False);
            Assert.That(log.Of<DuckKilled>(), Is.Empty);
        }

        [Test]
        public void An_explosion_does_not_reach_a_leader_either()
        {
            var wave = CloudWave();
            (wave.duck, wave.secondsBetweenGroups) = ("bomb", 1f);
            var cloud = Start(wave);
            var reached = false;
            hunt.Events.Subscribe<DuckExploded>(blast => reached = hunt.BlastReached(blast, cloud) || hunt.BlastReached(blast, Guides[0]));
            hunt.Tick(1);
            hunt.HitDuck(Me, gun, log.Of<DuckSpawned>().Last().Duck);
            Assert.That(log.Of<DuckExploded>(), Has.Count.EqualTo(1));
            Assert.That(reached, Is.False);
        }

        [Test]
        public void Mistakes_with_a_swarm_are_caught()
        {
            content.Levels[0].waves[0] = CloudWave();
            Assert.That(ContentRules.Problems(content), Is.Empty);
            var swarm = content.Duck("cloud").swarm;
            // Two breaks of one round for the leader and two for the crowd, that is all six rounds there are. Now it is three breaks.
            content.Duck("cloud").health = 11;
            swarm.leader = "gide";
            swarm.shapes[0].rows[0] = "###";
            swarm.shapes[1].rows[0] = "@#######";
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "duck cloud: there is no duck called 'gide' that can lead it", "duck cloud: the rows of the box must all be as long",
                "duck cloud: the line needs a place for each of its 2 leaders", "level one wave 1: too little ammo to reach the pass mark",
            }));
        }
    }
}
