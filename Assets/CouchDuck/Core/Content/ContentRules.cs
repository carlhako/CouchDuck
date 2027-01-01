using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;
using CouchDuck.Core.Waves;
using CouchDuck.Core.Weapons;

namespace CouchDuck.Core.Content
{
    /// <summary>Finds content that would break the game or make it unwinnable.</summary>
    public static class ContentRules
    {
        /// <summary>One readable line per problem. Empty means the content is fine.</summary>
        public static List<string> Problems(GameContent content)
        {
            var problems = new List<string>();
            void Need(bool ok, string problem) { if (!ok) problems.Add(problem); }

            CheckIds("weapons", content.Weapons.Select(w => w.id), Need);
            CheckIds("ducks", content.Ducks.Select(d => d.id), Need);
            CheckIds("levels", content.AllLevels.Select(l => l.id), Need);
            CheckIds("shop", content.Shop.Select(i => i.id), Need);
            CheckIds("looks", content.Looks.Select(l => l.id), Need);

            foreach (var weapon in content.Weapons) CheckWeapon(weapon, $"weapon {weapon.id}", GunsLike(content, weapon), Need);

            foreach (var d in content.Ducks)
            {
                Need(d.health > 0, $"duck {d.id}: health must be above 0");
                Need(d.points > 0, $"duck {d.id}: points must be above 0");
                Need(d.blastReach >= 0, $"duck {d.id}: blastReach must not be negative");
                Need(d.Explodes == d.blastDamage > 0, $"duck {d.id}: a duck that explodes needs both blastReach and blastDamage");
                Need(d.blastSeconds >= 0 && d.blastSeconds <= 1, $"duck {d.id}: blastSeconds must be from 0 to 1");
                if (d.splats) DropRules.CheckSplatter(d, Need);
                else CheckFlight(d.flight, $"duck {d.id}", Need);
                if (d.Drops) DropRules.CheckDropper(content, d, Need);
                if (d.steals) DropRules.CheckThief(content, d, Need);
                if (d.IsSwarm) SwarmRules.Check(content, d, Need);
                if (d.Honks) HonkRules.CheckHonk(d, Need);
                if (d.IsEgg) HonkRules.CheckEgg(content, d, Need);
            }

            foreach (var level in content.AllLevels)
            {
                Need(!string.IsNullOrWhiteSpace(level.name), $"level {level.id}: has no name");
                Need(level.restSeconds >= 0, $"level {level.id}: restSeconds must not be negative");
                foreach (var egg in content.Ducks.Where(d => d.splats && level.Kinds.Contains(d.id))) Need(false, $"level {level.id}: a '{egg.id}' needs a duck that drops it");
                Need(!level.HasBonus || content.Ducks.Any(d => d.id == level.bonusDuck), $"level {level.id}: there is no duck called '{level.bonusDuck}'");
                Need(level.HasBonus == level.bonusChance > 0, $"level {level.id}: bonusDuck and bonusChance only work together");
                Need(level.bonusChance >= 0 && level.bonusChance <= 1, $"level {level.id}: bonusChance must be from 0 to 1");
                StarRules.Check(content, level, Need);
                var waves = level.waves ?? new WaveDef[0];
                Need(waves.Length > 0, $"level {level.id}: has no waves");
                for (var i = 0; i < waves.Length; i++) CheckWave(content, waves[i], $"level {level.id} wave {i + 1}", Need);
            }

            var scoring = content.Scoring;
            Need(scoring.comboSeconds > 0, "scoring: comboSeconds must be above 0");
            Need(scoring.comboMax >= 1, "scoring: comboMax must be at least 1");
            Need(scoring.perfectBonus >= 0, "scoring: perfectBonus must not be negative");
            Need(scoring.headshotBonus >= 0, "scoring: headshotBonus must not be negative");

            NightmareRules.Check(content, Need);
            CheckShop(content, Need);
            UpgradeRules.Check(content, Need);
            LookRules.Check(content, Need);
            WildlifeRules.Check(content.Wildlife, Need);
            AchievementRules.Check(content, Need);
            VoiceRules.Check(content, Need);
            foreach (var special in content.Specials) CheckSpecial(content, special, Need);
            CheckControls(content.Controls, Need);
            return problems;
        }

        internal delegate void Check(bool ok, string problem);

        /// <summary>How many guns of this kind can be on the couch.</summary>
        internal static int GunsLike(GameContent content, WeaponDef weapon) => Math.Max(1, content.Shop.Count(i => i.weapon == weapon.id));

