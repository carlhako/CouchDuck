using System.Linq;
using CouchDuck.Core.Achievements;

namespace CouchDuck.Core.Content
{
    /// <summary>Checks achievements.json. A game without any is fine.</summary>
    static class AchievementRules
    {
        // What fits on one tab of the TV, and in one line of it.
        const int MostPerGroup = 6, LongestName = 17, LongestTask = 34;

        public static void Check(GameContent content, ContentRules.Check need)
        {
            foreach (var twice in content.Achievements.GroupBy(a => a.id).Where(g => g.Count() > 1))
                need(false, $"achievements: '{twice.Key}' is listed twice");
            foreach (var group in content.Achievements.GroupBy(a => a.group).Where(g => g.Count() > MostPerGroup))
                need(false, $"achievements: only {MostPerGroup} fit on the tab '{group.Key}'");

            foreach (var a in content.Achievements)
            {
                var name = $"achievement {a.id}";
                need(!string.IsNullOrWhiteSpace(a.id), "achievements: an entry has no id");
                need(!string.IsNullOrWhiteSpace(a.group), $"{name}: has no group");
                need(!string.IsNullOrWhiteSpace(a.name) && a.name.Length <= LongestName, $"{name}: needs a name of at most {LongestName} letters");
                need(!string.IsNullOrWhiteSpace(a.task) && a.task.Length <= LongestTask, $"{name}: needs a task of at most {LongestTask} letters");
                need(AchievementDef.Kinds.Contains(a.kind), $"{name}: kind must be " + string.Join(" or ", AchievementDef.Kinds));
                need(a.goal > 0, $"{name}: goal must be above 0");

                var picky = !string.IsNullOrEmpty(a.weapon) || !string.IsNullOrEmpty(a.duck);
                need(!picky || a.kind == AchievementDef.Kills, $"{name}: weapon and duck only work with kills");
                need(string.IsNullOrEmpty(a.weapon) || content.Weapons.Any(w => w.id == a.weapon), $"{name}: there is no weapon called '{a.weapon}'");
                need(string.IsNullOrEmpty(a.duck) || content.Ducks.Any(d => d.id == a.duck), $"{name}: there is no duck called '{a.duck}'");
                need(a.goal <= Most(content, a.kind), $"{name}: nobody can reach this goal");
            }
        }

        static int Most(GameContent content, string kind) => kind switch
        {
            AchievementDef.Accuracy => 100,
            AchievementDef.Levels => content.Levels.Count,
            AchievementDef.Guns => content.Shop.Count,
            AchievementDef.Specials => content.Specials.Count,
            _ => int.MaxValue,
        };
    }
}
