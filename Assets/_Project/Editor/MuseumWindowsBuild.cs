using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Museum.Editor
{
    public static class MuseumWindowsBuild
    {
        private const string OutputPath = "Builds/Windows/108_minut.exe";
        private const string ScenePath = "Assets/Scenes/Museum/Museum_Main.unity";

        [MenuItem("Museum/Build Windows", priority = 40)]
        public static void BuildWindows()
        {
            string directory = Path.GetDirectoryName(OutputPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.CompressWithLz4HC
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log("[MuseumBuild] Windows build OK: " + OutputPath +
                          " / " + (summary.totalSize / (1024f * 1024f)).ToString("F1") + " MB");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError("[MuseumBuild] Windows build failed: " + summary.result +
                               " / errors " + summary.totalErrors);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }
    }
}
