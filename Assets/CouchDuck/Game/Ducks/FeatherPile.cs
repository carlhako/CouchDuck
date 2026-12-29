using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// All feathers of one kind of duck, in the air and on the ground. The particle system only draws them, FeatherFall says where they are.
    /// One that lies still costs no work.
    /// </summary>
    public sealed class FeatherPile
    {
        // How long they still lie there once they may leave, and how much of that they spend shrinking away. The same as a dropped duck.
        const float LeaveSeconds = 3f;
        const float ShrinkSeconds = 0.4f;
        const float Forever = 100000f;

        readonly ParticleSystem system;
        readonly ParticleSystem.Particle[] drawn;
        readonly FeatherFall[] falls;
        readonly float[] ages, goneAt, sizes;
        int count, next;

        /// <param name="most">After that the oldest ones are used again.</param>
        public FeatherPile(ParticleSystem particles, int most)
        {
            system = particles;
            drawn = new ParticleSystem.Particle[most];
            falls = new FeatherFall[most];
            (ages, goneAt, sizes) = (new float[most], new float[most], new float[most]);
        }

        /// <summary>How many there are, in the air and on the ground.</summary>
        public int Count => count;

        /// <param name="kind">Which of the shapes of the particle system.</param>
        public void Add(FeatherFall fall, int kind, float size)
        {
            var i = next;
            next = (next + 1) % drawn.Length;
            count = Mathf.Max(count, i + 1);
            (falls[i], ages[i], goneAt[i], sizes[i]) = (fall, 0f, float.PositiveInfinity, size);
            drawn[i] = new ParticleSystem.Particle { startColor = Color.white, startLifetime = Forever, remainingLifetime = Forever };
            drawn[i].SetMeshIndex(kind);
            Place(i);
        }

        /// <summary>They lie there until this is called. Those still in the air get to land first.</summary>
        public void Leave()
        {
            for (var i = 0; i < count; i++) goneAt[i] = Mathf.Min(goneAt[i], Mathf.Max(ages[i], falls[i].LandsAfter) + LeaveSeconds);
        }

        public void Step(float seconds)
        {
            var moved = false;
            var left = false;
            for (var i = 0; i < count; i++)
            {
                if (ages[i] >= goneAt[i]) continue;
                left = true;
                if (ages[i] > falls[i].LandsAfter && float.IsPositiveInfinity(goneAt[i])) continue;
                ages[i] += seconds;
                Place(i);
                moved = true;
            }

            if (moved) system.SetParticles(drawn, count);
            if (left || count == 0) return;
            count = next = 0;
            system.Clear();
        }

        void Place(int i)
        {
            var pose = falls[i].At(ages[i]);
            drawn[i].position = pose.position;
            drawn[i].rotation3D = pose.rotation.eulerAngles;
            drawn[i].startSize = sizes[i] * Mathf.Clamp01((goneAt[i] - ages[i]) / ShrinkSeconds);
        }
    }
}
