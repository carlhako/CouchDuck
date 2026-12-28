using System.Collections.Generic;
using CouchDuck.Core.Weapons;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What you see and hear of a special: the line of a bounce, a blast, flames and ice.</summary>
    public sealed class SpecialEffects : MonoBehaviour
    {
        const float LineSeconds = 0.18f;
        const float LineWidth = 0.09f;
        const float FlashSeconds = 0.14f;
        const float FlashShare = 0.3f;
        const float BlastSeconds = 0.4f;
        const float FlamesPerSecond = 50f;
        const int Sparks = 8, Chunks = 45, Shards = 14;

        [SerializeField] DuckSpecials specials;
        [SerializeField] DuckFlock flock;
        [SerializeField] ParticleSystem fire;
        [SerializeField] ParticleSystem blast;
        [SerializeField] ParticleSystem ice;
        [SerializeField] LineRenderer line;
        [SerializeField] Transform flash;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip bounceSound;
        [SerializeField] AudioClip blastSound;
        [SerializeField] AudioClip fireSound;
        [SerializeField] AudioClip freezeSound;

        int next;
        float lineLeft;
        float flashLeft;
        float flashSize;
        float flamesDue;

        public AudioClip[] Clips => new[] { bounceSound, blastSound, fireSound, freezeSound };

        public void Configure(DuckSpecials duckSpecials, DuckFlock duckFlock, AudioSource[] sources)
        {
            specials = duckSpecials;
            flock = duckFlock;
            speakers = sources;
        }

        public void SetLooks(ParticleSystem flames, ParticleSystem chunks, ParticleSystem shards, LineRenderer bounceLine, Transform flashBall)
        {
            fire = flames;
            blast = chunks;
            ice = shards;
            line = bounceLine;
            flash = flashBall;
        }

        public void SetSounds(AudioClip bounce, AudioClip explosion, AudioClip catching, AudioClip freezing)
        {
            bounceSound = bounce;
            blastSound = explosion;
            fireSound = catching;
            freezeSound = freezing;
        }

        void OnEnable() => specials.WentOff += Show;
        void OnDisable() => specials.WentOff -= Show;

        void Show(SpecialDef special, Vector3 from, IReadOnlyList<Vector3> reached)
        {
            switch (special.kind)
            {
                case SpecialDef.Bounce:
                    if (reached.Count == 0) return;
                    DrawBounce(from, reached);
                    Play(bounceSound, from);
                    break;
                case SpecialDef.Blast:
                    Explode(from, special.reach);
                    Play(blastSound, from);
                    break;
                case SpecialDef.Fire:
                    if (reached.Count > 0) Play(fireSound, reached[0]);
                    break;
                case SpecialDef.Freeze:
                    Emit(ice, from, Shards);
                    foreach (var at in reached) Emit(ice, at, Shards);
                    Play(freezeSound, from);
                    break;
            }
        }

        void DrawBounce(Vector3 from, IReadOnlyList<Vector3> reached)
        {
            line.positionCount = reached.Count + 1;
            line.SetPosition(0, from);
            for (var i = 0; i < reached.Count; i++)
            {
                line.SetPosition(i + 1, reached[i]);
                Emit(fire, reached[i], Sparks);
            }

            lineLeft = LineSeconds;
        }

        // The chunks fly exactly as far as the blast reaches, so you can see who was in it.
        void Explode(Vector3 at, float reach)
        {
            var main = blast.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(BlastSeconds * 0.6f, BlastSeconds);
            main.startSpeed = new ParticleSystem.MinMaxCurve(reach / BlastSeconds * 0.4f, reach / BlastSeconds);
            Emit(blast, at, Chunks);
            flash.position = at;
            flashSize = reach * FlashShare;
            flashLeft = FlashSeconds;
        }

        void Update()
        {
            flamesDue += FlamesPerSecond * Time.deltaTime;
            var flames = (int)flamesDue;
            flamesDue -= flames;
            if (flames > 0)
                foreach (var duck in flock.OnFire) Emit(fire, duck.transform.position, flames);

            line.enabled = lineLeft > 0f;
            line.widthMultiplier = LineWidth * Mathf.Clamp01(lineLeft / LineSeconds);
            lineLeft -= Time.deltaTime;

            flash.gameObject.SetActive(flashLeft > 0f);
            flash.localScale = Vector3.one * (flashSize * Mathf.Sin(Mathf.PI * Mathf.Clamp01(flashLeft / FlashSeconds)));
            flashLeft -= Time.deltaTime;
        }

        static void Emit(ParticleSystem system, Vector3 at, int count) =>
            system.Emit(new ParticleSystem.EmitParams { position = at, applyShapeToPosition = true }, count);

        void Play(AudioClip clip, Vector3 at)
        {
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = at;
            speaker.pitch = Random.Range(0.94f, 1.07f);
            speaker.PlayOneShot(clip);
        }
    }
}
