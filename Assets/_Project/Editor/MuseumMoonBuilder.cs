using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        private const string MoonCaseRoot = "MoonDioramaCase";

        [MenuItem("Museum/Add Moon Exhibits", priority = 8)]
        public static void AddMoonExhibits()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumBuilder] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
                {
                    Debug.LogError("[MuseumBuilder] Museum scene not found: " + ScenePath);
                    return;
                }
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            Transform hall = GameObject.Find("MUSEUM/Hall") != null
                ? GameObject.Find("MUSEUM/Hall").transform
                : null;
            if (hall == null)
            {
                Debug.LogError("[MuseumBuilder] MUSEUM/Hall not found.");
                return;
            }

            Font = GetFont();
            Material wood = LoadOrMat("M_Hub_Wood", new Color(0.19f, 0.125f, 0.08f), 0.1f, 0.35f);
            Material woodLight = LoadOrMat("M_Hub_Wood_Light", new Color(0.38f, 0.27f, 0.16f), 0.05f, 0.32f);
            Material brass = LoadOrMat("M_Hub_Brass", new Color(0.52f, 0.36f, 0.18f), 0.75f, 0.42f);
            Material paper = LoadOrMat("M_Hub_Paper", new Color(0.86f, 0.80f, 0.66f), 0f, 0.10f);
            Material ink = LoadOrMat("M_Hub_Ink", new Color(0.10f, 0.08f, 0.06f), 0f, 0.15f);
            Material cream = LoadOrMat("M_Hub_Cream", new Color(0.85f, 0.78f, 0.64f), 0f, 0.25f);
            Material dark = LoadOrMat("M_Dark", new Color(0.028f, 0.026f, 0.022f), 0.2f, 0.4f);
            Material glass = GlassMaterial("M_MoonCase_Glass");
            Material moonSurface = Mat("M_Moon_Surface", new Color(0.46f, 0.43f, 0.39f), 0.02f, 0.12f);
            Material moonRock = Mat("M_Moon_Rock", new Color(0.34f, 0.32f, 0.29f), 0.02f, 0.1f);
            Material roverMetal = Mat("M_Rover_Metal", new Color(0.56f, 0.55f, 0.51f), 0.5f, 0.35f);
            Material roverDark = Mat("M_Rover_Dark", new Color(0.09f, 0.09f, 0.085f), 0.4f, 0.3f);
            Material roverRed = Mat("M_Rover_Red", new Color(0.48f, 0.12f, 0.07f), 0.1f, 0.35f);
            Material roverSolar = Mat("M_Rover_Solar", new Color(0.06f, 0.16f, 0.32f), 0.2f, 0.45f);
            Material roverLight = Mat("M_Rover_Light", new Color(0.78f, 0.76f, 0.68f), 0.1f, 0.3f);
            Material roverLamp = Mat("M_Rover_Lamp", new Color(1f, 0.78f, 0.48f), 0f, 0.2f, 2f);

            BuildMoonGlobe(hall, moonSurface);
            BuildMoonCase(hall, wood, woodLight, brass, paper, ink, cream, dark, glass, moonSurface, moonRock, roverMetal, roverDark, roverRed, roverSolar, roverLight, roverLamp);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Moon exhibits added.");
        }

        private static void BuildMoonGlobe(Transform hall, Material moonSurface)
        {
            Transform old = hall.Find("MoonGlobe_Detailed");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform placeholder = hall.Find("Moon");
            if (placeholder != null) placeholder.gameObject.SetActive(false);

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Imported/MoonGlobe.fbx");
            if (prefab == null) return;

            GameObject moon = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            moon.name = "MoonGlobe_Detailed";
            moon.transform.SetParent(hall, false);
            moon.transform.position = new Vector3(-3.6f, 4.8f, 14.2f);
            Quaternion importRotation = moon.transform.localRotation;
            moon.transform.localRotation = Quaternion.Euler(0f, 25f, 0f) * importRotation;

            Bounds b = GetBounds(moon);
            if (b.size.y > 0.01f)
                moon.transform.localScale *= 1.6f / b.size.y;

            foreach (Renderer r in moon.GetComponentsInChildren<Renderer>(true))
                r.sharedMaterial = moonSurface;

            Rotator rot = moon.AddComponent<Rotator>();
            rot.axis = Vector3.up;
            rot.speed = 1.4f;

            AddPoint(hall, "MoonSun", new Vector3(-2.8f, 7.4f, 12.0f), new Color(0.75f, 0.82f, 0.92f), 2.0f, 7f);
        }

        private static void BuildMoonCase(Transform hall, Material wood, Material woodLight, Material brass, Material paper, Material ink, Material cream, Material dark, Material glass, Material moonSurface, Material moonRock, Material roverMetal, Material roverDark, Material roverRed, Material roverSolar, Material roverLight, Material roverLamp)
        {
            Transform old = hall.Find(MoonCaseRoot);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject root = new GameObject(MoonCaseRoot);
            root.transform.SetParent(hall, false);
            root.transform.localPosition = new Vector3(-8.9f, 0f, 6.0f);
            root.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            Box(root.transform, "Plinth", new Vector3(0f, 0.32f, 0f), new Vector3(1.30f, 0.64f, 0.95f), wood, true);
            Box(root.transform, "PlinthTop", new Vector3(0f, 0.66f, 0f), new Vector3(1.24f, 0.04f, 0.89f), woodLight, false);
            Box(root.transform, "PlinthTrim", new Vector3(0f, 0.69f, 0.47f), new Vector3(1.24f, 0.02f, 0.02f), brass, false);
            Box(root.transform, "CaseGlass", new Vector3(0f, 1.20f, 0f), new Vector3(1.18f, 1.04f, 0.82f), glass, false);
            Box(root.transform, "CaseTop", new Vector3(0f, 1.74f, 0f), new Vector3(1.24f, 0.08f, 0.88f), wood, false);
            Box(root.transform, "CaseTopTrim", new Vector3(0f, 1.80f, 0f), new Vector3(1.24f, 0.025f, 0.88f), brass, false);
            for (int i = 0; i < 4; i++)
            {
                float x = i < 2 ? -0.56f : 0.56f;
                float z = i % 2 == 0 ? -0.38f : 0.38f;
                Box(root.transform, "CasePost_" + i, new Vector3(x, 1.20f, z), new Vector3(0.04f, 1.04f, 0.04f), brass, false);
            }

            GameObject modelRoot = new GameObject("DioramaModel");
            modelRoot.transform.SetParent(root.transform, false);
            modelRoot.transform.localPosition = new Vector3(0f, 1.02f, 0f);

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Imported/LunokhodDiorama.fbx");
            if (prefab != null)
            {
                GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                model.name = "DioramaModelInstance";
                model.transform.SetParent(modelRoot.transform, false);
                model.transform.localPosition = Vector3.zero;
                AssignMoonMaterials(model, moonSurface, moonRock, roverMetal, roverDark, roverRed, roverSolar, roverLight, roverLamp);

                Bounds b = GetBounds(model);
                if (b.size.x > 0.01f)
                    model.transform.localScale *= 0.95f / b.size.x;
                b = GetBounds(model);
                Vector3 target = modelRoot.transform.TransformPoint(Vector3.zero);
                model.transform.position += target - b.center;
            }

            AddPoint(root.transform, "CaseLight", new Vector3(0f, 1.62f, 0.22f), new Color(1f, 0.80f, 0.58f), 1.1f, 2.2f);
            Box(root.transform, "Plaque", new Vector3(0f, 0.55f, 0.49f), new Vector3(0.82f, 0.13f, 0.02f), wood, false);
            Box(root.transform, "PlaqueTrim", new Vector3(0f, 0.55f, 0.505f), new Vector3(0.82f, 0.012f, 0.01f), brass, false);
            Transform canvas = CreateCanvasRoot(root.transform, "PlaqueCanvas", new Vector3(0f, 0.55f, 0.51f), new Vector2(820f, 130f), Quaternion.identity).transform;
            AddText(canvas, "Text", "ЛУНА · «ЛУНОХОД-1»", Vector3.zero, new Vector2(800f, 110f), 26f, cream.color, TextAlignmentOptions.Center);
        }

        private static void AssignMoonMaterials(GameObject model, Material moonSurface, Material moonRock, Material roverMetal, Material roverDark, Material roverRed, Material roverSolar, Material roverLight, Material roverLamp)
        {
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>(true))
            {
                string n = r.gameObject.name.ToLowerInvariant();
                Material m = moonSurface;
                if (n.Contains("rock")) m = moonRock;
                else if (n.Contains("terrain")) m = moonSurface;
                else if (n.Contains("solar")) m = roverSolar;
                else if (n.Contains("red") || n.Contains("emblem")) m = roverRed;
                else if (n.Contains("dark") || n.Contains("wheel") || n.Contains("camera") || n.Contains("lens")) m = roverDark;
                else if (n.Contains("metal") || n.Contains("body") || n.Contains("front")) m = roverMetal;
                else if (n.Contains("lamp")) m = roverLamp;
                else if (n.Contains("light") || n.Contains("strut") || n.Contains("dish") || n.Contains("mast") || n.Contains("antenna")) m = roverLight;
                r.sharedMaterial = m;
            }
        }
    }
}
