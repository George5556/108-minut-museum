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
        private const string TimelineRootName = "Timeline_108";
        private const string VitrineRootName = "Vitrine_RD0109";
        private const string EarthSystemName = "EarthSystem";

        [MenuItem("Museum/Add Ambience And Hall Details", priority = 6)]
        public static void AddAmbienceAndHallDetails()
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
            Material glass = GlassMaterial("M_Vitrine_Glass");
            Material meteorMat = HoloMaterial("M_Meteor", null, new Color(1f, 0.84f, 0.60f));
            Material wheelMat = UnlitColorMaterial("M_Vitrine_Wheel", new Color(0.62f, 0.42f, 0.18f));

            BuildLivingWindow(hall, meteorMat);
            BuildTimeline(hall, wood, paper, brass, ink, cream);
            BuildVitrine(hall, wood, woodLight, brass, paper, ink, cream, glass, wheelMat, dark);
            AddRoomTone(hall);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Ambience, timeline and vitrine added.");
        }

        private static Material LoadOrMat(string name, Color color, float metallic, float smoothness)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/" + name + ".mat");
            if (mat == null) mat = Mat(name, color, metallic, smoothness);
            return mat;
        }

        private static Material GlassMaterial(string name)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            Color c = new Color(0.55f, 0.72f, 0.76f, 0.10f);
            mat.SetColor("_BaseColor", c);
            mat.SetColor("_Color", c);
            mat.SetFloat("_Metallic", 0.15f);
            mat.SetFloat("_Smoothness", 0.95f);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", (float)CullMode.Off);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material UnlitColorMaterial(string name, Color color)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_Color", color);
            mat.SetFloat("_Surface", 0f);
            mat.SetFloat("_Blend", 0f);
            mat.renderQueue = 2000;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void BuildLivingWindow(Transform hall, Material meteorMat)
        {
            Transform earth = hall.Find("Earth");
            if (earth != null && hall.Find(EarthSystemName) == null)
            {
                GameObject system = new GameObject(EarthSystemName);
                system.transform.SetParent(hall, false);
                system.transform.position = earth.position;
                Rotator rot = system.AddComponent<Rotator>();
                rot.axis = Vector3.up;
                rot.speed = 1.1f;

                ReparentKeepWorld(earth, system.transform);
                for (int i = 1; i <= 3; i++)
                {
                    Transform land = hall.Find("Earth_Land_" + i);
                    if (land != null) ReparentKeepWorld(land, system.transform);
                }

                Transform cloud = hall.Find("Earth_Cloud_1");
                if (cloud != null)
                {
                    GameObject drift = new GameObject("CloudDrift");
                    drift.transform.SetParent(system.transform, false);
                    drift.transform.localPosition = Vector3.zero;
                    Rotator cloudRot = drift.AddComponent<Rotator>();
                    cloudRot.axis = Vector3.up;
                    cloudRot.speed = 1.7f;
                    ReparentKeepWorld(cloud, drift.transform);
                }
            }

            // The original land and cloud patches sat inside the Earth sphere,
            // so the window showed a plain blue ball. Bring them to the front surface.
            Transform[] all = hall.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                string n = all[i].name;
                if (n.StartsWith("Earth_Land_") || n == "Earth_Cloud_1")
                {
                    Vector3 p = all[i].position;
                    p.z = 11.02f;
                    all[i].position = p;
                }
            }

            for (int i = 0; i < hall.childCount; i++)
            {
                Transform c = hall.GetChild(i);
                if (c.name.StartsWith("Star_") && c.GetComponent<StarTwinkle>() == null)
                {
                    StarTwinkle twinkle = c.gameObject.AddComponent<StarTwinkle>();
                    twinkle.amount = 0.18f;
                    twinkle.speed = Random.Range(0.35f, 1.25f);
                    twinkle.phase = Random.value * Mathf.PI * 2f;
                }
            }

            if (hall.Find("Meteor") == null)
            {
                GameObject meteor = Sphere(hall, "Meteor", new Vector3(20f, 5f, 11.45f), 1.2f, meteorMat, false);
                meteor.transform.localScale = new Vector3(1.2f, 0.035f, 0.035f);
                meteor.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
                MeteorStreak streak = meteor.AddComponent<MeteorStreak>();
                streak.z = 11.45f;
                streak.interval = 24f;
                streak.duration = 1.3f;
            }
        }

        private static void ReparentKeepWorld(Transform child, Transform parent)
        {
            Vector3 world = child.position;
            Quaternion rot = child.rotation;
            child.SetParent(parent, true);
            child.position = world;
            child.rotation = rot;
        }

        private static void BuildTimeline(Transform hall, Material wood, Material paper, Material brass, Material ink, Material cream)
        {
            Transform old = hall.Find(TimelineRootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject root = new GameObject(TimelineRootName);
            root.transform.SetParent(hall, false);
            root.transform.localPosition = new Vector3(9.78f, 3.30f, 1.35f);
            root.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);

            Box(root.transform, "Back", Vector3.zero, new Vector3(2.30f, 1.30f, 0.06f), wood, false);
            Box(root.transform, "Paper", new Vector3(0f, 0f, 0.045f), new Vector3(2.10f, 1.10f, 0.02f), paper, false);
            Box(root.transform, "TopTrim", new Vector3(0f, 0.62f, 0.06f), new Vector3(2.30f, 0.035f, 0.02f), brass, false);
            Box(root.transform, "BottomTrim", new Vector3(0f, -0.62f, 0.06f), new Vector3(2.30f, 0.035f, 0.02f), brass, false);

            Transform canvas = CreateCanvasRoot(root.transform, "Canvas", new Vector3(0f, 0f, 0.07f), new Vector2(2300f, 1100f), Quaternion.identity).transform;
            AddText(canvas, "Big", "108", new Vector3(0f, 270f, 0f), new Vector2(900f, 420f), 220f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Minutes", "МИНУТ", new Vector3(0f, 45f, 0f), new Vector2(900f, 100f), 44f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Sub", "ПЕРВЫЙ ВИТОК · 12 АПРЕЛЯ 1961", new Vector3(0f, -80f, 0f), new Vector2(2200f, 80f), 26f, new Color(0.30f, 0.24f, 0.17f), TextAlignmentOptions.Center);
            AddText(canvas, "Start", "СТАРТ", new Vector3(800f, -220f, 0f), new Vector2(500f, 80f), 24f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Orbit", "ВИТОК", new Vector3(267f, -220f, 0f), new Vector2(500f, 80f), 24f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Brake", "ТОРМОЖЕНИЕ", new Vector3(-267f, -220f, 0f), new Vector2(600f, 80f), 24f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Land", "ПОСАДКА", new Vector3(-800f, -220f, 0f), new Vector2(500f, 80f), 24f, ink.color, TextAlignmentOptions.Center);

            Box(root.transform, "Line", new Vector3(0f, -0.245f, 0.075f), new Vector3(1.90f, 0.018f, 0.01f), brass, false);
            AddDot(root.transform, new Vector3(0.80f, -0.245f, 0.085f), brass);
            AddDot(root.transform, new Vector3(0.267f, -0.245f, 0.085f), brass);
            AddDot(root.transform, new Vector3(-0.267f, -0.245f, 0.085f), brass);
            AddDot(root.transform, new Vector3(-0.80f, -0.245f, 0.085f), brass);

            Box(root.transform, "LightBar", new Vector3(0f, 0.73f, 0.12f), new Vector3(1.30f, 0.035f, 0.04f), brass, false);
            AddPoint(root.transform, "TimelineLight", new Vector3(0f, 0.68f, 0.62f), new Color(1f, 0.78f, 0.54f), 0.30f, 2.0f);
        }

        private static void AddDot(Transform parent, Vector3 pos, Material mat)
        {
            Sphere(parent, "Dot", pos, 0.035f, mat, false);
        }

        private static void AddRoomTone(Transform hall)
        {
            if (hall.Find("RoomTone") != null) return;
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/ambience_loop.wav");
            if (clip == null) return;

            GameObject go = new GameObject("RoomTone");
            go.transform.SetParent(hall, false);
            go.transform.localPosition = new Vector3(0f, 3f, 0f);
            AudioSource source = go.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = true;
            source.spatialBlend = 0f;
            source.volume = 0.35f;
            source.priority = 200;
        }

        private static void BuildVitrine(Transform hall, Material wood, Material woodLight, Material brass, Material paper, Material ink, Material cream, Material glass, Material wheelMat, Material dark)
        {
            Transform old = hall.Find(VitrineRootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject root = new GameObject(VitrineRootName);
            root.transform.SetParent(hall, false);
            root.transform.localPosition = new Vector3(9.0f, 0f, -6.9f);
            root.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);

            Box(root.transform, "Plinth", new Vector3(0f, 0.34f, 0f), new Vector3(1.00f, 0.68f, 0.62f), wood, true);
            Box(root.transform, "PlinthTop", new Vector3(0f, 0.70f, 0f), new Vector3(0.94f, 0.04f, 0.56f), woodLight, false);
            Box(root.transform, "PlinthTrim", new Vector3(0f, 0.72f, 0.30f), new Vector3(0.94f, 0.02f, 0.02f), brass, false);

            Box(root.transform, "Case", new Vector3(0f, 1.22f, 0f), new Vector3(0.90f, 0.94f, 0.54f), glass, false);
            Box(root.transform, "CaseBase", new Vector3(0f, 0.77f, 0f), new Vector3(0.92f, 0.06f, 0.56f), woodLight, false);
            Box(root.transform, "CaseTop", new Vector3(0f, 1.70f, 0f), new Vector3(0.92f, 0.06f, 0.56f), wood, false);
            Box(root.transform, "CaseTopTrim", new Vector3(0f, 1.74f, 0f), new Vector3(0.92f, 0.02f, 0.56f), brass, false);
            for (int i = 0; i < 4; i++)
            {
                float x = i < 2 ? -0.43f : 0.43f;
                float z = i % 2 == 0 ? -0.25f : 0.25f;
                Box(root.transform, "CasePost_" + i, new Vector3(x, 1.22f, z), new Vector3(0.035f, 0.94f, 0.035f), brass, false);
            }

            Cylinder(root.transform, "ArtifactBase", new Vector3(0f, 0.88f, 0f), new Vector3(0.22f, 0.05f, 0.22f), dark, false);
            BuildValveWheel(root.transform, wheelMat, brass);
            AddPoint(root.transform, "VitrineLight", new Vector3(0f, 1.62f, 0.20f), new Color(1f, 0.78f, 0.55f), 0.6f, 1.8f);
            Box(root.transform, "Plaque", new Vector3(0f, 0.66f, 0.315f), new Vector3(0.70f, 0.14f, 0.02f), wood, false);
            Box(root.transform, "PlaqueTrim", new Vector3(0f, 0.66f, 0.33f), new Vector3(0.70f, 0.012f, 0.01f), brass, false);
            Transform canvas = CreateCanvasRoot(root.transform, "PlaqueCanvas", new Vector3(0f, 0.66f, 0.33f), new Vector2(700f, 140f), Quaternion.identity).transform;
            AddText(canvas, "Text", "МАКЕТ КЛАПАНА · РД-0109", Vector3.zero, new Vector2(680f, 120f), 30f, cream.color, TextAlignmentOptions.Center);
            AddPoint(root.transform, "PlaqueLight", new Vector3(0f, 0.82f, 0.44f), new Color(1f, 0.80f, 0.58f), 0.5f, 1.4f);
        }

        private static void BuildValveWheel(Transform parent, Material wheelMat, Material brass)
        {
            GameObject wheel = new GameObject("ValveWheel");
            wheel.transform.SetParent(parent, false);
            wheel.transform.localPosition = new Vector3(0f, 1.18f, 0.08f);
            LineRenderer ring = wheel.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = 48;
            ring.startWidth = 0.020f;
            ring.endWidth = 0.020f;
            ring.sharedMaterial = wheelMat;
            ring.shadowCastingMode = ShadowCastingMode.Off;
            ring.receiveShadows = false;
            for (int i = 0; i < 48; i++)
            {
                float a = i / 48f * Mathf.PI * 2f;
                ring.SetPosition(i, new Vector3(Mathf.Cos(a) * 0.18f, Mathf.Sin(a) * 0.18f, 0f));
            }

            for (int i = 0; i < 8; i++)
            {
                GameObject spoke = Box(wheel.transform, "Spoke_" + i, Vector3.zero, new Vector3(0.34f, 0.014f, 0.014f), brass, false);
                spoke.transform.localRotation = Quaternion.Euler(0f, 0f, i * 45f);
            }
            Sphere(wheel.transform, "Hub", Vector3.zero, 0.06f, brass, false);
            Cylinder(wheel.transform, "Stem", new Vector3(0f, -0.21f, 0f), new Vector3(0.024f, 0.11f, 0.024f), brass, false);
        }
    }
}
