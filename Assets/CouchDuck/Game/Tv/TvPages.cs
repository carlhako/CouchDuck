using System;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;

namespace CouchDuck.Game.Tv
{
    /// <summary>Writes the pages you see between levels.</summary>
    public sealed class TvPages
    {
        readonly Hunt hunt;
        readonly GameContent content;

        public Action<string> Play = _ => { };
        public Action OpenLevels = () => { };
        public Action OpenShop = () => { };

        public TvPages(Hunt hunt, GameContent content) => (this.hunt, this.content) = (hunt, content);

        public TvPage Levels()
        {
            var page = new TvPage { Title = "Shoot a level to play it", Corner = Bank() };
            for (var i = 0; i < content.Levels.Count; i++)
            {
                var level = content.Levels[i];
                var open = hunt.IsOpen(level.id);
                var note = !open ? "Locked" : hunt.Progress.HasPassed(level.id) ? "Passed" : "New";
                page.Choices.Add(new TvChoice($"{i + 1}. {level.name}", note, open ? () => Play(level.id) : (Action)null));
            }

            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            return page;
        }

        public TvPage Shop()
        {
            var page = new TvPage { Title = "Shop", Corner = Bank() };
            foreach (var item in content.Shop)
            {
                var owned = hunt.Owns(item.id);
                var canBuy = !owned && hunt.Progress.Points >= item.price;
                page.Choices.Add(new TvChoice(item.name, owned ? "Yours" : $"{item.price:N0} points",
                    canBuy ? () => hunt.Buy(item.id) : (Action)null));
            }

            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            return page;
        }

        public TvPage Result(LevelEnded ended, WaveEnded lastWave, int waveNumber)
        {
            var level = content.Level(ended.Level);
            var page = new TvPage
            {
                Title = level.name,
                Corner = Bank(),
                Headline = ended.Passed ? "Level passed!" : "You failed",
                Detail = ended.Passed
                    ? $"+{ended.Points:N0} points in the bank"
                    : $"Wave {waveNumber}: {lastWave.Killed} {(lastWave.Killed == 1 ? "duck" : "ducks")}, you needed {lastWave.PassMark}\n{ended.Points:N0} points lost",
            };

            var next = content.Levels.SkipWhile(l => l.id != level.id).Skip(1).FirstOrDefault();
            if (ended.Passed && next != null) page.Links.Add(new TvChoice("Next level", "", () => Play(next.id)));
            page.Links.Add(new TvChoice(ended.Passed ? "Play again" : "Try again", "", () => Play(level.id)));
            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            return page;
        }

        string Bank() => $"{hunt.Progress.Points:N0} points";
    }
}
