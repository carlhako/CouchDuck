using System;
using System.Collections.Generic;

namespace CouchDuck.Game.Tv
{
    /// <summary>What the TV shows. Says nothing about how it looks, so pages can be tested without a screen.</summary>
    public sealed class TvPage
    {
        public string Title = "";
        /// <summary>Top right, small.</summary>
        public string Corner = "";
        /// <summary>The one thing to see from the corner of your eye.</summary>
        public string Headline = "";
        /// <summary>Twice the size, for a few characters.</summary>
        public bool HugeHeadline;
        public string Detail = "";
        /// <summary>Choices are flat and go two in a row, with the note beside the label.</summary>
        public bool InPairs;
        public readonly List<TvChoice> Choices = new List<TvChoice>();
        /// <summary>The row at the bottom, for going to other pages.</summary>
        public readonly List<TvChoice> Links = new List<TvChoice>();
    }

    /// <summary>A button. Shoot it to choose it.</summary>
    public sealed class TvChoice
    {
        public readonly string Label;
        public readonly string Note;
        /// <summary>Null if it cannot be chosen now.</summary>
        public readonly Action Chosen;

        public TvChoice(string label, string note, Action chosen) => (Label, Note, Chosen) = (label, note, chosen);
    }
}
