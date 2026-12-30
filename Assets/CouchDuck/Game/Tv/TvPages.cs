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
        public Action OpenUpgrades = () => { };
        /// <summary>Asks what to improve about this kind of gun.</summary>
        public Action<string> OpenWeapon = _ => { };

        public TvPages(Hunt hunt, GameContent content) => (this.hunt, this.content) = (hunt, content);

        public TvPage Levels()
        {
            var page = new TvPage { Title = "Pick a level", Corner = Bank() };
            for (var i = 0; i < content.Levels.Count; i++)
            {
                var level = content.Levels[i];
                var open = hunt.IsOpen(level.id);
                var note = !open ? "Locked" : hunt.Progress.HasPassed(level.id) ? "Passed" : "New";
                if (level.HasBoss) note = $"Boss, {note.ToLowerInvariant()}";
                page.Choices.Add(new TvChoice($"{i + 1}. {level.name}", note, open ? () => Play(level.id) : (Action)null));
            }

            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            page.Links.Add(new TvChoice("Upgrades", "", OpenUpgrades));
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
            page.Links.Add(new TvChoice("Upgrades", "", OpenUpgrades));
            page.Links.Add(new TvChoice("Guns", "", OpenGuns));
            return page;
        }

        /// <summary>Every kind of gun you own. Both pistols are one kind.</summary>
        public TvPage Upgrades()
        {
            var page = new TvPage { Title = "Upgrades", Corner = Bank() };
            foreach (var kind in content.Shop.Where(i => hunt.Owns(i.id)).GroupBy(i => i.weapon))
            {
                var upgrades = hunt.Upgrades.For(kind.Key).ToList();
                if (upgrades.Count == 0) continue;
                page.Choices.Add(new TvChoice(KindName(kind.Key), hunt.Upgrades.Special(kind.Key)?.name ?? $"{upgrades.Sum(hunt.Upgrades.Steps)} of {upgrades.Sum(u => u.prices.Length)}",
                    () => OpenWeapon(kind.Key)));
            }

            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            return page;
        }

        /// <summary>What can be improved about one kind of gun.</summary>
        public TvPage Weapon(string weapon)
        {
            var page = new TvPage { Title = $"{KindName(weapon)} upgrades", Corner = Bank(), Footer = SpecialLine(weapon) };
            foreach (var upgrade in hunt.Upgrades.For(weapon))
            {
                var finished = hunt.Upgrades.Finished(upgrade);
                var helps = hunt.Upgrades.Helps(upgrade);
                var note = finished ? "Finished" : helps ? $"{hunt.Upgrades.Price(upgrade):N0} points" : "No tough ducks yet";
                var canBuy = !finished && helps && hunt.Progress.Points >= hunt.Upgrades.Price(upgrade);
                page.Choices.Add(new TvChoice($"{Capital(upgrade.track)} {hunt.Upgrades.Steps(upgrade)}/{upgrade.prices.Length}", note,
                    canBuy ? () => hunt.Upgrade(weapon, upgrade.track) : (Action)null, Gain(upgrade, finished || !helps)));
            }

            page.Links.Add(new TvChoice("Back", "", OpenUpgrades));
            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            return page;
        }

        string SpecialLine(string weapon)
        {
            var special = content.Special(weapon);
            if (special == null) return "";
            return hunt.Upgrades.Special(weapon) != null ? $"{special.name}: {special.effect}" : $"Buy everything to unlock: {special.name}";
        }

        string Gain(UpgradeDef upgrade, bool nothingToBuy)
        {
            if (!string.IsNullOrEmpty(upgrade.effect)) return upgrade.effect;
            var number = upgrade.eachStep[0];
            var now = $"{number.Read(hunt.Upgrades.Stats(upgrade.weapon)):0.##}";
            return nothingToBuy ? now : $"{now} > {number.Read(hunt.Upgrades.StatsAfter(upgrade)):0.##}";
        }

        // The first one in the shop, so Pistol and not Second pistol.
        string KindName(string weapon) => content.Shop.First(i => i.weapon == weapon).name;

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
                    : $"Wave {waveNumber}: {WhyFailed(lastWave)}\n{ended.Points:N0} points lost",
            };

            var next = content.Levels.SkipWhile(l => l.id != level.id).Skip(1).FirstOrDefault();
            if (ended.Passed && next != null) page.Links.Add(new TvChoice("Next level", "", () => Play(next.id)));
            page.Links.Add(new TvChoice(ended.Passed ? "Play again" : "Try again", "", () => Play(level.id)));
            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            return page;
        }

        static string WhyFailed(WaveEnded wave) => wave.Boss != null ? "it got away"
            : $"{wave.Killed} {(wave.Killed == 1 ? "duck" : "ducks")}, you needed {wave.PassMark}";

        // All but the armrests are holsters, so the TV can leave that out.
        static string Short(string slot) => Capital(slot.Replace(" holster", ""));

        static string Capital(string text) => char.ToUpperInvariant(text[0]) + text.Substring(1);

        string Bank() => $"{hunt.Progress.Points:N0} points";
    }
}
