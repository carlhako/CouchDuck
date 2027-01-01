using System;
using System.IO;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Tv
{
    /// <summary>Lets a test see what is on the TV of the built game: "-mouse -tvPicture file.png". Test-Build in tools/unity.ps1 compares it with a good one.</summary>
    static class TvPicture
    {
        const string Argument = "-tvPicture";

        public static void SaveIfAsked(RenderTexture picture)
        {
            var file = TestStart.After(Argument, Environment.GetCommandLineArgs());
            if (file == null || !GameBoot.MouseForced) return;
            var before = RenderTexture.active;
            RenderTexture.active = picture;
            var copy = new Texture2D(picture.width, picture.height, TextureFormat.RGB24, false);
            copy.ReadPixels(new Rect(0, 0, picture.width, picture.height), 0, 0);
            RenderTexture.active = before;
            File.WriteAllBytes(file, copy.EncodeToPNG());
            UnityEngine.Object.Destroy(copy);
        }
    }
}
