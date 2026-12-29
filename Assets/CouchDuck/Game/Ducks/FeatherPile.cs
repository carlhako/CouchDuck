using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>
    /// All feathers of one kind of duck, in the air and on the ground. The particle system only draws them, FeatherFall says where they are.
    /// One that lies still costs no work.
    /// </summary>
    public sealed class FeatherPile
    {
        const float Forever = 100000f;

        readonly ParticleSystem system;
        readonly ParticleSystem.Particle[] drawn;
        readonly FeatherFall[] falls;
        readonly float[] ages;
        int count, next;

        /// <param name="most">After that the oldest ones are used again.</param>
        public FeatherPile(ParticleSystem particles, int most)
        {
            system = particles;
            drawn = new ParticleSystem.Particle[most];
            falls = new FeatherFall[most];
            ages = new float[most];
        }

        /// <summary>How many there are, in the air and on the ground.</summary>
        public int Count => count;

        /// <param name="kind">Which of the shapes of the particle system.</param>
        public void Add(FeatherFall fall, int kind, float size)
        {
            var i = next;
            next = (next + 1) % drawn.Length;
            count = Mathf.Max(count, i + 1);
            (falls[i], ages[i]) = (fall, 0f);
            drawn[i] = new ParticleSystem.Particle { startColor = Color.white, startSize = size, startLifetime = Forever, remainingLifetime = Forever };
            drawn[i].SetMeshIndex(kind);
            Place(i);
        }

        /// <summary>They lie there until this is called. Takes those still in the air too.</summary>
        public void Clear()
        {
            count = next = 0;
            system.Clear();
        }

        public void Step(float seconds)
        {
            var moved = false;
            for (var i = 0; i < count; i++)
            {
                if (ages[i] > falls[i].LandsAfter) continue;
                ages[i] += seconds;
                Place(i);
                moved = true;
            }

            if (moved) system.SetParticles(drawn, count);
        }

        void Place(int i)
        {
            var pose = falls[i].At(ages[i]);
            drawn[i].position = pose.position;
            drawn[i].rotation3D = pose.rotation.eulerAngles;
        }
    }
}
