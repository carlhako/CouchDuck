using System.Linq;
using System.Text.RegularExpressions;

namespace CouchDuck.Core.Content
{
    /// <summary>Finds mistakes in looks.json.</summary>
    static class LookRules
    {
        /// <summary>Lightning that comes more often than this many seconds is not nice to look at in a headset.</summary>
        const float CalmestLightning = 6f;

        public static void Check(GameContent content, ContentRules.Check need)
        {
            foreach (var look in content.Looks)
            {
                var name = $"look {look.id}";
                need(!string.IsNullOrWhiteSpace(look.name), $"{name}: has no name");
                foreach (var colour in look.Colours.Where(colour => !Regex.IsMatch(colour ?? "", "^#[0-9a-fA-F]{6}$")))
                    need(false, $"{name}: '{colour}' is not a colour like #ff8800");
                need(look.sunHeight >= 5 && look.sunHeight <= 90, $"{name}: sunHeight must be from 5 to 90");
                need(look.sunStrength > 0 && look.sunStrength <= 3, $"{name}: sunStrength must be above 0 and at most 3");
                need(IsShare(look.shine), $"{name}: shine must be from 0 to 1");
                need(IsShare(look.clouds), $"{name}: clouds must be from 0 to 1");
                need(IsShare(look.rain), $"{name}: rain must be from 0 to 1");
                need(look.wind >= 0 && look.wind <= 3, $"{name}: wind must be from 0 to 3");
                need(look.hazeMetres >= 300, $"{name}: hazeMetres must be at least 300, or the haze reaches the ducks");
                need(look.lightningSeconds == 0 || look.lightningSeconds >= CalmestLightning,
                    $"{name}: lightningSeconds must be 0 for none, or at least {CalmestLightning}");
            }

            foreach (var level in content.AllLevels)
                need(content.Looks.Any(look => look.id == level.look), $"level {level.id}: there is no look called '{level.look}'");
        }

        static bool IsShare(float value) => value >= 0 && value <= 1;
    }
}
