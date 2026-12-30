using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What a swarm sounds like: hundreds of wings, screams when it breaks apart, a rush when it pulls together, and birds that fall in the water.</summary>
    public sealed class CrowdSounds : MonoBehaviour
    {
        const float Loudness = 0.5f, LoudApart = 0.85f, FadePerSecond = 0.8f;
        // They fall by the dozen. One splash for each would only be noise.
        const float SplashEvery = 0.07f;

        [SerializeField] CrowdBoss boss;
        [SerializeField] AudioSource wings;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip form;
        [SerializeField] AudioClip apart;
        [SerializeField] AudioClip hit;
        [SerializeField] AudioClip beaten;
        [SerializeField] AudioClip splash;
        [SerializeField] AudioClip thud;

        int next;
        float splashAt;

        public AudioClip[] Clips => new[] { wings.clip, form, apart, hit, beaten, splash, thud };

        public void Configure(CrowdBoss crowdBoss, AudioSource wingSpeaker, AudioSource[] sources, AudioClip formClip, AudioClip apartClip, AudioClip hitClip,
            AudioClip beatenClip, AudioClip splashClip, AudioClip thudClip)
        {
            boss = crowdBoss;
            wings = wingSpeaker;
            speakers = sources;
            form = formClip;
            apart = apartClip;
            hit = hitClip;
            beaten = beatenClip;
            splash = splashClip;
            thud = thudClip;
        }

        void OnEnable()
        {
            boss.Formed += OnFormed;
            boss.Broke += OnBroke;
            boss.Hit += OnHit;
            boss.Beaten += OnBeaten;
            boss.Landed += OnLanded;
        }

        void OnDisable()
        {
            boss.Formed -= OnFormed;
            boss.Broke -= OnBroke;
            boss.Hit -= OnHit;
            boss.Beaten -= OnBeaten;
            boss.Landed -= OnLanded;
        }

        void OnFormed(Vector3 at) => Play(form, at, 0.8f);
        void OnBroke(Vector3 at) => Play(apart, at, 1f);
        void OnBeaten(Vector3 at) => Play(beaten, at, 1f);
        // One bird is a small thing, a dozen of them is not.
        void OnHit(Vector3 at, int birds) => Play(hit, at, birds > 1 ? 1f : 0.5f);

        void OnLanded(Vector3 at, bool water)
        {
            if (Time.time < splashAt) return;
            splashAt = Time.time + SplashEvery;
            Play(water ? splash : thud, at, 0.45f);
        }

        void Update()
        {
            var crowd = boss.Crowd;
            var wanted = crowd.Count == 0 ? 0f : crowd.Apart ? LoudApart : Loudness;
            wings.volume = Mathf.MoveTowards(wings.volume, wanted, FadePerSecond * Time.deltaTime);
            if (wings.isPlaying != wings.volume > 0f)
            {
                if (wings.isPlaying) wings.Stop();
                else wings.Play();
            }

            wings.transform.position = crowd.Now.Middle;
            wings.pitch = crowd.Apart ? 1.15f : 1f;
        }

        // Takes turns, so quick shots do not drag each other's sound across the sky.
        void Play(AudioClip clip, Vector3 at, float volume)
        {
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = at;
            speaker.pitch = Random.Range(0.92f, 1.1f);
            speaker.PlayOneShot(clip, volume);
        }
    }
}
