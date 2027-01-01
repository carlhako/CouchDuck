using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Voice;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    /// <summary>Every line takes 2 seconds here.</summary>
    public class VoiceTests
    {
        static readonly PlayerId Me = PlayerId.First;
        static readonly PlayerId You = new PlayerId(1);

        static MomentDef Moment(string on, string about = null, int rank = 1, float chance = 1f, float wait = 0f, float rest = 0f, int lines = 1) => new MomentDef
        {
            on = on, about = about, rank = rank, chance = chance, wait = wait, rest = rest,
            lines = Enumerable.Range(1, lines).Select(i => new LineDef { id = $"{on}{about}{i}", text = "Quack!" }).ToArray(),
        };

        static Speaker Speaker(params MomentDef[] moments) => new Speaker(new VoiceDef { patience = 1f, moments = moments }, _ => 2f, 1);

        [Test]
        public void He_never_says_two_things_at_once()
        {
            var speaker = Speaker(Moment("a"), Moment("b"));
            speaker.Happened("a");
            Assert.That(speaker.Tick(0.1).id, Is.EqualTo("a1"));
            Assert.That(speaker.Tick(1.5), Is.Null);
            speaker.Happened("b");
            Assert.That(speaker.Tick(0.1), Is.Null);
            Assert.That(speaker.Tick(0.5).id, Is.EqualTo("b1"));
        }

        [Test]
        public void A_line_that_waited_too_long_is_not_said_any_more()
        {
            var speaker = Speaker(Moment("a"), Moment("b"));
            speaker.Happened("a");
            speaker.Tick(0.1);
            speaker.Happened("b");
            Assert.That(speaker.Tick(1.5), Is.Null);
            Assert.That(speaker.Tick(5), Is.Null);
        }

        [Test]
        public void The_more_important_thing_gets_said()
        {
            var speaker = Speaker(Moment("big", rank: 2, wait: 1f), Moment("small", rank: 1));
            speaker.Happened("small");
            speaker.Happened("big");
            speaker.Happened("small");
            Assert.That(speaker.Tick(0.5), Is.Null);
            Assert.That(speaker.Tick(0.6).id, Is.EqualTo("big1"));
        }

        [Test]
        public void Small_talk_needs_a_rest_first()
        {
            var speaker = Speaker(Moment("a", rest: 5f));
            speaker.Happened("a");
            Assert.That(speaker.Tick(0.1), Is.Not.Null);
            speaker.Tick(6);
            speaker.Happened("a");
            Assert.That(speaker.Tick(0.1), Is.Null);
            speaker.Tick(1);
            speaker.Happened("a");
            Assert.That(speaker.Tick(0.1), Is.Not.Null);
        }

        [Test]
        public void He_says_everything_once_before_he_repeats_himself()
        {
            var speaker = Speaker(Moment("a", lines: 4));
            var said = new List<string>();
            for (var i = 0; i < 40; i++)
            {
                speaker.Happened("a");
                said.Add(speaker.Tick(3).id);
            }

            Assert.That(said.Take(4), Is.Unique);
            Assert.That(said.Zip(said.Skip(1), (one, next) => one == next), Has.None.True);
            Assert.That(said.GroupBy(id => id).Select(g => g.Count()), Has.All.InRange(7, 13));
        }

        [Test]
        public void Lines_about_one_thing_come_together_with_those_that_always_fit()
        {
            var speaker = Speaker(Moment("a"), Moment("a", "duck"), Moment("a", "goose"));
            var said = new HashSet<string>();
            for (var i = 0; i < 20; i++)
            {
                speaker.Happened("a", "duck");
                said.Add(speaker.Tick(3).id);
            }

            Assert.That(said, Is.EquivalentTo(new[] { "a1", "aduck1" }));
        }

        [Test]
        public void He_is_quiet_about_things_he_has_no_line_for()
        {
            var speaker = Speaker(Moment("a", "duck"));
            speaker.Happened("a", "goose");
            speaker.Happened("b");
            Assert.That(speaker.Tick(3), Is.Null);
        }

        Hunt hunt;
        EventLog log;
        Announcer announcer;
        int gun;

        // Always says something, and right away.
        void Play(params MomentDef[] moments)
        {
            var plain = TestContent.Make();
            var content = new GameContent(plain.Weapons.ToArray(), plain.Ducks.ToArray(), plain.Levels.ToArray(), plain.Scoring, plain.Shop.ToArray(),
                plain.Controls, plain.Upgrades.ToArray(), plain.Specials.ToArray(), plain.Looks.ToArray(), voice: new VoiceDef { moments = moments });
            hunt = new Hunt(content, new SaveData());
            gun = hunt.AddWeapon("gun").Id;
            log = new EventLog(hunt.Events);
            announcer = new Announcer(content, hunt.Events, _ => 0f, 1);
        }

        string Said() => announcer.Tick(1)?.id;

        int[] AllUp(params Core.Waves.WaveDef[] waves)
        {
            hunt.StartLevel(TestContent.Level(waves), 1);
            return Up();
        }

        int[] Up()
        {
            log.Clear();
            hunt.Tick(100);
            return log.Of<DuckSpawned>().Select(d => d.Duck).ToArray();
        }

        void Shoot(PlayerId player, params int[] ducks)
        {
            hunt.Tick(1);
            if (!hunt.Fire(player, gun))
            {
                hunt.Reload(player, gun);
                Assert.That(hunt.Fire(player, gun), Is.True);
            }

            foreach (var duck in ducks) hunt.HitDuck(player, gun, duck);
        }

        [Test]
        public void He_grumbles_when_the_game_starts()
        {
            Play(Moment("start"));
            Assert.That(Said(), Is.EqualTo("start1"));
            Assert.That(Said(), Is.Null);
        }

        [Test]
        public void A_streak_goes_on_until_a_shot_misses()
        {
            Play();
            var ducks = AllUp(TestContent.Wave("plain", 5, 5));
            Shoot(Me, ducks[0], ducks[1]);
            Shoot(Me, ducks[2]);
            Shoot(Me);
            Shoot(Me, ducks[3]);
            Assert.That(log.Of<KillStreak>().Select(s => s.Kills), Is.EqualTo(new[] { 1, 2, 3, 1 }));
        }

        [Test]
        public void Everyone_has_their_own_streak()
        {
            Play();
            var ducks = AllUp(TestContent.Wave("plain", 5, 5));
            Shoot(Me, ducks[0]);
            Shoot(You, ducks[1]);
            Shoot(You);
            Shoot(Me, ducks[2]);
            Assert.That(log.Of<KillStreak>().Select(s => (s.Player, s.Kills)), Is.EqualTo(new[] { (Me, 1), (You, 1), (Me, 2) }));
        }

        [Test]
        public void He_calls_out_streaks_and_headshots()
        {
            Play(Moment("streak", "2"), Moment("headshot", rank: 0));
            var ducks = AllUp(TestContent.Wave("plain", 4, 4));
            Shoot(Me, ducks[0]);
            Assert.That(Said(), Is.Null);
            Shoot(Me, ducks[1]);
            Assert.That(Said(), Is.EqualTo("streak21"));
            hunt.Tick(1);
            hunt.Fire(Me, gun);
            hunt.HitDuck(Me, gun, ducks[2], head: true);
            Assert.That(Said(), Is.EqualTo("headshot1"));
        }

        [Test]
        public void He_swears_when_nothing_hits()
        {
            Play(Moment("misses", "2"));
            var ducks = AllUp(TestContent.Wave("plain", 4, 4));
            Shoot(Me);
            Shoot(Me, ducks[0]);
            Shoot(Me);
            Shoot(Me);
            Assert.That(Said(), Is.Null);
            Shoot(Me);
            Assert.That(Said(), Is.EqualTo("misses21"));
        }

        [Test]
        public void He_has_something_to_say_about_how_a_level_went()
        {
            Play(Moment("level"), Moment("pass"), Moment("perfect"), Moment("fail"), Moment("level_pass", rank: 2));
            var ducks = AllUp(TestContent.Wave("plain", 2, 1), TestContent.Wave("plain", 1, 1), TestContent.Wave("plain", 1, 1));
            Assert.That(Said(), Is.EqualTo("level1"));
            hunt.HitDuck(Me, gun, ducks[0]);
            hunt.DuckGotAway(ducks[1]);
            Assert.That(Said(), Is.EqualTo("pass1"));
            Up();
            hunt.HitDuck(Me, gun, Up()[0]);
            Assert.That(Said(), Is.EqualTo("perfect1"));
            Up();
            hunt.HitDuck(Me, gun, Up()[0]);
            Assert.That(Said(), Is.EqualTo("level_pass1"));

            hunt.DuckGotAway(AllUp(TestContent.Wave("plain", 1, 1))[0]);
            Assert.That(Said(), Is.EqualTo("fail1"));
        }

        [Test]
        public void He_greets_a_gun_only_when_it_is_another_kind()
        {
            Play(Moment("taken", "gun"), Moment("taken", "cannon"));
            var (twin, cannon) = (hunt.AddWeapon("gun").Id, hunt.AddWeapon("cannon").Id);
            string Take(PlayerId player, int weapon)
            {
                hunt.PickUp(player, weapon);
                hunt.PutAway(weapon);
                return Said();
            }

            Assert.That(new[] { Take(Me, gun), Take(Me, gun), Take(Me, twin), Take(Me, cannon), Take(You, cannon), Take(Me, gun) },
                Is.EqualTo(new[] { "takengun1", null, null, "takencannon1", "takencannon1", "takengun1" }));
        }

        static Core.Waves.WaveDef Boss()
        {
            var wave = TestContent.Wave("plain", 0, 0);
            wave.boss = "zeppelin";
            return wave;
        }

        [Test]
        public void He_knows_every_part_of_a_boss_fight()
        {
            Play(new[] { "boss_up", "boss_back", "boss_hurt", "boss_flees", "boss_beaten", "boss_lost" }.Select(on => Moment(on, "zeppelin")).ToArray());
            var said = new List<string>();
            void Hit(int boss, int times)
            {
                for (var i = 0; i < times; i++)
                {
                    hunt.HitDuck(Me, gun, boss, head: true);
                    said.Add(Said());
                }
            }

            var first = AllUp(Boss(), Boss())[0];
            said.Add(Said());
            Hit(first, 3);
            hunt.Tick(3);
            var second = Up().Concat(Up()).First();
            said.Add(Said());
            Hit(second, 3);
            Assert.That(said, Is.EqualTo(new[]
            {
                "boss_upzeppelin1", "boss_hurtzeppelin1", "boss_hurtzeppelin1", "boss_fleeszeppelin1",
                "boss_backzeppelin1", "boss_hurtzeppelin1", "boss_hurtzeppelin1", "boss_beatenzeppelin1",
            }));

            hunt.DuckGotAway(AllUp(Boss())[0]);
            Assert.That(Said(), Is.EqualTo("boss_lostzeppelin1"));
        }

        [Test]
        public void There_is_a_line_for_every_moment_every_boss_and_every_gun()
        {
            var content = TestContent.Real();
            Assert.That(content.Voice.moments.Select(m => m.on).Distinct(), Is.EquivalentTo(MomentDef.All));
            foreach (var boss in content.Levels.SelectMany(l => l.waves).Where(w => w.HasBoss).Select(w => w.boss).Distinct())
                foreach (var on in new[] { MomentDef.BossUp, MomentDef.BossBack, MomentDef.BossFlees, MomentDef.BossBeaten, MomentDef.BossLost })
                    Assert.That(content.Voice.moments.Any(m => m.on == on && m.about == boss), $"{on} {boss}");
            foreach (var gun in content.Weapons)
                foreach (var on in new[] { MomentDef.Bought, MomentDef.Taken })
                    Assert.That(content.Voice.moments.Any(m => m.on == on && m.about == gun.id), $"{on} {gun.id}");
        }

        [Test]
        public void Mistakes_in_the_voice_are_caught()
        {
            var content = TestContent.Make();
            content = new GameContent(content.Weapons.ToArray(), content.Ducks.ToArray(), content.Levels.ToArray(), content.Scoring, content.Shop.ToArray(),
                content.Controls, content.Upgrades.ToArray(), content.Specials.ToArray(), content.Looks.ToArray(),
                voice: new VoiceDef { moments = new[] { Moment("sneeze"), Moment("streak"), Moment("bought", "spoon"), Moment("fail", chance: 2f) } });
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "voice sneeze: there is no such moment", "voice streak: '' never comes with this moment",
                "voice bought spoon: 'spoon' never comes with this moment", "voice fail: chance must be above 0 and at most 1",
            }));
        }
    }
}
