using System.IO;
using UnityEditor;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Small helpers shared by the scene and prefab builders.</summary>
    static class BuildParts
    {
        const string MaterialFolder = "Assets/CouchDuck/Materials";

        public static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            Object.DestroyImmediate(box.GetComponent<Collider>());
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
            return box;
        }

        public static Material Paint(string name, Color color)
        {
            var material = Load(name, "Universal Render Pipeline/Lit");
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.1f);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>Flat bright colour that ignores the light, for flashes and tracers.</summary>
        public static Material Glow(string name, Color color)
        {
            var material = Load(name, "Universal Render Pipeline/Unlit");
            material.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>Like Glow, but every particle brings its own colour.</summary>
        public static Material Sparkle(string name) => Load(name, "Universal Render Pipeline/Particles/Unlit");

        /// <summary>Loads a sound made by art/sounds.py.</summary>
        public static AudioClip Sound(string name) =>
            AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/CouchDuck/Audio/{name}.wav");

        public static Transform Child(string name, Transform parent, Vector3 position = default)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = position;
            return child;
        }

        public static Material Sky()
        {
            var material = Load("Sky", "Skybox/Procedural");
            material.SetFloat("_AtmosphereThickness", 0.8f);
            material.SetColor("_GroundColor", new Color(0.45f, 0.5f, 0.48f));
            EditorUtility.SetDirty(material);
            return material;
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // Reuses the existing file so rebuilding does not change ids and create noisy diffs.
        static Material Load(string name, string shader)
        {
            EnsureFolder(MaterialFolder);
            var path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
