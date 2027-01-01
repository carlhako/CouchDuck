using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

namespace CouchDuck.Editor
{
    /// <summary>Applies every project setting we care about, so nobody has to click through menus.</summary>
    public static class ProjectSetup
    {
        const string PipelinePath = "Assets/CouchDuck/Settings/PC_RPAsset.asset";
        const string RendererPath = "Assets/CouchDuck/Settings/PC_Renderer.asset";
        const string XrFolder = "Assets/XR";
        const string XrSettingsPath = XrFolder + "/XRGeneralSettingsPerBuildTarget.asset";
        const BuildTargetGroup Pc = BuildTargetGroup.Standalone;

        static readonly string[] ControllerProfiles =
        {
            "OculusTouchControllerProfile", "MetaQuestTouchPlusControllerProfile",
            "ValveIndexControllerProfile", "HTCViveControllerProfile", "HPReverbG2ControllerProfile",
        };

        [MenuItem("CouchDuck/Apply project settings")]
        public static void Apply()
        {
            PlayerSettings.companyName = "CouchDuck";
            PlayerSettings.productName = "CouchDuck";
            PlayerSettings.bundleVersion = "0.10.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.couchduck.couchduck");
            PlayerSettings.runInBackground = true;
            // A normal window on the PC, so you can close it after taking off the headset.
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            // Or an effect you see for the first time is solid light blue until Unity has compiled its shader.
            EditorSettings.asyncShaderCompilation = false;
            ApplyGraphics();
            KeepOnlyPcQuality();
            ApplyXr();
            ApplyAudio();
            AssetDatabase.SaveAssets();
        }

        static void ApplyGraphics()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            pipeline.msaaSampleCount = 4;
            pipeline.volumeProfile = null;
            EditorUtility.SetDirty(pipeline);

            // The template's ambient occlusion is too expensive for VR.
            foreach (var feature in AssetDatabase.LoadAllAssetsAtPath(RendererPath).OfType<ScriptableRendererFeature>())
            {
                feature.SetActive(false);
                EditorUtility.SetDirty(feature);
            }
        }

        static void KeepOnlyPcQuality()
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset").First();
            var settings = new SerializedObject(asset);
            var levels = settings.FindProperty("m_QualitySettings");
            for (var i = levels.arraySize - 1; i >= 0; i--)
                if (levels.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue != "PC")
                    levels.DeleteArrayElementAtIndex(i);
            settings.FindProperty("m_CurrentQuality").intValue = 0;
            var defaults = settings.FindProperty("m_PerPlatformDefaultQuality");
            for (var i = 0; i < defaults.arraySize; i++)
                defaults.GetArrayElementAtIndex(i).FindPropertyRelative("second").intValue = 0;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        // Small buffers, so a gunshot is heard about 20 ms after the trigger instead of 85.
        static void ApplyAudio()
        {
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/AudioManager.asset").First());
            settings.FindProperty("m_RequestedDSPBufferSize").intValue = 256;
            settings.FindProperty("m_DSPBufferSize").intValue = 256;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ApplyXr()
        {
            if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.settingsKey, out XRGeneralSettingsPerBuildTarget all))
            {
                if (!AssetDatabase.IsValidFolder(XrFolder)) AssetDatabase.CreateFolder("Assets", "XR");
                all = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(all, XrSettingsPath);
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.settingsKey, all, true);
            }
            if (!all.HasManagerSettingsForBuildTarget(Pc)) all.CreateDefaultManagerSettingsForBuildTarget(Pc);

            // GameBoot starts VR itself, so the game can fall back to the mouse rig.
            all.SettingsForBuildTarget(Pc).InitManagerOnStart = false;
            var manager = all.ManagerSettingsForBuildTarget(Pc);
            if (!XRPackageMetadataStore.AssignLoader(manager, typeof(OpenXRLoader).FullName, Pc))
                Debug.LogError("CouchDuck: could not enable OpenXR");
            EditorUtility.SetDirty(all);

            FeatureHelpers.RefreshFeatures(Pc);
            var openXr = OpenXRSettings.GetSettingsForBuildTargetGroup(Pc);
            openXr.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
            foreach (var feature in openXr.GetFeatures<OpenXRInteractionFeature>())
            {
                feature.enabled = ControllerProfiles.Contains(feature.GetType().Name);
                EditorUtility.SetDirty(feature);
            }
            EditorUtility.SetDirty(openXr);
        }
    }
}
