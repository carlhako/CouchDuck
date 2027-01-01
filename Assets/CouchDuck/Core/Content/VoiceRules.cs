using System.Linq;
using CouchDuck.Core.Voice;

namespace CouchDuck.Core.Content
{
    /// <summary>Checks voice.json. A game where nobody speaks is fine.</summary>
    static class VoiceRules
    {
        public static void Check(GameContent content, ContentRules.Check need)
        {
            var moments = content.Voice.moments;
            need(content.Voice.patience >= 0, "voice: patience must not be negative");
            foreach (var twice in moments.SelectMany(m => m.lines).GroupBy(l => l.id).Where(g => g.Count() > 1))
                need(false, $"voice: the line '{twice.Key}' is listed twice");
            foreach (var twice in moments.GroupBy(m => $"{m.on} {m.about}".Trim()).Where(g => g.Count() > 1))
                need(false, $"voice: the moment '{twice.Key}' is listed twice");

            foreach (var moment in moments)
            {
                var name = $"voice {moment.on} {moment.about}".Trim();
                need(MomentDef.All.Contains(moment.on), $"{name}: there is no such moment");
                need(Fits(content, moment), $"{name}: '{moment.about}' never comes with this moment");
                need(moment.chance > 0 && moment.chance <= 1, $"{name}: chance must be above 0 and at most 1");
                need(moment.wait >= 0 && moment.rest >= 0, $"{name}: wait and rest must not be negative");
                need(moment.lines.Length > 0, $"{name}: has no lines");
                need(moment.lines.All(l => !string.IsNullOrWhiteSpace(l.id) && !string.IsNullOrWhiteSpace(l.text)), $"{name}: every line needs an id and a text");
            }
        }

        static bool Fits(GameContent content, MomentDef moment)
        {
            var about = moment.about;
            switch (moment.on)
            {
                // Without a number he would say it all the time.
                case MomentDef.Streak: return int.TryParse(about, out var kills) && kills > 1;
                case MomentDef.Misses: return int.TryParse(about, out var misses) && misses > 0;
            }

            if (string.IsNullOrEmpty(about)) return true;
            switch (moment.on)
            {
                case MomentDef.Critter: return content.Wildlife.critters.Any(c => c.id == about);
                case MomentDef.Bought:
                case MomentDef.Taken: return content.Weapons.Any(w => w.id == about);
                case MomentDef.BossUp:
                case MomentDef.BossBack:
                case MomentDef.BossHurt:
                case MomentDef.BossFlees:
                case MomentDef.BossBeaten:
                case MomentDef.BossLost: return content.Levels.SelectMany(l => l.waves).Any(w => w.boss == about);
                default: return false;
            }
        }
    }
}
