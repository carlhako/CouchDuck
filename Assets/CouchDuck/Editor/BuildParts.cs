using System.IO;
using System.Linq;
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

        /// <summary>Puts a model made by art/make_model.py in the scene. Its parts are children with the names they have in the script.</summary>
        public static Transform Model(string id, Transform parent)
        {
            var file = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelImport.Folder}/{id}.fbx");
            if (file == null) throw new FileNotFoundException($"There is no model '{id}'. Make it with: tools/model.ps1 {id}");
            var model = Object.Instantiate(file, parent, false).transform;
            model.name = "Model";
            foreach (var part in model.GetComponentsInChildren<Renderer>()) part.sharedMaterial = Palette();
            return model;
        }

        /// <summary>The shape of a single part, from a model whose parts have nothing to do with each other.</summary>
        public static Mesh Part(string id, string part)
        {
            var file = $"{ModelImport.Folder}/{id}.fbx";
            return AssetDatabase.LoadAllAssetsAtPath(file).OfType<GameObject>().Where(o => o.name == part)
                .Select(o => o.GetComponent<MeshFilter>()).FirstOrDefault(f => f != null)?.sharedMesh
                ?? throw new FileNotFoundException($"There is no part '{part}' in {file}. Make it with: tools/model.ps1 {id}");
        }

        /// <summary>The one material all models share.</summary>
        public static Material Palette()
        {
            var material = Load("Palette", "Universal Render Pipeline/Lit");
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(ModelImport.Palette));
            material.SetFloat("_Smoothness", 0.1f);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>The colours of the palette for hundreds of the same thing that are drawn in one go.</summary>
        public static Material Instanced(string name)
        {
            var material = Load(name, "Universal Render Pipeline/Lit");
            material.SetTexture("_BaseMap", Palette().GetTexture("_BaseMap"));
            material.SetFloat("_Smoothness", 0.1f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>The colours of the palette for what bends in the wind, see Shaders/Plants.shader.</summary>
        public static Material Plants()
        {
            var material = FromShader("Plants", "CouchDuck/Plants");
            material.SetTexture("_BaseMap", Palette().GetTexture("_BaseMap"));
            return material;
        }

        /// <summary>The colours of the palette for a particle system that draws a lot of them at once.</summary>
        public static Material ManyOfPalette(string name)
        {
            var material = Load(name, "Universal Render Pipeline/Particles/Simple Lit");
            material.SetTexture("_BaseMap", Palette().GetTexture("_BaseMap"));
            material.SetFloat("_SpecularHighlights", 0f);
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

        /// <summary>A picture on old glass, see Shaders/TvGlass.shader. The numbers for the look are in there.</summary>
        public static Material TvGlass(string name, Texture picture)
        {
            var material = Load(name, "CouchDuck/TV glass");
            material.SetTexture("_BaseMap", picture);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>The colours of the palette, but bright whatever the light is, for the particles of a particle system.</summary>
        public static Material GlowOfPalette(string name)
        {
            var material = Load(name, "Universal Render Pipeline/Particles/Unlit");
            material.SetTexture("_BaseMap", Palette().GetTexture("_BaseMap"));
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>Hollow and see-through, brightest at the edge, see Shaders/Shell.shader.</summary>
        /// <param name="middle">How solid the middle is, from 0 to 1.</param>
        /// <param name="edge">The higher, the thinner the bright edge.</param>
        public static Material Shell(string name, Color color, float middle, float edge, bool ice)
        {
            var material = Load(name, "CouchDuck/Shell");
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Middle", middle);
            material.SetFloat("_Edge", edge);
            material.SetFloat("_Facets", ice ? 1f : 0f);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>The glow of a bullet on a line, see Shaders/Streak.shader. The line brings its own colour.</summary>
        public static Material Streak(string name) => Load(name, "CouchDuck/Streak");

        /// <summary>See-through with soft edges, see Shaders/Smoke.shader. Every particle brings its own colour.</summary>
        public static Material Smoke(string name, Color color)
        {
            var material = Load(name, "CouchDuck/Smoke");
            material.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>The surface of the lake, see Shaders/Water.shader. The numbers for the look are in there.</summary>
        public static Material Water(string name) => FromShader(name, "CouchDuck/Water");

        /// <summary>One whose numbers are all in the shader.</summary>
        public static Material FromShader(string name, string shader)
        {
            var material = Load(name, shader);
            // A material remembers the numbers of the day it was made.
            var fresh = new Material(material.shader);
            material.CopyPropertiesFromMaterial(fresh);
            Object.DestroyImmediate(fresh);
            EditorUtility.SetDirty(material);
            return material;
        }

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
            if (material != null)
            {
                if (material.shader.name != shader) material.shader = Shader.Find(shader);
                return material;
            }

            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
