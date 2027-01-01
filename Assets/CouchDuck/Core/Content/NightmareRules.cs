using System.Linq;

namespace CouchDuck.Core.Content
{
    /// <summary>Checks that every nightmare in levels.json belongs to an ordinary level. Everything else about it is checked like any level.</summary>
    static class NightmareRules
    {
        public static void Check(GameContent content, ContentRules.Check need)
        {
            foreach (var level in content.Levels) need(!level.IsNightmare, $"level {level.id}: nightmareOf is only for the nightmares");
            foreach (var level in content.Nightmares)
            {
                var original = content.Levels.FirstOrDefault(one => one.id == level.nightmareOf);
                need(original != null, $"level {level.id}: there is no level called '{level.nightmareOf}'");
                if (original == null) continue;
                need(level.look == original.look, $"level {level.id}: needs the same look as {original.id}, or it lands in another chapter");
                need(content.Nightmares.Count(other => other.nightmareOf == original.id) == 1, $"level {level.id}: {original.id} can have only one nightmare");
            }

            var order = content.Nightmares.Select(level => content.Levels.ToList().FindIndex(one => one.id == level.nightmareOf)).ToList();
            need(order.SequenceEqual(order.OrderBy(place => place)), "nightmares: must be in the same order as the levels");
        }
    }
}
