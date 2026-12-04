using System.Collections;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;
namespace MagicEscape
{
    public enum RigMode { Automatic, Desktop, VR }
    public sealed class RigSelector : MonoBehaviour
    {
        public RigMode mode;
        public GameObject desktopRig, vrRig, simulator;
        public Camera desktopCamera, vrCamera;
        public bool IsVR { get; private set; }
        public bool InitializationComplete { get; private set; }
        public static bool RuntimeManifestExists(string path) => !string.IsNullOrWhiteSpace(path) && System.IO.File.Exists(path);
        public static bool HasOpenXRRuntime()
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            // Respect the loader's explicit override; never invoke the native loader for a missing manifest.
            string overridden=System.Environment.GetEnvironmentVariable("XR_RUNTIME_JSON");
            if(!string.IsNullOrEmpty(overridden))return RuntimeManifestExists(overridden);
            try
            {
                return RuntimeManifestExists(ReadWindowsRuntimeManifest());
            }
            catch(System.Exception e){Debug.LogWarning("[Rig] OpenXR runtime lookup unavailable: "+e.GetType().Name);return false;}
#else
            return true;
#endif
        }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        // Unity's .NET Standard profile does not expose Microsoft.Win32.Registry.
        [System.Runtime.InteropServices.DllImport("advapi32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern int RegGetValueW(System.UIntPtr key, string subKey, string value,
            uint flags, out uint type, System.Text.StringBuilder data, ref uint size);
        static string ReadWindowsRuntimeManifest()
        {
            uint size = 32768, type;
            var path = new System.Text.StringBuilder((int)size / 2);
            int result = RegGetValueW(new System.UIntPtr(0x80000002u), @"SOFTWARE\Khronos\OpenXR\1",
                "ActiveRuntime", 0x6, out type, path, ref size);
            return result == 0 ? path.ToString() : null;
        }
#endif
        IEnumerator Start() => InitializeAndSelect();
        public IEnumerator InitializeAndSelect()
        {
            // Present a usable desktop camera before probing XR. Native failure must not leave a black view.
            InitializationComplete=false;Apply(false);
            var manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            bool desktopRequested=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--desktop")>=0;
            bool runtimeAvailable=HasOpenXRRuntime();
            if (!desktopRequested && mode != RigMode.Desktop && runtimeAvailable && manager != null && manager.activeLoader == null)
            {
                var initialize=manager.InitializeLoader();
                // Catch managed loader failures without converting expected no-HMD startup into an error dialog.
                while(true)
                {
                    bool next;object current=null;
                    try{next=initialize.MoveNext();if(next)current=initialize.Current;}
                    catch(System.Exception e){Debug.LogWarning("[Rig] XR initialization failed; desktop retained: "+e.GetType().Name);break;}
                    if(!next)break;yield return current;
                }
                if (manager.activeLoader != null)
                {
                    try{manager.StartSubsystems();}
                    catch(System.Exception e){Debug.LogWarning("[Rig] XR subsystem start failed; desktop retained: "+e.GetType().Name);}
                }
            }
            // Let the display subsystem publish device activity after StartSubsystems.
            yield return null;
            Apply(!desktopRequested && (mode == RigMode.VR || (mode == RigMode.Automatic && XRSettings.isDeviceActive)));
            if(!IsVR&&manager!=null&&manager.activeLoader!=null){manager.StopSubsystems();manager.DeinitializeLoader();}
            InitializationComplete=true;
            Debug.Log("[Rig] Selected="+(IsVR?"VR":"Desktop")+" runtimeManifest="+runtimeAvailable+" deviceActive="+XRSettings.isDeviceActive);
        }
        public void Apply(bool useVR)
        {
            var driver = desktopRig.GetComponentInChildren<DesktopXriDriver>(true);
            if (driver != null) driver.Drop();
            if (useVR && !IsVR) vrRig.transform.SetPositionAndRotation(desktopRig.transform.position, desktopRig.transform.rotation);
            else if (!useVR && IsVR) desktopRig.transform.SetPositionAndRotation(vrRig.transform.position, Quaternion.Euler(0,vrCamera.transform.eulerAngles.y,0));
            IsVR = useVR;
            // A loaded OpenXR runtime must not turn the manual desktop camera into a stereo camera.
            desktopCamera.GetUniversalAdditionalCameraData().allowXRRendering = false;
            vrCamera.GetUniversalAdditionalCameraData().allowXRRendering = true;
            // Keep PlayerInteraction as the shared inventory/UI facade on the desktop root.
            desktopRig.GetComponent<PlayerController>().enabled = !useVR;
            desktopRig.GetComponent<CharacterController>().enabled = !useVR;
            desktopCamera.gameObject.SetActive(!useVR);
            vrRig.SetActive(useVR);
            if (simulator != null) simulator.SetActive(useVR && mode == RigMode.VR && !XRSettings.isDeviceActive);
            var facade = desktopRig.GetComponent<PlayerInteraction>();
            facade.SetViewCamera(useVR ? vrCamera : desktopCamera);
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!canvas.isRootCanvas) continue;
                if (useVR) { canvas.renderMode = RenderMode.WorldSpace; canvas.worldCamera = vrCamera; canvas.transform.SetParent(vrCamera.transform, false); canvas.transform.localPosition = new Vector3(0, 0, 1.3f); canvas.transform.localRotation = Quaternion.identity; canvas.transform.localScale = Vector3.one * .001f; }
                else { canvas.transform.SetParent(null, true); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.worldCamera = null; }
            }
        }
        void Update()
        {
            var input = desktopRig.GetComponent<PlayerInputReader>();
            if (Debug.isDebugBuild && input != null && input.RigTogglePressed) { mode = IsVR ? RigMode.Desktop : RigMode.VR; Apply(!IsVR); }
        }
        void OnDestroy()
        {
            var manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            if (manager != null && manager.activeLoader != null) { manager.StopSubsystems(); manager.DeinitializeLoader(); }
        }
    }
}
