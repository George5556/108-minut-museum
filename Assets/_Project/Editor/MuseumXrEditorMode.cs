using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.XR.Management;

namespace Museum.Editor
{
    // SteamVR on this machine sometimes stays in standby, and Unity's OpenXR
    // startup then blocks the editor for minutes. Editor Play can run without
    // XR; player builds always get XR back through the build callbacks below.
    public static class MuseumXrEditorMode
    {
        private const string SettingsPath = "Assets/XR/XRGeneralSettings.asset";
        private const string StandaloneName = "Standalone Settings";

        [MenuItem("Museum/Editor XR/Enable For Play", priority = 40)]
        public static void EnableForPlay()
        {
            SetStandaloneXrEnabled(true);
            Debug.Log("[MuseumXr] Editor Play will initialize OpenXR. Wake SteamVR and the headset first.");
        }

        [MenuItem("Museum/Editor XR/Disable For Play", priority = 41)]
        public static void DisableForPlay()
        {
            SetStandaloneXrEnabled(false);
            Debug.Log("[MuseumXr] Editor Play runs without XR. Builds still initialize OpenXR.");
        }

        public static bool IsStandaloneXrEnabled()
        {
            XRGeneralSettings settings = FindStandaloneSettings();
            if (settings == null) return true;
            SerializedObject serialized = new SerializedObject(settings);
            SerializedProperty property = serialized.FindProperty("m_InitManagerOnStart");
            return property == null || property.boolValue;
        }

        public static void SetStandaloneXrEnabled(bool enabled)
        {
            XRGeneralSettings settings = FindStandaloneSettings();
            if (settings == null)
            {
                Debug.LogWarning("[MuseumXr] Standalone XR settings not found.");
                return;
            }

            SerializedObject serialized = new SerializedObject(settings);
            SerializedProperty property = serialized.FindProperty("m_InitManagerOnStart");
            if (property == null)
            {
                Debug.LogWarning("[MuseumXr] m_InitManagerOnStart not found.");
                return;
            }

            property.boolValue = enabled;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
        }

        private static XRGeneralSettings FindStandaloneSettings()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(SettingsPath);
            foreach (Object asset in assets)
            {
                XRGeneralSettings settings = asset as XRGeneralSettings;
                if (settings != null && settings.name == StandaloneName)
                    return settings;
            }
            return null;
        }
    }

    public class MuseumXrBuildGuard : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            bool previous = MuseumXrEditorMode.IsStandaloneXrEnabled();
            EditorPrefs.SetBool(MuseumXrEditorModeBuildKey, previous);
            MuseumXrEditorMode.SetStandaloneXrEnabled(true);
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            bool previous = EditorPrefs.GetBool(MuseumXrEditorModeBuildKey, true);
            MuseumXrEditorMode.SetStandaloneXrEnabled(previous);
        }

        private const string MuseumXrEditorModeBuildKey = "Museum.XR.PreBuildStandaloneXr";
    }
}
