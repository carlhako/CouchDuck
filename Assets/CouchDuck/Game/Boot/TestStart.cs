using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Content;
using CouchDuck.Core.Waves;

namespace CouchDuck.Game.Boot
{
    /// <summary>Lets a test jump right into a wave of the built game: "-mouse -level dawn-5 -wave 2". Only with the mouse, so nobody skips ahead in their own save.</summary>
    public static class TestStart
    {
        /// <returns>The rest of the level from that wave on, or null if nobody asked.</returns>
        public static LevelDef From(IReadOnlyList<string> arguments, GameContent content)
        {
            var id = After("-level", arguments);
            if (id == null || !arguments.Contains(GameBoot.ForceMouseArgument)) return null;
            var level = content.Level(id);
            var skipped = int.TryParse(After("-wave", arguments), out var wave) ? Math.Max(wave - 1, 0) : 0;
            return new LevelDef { id = level.id, name = level.name, look = level.look, restSeconds = level.restSeconds, waves = level.waves.Skip(skipped).ToArray() };
        }

        /// <summary>What comes after that argument, or null.</summary>
        public static string After(string name, IReadOnlyList<string> arguments) =>
            arguments.SkipWhile(argument => argument != name).Skip(1).FirstOrDefault();
    }
}
