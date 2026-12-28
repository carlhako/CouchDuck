using System;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Economy;

namespace CouchDuck.Game.Tv
{
    /// <summary>Writes the pages you see between levels.</summary>
    public sealed class TvPages
    {
        // From top to bottom on the Guns page.
        static readonly string[] Rows = { "armrest", "front", "middle", "back" };

        readonly Hunt hunt;
        readonly GameContent content;

        public Action<string> Play = _ => { };
        public Action OpenLevels = () => { };
        public Action OpenShop = () => { };
        public Action OpenGuns = () => { };
        /// <summary>Asks which gun goes in this slot.</summary>
        public Action<string> OpenSlot = _ => { };

        public TvPages(Hunt hunt, GameContent content) => (this.hunt, this.content) = (hunt, content);

        public TvPage Levels()
        {
            var page = new TvPage { Title = "Pick a level", Corner = Bank() };
            for (var i = 0; i < content.Levels.Count; i++)
            {
                var level = content.Levels[i];
                var open = hunt.IsOpen(level.id);
                var note = !open ? "Locked" : hunt.Progress.HasPassed(level.id) ? "Passed" : "New";
                page.Choices.Add(new TvChoice($"{i + 1}. {level.name}", note, open ? () => Play(level.id) : (Action)null));
            }

            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            page.Links.Add(new TvChoice("Guns", "", OpenGuns));
            return page;
        }

        /// <summary>The places on the couch and what is in them, one row for each pair, left on the left.</summary>
        public TvPage Guns()
        {
            var page = new TvPage { Title = "Your guns", Corner = Bank(), InPairs = true };
            foreach (var slot in ItemDef.Slots.OrderBy(s => Array.FindIndex(Rows, s.Contains)).ThenBy(s => s, StringComparer.Ordinal))
            {
                var item = hunt.Progress.Couch.In(slot);
                page.Choices.Add(new TvChoice(Short(slot), item == null ? "Empty" : content.Item(item).name, () => OpenSlot(slot)));
            }

            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            return page;
        }

        /// <summary>Every gun you own, to put in one slot.</summary>
        public TvPage Slot(string slot)
        {
            var page = new TvPage { Title = Capital(slot), Corner = Bank() };
            foreach (var item in content.Shop.Where(i => hunt.Owns(i.id)))
            {
                var now = hunt.Progress.Couch.SlotOf(item.id);
                page.Choices.Add(new TvChoice(item.name, now == null ? "At home" : now == slot ? "Here now" : Short(now), () =>
                {
                    hunt.PutOnCouch(item.id, slot);
                    OpenGuns();
                }));
            }

            page.Links.Add(new TvChoice("Back", "", OpenGuns));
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
            page.Links.Add(new TvChoice("Guns", "", OpenGuns));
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

        // All but the armrests are holsters, so the TV can leave that out.
        static string Short(string slot) => Capital(slot.Replace(" holster", ""));

        static string Capital(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);

        string Bank() => $"{hunt.Progress.Points:N0} points";
    }
}
