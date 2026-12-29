using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Unity keeps its own copy of every shader, and once in a while that copy breaks while the file is fine.
    /// Whatever uses it is then bright purple and in the wrong place. Importing the file again repairs it.</summary>
    public static class ShaderCare
    {
        const string Folder = "Assets/CouchDuck/Shaders";

        public static IEnumerable<string> Files =>
            AssetDatabase.FindAssets("t:Shader", new[] { Folder }).Select(AssetDatabase.GUIDToAssetPath);

        public static bool Works(string file)
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(file);
            return shader != null && shader.isSupported;
        }

        public static void RepairBroken()
        {
            foreach (var file in Files.Where(file => !Works(file)).ToArray())
            {
                AssetDatabase.ImportAsset(file, ImportAssetOptions.ForceUpdate);
                if (Works(file)) Debug.Log($"CouchDuck: repaired {file}");
                else Debug.LogError($"CouchDuck: {file} does not work, what it draws will be purple");
            }
        }
    }
}
