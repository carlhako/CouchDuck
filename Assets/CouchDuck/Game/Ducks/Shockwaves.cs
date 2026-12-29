using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>See-through balls that grow out of a special. They are reused, the oldest first.</summary>
    public sealed class Shockwaves : MonoBehaviour
    {
        static readonly int BaseColour = Shader.PropertyToID("_BaseColor");

        [SerializeField] Renderer[] balls;

        (float radius, float lasts, float age, Color colour)[] waves;
        MaterialPropertyBlock look;
        int next;

        public Renderer[] Balls => balls;

        /// <param name="shells">A metre across.</param>
        public void Configure(Renderer[] shells) => balls = shells;

        void Awake()
        {
            waves = new (float, float, float, Color)[balls.Length];
            look = new MaterialPropertyBlock();
        }

        public void Show(Vector3 at, float radius, float seconds, Color colour)
        {
            waves[next] = (radius, seconds, 0f, colour);
            balls[next].transform.position = at;
            balls[next].enabled = true;
            Draw(next);
            next = (next + 1) % balls.Length;
        }

        void Update()
        {
            for (var i = 0; i < balls.Length; i++)
            {
                if (!balls[i].enabled) continue;
                waves[i].age += Time.deltaTime;
                balls[i].enabled = waves[i].age < waves[i].lasts;
                Draw(i);
            }
        }

        void Draw(int i)
        {
            var (radius, lasts, age, colour) = waves[i];
            var (size, bright) = ShockwaveMotion.At(age, lasts);
            balls[i].transform.localScale = Vector3.one * (2f * radius * size);
            colour.a *= bright;
            look.SetColor(BaseColour, colour);
            balls[i].SetPropertyBlock(look);
        }
    }
}
