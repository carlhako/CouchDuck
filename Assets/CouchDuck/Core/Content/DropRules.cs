using System.Linq;
using CouchDuck.Core.Ducks;

namespace CouchDuck.Core.Content
{
    /// <summary>Finds mistakes in ducks that drop eggs at the guns, and in those eggs.</summary>
    static class DropRules
    {
        public static void CheckDropper(GameContent content, DuckDef duck, ContentRules.Check need)
        {
            var (drop, name) = (duck.drop, $"duck {duck.id}");
            need(content.Ducks.Any(d => d.id == drop.duck && d.splats), $"{name}: there is no duck called '{drop.duck}' with splats that it can drop");
            need(drop.firstSeconds > 0, $"{name}: firstSeconds must be above 0");
            need(drop.most == 1 || drop.everySeconds > 0, $"{name}: everySeconds must be above 0 to drop more than one");
        }

        /// <summary>It flies at a gun, so of its flight only the speeds matter.</summary>
        public static void CheckSplatter(DuckDef egg, ContentRules.Check need)
        {
            var name = $"duck {egg.id}";
            need(!egg.Drops && !egg.IsEgg && !egg.airship && !egg.IsSwarm && !egg.Honks, $"{name}: with splats it cannot be anything else");
            need(egg.flight != null && egg.flight.speed > 0, $"{name}: speed must be above 0");
            need(egg.flight != null && egg.flight.fleeSpeed > egg.flight.speed, $"{name}: fleeSpeed must be above speed");
        }
    }
}
