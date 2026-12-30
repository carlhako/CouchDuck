using CouchDuck.Game.Audio;
using CouchDuck.Game.Boot;
using CouchDuck.Game.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CouchDuck.Editor
{
    /// <summary>The sun, the sky, the rain and the thunder. What they look like is in Content/looks.json.</summary>
    static class WeatherBuilder
    {
        public static Weather Build(HuntRunner runner)
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            RenderSettings.sun = sun;
            RenderSettings.skybox = BuildParts.FromShader("Sky", "CouchDuck/Sky");

            var root = new GameObject("Weather");
            var weather = root.AddComponent<Weather>();
            weather.Configure(runner, sun);

            var rain = BuildParts.Child("Rain", root.transform).gameObject.AddComponent<Rain>();
            rain.Configure(weather);
            var look = rain.GetComponent<MeshRenderer>();
            look.sharedMaterial = BuildParts.FromShader("Rain", "CouchDuck/Rain");
            look.shadowCastingMode = ShadowCastingMode.Off;
            look.receiveShadows = false;

            var hiss = Speaker("Rain sound", root.transform, "rain");
            hiss.loop = true;
            var thunder = Speaker("Thunder", root.transform, "thunder");
            thunder.spatialBlend = 0.8f;
            thunder.minDistance = 60f;
            root.AddComponent<StormSounds>().Configure(weather, hiss, thunder);

            // The first level's, until the game starts and Weather takes over.
            var content = runner.ReadContent();
            LookPaint.Show(new Look(content.Look(content.Levels[0].look)), sun);
            return weather;
        }

        static AudioSource Speaker(string name, Transform parent, string sound)
        {
            var speaker = BuildParts.Child(name, parent).gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.clip = BuildParts.Sound(sound);
            return speaker;
        }
    }
}