        /// <param name="guns">How many of them share their ammo.</param>
        internal static void CheckWeapon(WeaponDef w, string name, int guns, Check need)
        {
            need(w.damage > 0, $"{name}: damage must be above 0");
            need(w.pellets > 0, $"{name}: pellets must be above 0");
            need(w.spreadDegrees >= 0 && w.spreadDegrees < 45, $"{name}: spreadDegrees must be from 0 to 45");
            need(w.magazine > 0, $"{name}: magazine must be above 0");
            need(w.ammoPerWave >= w.magazine, $"{name}: ammoPerWave must fill at least one magazine");
            need(w.magazine < 100 && guns * w.ammoPerWave - w.magazine < 100,
                $"{name}: magazine and spare rounds must each stay below 100, the counter has two digits");
            need(w.shotsPerSecond > 0, $"{name}: shotsPerSecond must be above 0");
            need(w.wildDegrees >= 0 && w.wildDegrees < 45, $"{name}: wildDegrees must be from 0 to 45");
            need(w.swayDegrees >= 0 && w.swayDegrees < 45, $"{name}: swayDegrees must be from 0 to 45");
            need(w.zoom == 0 || (w.zoom >= 1 && w.zoom <= 20), $"{name}: zoom must be 0 for no scope, or from 1 to 20");
            need(w.aimHelpExtra >= 0 && w.aimHelpExtra <= 1, $"{name}: aimHelpExtra must be from 0 to 1");
            need(w.kickDegrees >= 0, $"{name}: kickDegrees must not be negative");
            need(IsShare(w.vibration), $"{name}: vibration must be from 0 to 1");
            need(WeaponDef.Kills.Contains(w.kill), $"{name}: kill must be " + string.Join(" or ", WeaponDef.Kills));
        }

        static void CheckIds(string file, IEnumerable<string> ids, Check need)
        {
            var all = ids.ToList();
            need(all.Count > 0, $"{file}: the list is empty");
            need(!all.Any(string.IsNullOrWhiteSpace), $"{file}: an entry has no id");
            foreach (var twice in all.GroupBy(id => id).Where(g => g.Count() > 1))
                need(false, $"{file}: '{twice.Key}' is listed twice");
        }

        static void CheckShop(GameContent content, Check need)
        {
            need(content.Shop.Any(i => i.price == 0), "shop: nothing is free, so a new player has no gun");
            foreach (var item in content.Shop)
            {
                need(!string.IsNullOrWhiteSpace(item.name), $"shop {item.id}: has no name");
                need(item.price >= 0, $"shop {item.id}: price must not be negative");
                need(content.Weapons.Any(w => w.id == item.weapon), $"shop {item.id}: there is no weapon called '{item.weapon}'");
                need(ItemDef.Slots.Contains(item.slot), $"shop {item.id}: there is no slot called '{item.slot}'");
            }
        }

        static void CheckSpecial(GameContent content, SpecialDef s, Check need)
        {
            var name = $"special {s.weapon}";
            need(content.Weapons.Any(w => w.id == s.weapon), $"{name}: there is no weapon called '{s.weapon}'");
            need(content.Upgrades.Any(u => u.weapon == s.weapon), $"{name}: the gun has no upgrades to finish");
            need(content.Specials.Count(other => other.weapon == s.weapon) == 1, $"{name}: a gun can have only one");
            need(!string.IsNullOrWhiteSpace(s.name) && !string.IsNullOrWhiteSpace(s.effect), $"{name}: needs a name and an effect");
            need(SpecialDef.Kinds.Contains(s.kind), $"{name}: kind must be " + string.Join(" or ", SpecialDef.Kinds));
            need(s.reach > 0, $"{name}: reach must be above 0");
            need(s.ducks >= 0, $"{name}: ducks must not be negative");
            need(s.damage >= 0, $"{name}: damage must not be negative");
            need(!s.Lasts || s.seconds > 0, $"{name}: seconds must be above 0");
            need(s.kind != SpecialDef.Freeze || (s.slowTo > 0 && s.slowTo < 1), $"{name}: slowTo must be between 0 and 1, or the duck never leaves");
        }

        static bool IsShare(float value) => value >= 0 && value <= 1;

        static void CheckControls(ControlsDef c, Check need)
        {
            need(c.grabReach > 0, "controls: grabReach must be above 0");
            need(c.placeReach > 0, "controls: placeReach must be above 0");
            need(c.returnSeconds > 0, "controls: returnSeconds must be above 0");
            need(c.rescueSeconds > 0, "controls: rescueSeconds must be above 0");
            need(c.aimHelpRadius > 0, "controls: aimHelpRadius must be above 0");
            need(c.headHelpRadius >= 0 && c.headHelpRadius <= c.aimHelpRadius, "controls: headHelpRadius must be from 0 to aimHelpRadius");
            need(c.shotRange > 0, "controls: shotRange must be above 0");
            need(c.reloadDipDegrees > -90 && c.reloadDipDegrees < c.reloadRaiseDegrees && c.reloadRaiseDegrees < 90,
                "controls: reloadDipDegrees must be below reloadRaiseDegrees, both between -90 and 90");
            need(c.reloadFlickSeconds > 0, "controls: reloadFlickSeconds must be above 0");
            need(c.pumpPullDistance > 0, "controls: pumpPullDistance must be above 0");
            need(c.pumpPushDistance > 0, "controls: pumpPushDistance must be above 0");
            need(c.shakeStrokes > 0, "controls: shakeStrokes must be above 0");
            need(c.shakeSpeed > 0, "controls: shakeSpeed must be above 0");
            need(c.shakePauseSeconds > 0, "controls: shakePauseSeconds must be above 0");
            need(c.scopeReach > 0, "controls: scopeReach must be above 0");
            need(IsShare(c.lowAmmoShare), "controls: lowAmmoShare must be from 0 to 1");
            need(IsShare(c.clickVibration), "controls: clickVibration must be from 0 to 1");
            need(IsShare(c.reloadVibration), "controls: reloadVibration must be from 0 to 1");
        }

