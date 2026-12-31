using System.Collections.Generic;
using System.Linq;
using CouchDuck.Game.Tv;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine;

namespace CouchDuck.Tests
{
    public class TvHealthTests
    {
        readonly List<string> news = new List<string>();
        TvHealth health;

        [SetUp]
        public void SetUp()
        {
            news.Clear();
            health = new TvHealth();
        }

        TvCure[] Look(string looks) => looks.Select(look =>
        {
            var cure = health.Look(look == 'T', out var said);
            if (said != null) news.Add(said);
            return cure;
        }).ToArray();

        [Test]
        public void A_healthy_tv_is_left_alone_and_said_once()
        {
            Assert.That(Look("TTTT"), Has.All.EqualTo(TvCure.None));
            Assert.That(news, Is.EqualTo(new[] { "the TV has text" }));
        }

        [Test]
        public void One_empty_look_means_nothing()
        {
            Assert.That(Look("T-T-T"), Has.All.EqualTo(TvCure.None));
            Assert.That(news, Has.Count.EqualTo(1));
        }

        [Test]
        public void It_tries_everything_once_and_then_gives_up()
        {
            Assert.That(Look("------------").Where(cure => cure != TvCure.None), Is.EqualTo(new[] { TvCure.NewPage, TvCure.NewScreen, TvCure.NewFont }));
            Assert.That(news, Has.Count.EqualTo(4));
            Assert.That(news.Last(), Is.EqualTo("the TV is still empty, nothing helped"));
        }

        [Test]
        public void The_log_says_what_helped_and_the_next_time_starts_over()
        {
            Look("----T");
            Assert.That(news.Last(), Is.EqualTo("the TV has text again, after NewScreen"));
            Assert.That(Look("--").Last(), Is.EqualTo(TvCure.NewPage));
        }

        [Test]
        public void Letters_are_bright_and_the_page_is_not()
        {
            var pixels = new NativeArray<Color32>(100, Allocator.Temp);
            for (var i = 0; i < pixels.Length; i++) pixels[i] = new Color32(18, 34, 38, 255);
            Assert.That(TvWatch.HasText(pixels), Is.False);
            for (var i = 0; i < 10; i++) pixels[i * 7] = new Color32(235, 240, 220, 255);
            Assert.That(TvWatch.HasText(pixels), Is.True);
        }
    }
}
