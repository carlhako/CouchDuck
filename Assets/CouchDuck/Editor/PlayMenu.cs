using CouchDuck.Game.Boot;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace CouchDuck.Editor
{
    /// <summary>Starts the game scene from anywhere, in VR or with the mouse. Used by tools/play.ps1 and tools/shot.ps1.</summary>
    [InitializeOnLoad]
    static class PlayMenu
    {
        static PlayMenu()
        {
            EditorApplication.playModeStateChanged += change =>
            {
                if (change == PlayModeStateChange.EnteredEditMode) SessionState.EraseBool(GameBoot.ForceMouseKey);
            };
        }

        [MenuItem("CouchDuck/Play in VR")]
        static void PlayInVr() => Play(false);

        [MenuItem("CouchDuck/Play with mouse")]
        static void PlayWithMouse() => Play(true);

        static void Play(bool mouse)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            ShaderCare.RepairBroken();
            SessionState.SetBool(GameBoot.ForceMouseKey, mouse);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneBuilder.ScenePath);
            EditorApplication.EnterPlaymode();
        }
    }
}
