using System.Linq;
using CouchDuck.Core.Ducks;

namespace CouchDuck.Core.Content
{
    /// <summary>Finds mistakes in a boss that honks, and in eggs.</summary>
    static class HonkRules
    {
        public static void CheckHonk(DuckDef duck, ContentRules.Check need)
        {
            var (honk, name) = (duck.honk, $"duck {duck.id}");
            need(!duck.airship && !duck.hardHead && !duck.IsSwarm, $"{name}: a duck that honks cannot be an airship or a swarm, or wear something hard");
            need(honk.restSeconds > 0 && honk.breathSeconds > 0, $"{name}: restSeconds and breathSeconds must be above 0");
            need(honk.mostHits > 0, $"{name}: mostHits must be above 0, or nothing hurts it");
        }

        public static void CheckEgg(GameContent content, DuckDef egg, ContentRules.Check need)
        {
            var name = $"duck {egg.id}";
            need(egg.hatch.seconds > 0, $"{name}: an egg needs seconds above 0 before it hatches");
            // An egg in an egg would never end.
            need(content.Ducks.Any(d => d.id == egg.hatch.duck && !d.IsEgg), $"{name}: there is no duck called '{egg.hatch.duck}' that can hatch from it");
        }
    }
}
