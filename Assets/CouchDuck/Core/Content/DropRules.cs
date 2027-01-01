using System.Linq;
using CouchDuck.Core.Ducks;

namespace CouchDuck.Core.Content
{
    /// <summary>Finds mistakes in ducks that drop eggs at the guns, in those eggs, and in ducks that steal guns.</summary>
    static class DropRules
    {
        public static void CheckDropper(GameContent content, DuckDef duck, ContentRules.Check need)
        {
            var (drop, name) = (duck.drop, $"duck {duck.id}");
            need(content.Ducks.Any(d => d.id == drop.duck && d.splats), $"{name}: there is no duck called '{drop.duck}' with splats that it can drop");
            need(drop.firstSeconds > 0, $"{name}: firstSeconds must be above 0");
            need(drop.most == 1 || drop.everySeconds > 0, $"{name}: everySeconds must be above 0 to drop more than one");
        }

        /// <summary>It needs feet, and has to be gone for good when it dies.</summary>
        public static void CheckThief(GameContent content, DuckDef duck, ContentRules.Check need)
        {
            need(!duck.IsEgg && !duck.airship && !duck.IsSwarm && !duck.Honks, $"duck {duck.id}: with steals it cannot be an egg or a boss");
            need(!content.AllLevels.Any(level => level.waves.Any(wave => wave.boss == duck.id)), $"duck {duck.id}: with steals it cannot be the boss of a wave");
        }

        /// <summary>It flies at a gun, so of its flight only the speeds matter.</summary>
        public static void CheckSplatter(DuckDef egg, ContentRules.Check need)
        {
            var name = $"duck {egg.id}";
            need(!egg.Drops && !egg.IsEgg && !egg.airship && !egg.IsSwarm && !egg.Honks && !egg.steals, $"{name}: with splats it cannot be anything else");
            need(egg.flight != null && egg.flight.speed > 0, $"{name}: speed must be above 0");
            need(egg.flight != null && egg.flight.fleeSpeed > egg.flight.speed, $"{name}: fleeSpeed must be above speed");
        }
    }
}
