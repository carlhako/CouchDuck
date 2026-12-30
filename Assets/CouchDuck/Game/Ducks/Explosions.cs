using System.Linq;
using CouchDuck.Core;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>When a duck explodes, tells Core which ducks are close enough, and shows the bang: a blast, scraps of balloon, and the noise.</summary>
    public sealed class Explosions : MonoBehaviour
    {
        const int Scraps = 26;

        [SerializeField] HuntRunner runner;
        [SerializeField] DuckFlock flock;
        [SerializeField] BlastEffect blast;
        [SerializeField] ParticleSystem scraps;
        [SerializeField] AudioSource[] speakers;
        [SerializeField] AudioClip bang;

        EventBus events;
        int next;

        public AudioClip Sound => bang;

        public void Configure(HuntRunner huntRunner, DuckFlock duckFlock, BlastEffect blastEffect, ParticleSystem flyingScraps, AudioSource[] sources, AudioClip clip)
        {
            runner = huntRunner;
            flock = duckFlock;
            blast = blastEffect;
            scraps = flyingScraps;
            speakers = sources;
            bang = clip;
        }

        void Start()
        {
            events = runner.Hunt.Events;
            events.Subscribe<DuckExploded>(OnExploded);
        }

        void OnDestroy() => events?.Unsubscribe<DuckExploded>(OnExploded);

        void OnExploded(DuckExploded exploded)
        {
            var origin = flock.Find(exploded.Duck);
            if (origin == null) return;
            var from = origin.transform.position;
            foreach (var (duck, _) in DuckSpecials.Closest(flock.InReach.Select(d => (d.Duck, d.transform.position)), from, exploded.Reach, 0))
                runner.Hunt.BlastReached(exploded, duck);

            blast.Boom(from, exploded.Reach);
            scraps.Throw(Scraps, from, 0.3f, 4f, 14f);
            // Takes turns, so a row of them does not drag each other's sound across the sky.
            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = from;
            speaker.pitch = Random.Range(0.9f, 1.15f);
            speaker.PlayOneShot(bang);
        }
    }
}
