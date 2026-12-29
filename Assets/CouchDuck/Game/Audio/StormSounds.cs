using CouchDuck.Game.World;
using UnityEngine;

namespace CouchDuck.Game.Audio
{
    /// <summary>Rain all around you, and thunder that comes after the lightning, the further away the later.</summary>
    public sealed class StormSounds : MonoBehaviour
    {
        const float SoundPerSecond = 340f;
        // Not too loud, or you do not hear the ducks.
        const float RainVolume = 0.22f;

        [SerializeField] Weather weather;
        [SerializeField] AudioSource rain;
        [SerializeField] AudioSource thunder;

        public AudioClip[] Clips => new[] { rain.clip, thunder.clip };

        public void Configure(Weather source, AudioSource rainSpeaker, AudioSource thunderSpeaker)
        {
            weather = source;
            rain = rainSpeaker;
            thunder = thunderSpeaker;
        }

        void OnEnable() => weather.Struck += OnStruck;
        void OnDisable() => weather.Struck -= OnStruck;

        void Update()
        {
            rain.volume = weather.Now.Rain * RainVolume;
            var wanted = rain.volume > 0.001f;
            if (wanted && !rain.isPlaying) rain.Play();
            if (!wanted && rain.isPlaying) rain.Stop();
        }

        void OnStruck(float degrees, float metres)
        {
            thunder.transform.position = Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * 30f;
            thunder.volume = Mathf.Lerp(0.9f, 0.35f, metres / 1100f);
            thunder.pitch = Random.Range(0.85f, 1.1f);
            thunder.PlayDelayed(metres / SoundPerSecond);
        }
    }
}
