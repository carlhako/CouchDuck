using System;
using System.IO;
using CouchDuck.Core.Save;
using UnityEngine;

namespace CouchDuck.Game.Save
{
    /// <summary>
    /// The save file on disk. Writes a new file next to the old one and then swaps them, so a crash halfway loses nothing.
    /// The one before is kept as a backup.
    /// </summary>
    public sealed class SaveFile
    {
        readonly string path;

        string Backup => path + ".backup";
        string Broken => path + ".broken";

        public SaveFile(string path) => this.path = path;

        /// <summary>The saved game, or else its backup, or else a new game. Throws if a file is there but Windows will not let us read it.</summary>
        public SaveData Load()
        {
            var save = Read(path);
            if (save == null && File.Exists(path))
            {
                // Out of the way, so the next save does not push it over the good backup.
                Debug.LogWarning($"CouchDuck: could not make sense of {path}. Kept a copy as {Broken}");
                File.Copy(path, Broken, true);
                File.Delete(path);
            }

            return save ?? Read(Backup) ?? new SaveData();
        }

        public void Write(SaveData save)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var fresh = path + ".new";
            using (var stream = File.Create(fresh))
            using (var writer = new StreamWriter(stream))
            {
                writer.Write(JsonUtility.ToJson(save, true));
                writer.Flush();
                stream.Flush(true);
            }

            if (File.Exists(path)) File.Replace(fresh, path, Backup);
            else File.Move(fresh, path);
        }

        /// <summary>Null if there is no such file or it is damaged or from a newer game.</summary>
        static SaveData Read(string file)
        {
            if (!File.Exists(file)) return null;
            try
            {
                // Starts at 0, so a file without a version is not mistaken for a good one.
                var save = new SaveData { version = 0 };
                JsonUtility.FromJsonOverwrite(File.ReadAllText(file), save);
                return save.version >= 1 && save.version <= SaveData.CurrentVersion ? save : null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
