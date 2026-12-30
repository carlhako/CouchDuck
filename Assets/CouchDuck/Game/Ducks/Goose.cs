using CouchDuck.Core;
using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>What a boss that honks has on top of a duck: a head that turns to you, a beak that opens with a light in it, a voice of its own, and bruises from the last time.</summary>
    [RequireComponent(typeof(DuckView))]
    public sealed class Goose : MonoBehaviour
    {
        const float OpenDegrees = 34f, BreathShare = 0.3f;
        // She looks you in the eye, but her neck has its limits. While she breathes in, her head goes back.
        const float MostTurn = 115f, BackDegrees = 24f, LimpDegrees = 40f;
        // How fast it all moves, as a share of the whole way per second.
        const float BeakSpeed = 9f, TurnSpeed = 1.6f, FadeSpeed = 9f;
        // The beak trembles as long as she honks.
        const float TremblesPerSecond = 13f, Tremble = 0.09f;
        // Where your eyes are. You never move.
        static readonly Vector3 You = new Vector3(0f, 1.2f, 0f);

        [SerializeField] Transform head;
        [SerializeField] Transform jaw;
        [SerializeField] GameObject bruises;
        [SerializeField] Renderer glow;
        [SerializeField] float glowSize;
        [SerializeField] AudioSource throat;

        HonkPhase phase;
        float open, turned, back;
        bool silenced;

        public Transform Head => head;
        public Transform Jaw => jaw;
        public GameObject Bruises => bruises;
        public Renderer Glow => glow;
        public AudioSource Throat => throat;
        public bool Honking => phase == HonkPhase.Honk;
        /// <summary>Between the halves of the beak, in the world.</summary>
        public Vector3 Mouth => glow.transform.position;

        /// <param name="light">A ball in the beak.</param>
        /// <param name="lightSize">Its scale when the beak is wide open.</param>
        public void Configure(Transform turningHead, Transform lowerBeak, GameObject blackEye, Renderer light, float lightSize, AudioSource voice)
        {
            head = turningHead;
            jaw = lowerBeak;
            bruises = blackEye;
            glow = light;
            glowSize = lightSize;
            throat = voice;
        }

        /// <param name="beaten">She was here before, and you won.</param>
        public void Arrive(bool beaten)
        {
            bruises.SetActive(beaten);
            phase = HonkPhase.Quiet;
            open = turned = back = 0f;
            throat.Stop();
            Pose(0f);
        }

        /// <param name="sound">Null for none. Stops the last one either way.</param>
        public void Begin(HonkPhase next, AudioClip sound)
        {
            phase = next;
            silenced = sound == null;
            if (silenced) return;
            throat.clip = sound;
            throat.volume = 1f;
            throat.Play();
        }

        // After the flock has put her where she is now.
        void LateUpdate() => Pose(Time.deltaTime);

        void Pose(float seconds)
        {
            var wantedOpen = phase == HonkPhase.Honk ? 1f : phase == HonkPhase.Breath ? BreathShare : 0f;
            open = Mathf.MoveTowards(open, wantedOpen, BeakSpeed * seconds);
            turned = Mathf.MoveTowards(turned, phase == HonkPhase.Quiet ? 0f : 1f, TurnSpeed * seconds);
            back = Mathf.MoveTowards(back, phase == HonkPhase.Breath ? 1f : 0f, (phase == HonkPhase.Breath ? 1f : 8f) * seconds);
            // A sound that stops at once would click.
            if (silenced) throat.volume = Mathf.MoveTowards(throat.volume, 0f, FadeSpeed * seconds);
            if (silenced && throat.volume <= 0f && throat.isPlaying) throat.Stop();

            var duck = GetComponent<DuckView>();
            var ahead = transform.rotation * Quaternion.Euler(duck.Dropped ? LimpDegrees : 0f, 0f, 0f);
            var atYou = Quaternion.RotateTowards(ahead, Quaternion.LookRotation(You - head.position), MostTurn);
            head.rotation = Quaternion.Slerp(ahead, atYou, Mathf.SmoothStep(0f, 1f, turned)) * Quaternion.Euler(-BackDegrees * back, 0f, 0f);

            var tremble = Honking ? Tremble * Mathf.Sin(Time.time * TremblesPerSecond * 2f * Mathf.PI) : 0f;
            jaw.localRotation = Quaternion.Euler(OpenDegrees * open * (1f + tremble), 0f, 0f);
            glow.enabled = open > 0.02f;
            glow.transform.localScale = Vector3.one * (glowSize * open * (1f + tremble));
        }
    }
}
