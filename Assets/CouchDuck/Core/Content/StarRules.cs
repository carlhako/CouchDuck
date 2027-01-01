using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Waves;

namespace CouchDuck.Core.Content
{
    /// <summary>Checks the stars in levels.json. A level without them is fine, it only has the one for passing.</summary>
    static class StarRules
    {
        // What fits in one line of the TV.
        const int LongestTask = 34;

        public static void Check(GameContent content, LevelDef level, ContentRules.Check need)
        {
            need(level.aimMark >= 0 && level.aimMark <= 100, $"level {level.id}: aimMark must be from 0 to 100");
            if (!level.HasChallenge || level.waves == null) return;

            var c = level.challenge;
            var name = $"level {level.id} challenge";
            need(ChallengeDef.Kinds.Contains(c.kind), $"{name}: kind must be " + string.Join(" or ", ChallengeDef.Kinds));
            need(!string.IsNullOrWhiteSpace(c.task) && c.task.Length <= LongestTask, $"{name}: needs a task of at most {LongestTask} letters");
            need(c.IsLimit ? c.goal >= 0 : c.goal > 0, $"{name}: goal must be {(c.IsLimit ? "0 or more" : "above 0")}");
            need(c.wave >= 0 && c.wave <= level.waves.Length, $"{name}: there is no wave {c.wave}");

            need(c.kind == ChallengeDef.OtherGuns == !string.IsNullOrEmpty(c.weapon), $"{name}: weapon and otherGuns only work together");
            // Everyone who gets to a level has to be able to do it.
            need(string.IsNullOrEmpty(c.weapon) || content.Shop.Any(i => i.weapon == c.weapon && i.price == 0), $"{name}: '{c.weapon}' is not a gun that everyone has");
            need(c.kind == ChallengeDef.Kills == !string.IsNullOrEmpty(c.duck), $"{name}: duck and kills only work together");
            need(string.IsNullOrEmpty(c.duck) || content.Ducks.Any(d => d.id == c.duck), $"{name}: there is no duck called '{c.duck}'");

            var waves = level.waves.Where((_, i) => c.wave == 0 || c.wave == i + 1).ToList();
            need(c.IsLimit || c.goal <= Most(c, waves), $"{name}: nobody can reach this goal");
        }

        static int Most(ChallengeDef c, List<WaveDef> waves) => c.kind switch
        {
            // A boss wave has no bonus for hitting everything.
            ChallengeDef.Perfect => waves.Count(w => !w.HasBoss),
            ChallengeDef.Kills => waves.Sum(w => Enumerable.Range(1, Math.Max(0, w.count)).Count(number => w.KindOf(number) == c.duck)),
            ChallengeDef.Headshots => waves.Sum(w => w.count),
            _ => int.MaxValue,
        };
    }
}
