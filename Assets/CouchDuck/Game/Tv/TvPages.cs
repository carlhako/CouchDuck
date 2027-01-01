using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Stars;

namespace CouchDuck.Game.Tv
{
    /// <summary>Writes the pages you see between levels.</summary>
    public sealed class TvPages
    {
        // From top to bottom on the Guns page.
        static readonly string[] Rows = { "armrest", "front", "middle", "back" };

        readonly Hunt hunt;
        readonly GameContent content;
        // The look of the levels on the list. Null until you picked one or played.
        string chapter;

        public Action<string> Play = _ => { };
        public Action OpenLevels = () => { };
        /// <summary>Shows what you can get in this level, before it starts.</summary>
        public Action<string> OpenLevel = _ => { };
        public Action OpenShop = () => { };
        public Action OpenGuns = () => { };
        /// <summary>Asks which gun goes in this slot.</summary>
        public Action<string> OpenSlot = _ => { };
        public Action OpenUpgrades = () => { };
        /// <summary>Asks what to improve about this kind of gun.</summary>
        public Action<string> OpenWeapon = _ => { };

        public Action OpenStats = () => { };

        public TvPages(Hunt hunt, GameContent content) => (this.hunt, this.content) = (hunt, content);

        /// <summary>One chapter at a time, because all levels together would need tiny buttons.</summary>
        public TvPage Levels()
        {
            var page = new TvPage { Title = "Pick a level", Corner = Bank() };
            chapter ??= (content.Levels.FirstOrDefault(l => hunt.IsOpen(l.id) && !hunt.Progress.HasPassed(l.id)) ?? content.Levels.Last()).look;
            var chapters = content.Levels.GroupBy(l => l.look).ToList();
            page.Tab = chapters.FindIndex(c => c.Key == chapter);
            if (chapters.Count > 1)
                foreach (var one in chapters)
                    page.Tabs.Add(new TvChoice(content.Look(one.Key).name, $"{one.Count(l => hunt.Progress.HasPassed(l.id))}/{one.Count()}", () =>
                    {
                        chapter = one.Key;
                        OpenLevels();
                    }));

            for (var i = 0; i < content.Levels.Count; i++)
            {
                var level = content.Levels[i];
                if (level.look != chapter) continue;
                var open = hunt.IsOpen(level.id);
                var passed = hunt.Progress.HasPassed(level.id);
                // The first star already says that you passed.
                var note = passed ? "" : open ? "New" : "Locked";
                if (level.HasBoss) note = passed ? "Boss" : $"Boss, {note.ToLowerInvariant()}";
                page.Choices.Add(new TvChoice($"{i + 1}. {level.name}", note, open ? () => OpenLevel(level.id) : (Action)null,
                    stars: passed ? TvStars.Of(hunt, level) : null));
            }

            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            page.Links.Add(new TvChoice("Upgrades", "", OpenUpgrades));
            page.Links.Add(new TvChoice("Guns", "", OpenGuns));
            page.Links.Add(new TvChoice("Stats", "", OpenStats));
            return page;
        }

        /// <summary>The stars of one level and how to get them, with the button that starts it.</summary>
        public TvPage Level(string id)
        {
            var level = content.Level(id);
            chapter = level.look;
            var page = new TvPage { Title = $"{content.Levels.ToList().IndexOf(level) + 1}. {level.name}", Corner = Bank(), Stars = TvStars.Of(hunt, level) };
            page.Table.AddRange(TvStars.Rows(hunt, level));
            page.Links.Add(new TvChoice("Play", "", () => Play(id)));
            page.Links.Add(new TvChoice("Guns", "", OpenGuns));
            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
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
                page.Choices.Add(new TvChoice(KindName(content, kind.Key), hunt.Upgrades.Special(kind.Key)?.name ?? $"{upgrades.Sum(hunt.Upgrades.Steps)} of {upgrades.Sum(u => u.prices.Length)}",
                    () => OpenWeapon(kind.Key)));
            }

            page.Links.Add(new TvChoice("Levels", "", OpenLevels));
            page.Links.Add(new TvChoice("Shop", "", OpenShop));
            return page;
        }

        /// <summary>What can be improved about one kind of gun.</summary>
        public TvPage Weapon(string weapon)
        {
            var page = new TvPage { Title = $"{KindName(content, weapon)} upgrades", Corner = Bank(), Footer = SpecialLine(weapon) };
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
        internal static string KindName(GameContent content, string weapon) => content.Shop.First(i => i.weapon == weapon).name;

        /// <param name="earned">New achievements since the level began.</param>
        /// <param name="stars">New stars for this level, without the one for passing.</param>
        public TvPage Result(LevelEnded ended, WaveEnded lastWave, int waveNumber, IReadOnlyCollection<string> earned, IReadOnlyCollection<Star> stars)
        {
            var aim = TvRecords.Line(hunt.Shots.Level, ducks: true);
            var level = content.Level(ended.Level);
            var page = new TvPage
            {
                Title = level.name,
                Corner = Bank(),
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
                page.Footer = string.Join("\n", new[] { TvStars.News(hunt, content, level.id, stars), page.Footer }.Where(line => line != ""));
            }

            var next = content.Levels.SkipWhile(l => l.id != level.id).Skip(1).FirstOrDefault();
            // The list opens where you go on.
            chapter = (ended.Passed && next != null ? next : level).look;
            if (ended.Passed && next != null) page.Links.Add(new TvChoice("Next level", "", () => OpenLevel(next.id)));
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
