using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Museum.Editor
{
    // PICO Connect ships its own OpenXR runtime. SteamVR's runtime hangs Unity
    // on this machine when the Pico headset is streaming, so the editor and
    // Build & Run use the PICO runtime through the standard XR_RUNTIME_JSON
    // override. The system runtime stays untouched for other applications.
    public static class MuseumOpenXrRuntime
    {
        private const string PicoRuntime =
            @"C:\Program Files\PICO Connect\openvr_driver\resources\ps_xrt\picostreaming-openxr.json";

        [InitializeOnLoadMethod]
        private static void ApplyAtLoad()
        {
            if (!File.Exists(PicoRuntime)) return;
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XR_RUNTIME_JSON"))) return;
            Environment.SetEnvironmentVariable("XR_RUNTIME_JSON", PicoRuntime, EnvironmentVariableTarget.Process);
        }

        [MenuItem("Museum/XR Runtime/Use PICO Connect", priority = 50)]
        private static void UsePico()
        {
            if (!File.Exists(PicoRuntime))
            {
                Debug.LogError("[MuseumXR] PICO Connect runtime not found: " + PicoRuntime);
                return;
            }

            Environment.SetEnvironmentVariable("XR_RUNTIME_JSON", PicoRuntime, EnvironmentVariableTarget.Process);
            Debug.Log("[MuseumXR] PICO Connect OpenXR runtime selected. Restart Play mode.");
        }

        [MenuItem("Museum/XR Runtime/Use System Runtime", priority = 51)]
        private static void UseSystem()
        {
            Environment.SetEnvironmentVariable("XR_RUNTIME_JSON", null, EnvironmentVariableTarget.Process);
            Debug.Log("[MuseumXR] System OpenXR runtime selected. Restart Play mode.");
        }
    }
}
