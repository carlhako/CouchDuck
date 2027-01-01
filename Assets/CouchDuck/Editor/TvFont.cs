using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

namespace CouchDuck.Editor
{
    /// <summary>
    /// Draws all letters of the TV in advance. Unity can also draw each one the first time it is needed, but it keeps the letters it works on
    /// in lists without a lock. Now and then every second letter was missing and the others had the wrong width, until the next start.
    /// Tv.tss uses these fonts, and the text generator that can work with them. They are only made if they are not there, so delete them to draw them again.
    /// </summary>
    public static class TvFont
    {
        public const string RegularPath = "Assets/CouchDuck/Settings/TV font.asset";
        public const string BoldPath = "Assets/CouchDuck/Settings/TV font bold.asset";
        const string Source = "Assets/CouchDuck/Fonts/Aileron-{0}.otf";
        const int LetterSize = 90, Padding = 9, PictureSize = 1024;
        // In the list of weights of a font, 400 is normal and 700 is bold.
        const int Bold = 7;

        // Big numbers get the separator Windows uses in that country, and some of those are not on a keyboard.
        const char NoBreakSpace = '\u00a0', NarrowSpace = '\u202f';
        public static readonly string Letters = new string(Enumerable.Range(' ', '~' - ' ' + 1).Select(i => (char)i).ToArray())
            + "\u2019\u2018\u201c\u201d\u2013\u2014\u2026\u00d7" + NoBreakSpace + NarrowSpace;

        public static void Build()
        {
            if (AssetDatabase.LoadAssetAtPath<FontAsset>(RegularPath) != null && AssetDatabase.LoadAssetAtPath<FontAsset>(BoldPath) != null) return;
            var bold = Draw("Bold", BoldPath);
            var regular = Draw("Regular", RegularPath);
            regular.fontWeightTable[Bold].regularTypeface = bold;
            EditorUtility.SetDirty(regular);
            AssetDatabase.SaveAssets();
        }

        static FontAsset Draw(string weight, string path)
        {
            var source = AssetDatabase.LoadAssetAtPath<Font>(string.Format(Source, weight));
            var font = FontAsset.CreateFontAsset(source, LetterSize, Padding, GlyphRenderMode.SDFAA, PictureSize, PictureSize, AtlasPopulationMode.Dynamic, false);
            font.TryAddCharacters(Letters, out var missing, true);
            // A space looks the same everywhere.
            foreach (var space in (missing ?? "").Where(char.IsWhiteSpace))
                font.characterTable.Add(new Character(space, font, font.characterLookupTable[' '].glyph));
            var gone = new string((missing ?? "").Where(letter => !char.IsWhiteSpace(letter)).ToArray());
            if (gone != "") Debug.LogError($"The font of the TV has no {gone}");
            // From here on Unity never draws a letter by itself. It would rather have us use its new text generator, which cannot do that.
#pragma warning disable CS0618
            font.atlasPopulationMode = AtlasPopulationMode.Static;
#pragma warning restore CS0618

            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(font, path);
            font.atlasTexture.name = font.name + " letters";
            font.material.name = font.name + " material";
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            AssetDatabase.AddObjectToAsset(font.material, font);
            EditorUtility.SetDirty(font);
            return font;
        }
    }
}
