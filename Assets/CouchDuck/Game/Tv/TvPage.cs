using System;
using System.Collections.Generic;

namespace CouchDuck.Game.Tv
{
    /// <summary>What the TV shows. Says nothing about how it looks, so pages can be tested without a screen.</summary>
    public sealed class TvPage
    {
        public string Title = "";
        /// <summary>About a nightmare level, so everything is red.</summary>
        public bool Nightmare;
        /// <summary>Top right, small.</summary>
        public string Corner = "";
        /// <summary>The one thing to see from the corner of your eye.</summary>
        public string Headline = "";
        /// <summary>Twice the size, for a few characters.</summary>
        public bool HugeHeadline;
        /// <summary>Big ones under the headline, true for those you have. Null for a page without.</summary>
        public bool[] Stars;
        public string Detail = "";
        /// <summary>A row above the choices, for the parts of a page that is too long. Mostly empty.</summary>
        public readonly List<TvChoice> Tabs = new List<TvChoice>();
        /// <summary>Which of them you see now. The first is 0.</summary>
        public int Tab;
        /// <summary>Choices are flat and go two in a row, with the note beside the label.</summary>
        public bool InPairs;
        public readonly List<TvChoice> Choices = new List<TvChoice>();
        /// <summary>Lines with columns, all with the same number of them. Only to read. Mostly empty.</summary>
        public readonly List<TvRow> Table = new List<TvRow>();
        /// <summary>One small line under the choices.</summary>
        public string Footer = "";
        /// <summary>The row at the bottom, for going to other pages.</summary>
        public readonly List<TvChoice> Links = new List<TvChoice>();
    }

    public enum TvRowLook { Plain, Header, Bright }

    /// <summary>One line of a table.</summary>
    public sealed class TvRow
    {
        public readonly TvRowLook Look;
        public readonly string[] Cells;

        public TvRow(TvRowLook look, params string[] cells) => (Look, Cells) = (look, cells);
    }

    /// <summary>A button. Shoot it to choose it.</summary>
    public sealed class TvChoice
    {
        public readonly string Label;
        public readonly string Note;
        /// <summary>A line between the two that says what you get. Makes the button bigger. Mostly empty.</summary>
        public readonly string Detail;
        /// <summary>Small ones beside the note, true for those you have. Mostly null.</summary>
        public readonly bool[] Stars;
        /// <summary>Null if it cannot be chosen now.</summary>
        public readonly Action Chosen;

        public TvChoice(string label, string note, Action chosen, string detail = "", bool[] stars = null) =>
            (Label, Note, Chosen, Detail, Stars) = (label, note, chosen, detail, stars);
    }
}
