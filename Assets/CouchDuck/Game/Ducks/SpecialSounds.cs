using System;
using System.Collections.Generic;
using CouchDuck.Core.Weapons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The sound of a special, from where it happens.</summary>
    public sealed class SpecialSounds : MonoBehaviour
    {
        [SerializeField] DuckSpecials specials;
        [SerializeField] AudioSource[] speakers;
        // In the order of SpecialDef.Kinds.
        [SerializeField] AudioClip[] clips;

        int next;

        public AudioClip[] Clips => clips;

        public void Configure(DuckSpecials duckSpecials, AudioSource[] sources, AudioClip[] oneForEachKind)
        {
            specials = duckSpecials;
            speakers = sources;
            clips = oneForEachKind;
        }

        void OnEnable() => specials.WentOff += Play;
        void OnDisable() => specials.WentOff -= Play;

        void Play(SpecialDef special, Vector3 from, IReadOnlyList<Vector3> reached)
        {
            // These two are only something when they get to another duck.
            var spreads = special.kind == SpecialDef.Bounce || special.kind == SpecialDef.Fire;
            if (spreads && reached.Count == 0) return;

            var speaker = speakers[next];
            next = (next + 1) % speakers.Length;
            speaker.transform.position = special.kind == SpecialDef.Fire ? reached[0] : from;
            speaker.pitch = Random.Range(0.94f, 1.07f);
            speaker.PlayOneShot(clips[Array.IndexOf(SpecialDef.Kinds, special.kind)]);
        }
    }
}
