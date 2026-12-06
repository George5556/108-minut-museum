using System.Threading.Tasks;
using MCPForUnity.Editor.Services;
using UnityEditor;
using UnityEngine;

namespace Museum.Editor
{
    [InitializeOnLoad]
    public static class MCPBoot
    {
        private static double _startedAt;

        static MCPBoot()
        {
            EditorApplication.delayCall += Boot;
        }

        private static string ResolveUvxPath()
        {
            string fromEnv = System.Environment.GetEnvironmentVariable("MCP_FOR_UNITY_UVX");
            if (!string.IsNullOrEmpty(fromEnv) && System.IO.File.Exists(fromEnv)) return fromEnv;

            string local = System.IO.Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile),
                @".local\bin\uvx.exe");
            if (System.IO.File.Exists(local)) return local;
            return "uvx";
        }

        private static void Boot()
        {
            // Configure the package for HTTP transport; the uvx path is resolved
            // per user instead of being baked into the project.
            bool autoStart = System.Environment.GetEnvironmentVariable("MCP_FOR_UNITY_AUTOSTART") == "1";
            EditorPrefs.SetBool("MCPForUnity.AutoStartOnLoad", autoStart);
            EditorPrefs.SetBool("MCPForUnity.UseHttpTransport", true);
            EditorPrefs.SetString("MCPForUnity.UvxPath", ResolveUvxPath());
            EditorPrefs.SetString("MCPForUnity.HttpUrl", "http://127.0.0.1:8080");
            EditorPrefs.SetString("MCPForUnity.HttpTransportScope", "local");
            EditorPrefs.SetBool("MCPForUnity.HttpServerLaunchConfirmed", true);

            if (!autoStart)
            {
                Debug.Log("[MCPBoot] Auto-start is opt-in; set MCP_FOR_UNITY_AUTOSTART=1 to enable.");
                return;
            }

            if (MCPServiceLocator.Bridge.IsRunning)
            {
                Debug.Log("[MCPBoot] Bridge already running.");
                return;
            }

            if (!MCPServiceLocator.Server.IsLocalHttpServerRunning())
            {
                bool started = MCPServiceLocator.Server.StartLocalHttpServer(quiet: true);
                Debug.Log("[MCPBoot] StartLocalHttpServer -> " + started);
            }

            _startedAt = EditorApplication.timeSinceStartup;
            EditorApplication.update += WaitForServer;
        }

        private static void WaitForServer()
        {
            if (MCPServiceLocator.Bridge.IsRunning)
            {
                EditorApplication.update -= WaitForServer;
                return;
            }

            if (MCPServiceLocator.Server.IsLocalHttpServerReachable())
            {
                EditorApplication.update -= WaitForServer;
                _ = ConnectBridge();
                return;
            }

            if (EditorApplication.timeSinceStartup - _startedAt > 180.0)
            {
                EditorApplication.update -= WaitForServer;
                Debug.LogWarning("[MCPBoot] Local MCP server did not become reachable in 180 s.");
            }
        }

        private static async Task ConnectBridge()
        {
            bool connected = await MCPServiceLocator.Bridge.StartAsync();
            Debug.Log("[MCPBoot] Bridge.StartAsync -> " + connected);
        }
    }
}
