using System.Linq;
using CouchDuck.Core.Critters;
using CouchDuck.Core.Ducks;

namespace CouchDuck.Core.Content
{
    /// <summary>Checks critters.json. A game without any little animals is fine.</summary>
    static class WildlifeRules
    {
        public static void Check(WildlifeDef wildlife, ContentRules.Check need)
        {
            if (wildlife.critters.Length == 0) return;
            need(wildlife.most > 0, "critters: most must be above 0");
            // Behind you there is no way to see them, and closer by they would run through your legs.
            need(wildlife.sideDegrees > 0 && wildlife.sideDegrees <= 100, "critters: sideDegrees must be from 0 to 100");
            Within(wildlife.secondsBetween, "critters: secondsBetween", 0.5f, 600, need);
            Within(wildlife.distance, "critters: distance", 3, 40, need);

            foreach (var twice in wildlife.critters.GroupBy(c => c.id).Where(g => g.Count() > 1))
                need(false, $"critters: '{twice.Key}' is listed twice");
            foreach (var c in wildlife.critters)
            {
                var name = $"critter {c.id}";
                need(!string.IsNullOrWhiteSpace(c.id), "critters: an entry has no id");
                need(c.size > 0 && c.size <= 3, $"{name}: size must be above 0 and at most 3");
                need(c.points > 0, $"{name}: points must be above 0");
                need(c.speed > 0, $"{name}: speed must be above 0");
                need(c.hopMetres > 0, $"{name}: hopMetres must be above 0");
                need(c.hopHeight >= 0, $"{name}: hopHeight must not be negative");
                Within(c.runs, $"{name}: runs", 1, 50, need);
                Within(c.runMetres, $"{name}: runMetres", 0.5f, 20, need);
                Within(c.restSeconds, $"{name}: restSeconds", 0, 30, need);
            }
        }

        static void Within(RangeDef range, string name, float low, float high, ContentRules.Check need) =>
            need(range != null && range.min >= low && range.max <= high && range.min <= range.max,
                $"{name} must run from min to max, between {low} and {high}");
    }
}
