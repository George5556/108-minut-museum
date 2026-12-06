using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Museum
{
    public static class MuseumAutoPilotLauncher
    {
        private const string PrefKey = "Museum.AutoTest.Run";

#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartIfRequested()
        {
            if (!EditorPrefs.GetBool(PrefKey, false)) return;
            EditorPrefs.SetBool(PrefKey, false);
            GameObject go = new GameObject("MuseumAutoPilot");
            go.AddComponent<MuseumAutoPilot>();
            Debug.Log("[AutoPilot] started");
        }

        [MenuItem("Museum/Auto Test/Run Full Pass", priority = 30)]
        private static void RunFullPass()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Auto Test", "Останови Play mode и запусти снова.", "OK");
                return;
            }

            EditorPrefs.SetBool(PrefKey, true);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Museum/Auto Test/Cancel Pending Run", priority = 31)]
        private static void CancelPending()
        {
            EditorPrefs.SetBool(PrefKey, false);
            Debug.Log("[AutoPilot] pending run cancelled");
        }
#endif
    }
}
