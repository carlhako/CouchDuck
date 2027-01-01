using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core;
using CouchDuck.Core.Content;
using CouchDuck.Core.Stars;
using CouchDuck.Core.Waves;
using UnityEngine;
using UnityEngine.UIElements;

namespace CouchDuck.Game.Tv
{
    /// <summary>Everything the TV says about stars, and how it draws one.</summary>
    public static class TvStars
    {
        // How far the inner corners are from the middle, compared to the points.
        const float Waist = 0.45f;
        static readonly Color Gold = new Color32(255, 200, 80, 255), Empty = new Color32(255, 255, 255, 30);

        /// <summary>One for each star you can get in this level. True if you have it.</summary>
        public static bool[] Of(Hunt hunt, LevelDef level) => level.Stars.Select(star => hunt.Progress.Stars.Has(level.id, star)).ToArray();

        /// <summary>A line for each star: what it is for, what you have to do, and whether you have it.</summary>
        public static IEnumerable<TvRow> Rows(Hunt hunt, LevelDef level) => level.Stars.Select(star =>
        {
            var has = hunt.Progress.Stars.Has(level.id, star);
            return new TvRow(has ? TvRowLook.Bright : TvRowLook.Plain, star == Star.Passed ? "Pass" : star == Star.Aim ? "Aim" : "Challenge", Task(level, star), has ? "Done" : "");
        });

        static string Task(LevelDef level, Star star) => star switch
        {
            Star.Passed => level.HasBoss ? "Beat the boss" : "Pass every wave",
            Star.Aim => $"{level.aimMark}% of your shots hit",
            _ => level.challenge.task,
        };

        /// <summary>After a passed level, in one line: the new stars, or else what is still missing. Empty if you had them all.</summary>
        public static string News(Hunt hunt, GameContent content, string level, IReadOnlyCollection<Star> earned)
        {
            var def = content.Level(level);
            if (earned.Count > 0) return $"New star{(earned.Count > 1 ? "s" : "")}: {Tasks(def, earned)}";
            var missing = def.Stars.Where(star => !hunt.Progress.Stars.Has(level, star)).ToList();
            return missing.Count == 0 ? "" : $"Still to get: {Tasks(def, missing)}";
        }

        static string Tasks(LevelDef level, IEnumerable<Star> stars) => string.Join(" + ", stars.Select(star => star == Star.Aim ? $"{level.aimMark}% hit" : Task(level, star)));

        /// <summary>Drawn and not written, because the font of the TV has no stars. How big they are is in Tv.tss.</summary>
        public static void Add(VisualElement parent, bool[] stars)
        {
            var row = TvLayout.Add(parent, "stars");
            foreach (var has in stars)
            {
                var star = TvLayout.Add(row, "star");
                star.EnableInClassList("earned", has);
                star.generateVisualContent += context => Draw(context.painter2D, star.contentRect, has);
            }
        }

        static void Draw(Painter2D painter, Rect space, bool has)
        {
            var size = Mathf.Min(space.width, space.height) / 2f;
            painter.BeginPath();
            for (var i = 0; i < 10; i++)
            {
                var angle = i * 36f * Mathf.Deg2Rad;
                // Upwards first. Down is positive on a screen.
                var corner = space.center + new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle)) * (i % 2 == 0 ? size : size * Waist);
                if (i == 0) painter.MoveTo(corner);
                else painter.LineTo(corner);
            }

            painter.ClosePath();
            painter.fillColor = has ? Gold : Empty;
            painter.Fill();
        }
    }
}
