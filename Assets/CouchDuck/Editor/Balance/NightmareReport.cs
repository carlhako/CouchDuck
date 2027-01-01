using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Waves;

namespace CouchDuck.Editor.Balance
{
    /// <summary>What tools/balance.ps1 prints about the nightmares. In two parts, because together they take too long.</summary>
    static class NightmareReport
    {
        /// <summary>For one with everything, because that is who they are made for.</summary>
        public static string Hard(BotGame game, int games)
        {
            var content = game.Content;
            var everything = BotShopper.Everything(content);
            List<string> lines = new List<string>(), stars = new List<string>();
            lines.Add("With everything. What it pays when passed and what the normal level pays, the same per minute with the lost games, and how often each wave was passed.");
            lines.Add($"{"",-16}{"passed",7}{"points",8}{"normal",8}{"a minute",10}{"normal",8}{"minutes",9}  waves");
            foreach (var level in content.Nightmares)
            {
                var normal = content.Level(level.nightmareOf);
                var all = Enumerable.Range(1, games).Select(seed => game.Play(level, everything, seed)).ToList();
                var before = Enumerable.Range(1, games / 2).Select(seed => game.Play(normal, everything, seed)).ToList();
                lines.Add($"{Name(game, level),-16}{BalanceReport.Share(all),7}{Points(all),8:N0}{Points(before),8:N0}{Earned(all),10:N0}{Earned(before),8:N0}{all.Average(one => one.Seconds) / 60,9:0.0}  {Waves(level, all)}");
                stars.Add($"{Name(game, level),-16}{level.aimMark,4}%{BalanceReport.Stars(all)}  {level.challenge?.task}");
                if (all.Any(result => result.Stuck)) lines.Add("  WARNING: a game never ended here");
            }

            return string.Join("\n", lines.Append("").Append($"{"Aim and stars",-16}{"mark",5}{"",18}").Concat(stars));
        }

        /// <summary>For a new player who just beat the boss of that chapter. If it earns a lot more there than in the normal levels, the guns get too cheap.</summary>
        public static string New(BotGame game, int games)
        {
            var content = game.Content;
            var levels = content.Levels.ToList();
            var careers = Enumerable.Range(1, System.Math.Max(1, games / 2)).Select(seed => BotCareer.Play(game, seed, onlyLevels: true)).ToList();
            var lines = new List<string> { "A new player who just beat the boss of that chapter: how often it passes, and the points per minute with the lost games, here and in the normal level.", $"{"",-16}{"passed",7}{"a minute",10}{"normal",8}" };
            foreach (var level in content.Nightmares)
            {
                var boss = levels.FindLastIndex(one => one.look == level.look);
                var saves = careers.Where(career => career.Levels.Count > boss).Select(career => career.Levels[boss].passed.Save).ToList();
                List<BotResult> Play(LevelDef def) => saves.SelectMany((save, i) => new[] { game.Play(def, save, 2 * i + 1), game.Play(def, save, 2 * i + 2) }).ToList();
                List<BotResult> here = Play(level), before = Play(content.Level(level.nightmareOf));
                lines.Add($"{Name(game, level),-16}{BalanceReport.Share(here),7}{Earned(here),10:N0}{Earned(before),8:N0}");
            }

            return string.Join("\n", lines);
        }

        static string Name(BotGame game, LevelDef level) => $"{game.Content.Levels.ToList().FindIndex(one => one.id == level.nightmareOf) + 1}. {level.name}";

        static double Points(IEnumerable<BotResult> results) => results.Where(result => result.Passed).Select(result => (double)result.Points).DefaultIfEmpty(0).Average();

        static double Earned(IReadOnlyCollection<BotResult> results) =>
            results.Count == 0 ? 0 : results.Where(result => result.Passed).Sum(result => result.Points) / (results.Sum(result => result.Seconds) / 60);

        static string Waves(LevelDef level, IReadOnlyCollection<BotResult> results) => string.Join(" ", level.waves.Select((wave, i) =>
        {
            var killed = results.Where(result => result.Killed.Count > i).Select(result => result.Killed[i]).ToList();
            return killed.Count == 0 ? "-" : $"{100f * killed.Count(ducks => ducks >= (wave.HasBoss ? 1 : wave.passMark)) / killed.Count:0}%" + (wave.HasBoss ? "" : $" ({killed.Average():0} of {wave.count})");
        }));
    }
}
