using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Waves;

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
            CheckIds("levels", content.Levels.Select(l => l.id), Need);

            foreach (var w in content.Weapons)
            {
                Need(w.damage > 0, $"weapon {w.id}: damage must be above 0");
                Need(w.magazine > 0, $"weapon {w.id}: magazine must be above 0");
                Need(w.ammoPerWave >= w.magazine, $"weapon {w.id}: ammoPerWave must fill at least one magazine");
                Need(w.shotsPerSecond > 0, $"weapon {w.id}: shotsPerSecond must be above 0");
            }

            foreach (var d in content.Ducks) Need(d.health > 0, $"duck {d.id}: health must be above 0");

            foreach (var level in content.Levels)
            {
                var waves = level.waves ?? new WaveDef[0];
                Need(waves.Length > 0, $"level {level.id}: has no waves");
                for (var i = 0; i < waves.Length; i++) CheckWave(content, waves[i], $"level {level.id} wave {i + 1}", Need);
            }

            return problems;
        }

        delegate void Check(bool ok, string problem);

        static void CheckIds(string file, IEnumerable<string> ids, Check need)
        {
            var all = ids.ToList();
            need(all.Count > 0, $"{file}: the list is empty");
            need(!all.Any(string.IsNullOrWhiteSpace), $"{file}: an entry has no id");
            foreach (var twice in all.GroupBy(id => id).Where(g => g.Count() > 1))
                need(false, $"{file}: '{twice.Key}' is listed twice");
        }

        static void CheckWave(GameContent content, WaveDef wave, string name, Check need)
        {
            need(wave.count > 0, $"{name}: count must be above 0");
            need(wave.passMark > 0, $"{name}: passMark must be above 0");
            need(wave.passMark <= wave.count, $"{name}: passMark is above the duck count");
            need(wave.secondsBetweenDucks > 0, $"{name}: secondsBetweenDucks must be above 0");

            var duck = content.Ducks.FirstOrDefault(d => d.id == wave.duck);
            need(duck != null, $"{name}: there is no duck called '{wave.duck}'");
            if (duck == null || duck.health <= 0) return;

            // With every gun in the game on the couch. Whether a cheaper loadout is enough is a balance question.
            var killable = content.Weapons.Where(w => w.damage > 0)
                .Sum(w => w.ammoPerWave / ((duck.health + w.damage - 1) / w.damage));
            need(killable >= wave.passMark, $"{name}: too little ammo to reach the pass mark");
        }
    }
}
