using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Game.World
{
    /// <summary>Shows a look: sets the light, the haze, and the numbers in Shaders/Weather.hlsl.</summary>
    public static class LookPaint
    {
        /// <summary>The haze begins behind the furthest ducks, so it never makes them harder to see.</summary>
        public const float HazeFrom = 90f;
        // How much brighter lightning makes everything. Not much, it must never hurt your eyes.
        static readonly Color FlashLight = new Color(0.16f, 0.18f, 0.24f);

        static readonly int SunWay = Shader.PropertyToID("_SunWay"), SkyHigh = Shader.PropertyToID("_SkyHigh"), SkyLow = Shader.PropertyToID("_SkyLow"),
            SkyGlow = Shader.PropertyToID("_SkyGlow"), Cloud = Shader.PropertyToID("_CloudColour"), Water = Shader.PropertyToID("_WaterColour"),
            FarShore = Shader.PropertyToID("_FarShore"), Clouds = Shader.PropertyToID("_Clouds"), Wind = Shader.PropertyToID("_WindNow"),
            Rain = Shader.PropertyToID("_RainNow"), Flash = Shader.PropertyToID("_FlashNow");

        /// <param name="flash">Lightning, from 0 to 1.</param>
        public static void Show(Look look, Light sun, float flash = 0f)
        {
            sun.transform.rotation = Quaternion.LookRotation(-look.SunWay);
            sun.color = look.Sun;
            sun.intensity = look.SunStrength;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = look.ShadeSky + FlashLight * flash;
            RenderSettings.ambientEquatorColor = look.ShadeSide + FlashLight * flash;
            RenderSettings.ambientGroundColor = look.ShadeGround;
            RenderSettings.reflectionIntensity = look.Shine;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = HazeFrom;
            RenderSettings.fogEndDistance = look.HazeMetres;
            RenderSettings.fogColor = look.Haze + FlashLight * flash * 0.6f;

            Shader.SetGlobalVector(SunWay, look.SunWay);
            Set(SkyHigh, look.SkyHigh);
            Set(SkyLow, look.SkyLow);
            Set(SkyGlow, look.SkyGlow);
            Set(Cloud, look.Cloud);
            Set(Water, look.Water);
            Set(FarShore, look.FarShore);
            Shader.SetGlobalFloat(Clouds, look.Clouds);
            Shader.SetGlobalFloat(Wind, look.Wind);
            Shader.SetGlobalFloat(Rain, look.Rain);
            Shader.SetGlobalFloat(Flash, flash);
        }

        // Unity converts the colours of materials by itself, but not these.
        static void Set(int name, Color colour) =>
            Shader.SetGlobalVector(name, QualitySettings.activeColorSpace == ColorSpace.Linear ? colour.linear : colour);
    }
}
