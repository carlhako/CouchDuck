using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CouchDuck.Core.Achievements;
using CouchDuck.Core.Content;
using CouchDuck.Core.Critters;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Voice;
using CouchDuck.Core.Waves;
using CouchDuck.Core.Weapons;
using NUnit.Framework;

namespace CouchDuck.Tests
{
    public class ContentTests
    {
        static string Json(string file) => File.ReadAllText($"Assets/CouchDuck/Content/{file}.json");

        [Test]
        public void The_real_content_has_no_problems()
        {
            var content = TestContent.Real();
            Assert.That(ContentRules.Problems(content), Is.Empty);
        }

        [Test]
        public void Every_gun_has_all_its_upgrades()
        {
            var content = TestContent.Real();
            foreach (var weapon in content.Weapons)
                Assert.That(content.Upgrades.Where(u => u.weapon == weapon.id).Select(u => u.track), Is.EquivalentTo(UpgradeDef.Tracks), weapon.id);
            Assert.That(content.Weapons.Select(w => content.Special(w.id)), Has.All.Not.Null);
        }

        // Unity's JSON reader skips names it does not know, so a typo would otherwise go unnoticed.
        [TestCase("weapons", typeof(WeaponDef))]
        [TestCase("ducks", typeof(DuckDef), typeof(FlightDef), typeof(RangeDef), typeof(SwarmDef), typeof(SwarmShapeDef), typeof(HonkDef), typeof(HatchDef), typeof(DropDef))]
        [TestCase("controls", typeof(ControlsDef))]
        [TestCase("scoring", typeof(ScoringDef))]
        [TestCase("shop", typeof(ItemDef))]
        [TestCase("upgrades", typeof(UpgradeDef), typeof(StatChange))]
        [TestCase("specials", typeof(SpecialDef))]
        [TestCase("levels", typeof(LevelDef), typeof(WaveDef), typeof(ChallengeDef))]
        [TestCase("voice", typeof(VoiceDef), typeof(MomentDef), typeof(LineDef))]
        [TestCase("looks", typeof(LookDef))]
        [TestCase("achievements", typeof(AchievementDef))]
        [TestCase("critters", typeof(WildlifeDef), typeof(CritterDef), typeof(RangeDef))]
        public void Every_name_in_the_json_is_spelled_right(string file, params Type[] types)
        {
            var known = types.SelectMany(t => t.GetFields()).Select(f => f.Name).Append(file).Append("nightmares");
            var used = Regex.Matches(Json(file), "\"([^\"]*)\"\\s*:").Cast<Match>().Select(m => m.Groups[1].Value);
            Assert.That(used.Distinct().Except(known), Is.Empty);
        }

        [Test]
        public void Good_content_passes() => Assert.That(ContentRules.Problems(TestContent.Make()), Is.Empty);

        [Test]
        public void An_impossible_pass_mark_is_caught() =>
            AssertWaveProblem(TestContent.Wave("plain", 2, 3), "passMark is above the duck count");

        [Test]
        public void A_forgotten_group_size_is_caught()
        {
            var wave = TestContent.Wave("plain", 2, 1);
            wave.groupSize = 0;
            AssertWaveProblem(wave, "groupSize must be above 0");
        }

        [Test]
        public void A_misspelled_duck_is_caught() =>
            AssertWaveProblem(TestContent.Wave("plian", 2, 1), "there is no duck called 'plian'");

        // All guns together can kill two tough ducks: five rounds of one damage, and one of nine.
        [Test]
        public void Too_little_ammo_is_caught() =>
            AssertWaveProblem(TestContent.Wave("tough", 5, 3), "too little ammo to reach the pass mark");

        [Test]
        public void A_misspelled_kill_is_caught()
        {
            var content = TestContent.Make();
            content.Weapon("gun").kill = "brust";
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "weapon gun: kill must be drop or burst" }));
        }

        [Test]
        public void A_gun_that_shoots_nothing_is_caught()
        {
            var content = TestContent.Make();
            content.Weapon("gun").pellets = 0;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "weapon gun: pellets must be above 0" }));
        }

        [Test]
        public void A_scope_that_makes_things_smaller_is_caught()
        {
            var content = TestContent.Make();
            content.Weapon("gun").zoom = 0.5f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "weapon gun: zoom must be 0 for no scope, or from 1 to 20" }));
        }

        [Test]
        public void More_ammo_than_the_counter_can_show_is_caught()
        {
            var content = TestContent.Make();
            content.Weapon("gun").ammoPerWave = 103;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "weapon gun: magazine and spare rounds must each stay below 100, the counter has two digits" }));
        }

        [Test]
        public void A_duck_that_would_fly_behind_the_couch_is_caught()
        {
            var content = TestContent.Make();
            content.Duck("plain").flight.sideDegrees.max = 120f;
            Assert.That(ContentRules.Problems(content), Has.Some.Contains("duck plain: sideDegrees"));
        }

        [Test]
        public void A_duck_that_flees_slower_than_it_flies_is_caught()
        {
            var content = TestContent.Make();
            content.Duck("plain").flight.fleeSpeed = 5f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "duck plain: fleeSpeed must be above speed" }));
        }

        [Test]
        public void A_duck_that_forgets_to_shrink_away_is_caught()
        {
            var content = TestContent.Make();
            content.Duck("plain").flight.shrinkDistance = 0f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "duck plain: shrinkDistance must be above 0" }));
        }

        [Test]
        public void A_zigzag_without_a_length_or_into_the_ground_is_caught()
        {
            var content = TestContent.Make();
            content.Duck("plain").flight.zigzagHeight = 1f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
            {
                "duck plain: zigzagLength must be above 0 for a duck that zigzags", "duck plain: zigzagHeight takes it below 1 metre",
            }));
        }

        // With as much help as for the rest of the duck, nearly every hit would be a headshot.
        [Test]
        public void Too_much_help_with_headshots_is_caught()
        {
            var content = TestContent.Make();
            content.Controls.headHelpRadius = 0.3f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "controls: headHelpRadius must be from 0 to aimHelpRadius" }));
        }

        [Test]
        public void A_misspelled_look_is_caught()
        {
            var content = TestContent.Make();
            content.Level("two").look = "dya";
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { "level two: there is no look called 'dya'" }));
        }

        [Test]
        public void A_look_with_a_broken_colour_or_too_much_lightning_is_caught()
        {
            var content = TestContent.Make();
            content.Look("day").haze = "#12345";
            content.Look("day").lightningSeconds = 1f;
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[]
                { "look day: '#12345' is not a colour like #ff8800", "look day: lightningSeconds must be 0 for none, or at least 6" }));
        }

        [Test]
        public void Asking_for_something_that_does_not_exist_names_it()
        {
            var error = Assert.Throws<KeyNotFoundException>(() => TestContent.Make().Weapon("banana"));
            Assert.That(error.Message, Does.Contain("banana"));
        }

        static void AssertWaveProblem(WaveDef wave, string expected)
        {
            var good = TestContent.Make();
            var levels = new[] { new LevelDef { id = "bad", name = "Bad", look = "day", waves = new[] { wave } } };
            var content = new GameContent(good.Weapons.ToArray(), good.Ducks.ToArray(), levels, good.Scoring, good.Shop.ToArray(), good.Controls,
                good.Upgrades.ToArray(), good.Specials.ToArray(), good.Looks.ToArray());
            Assert.That(ContentRules.Problems(content), Is.EqualTo(new[] { $"level bad wave 1: {expected}" }));
        }
    }
}
