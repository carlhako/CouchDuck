using System.Linq;
using CouchDuck.Core.Ducks;
using CouchDuck.Core.Economy;

namespace CouchDuck.Core.Content
{
    /// <summary>Finds mistakes in a boss that is a swarm.</summary>
    static class SwarmRules
    {
        public static void Check(GameContent content, DuckDef duck, ContentRules.Check need)
        {
            var (swarm, name) = (duck.swarm, $"duck {duck.id}");
            need(!duck.airship && !duck.hardHead && !duck.Explodes, $"{name}: a swarm cannot be an airship, wear something hard or explode");
            need(duck.health < swarm.birds, $"{name}: health must be below birds, or nobody is left at the end");
            need(swarm.leaders > 0, $"{name}: leaders must be above 0, or it never breaks apart");
            need(content.Ducks.Any(d => d.id == swarm.leader && !d.IsSwarm), $"{name}: there is no duck called '{swarm.leader}' that can lead it");
            need(swarm.breakSeconds > 0, $"{name}: breakSeconds must be above 0");
            need(swarm.breakLoss > 0, $"{name}: breakLoss must be above 0");
            need(swarm.bulletLoss > 0 && swarm.pelletLoss > 0, $"{name}: bulletLoss and pelletLoss must be above 0");
            need(swarm.shapeSeconds > 0, $"{name}: shapeSeconds must be above 0");
            need(swarm.width > 0, $"{name}: width must be above 0");
            need(swarm.shapes != null && swarm.shapes.Length > 0, $"{name}: has no shapes");
            foreach (var shape in swarm.shapes ?? new SwarmShapeDef[0])
            {
                var rows = shape.rows ?? new string[0];
                need(!string.IsNullOrWhiteSpace(shape.name), $"{name}: a shape has no name");
                need(rows.Length > 0 && rows.All(row => row.Length == rows[0].Length), $"{name}: the rows of the {shape.name} must all be as long");
                need(rows.Any(row => row.Contains(SwarmShapeDef.Bird)), $"{name}: the {shape.name} has no place for birds");
                need(rows.Length == 0 || shape.Count(SwarmShapeDef.Leader) == swarm.leaders, $"{name}: the {shape.name} needs a place for each of its {swarm.leaders} leaders");
            }
        }

        /// <summary>With the best guns in the shop on the couch, and every shot a hit.</summary>
        public static void CheckAmmo(GameContent content, DuckDef duck, string wave, ContentRules.Check need)
        {
            if (duck.swarm.breakLoss <= 0 || duck.swarm.bulletLoss <= 0) return;
            var rounds = content.Shop.SelectMany(i => content.Weapons.Where(w => w.id == i.weapon)).Select(w => w.ammoPerWave)
                .OrderByDescending(ammo => ammo).Take(ItemDef.Slots.Length).Sum();
            need(rounds >= duck.swarm.RoundsToLose(duck.health), $"{wave}: too little ammo to reach the pass mark");
        }
    }
}
