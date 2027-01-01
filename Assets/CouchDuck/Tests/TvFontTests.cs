using System.Linq;
using CouchDuck.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.TextCore.Text;

namespace CouchDuck.Tests
{
    public class TvFontTests
    {
        static FontAsset Load(string path) => AssetDatabase.LoadAssetAtPath<FontAsset>(path);

        // If Unity has to draw a letter during the game, it can damage all others, see TvFont.
        [TestCase(TvFont.RegularPath)]
        [TestCase(TvFont.BoldPath)]
        public void Every_letter_of_the_tv_is_drawn_in_advance(string path)
        {
            var font = Load(path);
#pragma warning disable CS0618
            Assert.That(font.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Static));
#pragma warning restore CS0618
            Assert.That(TvFont.Letters.Select(letter => (uint)letter), Is.SubsetOf(font.characterTable.Select(character => character.unicode)));
        }

        [Test]
        public void Bold_words_use_the_bold_letters() =>
            Assert.That(Load(TvFont.RegularPath).fontWeightTable[7].regularTypeface, Is.EqualTo(Load(TvFont.BoldPath)));
    }
}
