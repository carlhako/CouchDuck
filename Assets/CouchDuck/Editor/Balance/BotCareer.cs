using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Save;

namespace CouchDuck.Editor.Balance
{
    /// <summary>One new player from the first level to the last, who buys guns on the way. This is what the prices are for.</summary>
    public sealed class BotCareer
    {
        // After so many failures in a row it goes back to earn some points first.
        const int Patience = 3;
        /// <summary>Nobody plays longer than this. Then it is stuck.</summary>
        public const int MostGames = 120;

        /// <summary>How it went the first time it got to a level, how many tries it took to pass, what that paid, and the game that passed. One for each level it passed.</summary>
        public readonly List<(BotResult first, int tries, int points, BotResult passed)> Levels = new List<(BotResult, int, int, BotResult)>();
        /// <summary>After how many games it had each gun, and "all" for everything there is. Without the ones it never got.</summary>
        public readonly Dictionary<string, int> Bought = new Dictionary<string, int>();
        /// <summary>The highest level it had passed by then, counted from 1.</summary>
        public readonly Dictionary<string, int> BoughtAfter = new Dictionary<string, int>();
        public int Games { get; private set; }
        public float Seconds { get; private set; }
        public bool Finished { get; private set; }

        /// <param name="onlyLevels">Stop after the last level, even if there is something left to buy.</param>
        public static BotCareer Play(BotGame game, int seed, bool onlyLevels = false)
        {
            var career = new BotCareer();
            var levels = game.Content.Levels;
            var shopper = new BotShopper(game.Content);
            var save = new SaveData();
            // What each level paid the last time.
            var pay = new int[levels.Count];
            for (var level = 0; level < levels.Count; level++)
            {
                BotResult first = null;
                for (var tries = 1; ; tries++)
                {
                    // After it lost, it tries another gun.
                    var result = Go(level, tries - 1);
                    first ??= result;
                    if (result.Passed)
                    {
                        career.Levels.Add((first, tries, result.Points, result));
                        break;
                    }

                    if (career.Games >= MostGames) return career;
                    if (tries % Patience == 0 && level > 0) Go(System.Array.IndexOf(pay, pay.Max()));
                }
            }

            career.Finished = true;
            // Everybody wants the last gun as well.
            while (!onlyLevels && !career.Bought.ContainsKey("all") && career.Games < MostGames) Go(System.Array.IndexOf(pay, pay.Max()));
            return career;

            BotResult Go(int level, int gun = 0)
            {
                var result = game.Play(levels[level], save, seed * 1000 + career.Games, gun);
                career.Games++;
                if (!career.Finished) career.Seconds += result.Seconds;
                save = result.Save;
                if (!result.Passed) return result;
                pay[level] = result.Points;
                save = shopper.Spend(save, result.Points, what =>
                {
                    if (career.Bought.TryAdd(what, career.Games)) career.BoughtAfter[what] = levels.Count(l => save.passedLevels.Contains(l.id) || result.Save.passedLevels.Contains(l.id));
                });
                return result;
            }
        }
    }
}
