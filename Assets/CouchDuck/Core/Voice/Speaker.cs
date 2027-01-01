using System;
using System.Collections.Generic;
using System.Linq;

namespace CouchDuck.Core.Voice
{
    /// <summary>
    /// Picks what is said and when. Never two lines at once, and a line only comes back when all others of its moment had their turn.
    /// Knows nothing about what happened, that is up to Announcer.
    /// </summary>
    public sealed class Speaker
    {
        readonly VoiceDef voice;
        readonly Func<string, float> secondsOf;
        readonly Random random;
        // What is left to say before it starts over, for each moment.
        readonly Dictionary<string, List<LineDef>> left = new Dictionary<string, List<LineDef>>();
        readonly Dictionary<string, LineDef> last = new Dictionary<string, LineDef>();

        double now, quietSince, due;
        MomentDef waiting;
        string waitingKey;
        List<MomentDef> waitingFits;

        /// <param name="secondsOf">How long it takes to say the line with this id.</param>
        public Speaker(VoiceDef voice, Func<string, float> secondsOf, int seed)
        {
            this.voice = voice;
            this.secondsOf = secondsOf;
            random = new Random(seed);
            // Nothing was said yet, so nothing needs a rest.
            quietSince = -1000;
        }

        /// <summary>Something happened. He may say something about it, soon.</summary>
        /// <param name="about">Which duck, gun or number it was. Lines about exactly that come together with those that always fit.</param>
        public void Happened(string on, string about = null)
        {
            var fits = voice.moments.Where(m => m.on == on && (string.IsNullOrEmpty(m.about) || m.about == about)).ToList();
            if (fits.Count == 0) return;
            // The closest one decides how often and how soon.
            var moment = fits.Find(m => !string.IsNullOrEmpty(m.about)) ?? fits[0];
            if (moment.rest > 0 && now - quietSince < moment.rest) return;
            if (waiting != null && waiting.rank > moment.rank) return;
            if (random.NextDouble() >= moment.chance) return;
            (waiting, waitingKey, waitingFits) = (moment, $"{on} {about}", fits);
            due = now + moment.wait;
        }

        /// <summary>Whatever was about to be said does not matter any more.</summary>
        public void Forget() => waiting = null;

        /// <summary>Call once a frame.</summary>
        /// <returns>The line to say now, or null.</returns>
        public LineDef Tick(double seconds)
        {
            now += seconds;
            if (waiting == null || now < due) return null;
            if (now < quietSince)
            {
                if (now > due + voice.patience) waiting = null;
                return null;
            }

            waiting = null;
            var line = Pick(waitingKey, waitingFits);
            quietSince = now + secondsOf(line.id);
            return line;
        }

        LineDef Pick(string key, List<MomentDef> fits)
        {
            if (!left.TryGetValue(key, out var lines)) left[key] = lines = new List<LineDef>();
            if (lines.Count == 0)
            {
                lines.AddRange(fits.SelectMany(m => m.lines));
                // Or the last one of the old round could be the first one of the new.
                if (last.TryGetValue(key, out var before) && lines.Count > 1) lines.Remove(before);
            }

            var line = lines[random.Next(lines.Count)];
            lines.Remove(line);
            last[key] = line;
            return line;
        }
    }
}
