using UnityEngine;

namespace CouchDuck.Game.Ducks
{
    /// <summary>The way something takes through the air, by how many metres of it are behind it.</summary>
    public interface IRoute
    {
        /// <summary>In metres.</summary>
        float Length { get; }
        Pose At(float metres);
        /// <summary>How big it is there. 1 is its real size.</summary>
        float SizeAt(float metres);
    }
}
