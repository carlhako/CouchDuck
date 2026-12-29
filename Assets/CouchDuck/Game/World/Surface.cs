namespace CouchDuck.Game.World
{
    /// <summary>What something lands on. The default is dry ground at height 0.</summary>
    public readonly struct Surface
    {
        /// <summary>Of the ground, or of the water if there is any.</summary>
        public float Height { get; }
        /// <summary>How deep the water is, in metres. 0 on land.</summary>
        public float Depth { get; }
        public bool Water => Depth > 0f;

        public Surface(float height, float depth = 0f)
        {
            Height = height;
            Depth = depth;
        }
    }
}
