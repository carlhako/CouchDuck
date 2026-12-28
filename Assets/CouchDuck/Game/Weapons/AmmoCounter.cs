using UnityEngine;

namespace CouchDuck.Game.Weapons
{
    public enum AmmoState { Fine, Low, Empty }

    /// <summary>The little screen on the back of a gun: shots left in the magazine, then the spare rounds, like 6/16.</summary>
    public sealed class AmmoCounter : MonoBehaviour
    {
        /// <summary>For each of the two numbers. ContentRules keeps the ammo below 100.</summary>
        public const int Digits = 2;

        [SerializeField] Gun gun;
        [SerializeField] Transform row;
        [SerializeField] CounterDigit[] loaded;
        [SerializeField] CounterDigit[] spare;
        [SerializeField] float loadedStep;
        [SerializeField] float spareStep;
        [SerializeField] Material fine;
        [SerializeField] Material low;
        [SerializeField] Material empty;
        [SerializeField] Material dim;

        int shownLoaded = -1;
        int shownSpare = -1;

        /// <param name="everything">Holds all digits and slides sideways, so short numbers stay in the middle.</param>
        /// <param name="loadedDigits">From left to right. So are the spare ones.</param>
        /// <param name="loadedWidth">From one loaded digit to the next.</param>
        /// <param name="spareWidth">From one spare digit to the next.</param>
        public void Configure(Gun owner, Transform everything, CounterDigit[] loadedDigits, CounterDigit[] spareDigits, float loadedWidth, float spareWidth)
        {
            gun = owner;
            row = everything;
            loaded = loadedDigits;
            spare = spareDigits;
            loadedStep = loadedWidth;
            spareStep = spareWidth;
        }

        public void Paint(Material fineColour, Material lowColour, Material emptyColour, Material spareColour)
        {
            fine = fineColour;
            low = lowColour;
            empty = emptyColour;
            dim = spareColour;
        }

        public static AmmoState StateOf(int loaded, int magazine, float lowShare) =>
            loaded == 0 ? AmmoState.Empty : loaded <= magazine * lowShare ? AmmoState.Low : AmmoState.Fine;

        /// <summary>The digit in one place of a number, or null where a leading zero would be.</summary>
        /// <param name="place">0 for the ones, 1 for the tens.</param>
        public static int? DigitAt(int number, int place)
        {
            for (var i = 0; i < place; i++) number /= 10;
            return number == 0 && place > 0 ? (int?)null : number % 10;
        }

        void LateUpdate()
        {
            var weapon = gun.Weapon;
            if (weapon.Loaded == shownLoaded && weapon.Reserve == shownSpare) return;
            shownLoaded = weapon.Loaded;
            shownSpare = weapon.Reserve;

            var state = StateOf(weapon.Loaded, weapon.Magazine, gun.Runner.Content.Controls.lowAmmoShare);
            var colour = state == AmmoState.Empty ? empty : state == AmmoState.Low ? low : fine;
            // Both numbers hug the slash, the loaded one from the left and the spare one from the right.
            var blankLeft = 0;
            var blankRight = 0;
            for (var i = 0; i < Digits; i++)
            {
                var digit = DigitAt(shownLoaded, Digits - 1 - i);
                if (digit == null) blankLeft++;
                loaded[i].Show(digit, colour);
            }

            var spareLength = shownSpare < 10 ? 1 : Digits;
            for (var i = 0; i < Digits; i++)
            {
                if (i >= spareLength) blankRight++;
                spare[i].Show(i < spareLength ? DigitAt(shownSpare, spareLength - 1 - i) : null, dim);
            }

            row.localPosition = Vector3.right * ((blankRight * spareStep - blankLeft * loadedStep) / 2f);
        }
    }
}
