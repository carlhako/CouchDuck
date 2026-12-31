namespace CouchDuck.Game.Tv
{
    /// <summary>What can be done about a TV without text, from the smallest to the biggest.</summary>
    public enum TvCure { None, NewPage, NewScreen, NewFont }

    /// <summary>
    /// Decides what to do about a TV that stays empty. Nobody knows yet why that happens, so it tries one cure at a time,
    /// and the one that helped tells where to look.
    /// </summary>
    public sealed class TvHealth
    {
        // One look can fall right between two pages.
        const int LooksToBeSure = 2;

        int emptyLooks;
        TvCure tried;
        bool gaveUp, sawText;

        /// <param name="hasText">What the last look at the glass showed.</param>
        /// <param name="news">Something for the log, or null.</param>
        /// <returns>What to try now.</returns>
        public TvCure Look(bool hasText, out string news)
        {
            news = null;
            if (hasText)
            {
                if (tried != TvCure.None) news = $"the TV has text again, after {tried}";
                // So the log also shows that somebody is looking.
                else if (!sawText) news = "the TV has text";
                (emptyLooks, tried, gaveUp, sawText) = (0, TvCure.None, false, true);
                return TvCure.None;
            }

            if (gaveUp || ++emptyLooks < LooksToBeSure) return TvCure.None;
            emptyLooks = 0;
            if (tried == TvCure.NewFont)
            {
                gaveUp = true;
                news = "the TV is still empty, nothing helped";
                return TvCure.None;
            }

            tried++;
            news = $"the TV is empty, trying {tried}";
            return tried;
        }
    }
}
