using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;

namespace CouchDuck.Game.Boot
{
    /// <summary>Starts VR if a headset is available, otherwise falls back to the mouse rig.</summary>
    public sealed class GameBoot : MonoBehaviour
    {
        /// <summary>Editor session flag, set by tools/shot.ps1, that skips the headset.</summary>
        public const string ForceMouseKey = "CouchDuck.ForceMouse";
        public const string ForceMouseArgument = "-mouse";

        [SerializeField] GameObject vrRig;
        [SerializeField] GameObject mouseRig;

        XRManagerSettings xr;

        public GameObject VrRig => vrRig;
        public GameObject MouseRig => mouseRig;

        public void Configure(GameObject vr, GameObject mouse)
        {
            vrRig = vr;
            mouseRig = mouse;
        }

        IEnumerator Start()
        {
            if (!MouseForced && XRGeneralSettings.Instance != null)
            {
                xr = XRGeneralSettings.Instance.Manager;
                yield return xr.InitializeLoader();
                if (xr.activeLoader != null) xr.StartSubsystems();
            }

            var inVr = xr != null && xr.activeLoader != null;
            vrRig.SetActive(inVr);
            mouseRig.SetActive(!inVr);
            Debug.Log(inVr ? "CouchDuck: VR rig" : "CouchDuck: mouse rig");
        }

        void OnDestroy()
        {
            if (xr == null || !xr.isInitializationComplete) return;
            xr.StopSubsystems();
            xr.DeinitializeLoader();
        }

        /// <summary>Someone asked for the mouse rig, which is how the game is tested.</summary>
        public static bool MouseForced
        {
            get
            {
#if UNITY_EDITOR
                if (UnityEditor.SessionState.GetBool(ForceMouseKey, false)) return true;
#endif
                return System.Array.IndexOf(System.Environment.GetCommandLineArgs(), ForceMouseArgument) >= 0;
            }
        }
    }
}