        static void CheckFlight(FlightDef f, string name, Check need)
        {
            need(f != null, $"{name}: has no flight");
            if (f == null) return;
            need(f.speed > 0, $"{name}: speed must be above 0");
            need(f.fleeSpeed > f.speed, $"{name}: fleeSpeed must be above speed");
            need(f.growDistance >= 0, $"{name}: growDistance must not be negative");
            need(f.shrinkDistance > 0, $"{name}: shrinkDistance must be above 0");

            void Within(RangeDef range, string field, float low, float high) =>
                need(range != null && range.min >= low && range.max <= high && range.min <= range.max,
                    $"{name}: {field} must run from min to max, between {low} and {high}");

            // Side to side, never behind the couch or straight overhead.
            Within(f.sideDegrees, "sideDegrees", 0, 80);
            Within(f.bendDegrees, "bendDegrees", -80, 80);
            Within(f.startDistance, "startDistance", 5, 200);
            Within(f.bendDistance, "bendDistance", 5, 200);
            Within(f.endDistance, "endDistance", 5, 200);
            Within(f.startHeight, "startHeight", 1, 100);
            Within(f.bendHeight, "bendHeight", 1, 100);
            Within(f.endHeight, "endHeight", 1, 100);

            need(f.zigzagWidth >= 0 && f.zigzagHeight >= 0, $"{name}: zigzagWidth and zigzagHeight must not be negative");
            need(f.zigzagLength > 0 || (f.zigzagWidth == 0 && f.zigzagHeight == 0), $"{name}: zigzagLength must be above 0 for a duck that zigzags");
            var lowest = new[] { f.startHeight, f.bendHeight, f.endHeight }.Where(range => range != null).Select(range => range.min).DefaultIfEmpty(1).Min();
            need(f.zigzagHeight <= 0 || lowest - f.zigzagHeight >= 1, $"{name}: zigzagHeight takes it below 1 metre");
        }

        static void CheckWave(GameContent content, WaveDef wave, string name, Check need)
        {
            need(wave.count > 0, $"{name}: count must be above 0");
            need(wave.HasBoss ? wave.passMark == 0 : wave.passMark > 0, $"{name}: passMark must be " + (wave.HasBoss ? "left out, only the boss counts" : "above 0"));
            need(wave.passMark <= wave.count, $"{name}: passMark is above the duck count");
            need(wave.groupSize > 0, $"{name}: groupSize must be above 0");
            need(wave.secondsBetweenGroups > 0, $"{name}: secondsBetweenGroups must be above 0");
            need(wave.duckSpeed > 0, $"{name}: duckSpeed must be above 0");

            need(wave.HasGuests == wave.guestEvery > 0, $"{name}: guest and guestEvery only work together");

            foreach (var kind in wave.Kinds) need(content.Ducks.Any(d => d.id == kind), $"{name}: there is no duck called '{kind}'");
            // As if all of them were the toughest kind. Next to a boss nobody has to hit them.
            var health = content.Ducks.Where(d => wave.HasBoss ? d.id == wave.boss : wave.Kinds.Contains(d.id)).Select(d => d.health).DefaultIfEmpty(0).Max();
            if (health <= 0) return;
            if (wave.HasBoss && content.Duck(wave.boss).IsSwarm)
            {
                SwarmRules.CheckAmmo(content, content.Duck(wave.boss), name, need);
                return;
            }

            // One that honks loses the same to every gun.
            var everyShotIsOne = wave.HasBoss && content.Duck(wave.boss).Honks;
            // With the best guns in the shop on the couch. Whether a cheaper loadout is enough is a balance question.
            var killable = content.Shop.SelectMany(i => content.Weapons.Where(w => w.id == i.weapon && w.damage > 0))
                .Select(w => (w.ammoPerWave, perShot: everyShotIsOne ? 1 : w.damage * Math.Max(1, w.pellets)))
                .Select(w => w.ammoPerWave / ((health + w.perShot - 1) / w.perShot))
                .OrderByDescending(kills => kills).Take(ItemDef.Slots.Length).Sum();
            need(killable >= Math.Max(1, wave.passMark), $"{name}: too little ammo to reach the pass mark");
        }
    }
}
