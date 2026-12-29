using System.Linq;
using CouchDuck.Core.Weapons;
using CouchDuck.Game.Weapons;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>Gives a gun the glowing streaks of its bullets. Call it when the gun is finished.</summary>
    static class TracerBuilder
    {
        /// <param name="seconds">How long you see a streak.</param>
        /// <param name="width">At the barrel, in metres.</param>
        /// <param name="widthPerMetre">How much wider it gets, or you would not see it far away.</param>
        public static void Add(Gun gun, WeaponDef weapon, Color colour, float seconds, float width, float widthPerMetre)
        {
            // Those of the last shots can still be there.
            var shots = 1 + Mathf.CeilToInt(seconds * weapon.shotsPerSecond);
            var tracer = gun.gameObject.AddComponent<Tracer>();
            tracer.Configure(gun, Enumerable.Range(0, weapon.pellets * shots).Select(_ => Line(gun.transform)).ToArray());
            tracer.SetLook(colour, seconds, width, widthPerMetre);
        }

        static LineRenderer Line(Transform gun)
        {
            var line = BuildParts.Child("Tracer line", gun).gameObject.AddComponent<LineRenderer>();
            line.gameObject.layer = ScopeBuilder.TracerLayer;
            line.sharedMaterial = BuildParts.Streak("Bullet streak");
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
            return line;
        }
    }
}
