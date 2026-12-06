using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static class MuseumPlanBoardBuilder
    {
        [MenuItem("Museum/Fix Assembly Plan Board", priority = 20)]
        public static void FixPlanBoard()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumPlan] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MuseumBuilder.ScenePath) == null)
                {
                    Debug.LogError("[MuseumPlan] Museum scene not found.");
                    return;
                }
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            Transform board = FindDeep("AssemblyBoard");
            if (board == null)
            {
                Debug.LogError("[MuseumPlan] AssemblyBoard not found.");
                return;
            }

            TMP_Text lines = null;
            foreach (TMP_Text text in board.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.name == "Lines")
                {
                    lines = text;
                    break;
                }
            }

            if (lines == null)
            {
                Debug.LogError("[MuseumPlan] AssemblyBoard/Lines text not found.");
                return;
            }

            RocketAssemblyManager assembly = Object.FindObjectOfType<RocketAssemblyManager>();
            AssemblyPlanBoard plan = board.GetComponent<AssemblyPlanBoard>();
            if (plan == null) plan = board.gameObject.AddComponent<AssemblyPlanBoard>();
            plan.assembly = assembly;
            plan.lines = lines;
            lines.fontSize = 56f;
            lines.lineSpacing = 8f;

            TMP_Text title = null;
            foreach (TMP_Text text in board.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.name == "Title") { title = text; break; }
            }
            if (title != null) title.fontSize = 52f;

            lines.text =
                "1. 1-Я СТУПЕНЬ — ЖДЁТ\n" +
                "2. 2-Я СТУПЕНЬ — ЖДЁТ\n" +
                "3. 3-Я СТУПЕНЬ — ЖДЁТ\n" +
                "4. ГОЛОВНОЙ БЛОК — ЖДЁТ\n\n" +
                "СОБРАНО 0 / 4";

            Transform existingLight = board.Find("PlanBoardLight");
            if (existingLight == null)
            {
                GameObject lightObject = new GameObject("PlanBoardLight");
                lightObject.transform.SetParent(board, false);
                lightObject.transform.localPosition = new Vector3(0f, 0.42f, 0.78f);
                Light light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.82f, 0.62f);
                light.intensity = 1.5f;
                light.range = 2.8f;
                light.shadows = LightShadows.None;
            }

            EditorUtility.SetDirty(plan);
            EditorUtility.SetDirty(lines);
            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumPlan] Live four-step plan board and warm light added.");
        }

        private static Transform FindDeep(string name)
        {
            foreach (Transform transform in Object.FindObjectsOfType<Transform>(true))
            {
                if (transform.name == name) return transform;
            }
            return null;
        }
    }
}
