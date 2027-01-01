using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Content;
using CouchDuck.Core.Save;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Waves;

namespace CouchDuck.Editor.Balance
{
    /// <summary>What tools/balance.ps1 prints: how hard each level is, and how long it takes to earn everything.</summary>
    public static class BalanceReport
    {
        /// <param name="only">Just this level, with every wave of it. "nightmare" and "nightmare-new" for those. Empty for the normal ones, and the shop.</param>
        /// <param name="games">How many times it plays every level with each set of guns. A new player goes through the game half as often.</param>
        public static string Make(string only, int games)
        {
            var (content, shapes) = BotShapes.FromScene();
            var game = new BotGame(content, shapes, new BotSkill());
            var lines = new List<string>();
            var start = new SaveData();
            if (only == "nightmare") return NightmareReport.Hard(game, games);
            if (only == "nightmare-new") return NightmareReport.New(game, games);
            var everything = BotShopper.Everything(content);
            if (!string.IsNullOrEmpty(only))
            {
                var level = content.AllLevels.FirstOrDefault(one => one.id == only);
                if (level == null) return $"FAIL: there is no level {only}, only {string.Join(", ", content.AllLevels.Select(one => one.id))}";
                lines.Add($"{level.name}: average ducks per wave, and how often the wave was passed");
                lines.Add(Waves("one pistol", level, Play(game, level, start, games)));
                lines.Add(Waves("everything", level, Play(game, level, everything, games)));
                return string.Join("\n", lines);
            }

            var stars = new List<string>();
            var careers = Enumerable.Range(1, Math.Max(1, games / 2)).Select(seed => BotCareer.Play(game, seed)).ToList();
            lines.Add("How often a level is passed: with one pistol, by a new player who gets there, and with everything.");
            lines.Add($"{"",-16}{"pistol",7}{"new",7}{"all",7}{"tries",7}{"points",8}{"minutes",9}  hardest wave");
            for (var i = 0; i < content.Levels.Count; i++)
            {
                var level = content.Levels[i];
                var pistol = Play(game, level, start, games);
                var all = Play(game, level, everything, games);
                var got = careers.Where(career => career.Levels.Count > i).Select(career => career.Levels[i]).ToList();
                var passed = pistol.Concat(all).Concat(got.Select(one => one.first)).Where(result => result.Passed).ToList();
                var firsts = got.Select(one => one.first).ToList();
                var paid = got.Count == 0 ? 0 : got.Average(one => one.points);
                lines.Add($"{$"{i + 1}. {level.name}",-16}{Share(pistol),7}{Share(firsts),7}{Share(all),7}"
                    + $"{(got.Count == 0 ? "-" : $"{got.Average(one => one.tries):0.0}"),7}{paid,8:N0}{(passed.Count == 0 ? 0 : passed.Average(result => result.Seconds) / 60),9:0.0}  {Hardest(firsts)}");
                stars.Add($"{$"{i + 1}. {level.name}",-16}{level.aimMark,4}%{Stars(pistol)}{Stars(got.Select(one => one.passed).ToList())}{Stars(all)}  {level.challenge?.task}");
                if (pistol.Concat(all).Concat(firsts).Any(result => result.Stuck)) lines.Add("  WARNING: a game never ended here");
            }

            lines.Add("");
            lines.Add("Of the games it passed: percent of the shots that hit, and how often it got the star for aim and for the challenge. It does not know the challenges.");
            lines.Add($"{"",-16}{"mark",5}{"pistol",18}{"new",18}{"all",18}");
            lines.AddRange(stars);
            lines.Add("");
            lines.Add($"A new player: {careers.Count(career => career.Finished)} of {careers.Count} finish the game"
                + Finish(careers.Where(career => career.Finished).ToList()));
            foreach (var what in content.Shop.Where(item => item.price > 0).OrderBy(item => item.price).Select(item => item.id).Append("all"))
                lines.Add($"  {(what == "all" ? "everything" : content.Item(what).name),-16}{Bought(careers, what)}");
            return string.Join("\n", lines);
        }

        static List<BotResult> Play(BotGame game, LevelDef level, SaveData save, int games) =>
            Enumerable.Range(1, games).Select(seed => game.Play(level, save, seed)).ToList();

        internal static string Share(IReadOnlyCollection<BotResult> results) => results.Count == 0 ? "-" : $"{100f * results.Count(result => result.Passed) / results.Count:0}%";

        internal static string Stars(IEnumerable<BotResult> results)
        {
            var passed = results.Where(result => result.Passed).ToList();
            string Got(Star star) => $"{100f * passed.Count(result => result.Stars.Contains(star)) / passed.Count:0}%";
            return passed.Count == 0 ? $"{"-",18}" : $"{$"{passed.Average(result => result.Aim):0}",8}{Got(Star.Aim),5}{Got(Star.Challenge),5}";
        }

        static string Hardest(IEnumerable<BotResult> results)
        {
            var lost = results.Where(result => !result.Passed).GroupBy(result => result.Wave).OrderByDescending(wave => wave.Count()).FirstOrDefault();
            return lost == null ? "" : $"{lost.Key}";
        }

        static string Finish(IReadOnlyCollection<BotCareer> careers) =>
            careers.Count == 0 ? "" : $", in {careers.Average(career => career.Levels.Sum(level => level.tries)):0} tries and {careers.Average(career => career.Seconds) / 60:0} minutes of shooting";

        static string Bought(IReadOnlyCollection<BotCareer> careers, string what)
        {
            var got = careers.Where(career => career.Bought.ContainsKey(what)).ToList();
            if (got.Count == 0) return "never";
            var some = got.Count == careers.Count ? "" : $", but only {got.Count} of {careers.Count} got it";
            return $"after {got.Average(career => career.Bought[what]):0} games, {got.Average(career => career.BoughtAfter[what]):0} levels passed{some}";
        }

        static string Waves(string guns, LevelDef level, IReadOnlyCollection<BotResult> results) => $"{guns,-12}" + string.Join("  ", level.waves.Select((wave, i) =>
        {
            var killed = results.Where(result => result.Killed.Count > i).Select(result => result.Killed[i]).ToList();
            var need = wave.HasBoss ? 1 : wave.passMark;
            return killed.Count == 0 ? $"wave {i + 1}: never got there"
                : $"wave {i + 1}: {(wave.HasBoss ? wave.boss : $"{killed.Average():0} of {wave.count}, needs {need},")} {100f * killed.Count(ducks => ducks >= need) / killed.Count:0}%";
        }));
    }
}
