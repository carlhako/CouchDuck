using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Stats;

namespace CouchDuck.Game.Tv
{
    /// <summary>Writes the pages about how well you shoot, and what you achieved.</summary>
    public sealed class TvRecords
    {
        // More names than this do not fit in one line.
        const int MostNames = 3;

        readonly Hunt hunt;
        readonly GameContent content;
        // The group of achievements you look at. Null until you picked one.
        string group;

        public Action OpenLevels = () => { };
        public Action OpenStats = () => { };
        public Action OpenAchievements = () => { };

        public TvRecords(Hunt hunt, GameContent content) => (this.hunt, this.content) = (hunt, content);

        /// <summary>One line for each kind of gun this player owns or ever used, and one for all of them together.</summary>
        public TvPage Stats(PlayerId player)
        {
            var stats = hunt.Progress.Shots;
            var page = new TvPage { Title = "Your aim", Corner = $"{stats.Total(player).Percent}% hit" };
            page.Table.Add(new TvRow(TvRowLook.Header, "", "Shots", "Hit", "Ducks", "Heads"));
            foreach (var weapon in content.Weapons)
                if (stats.Of(player, weapon.id).Shots > 0 || content.Shop.Any(i => i.weapon == weapon.id && hunt.Owns(i.id)))
                    page.Table.Add(Row(TvRowLook.Plain, TvPages.KindName(content, weapon.id), stats.Of(player, weapon.id)));
            page.Table.Add(Row(TvRowLook.Bright, "All guns", stats.Total(player)));

            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            page.Links.Add(new TvChoice("Achievements", "", OpenAchievements));
            return page;
        }

        static TvRow Row(TvRowLook look, string name, ShotTally aim) =>
            new TvRow(look, name, $"{aim.Shots:N0}", aim.Shots == 0 ? "-" : $"{aim.Percent}%", $"{aim.Kills:N0}", $"{aim.Headshots:N0}");

        /// <summary>One group at a time, with how far you are.</summary>
        public TvPage Achievements()
        {
            var book = hunt.Progress.Achievements;
            var page = new TvPage { Title = "Achievements", Corner = $"{content.Achievements.Count(a => book.Has(a.id))} of {content.Achievements.Count}" };
            var groups = content.Achievements.GroupBy(a => a.group).ToList();
            group ??= groups.FirstOrDefault()?.Key;
            page.Tab = Math.Max(0, groups.FindIndex(g => g.Key == group));
            foreach (var one in groups)
                page.Tabs.Add(new TvChoice(one.Key, $"{one.Count(a => book.Has(a.id))}/{one.Count()}", () =>
                {
                    group = one.Key;
                    OpenAchievements();
                }));

            foreach (var a in content.Achievements.Where(a => a.group == group))
                page.Table.Add(new TvRow(book.Has(a.id) ? TvRowLook.Bright : TvRowLook.Plain, a.name, a.task,
                    book.Has(a.id) ? "Done" : $"{book.Progress(a.id):N0}/{a.goal:N0}"));

            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            page.Links.Add(new TvChoice("Stats", "", OpenStats));
            return page;
        }

        /// <summary>What everyone together did with their shots, in one line. Empty if nobody fired.</summary>
        /// <param name="ducks">Also how many ducks that got.</param>
        public static string Line(ShotStats stats, bool ducks)
        {
            var aim = stats.Total();
            if (aim.Shots == 0) return "";
            return $"{Many(aim.Shots, "shot")}{(ducks ? $", {Many(aim.Kills, "duck")}" : "")}, {aim.Percent}% hit";
        }

        static string Many(int count, string what) => $"{count:N0} {what}{(count == 1 ? "" : "s")}";

        /// <summary>The names of new achievements, in one line. Empty if there are none.</summary>
        public static string News(GameContent content, IReadOnlyCollection<string> earned)
        {
            if (earned.Count == 0) return "";
            var names = string.Join(", ", earned.Take(MostNames).Select(id => content.Achievement(id).name));
            return $"New: {names}{(earned.Count > MostNames ? $" and {earned.Count - MostNames} more" : "")}";
        }
    }
}
