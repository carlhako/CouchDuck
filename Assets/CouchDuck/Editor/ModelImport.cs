using UnityEditor;
using UnityEngine;

namespace CouchDuck.Editor
{
    /// <summary>Gives everything art/make_model.py saves the right import settings, so nobody has to click them together.</summary>
    sealed class ModelImport : AssetPostprocessor
    {
        public const string Folder = "Assets/CouchDuck/Models";
        public const string Palette = Folder + "/palette.png";

        // Raise this after changing something below, or Unity keeps what it imported before.
        public override uint GetVersion() => 5;

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Folder + "/")) return;
            var model = (ModelImporter)assetImporter;
            // The builders paint every model with the palette.
            model.materialImportMode = ModelImporterMaterialImportMode.None;
            // Undergrowth.cs puts shapes together while the game runs.
            model.isReadable = true;
            // Without this a model of a single part loses the point it turns around.
            model.preserveHierarchy = true;
            model.importNormals = ModelImporterNormals.Import;
            model.importTangents = ModelImporterTangents.None;
            model.animationType = ModelImporterAnimationType.None;
            model.importAnimation = false;
            model.importBlendShapes = false;
            model.importCameras = false;
            model.importLights = false;
        }

        void OnPostprocessModel(GameObject model)
        {
            if (!assetPath.StartsWith(Folder + "/")) return;
            foreach (var part in model.GetComponentsInChildren<MeshFilter>())
                PlantSway.Put(System.IO.Path.GetFileNameWithoutExtension(assetPath), part.sharedMesh);
        }

        // Every pixel counts: no blending between neighbours, no smaller versions for far away, no compression.
        void OnPreprocessTexture()
        {
            if (assetPath != Palette) return;
            var texture = (TextureImporter)assetImporter;
            texture.mipmapEnabled = false;
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
