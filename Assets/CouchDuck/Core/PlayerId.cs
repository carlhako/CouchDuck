using System;

namespace CouchDuck.Core
{
    /// <summary>Identifies who did something. Every event that involves a player carries one.</summary>
    public readonly struct PlayerId : IEquatable<PlayerId>
    {
        public static readonly PlayerId First = new PlayerId(0);

        public readonly int Seat;

        public PlayerId(int seat)
        {
            if (seat < 0) throw new ArgumentOutOfRangeException(nameof(seat));
            Seat = seat;
        }

        public bool Equals(PlayerId other) => Seat == other.Seat;
        public override bool Equals(object obj) => obj is PlayerId other && Equals(other);
        public override int GetHashCode() => Seat;
        public override string ToString() => $"Player {Seat + 1}";
        public static bool operator ==(PlayerId a, PlayerId b) => a.Equals(b);
        public static bool operator !=(PlayerId a, PlayerId b) => !a.Equals(b);
    }
}
