using UnityEngine;

namespace CouchDuck.Game.World
{
    /// <summary>Lightning that comes down on something in front of you, and not behind the hills. As soft and as slow as the flash in the sky, see FlashMotion.</summary>
    public sealed class Bolt : MonoBehaviour
    {
        // How far up it starts, how far to the side at most, and how far each corner is off the straight way.
        const float Up = 55f, Aside = 9f, Jagged = 1.7f;
        static readonly Color Colour = new Color(0.72f, 0.85f, 1f);

        [SerializeField] LineRenderer line;

        float age = FlashMotion.Seconds;

        public LineRenderer Line => line;

        public void Configure(LineRenderer streak) => line = streak;

        public void Strike(Vector3 at)
        {
            var from = at + new Vector3(Random.Range(-Aside, Aside), Up, Random.Range(0f, Aside));
            for (var i = 0; i < line.positionCount; i++)
            {
                var share = i / (line.positionCount - 1f);
                // Straight at both ends, so it does hit what it should.
                var off = Random.insideUnitSphere * (Jagged * Mathf.Sqrt(4f * share * (1f - share)));
                line.SetPosition(i, Vector3.Lerp(from, at, share) + off);
            }

            age = 0f;
        }

        void Update()
        {
            age += Time.deltaTime;
            var bright = FlashMotion.At(age);
            line.enabled = bright > 0f;
            if (!line.enabled) return;
            line.startColor = line.endColor = new Color(Colour.r, Colour.g, Colour.b, bright);
        }
    }
}
