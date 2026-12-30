using System;

namespace CouchDuck.Core.Content
{
    /// <summary>One time of day with its weather, from looks.json. Colours are written like on a web page: #ff8800.</summary>
    [Serializable]
    public sealed class LookDef
    {
        public string id;
        /// <summary>What the TV calls the chapter that looks like this.</summary>
        public string name;

        /// <summary>Where the sun or the moon stands: degrees to the right of straight ahead, and above the horizon.</summary>
        public float sunDegrees, sunHeight;
        public float sunStrength;
        public string sunColour;

        /// <summary>The light where the sun does not come: from above, from the side and from the ground.</summary>
        public string shadeSky, shadeSide, shadeGround;
        /// <summary>How much things shine in the light of the sky, from 0 to 1. Little at night.</summary>
        public float shine;

        public string skyHigh, skyLow;
        /// <summary>Around the sun.</summary>
        public string skyGlow;
        /// <summary>0 is a clear sky, 1 is covered.</summary>
        public float clouds;
        public string cloudColour;

        /// <summary>What far hills fade to, and after how many metres nothing else is left.</summary>
        public string haze;
        public float hazeMetres;

        public string water;
        /// <summary>The trees across the lake, as the water shows them.</summary>
        public string farShore;

        /// <summary>1 is a calm day.</summary>
        public float wind;
        /// <summary>From 0 to 1.</summary>
        public float rain;
        /// <summary>About how long from one lightning to the next. 0 is none.</summary>
        public float lightningSeconds;

        public string[] Colours => new[] { sunColour, shadeSky, shadeSide, shadeGround, skyHigh, skyLow, skyGlow, cloudColour, haze, water, farShore };
    }
}
