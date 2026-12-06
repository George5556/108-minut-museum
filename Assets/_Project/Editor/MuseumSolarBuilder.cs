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
        private const string SolarRootName = "SolarSystemHologram";

        [MenuItem("Museum/Add Solar System Hologram", priority = 4)]
        public static void AddSolarSystemHologram()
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

            Debug.Log("[MuseumBuilder] Solar system build started.");

            Transform hall = GameObject.Find("MUSEUM/Hall") != null
                ? GameObject.Find("MUSEUM/Hall").transform
                : null;
            if (hall == null)
            {
                Debug.LogError("[MuseumBuilder] MUSEUM/Hall not found.");
                return;
            }

            Transform old = hall.Find(SolarRootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            // Do not rebuild every museum material here: reimporting the Earth texture can
            // trigger a domain reload mid-build. Only touch what this exhibit needs.
            MDark = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/M_Dark.mat");
            if (MDark == null)
                MDark = Mat("M_Dark", new Color(0.028f, 0.026f, 0.022f), 0.2f, 0.4f);
            MTrim = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/M_Hall_Trim.mat");
            if (MTrim == null)
                MTrim = Mat("M_Hall_Trim", new Color(0.45f, 0.33f, 0.20f), 0.75f, 0.35f);
            Font = GetFont();

            Material sunMat = HoloMaterial("M_Solar_Sun", null, new Color(0.95f, 0.55f, 0.22f));
            Material sunGlowMat = HoloMaterial("M_Solar_SunGlow", null, new Color(0.18f, 0.08f, 0.025f));
            Material mercuryMat = HoloMaterial("M_Solar_Mercury", null, new Color(0.65f, 0.60f, 0.50f));
            Material venusMat = HoloMaterial("M_Solar_Venus", null, new Color(0.85f, 0.70f, 0.42f));
            Material earthMat = HoloMaterial("M_Solar_Earth", null, new Color(0.25f, 0.50f, 0.68f));
            Material marsMat = HoloMaterial("M_Solar_Mars", null, new Color(0.75f, 0.34f, 0.18f));
            Material jupiterMat = HoloMaterial("M_Solar_Jupiter", null, new Color(0.80f, 0.64f, 0.44f));
            Material saturnMat = HoloMaterial("M_Solar_Saturn", null, new Color(0.85f, 0.72f, 0.48f));
            Material uranusMat = HoloMaterial("M_Solar_Uranus", null, new Color(0.38f, 0.62f, 0.62f));
            Material neptuneMat = HoloMaterial("M_Solar_Neptune", null, new Color(0.25f, 0.38f, 0.68f));
            Material moonMat = HoloMaterial("M_Solar_Moon", null, new Color(0.52f, 0.50f, 0.44f));
            Material orbitMat = HoloMaterial("M_Solar_Orbit", null, new Color(0.32f, 0.27f, 0.19f));
            Material frameMat = HoloMaterial("M_Solar_Frame", null, new Color(0.55f, 0.38f, 0.20f));
            Material beamMat = HoloMaterial("M_Solar_Beam", null, new Color(0.14f, 0.10f, 0.07f));

            orbitMat.renderQueue = 2900;
            beamMat.renderQueue = 2900;
            frameMat.renderQueue = 2950;
            EditorUtility.SetDirty(orbitMat);
            EditorUtility.SetDirty(beamMat);
            EditorUtility.SetDirty(frameMat);

            // The exhibit stands in the quiet left corner, in front of the empty part of the window.
            GameObject root = new GameObject(SolarRootName);
            root.transform.SetParent(hall, false);
            root.transform.localPosition = new Vector3(-5.4f, 0f, 3.8f);

            Cylinder(root.transform, "Base", new Vector3(0f, 0.08f, 0f), new Vector3(0.72f, 0.04f, 0.72f), MDark, true);
            Cylinder(root.transform, "BaseTrim", new Vector3(0f, 0.125f, 0f), new Vector3(0.65f, 0.012f, 0.65f), MTrim, false);
            Cylinder(root.transform, "BaseRing", new Vector3(0f, 0.145f, 0f), new Vector3(0.58f, 0.008f, 0.58f), frameMat, false);
            Cylinder(root.transform, "Emitter", new Vector3(0f, 0.34f, 0f), new Vector3(0.16f, 0.20f, 0.16f), MTrim, true);
            Cylinder(root.transform, "EmitterCap", new Vector3(0f, 0.545f, 0f), new Vector3(0.22f, 0.035f, 0.22f), MDark, false);
            Cylinder(root.transform, "Beam", new Vector3(0f, 1.57f, 0f), new Vector3(0.035f, 1.03f, 0.035f), beamMat, false);

            Vector3 toViewer = new Vector3(5.4f, 0f, -8.3f).normalized;
            GameObject disc = new GameObject("Orrery");
            disc.transform.SetParent(root.transform, false);
            disc.transform.localPosition = new Vector3(0f, 2.6f, 0f);
            disc.transform.localRotation = Quaternion.LookRotation(toViewer, Vector3.up) * Quaternion.Euler(6f, 0f, 0f);

            Sphere(disc.transform, "Sun", Vector3.zero, 0.38f, sunMat, false);
            Sphere(disc.transform, "SunGlow", Vector3.zero, 0.64f, sunGlowMat, false);

            string[] names = { "Mercury", "Venus", "Earth", "Mars", "Jupiter", "Saturn", "Uranus", "Neptune" };
            float[] radii = { 0.38f, 0.50f, 0.64f, 0.78f, 0.98f, 1.14f, 1.28f, 1.42f };
            float[] sizes = { 0.055f, 0.085f, 0.100f, 0.075f, 0.170f, 0.150f, 0.115f, 0.100f };
            float[] speeds = { 16f, 12f, 9f, 7f, 4.5f, 3.2f, 2.3f, 1.7f };
            float[] startAngles = { 20f, 120f, 250f, 330f, 65f, 200f, 300f, 150f };
            Material[] mats = { mercuryMat, venusMat, earthMat, marsMat, jupiterMat, saturnMat, uranusMat, neptuneMat };

            Transform[] pivots = new Transform[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                GameObject pivot = new GameObject("Orbit_" + names[i]);
                pivot.transform.SetParent(disc.transform, false);
                pivot.transform.localPosition = Vector3.zero;
                pivot.transform.localRotation = Quaternion.Euler(0f, 0f, startAngles[i]);
                pivots[i] = pivot.transform;

                Sphere(pivot.transform, names[i], new Vector3(radii[i], 0f, 0f), sizes[i], mats[i], false);
                AddOrbitLine(disc.transform, "OrbitLine_" + names[i], radii[i], orbitMat, -0.008f, 0.009f);
            }

            // Saturn's ring.
            LineRenderer saturnRing = CreateLine(pivots[5], "SaturnRing", new Vector3(1.14f, 0f, 0f), frameMat, 0.005f);
            saturnRing.transform.localRotation = Quaternion.Euler(18f, 0f, 0f);
            saturnRing.positionCount = 64;
            for (int i = 0; i < 64; i++)
            {
                float a = i / 64f * Mathf.PI * 2f;
                saturnRing.SetPosition(i, new Vector3(Mathf.Cos(a) * 0.21f, Mathf.Sin(a) * 0.21f, 0f));
            }

            // A small moon for Earth.
            GameObject moonOrbit = new GameObject("MoonOrbit");
            moonOrbit.transform.SetParent(pivots[2], false);
            moonOrbit.transform.localPosition = new Vector3(0.64f, 0f, 0f);
            Rotator moonRotator = moonOrbit.AddComponent<Rotator>();
            moonRotator.axis = Vector3.forward;
            moonRotator.speed = 70f;
            Sphere(moonOrbit.transform, "Moon", new Vector3(0.11f, 0f, 0f), 0.022f, moonMat, false);

            // Outer frame ring, slightly behind the orbits.
            AddOrbitLine(disc.transform, "FrameRing", 1.58f, frameMat, -0.012f, 0.014f);

            SolarSystemHologram anim = root.AddComponent<SolarSystemHologram>();
            anim.orbitPivots = pivots;
            anim.orbitSpeeds = speeds;
            anim.orbitAxis = Vector3.forward;
            anim.sun = disc.transform.Find("Sun");

            FloatBob bob = disc.AddComponent<FloatBob>();
            bob.amplitude = 0.015f;
            bob.speed = 0.6f;
            bob.rotationSpeed = 0f;

            GameObject floorRing = new GameObject("FloorRing");
            floorRing.transform.SetParent(root.transform, false);
            floorRing.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            LineRenderer floorLine = floorRing.AddComponent<LineRenderer>();
            SetupLine(floorLine, frameMat, 0.010f);
            floorLine.positionCount = 96;
            for (int i = 0; i < 96; i++)
            {
                float a = i / 96f * Mathf.PI * 2f;
                floorLine.SetPosition(i, new Vector3(Mathf.Cos(a) * 1.75f, 0f, Mathf.Sin(a) * 1.75f));
            }

            GameObject title = new GameObject("SolarTitle");
            title.transform.SetParent(root.transform, false);
            title.transform.localPosition = new Vector3(0f, 4.55f, 0f);
            Transform canvas = CreateCanvasRoot(title.transform, "Canvas", Vector3.zero, new Vector2(3200f, 600f), Quaternion.identity).transform;
            AddText(canvas, "Title", "СОЛНЕЧНАЯ СИСТЕМА", new Vector3(0f, 70f, 0f), new Vector2(3200f, 300f), 140f, new Color(0.95f, 0.87f, 0.72f), TextAlignmentOptions.Center);
            AddText(canvas, "Sub", "ГОЛОГРАММА · 8 ПЛАНЕТ", new Vector3(0f, -120f, 0f), new Vector2(3200f, 200f), 96f, new Color(0.72f, 0.66f, 0.55f), TextAlignmentOptions.Center);
            Billboard billboard = title.AddComponent<Billboard>();
            Camera cam = Camera.main;
            if (cam == null) cam = Object.FindObjectOfType<Camera>();
            if (cam != null) billboard.target = cam.transform;

            // Billboard updates only in play mode; face the title toward the entrance now
            // so it reads correctly while editing the scene too.
            Vector3 titleLook = (cam != null ? cam.transform.position : new Vector3(0f, 1.7f, -6.2f)) - title.transform.position;
            if (titleLook.sqrMagnitude > 0.001f)
                title.transform.rotation = Quaternion.LookRotation(titleLook, Vector3.up);

            AddPoint(root.transform, "SolarGlow", new Vector3(0f, 2.35f, 0.15f), new Color(1f, 0.70f, 0.42f), 3.2f, 5.5f);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Solar system hologram added in the hub.");
        }

        private static void AddOrbitLine(Transform parent, string name, float radius, Material mat, float z, float width)
        {
            LineRenderer line = CreateLine(parent, name, new Vector3(0f, 0f, z), mat, width);
            line.positionCount = 96;
            for (int i = 0; i < 96; i++)
            {
                float a = i / 96f * Mathf.PI * 2f;
                line.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
            }
        }

        private static LineRenderer CreateLine(Transform parent, string name, Vector3 localPos, Material mat, float width)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            LineRenderer line = go.AddComponent<LineRenderer>();
            SetupLine(line, mat, width);
            return line;
        }

        private static void SetupLine(LineRenderer line, Material mat, float width)
        {
            line.useWorldSpace = false;
            line.loop = true;
            line.sharedMaterial = mat;
            line.startWidth = width;
            line.endWidth = width;
            line.numCornerVertices = 2;
            line.numCapVertices = 2;
            line.startColor = Color.white;
            line.endColor = Color.white;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
        }
    }
}
