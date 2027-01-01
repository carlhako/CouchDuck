using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Waves;

namespace CouchDuck.Game.Tv
{
    /// <summary>Writes the pages about levels: the list, what one asks for, and how it went. Nightmares have a list of their own, one button away.</summary>
    public sealed class TvLevels
    {
        readonly Hunt hunt;
        readonly GameContent content;
        // The look of the levels on the list. Null until you picked one or played.
        string chapter;
        bool nightmares;

        public Action<string> Play = _ => { };
        public Action OpenLevels = () => { };
        /// <summary>Shows what you can get in this level, before it starts.</summary>
        public Action<string> OpenLevel = _ => { };
        public Action OpenShop = () => { };
        public Action OpenGuns = () => { };
        public Action OpenUpgrades = () => { };
        public Action OpenStats = () => { };

        public TvLevels(Hunt hunt, GameContent content) => (this.hunt, this.content) = (hunt, content);

        /// <summary>One chapter at a time, because all levels together would need tiny buttons.</summary>
        public TvPage Levels()
        {
            chapter ??= (content.Levels.FirstOrDefault(l => hunt.IsOpen(l.id) && !hunt.Progress.HasPassed(l.id)) ?? content.Levels.Last()).look;
            var chapters = (nightmares ? content.Nightmares : content.Levels).GroupBy(l => l.look).ToList();
            var page = new TvPage
            {
                Title = !nightmares ? "Pick a level" : NightmaresOpen(chapter) ? "Pick a nightmare" : "Beat the boss first",
                Corner = TvGuns.Bank(hunt), Nightmare = nightmares, Tab = chapters.FindIndex(c => c.Key == chapter),
            };
            if (chapters.Count > 1)
                foreach (var one in chapters)
                    page.Tabs.Add(new TvChoice(content.Look(one.Key).name, Passed(one), () => Open(one.Key, nightmares)));

            foreach (var level in chapters[page.Tab])
            {
                var open = hunt.IsOpen(level.id);
                var passed = hunt.Progress.HasPassed(level.id);
                // The first star already says that you passed.
                var note = passed ? "" : open ? "New" : "Locked";
                if (level.HasBoss) note = passed ? "Boss" : $"Boss, {note.ToLowerInvariant()}";
                page.Choices.Add(new TvChoice($"{Number(level)}. {level.name}", note, open ? () => OpenLevel(level.id) : (Action)null,
                    stars: passed ? TvStars.Of(hunt, level) : null));
            }

            if (nightmares) page.Choices.Add(new TvChoice("Wake up", "Normal levels", () => Open(chapter, false)));
            else if (content.Nightmares.Any(l => l.look == chapter))
                page.Choices.Add(NightmaresOpen(chapter)
                    ? new TvChoice("Nightmare", Passed(content.Nightmares.Where(l => l.look == chapter).ToList()), () => Open(chapter, true))
                    : new TvChoice("Nightmare", "Beat the boss", null));

            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            page.Links.Add(new TvChoice("Upgrades", "", OpenUpgrades));
            page.Links.Add(new TvChoice("Guns", "", OpenGuns));
            page.Links.Add(new TvChoice("Stats", "", OpenStats));
            return page;
        }

        void Open(string look, bool asNightmares)
        {
            (chapter, nightmares) = (look, asNightmares);
            OpenLevels();
        }

        // They all open together.
        bool NightmaresOpen(string look) => content.Nightmares.Any(l => l.look == look && hunt.IsOpen(l.id));

        string Passed(IEnumerable<LevelDef> levels) => $"{levels.Count(l => hunt.Progress.HasPassed(l.id))}/{levels.Count()}";

        // A nightmare has the number of the level it comes from.
        int Number(LevelDef level) => content.Levels.ToList().FindIndex(l => l.id == (level.IsNightmare ? level.nightmareOf : level.id)) + 1;

        /// <summary>The stars of one level and how to get them, with the button that starts it.</summary>
        public TvPage Level(string id)
        {
            var level = content.Level(id);
            (chapter, nightmares) = (level.look, level.IsNightmare);
            var page = new TvPage { Title = $"{Number(level)}. {level.name}", Corner = TvGuns.Bank(hunt), Stars = TvStars.Of(hunt, level), Nightmare = nightmares };
            if (nightmares) page.Title = $"Nightmare {page.Title}";
            page.Table.AddRange(TvStars.Rows(hunt, level));
            page.Links.Add(new TvChoice("Play", "", () => Play(id)));
            page.Links.Add(new TvChoice("Guns", "", OpenGuns));
            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            return page;
        }

        /// <param name="earned">New achievements since the level began.</param>
        /// <param name="stars">New stars for this level, without the one for passing.</param>
        public TvPage Result(LevelEnded ended, WaveEnded lastWave, int waveNumber, IReadOnlyCollection<string> earned, IReadOnlyCollection<Star> stars)
        {
            var aim = TvRecords.Line(hunt.Shots.Level, ducks: true);
            var level = content.Level(ended.Level);
            var page = new TvPage
            {
                Title = level.name,
                Corner = TvGuns.Bank(hunt),
                Nightmare = level.IsNightmare,
                Headline = ended.Passed ? "Level passed!" : "You failed",
                Detail = ended.Passed
                    ? $"+{ended.Points:N0} points in the bank"
                    : $"Wave {waveNumber}: {WhyFailed(lastWave)}\n{ended.Points:N0} points lost",
                Footer = TvRecords.News(content, earned),
            };

            if (aim != "") page.Detail += $"\n{aim}";
            if (ended.Passed)
            {
                page.Stars = TvStars.Of(hunt, level);
                // Only two lines fit, and the stars above already show which ones you have.
                var opened = Opened(ended, level);
                page.Footer = string.Join("\n", new[] { opened != "" ? opened : TvStars.News(hunt, content, level.id, stars), page.Footer }.Where(line => line != ""));
            }

            var next = (level.IsNightmare ? content.Nightmares : content.Levels).SkipWhile(l => l.id != level.id).Skip(1).FirstOrDefault(l => ended.Passed && hunt.IsOpen(l.id));
            // The list opens where you go on.
            (chapter, nightmares) = ((next ?? level).look, level.IsNightmare);
            if (next != null) page.Links.Add(new TvChoice("Next level", "", () => OpenLevel(next.id)));
            page.Links.Add(new TvChoice(ended.Passed ? "Play again" : "Try again", "", () => Play(level.id)));
            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            return page;
        }

        // The list goes on with the next chapter, so this has to say where they are.
        string Opened(LevelEnded ended, LevelDef level) =>
            ended.FirstPass && !level.IsNightmare && level == content.Levels.Last(l => l.look == level.look) && NightmaresOpen(level.look)
                ? $"Unlocked: the nightmares of {content.Look(level.look).name}" : "";

        static string WhyFailed(WaveEnded wave) => wave.Boss != null ? "it got away"
            : $"{wave.Killed} {(wave.Killed == 1 ? "duck" : "ducks")}, you needed {wave.PassMark}";
    }
}
