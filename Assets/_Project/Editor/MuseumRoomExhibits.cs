using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        [MenuItem("Museum/Add Room Exhibits", priority = 7)]
        public static void AddRoomExhibits()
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

            Font = GetFont();
            Material wood = LoadOrMat("M_Hub_Wood", new Color(0.19f, 0.125f, 0.08f), 0.1f, 0.35f);
            Material woodLight = LoadOrMat("M_Hub_Wood_Light", new Color(0.38f, 0.27f, 0.16f), 0.05f, 0.32f);
            Material brass = LoadOrMat("M_Hub_Brass", new Color(0.52f, 0.36f, 0.18f), 0.75f, 0.42f);
            Material paper = LoadOrMat("M_Hub_Paper", new Color(0.86f, 0.80f, 0.66f), 0f, 0.10f);
            Material ink = LoadOrMat("M_Hub_Ink", new Color(0.10f, 0.08f, 0.06f), 0f, 0.15f);
            Material cream = LoadOrMat("M_Hub_Cream", new Color(0.85f, 0.78f, 0.64f), 0f, 0.25f);
            Material earth = LoadOrMat("M_Earth", new Color(0.03f, 0.12f, 0.24f), 0.05f, 0.4f);
            Material green = LoadOrMat("M_EarthLand", new Color(0.08f, 0.22f, 0.12f), 0.05f, 0.55f);
            Material dark = LoadOrMat("M_Dark", new Color(0.028f, 0.026f, 0.022f), 0.2f, 0.4f);
            Material lineBrass = UnlitColorMaterial("M_Exhibit_BrassLine", new Color(0.62f, 0.42f, 0.18f));

            BuildStartCutaway(wood, brass, paper, ink, cream, dark);
            BuildVostokOrbit(wood, woodLight, brass, paper, ink, cream, earth, green, dark, lineBrass);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Room exhibits added.");
        }

        private static void BuildStartCutaway(Material wood, Material brass, Material paper, Material ink, Material cream, Material dark)
        {
            Transform room = GameObject.Find("MUSEUM/Exhibits/Room_Start") != null
                ? GameObject.Find("MUSEUM/Exhibits/Room_Start").transform
                : null;
            if (room == null) return;

            Transform old = room.Find("Cutaway_RD0109");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject root = new GameObject("Cutaway_RD0109");
            root.transform.SetParent(room, false);
            root.transform.localPosition = new Vector3(-5.78f, 2.20f, 2.40f);
            root.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            Box(root.transform, "Back", Vector3.zero, new Vector3(1.90f, 1.20f, 0.06f), wood, false);
            Box(root.transform, "Paper", new Vector3(0f, 0f, 0.045f), new Vector3(1.70f, 1.00f, 0.02f), paper, false);
            Box(root.transform, "TopTrim", new Vector3(0f, 0.57f, 0.06f), new Vector3(1.90f, 0.03f, 0.02f), brass, false);
            Box(root.transform, "BottomTrim", new Vector3(0f, -0.57f, 0.06f), new Vector3(1.90f, 0.03f, 0.02f), brass, false);

            Transform canvas = CreateCanvasRoot(root.transform, "Canvas", new Vector3(0f, 0f, 0.07f), new Vector2(1700f, 1000f), Quaternion.identity).transform;
            AddText(canvas, "Title", "РД-0109 · СХЕМА", new Vector3(0f, 400f, 0f), new Vector2(1600f, 130f), 52f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Sub", "ЧЕТЫРЕ УЗЛА", new Vector3(0f, 320f, 0f), new Vector2(1600f, 70f), 24f, new Color(0.30f, 0.24f, 0.17f), TextAlignmentOptions.Center);
            AddText(canvas, "Row1", "01   КАМЕРА СГОРАНИЯ", new Vector3(0f, 180f, 0f), new Vector2(1500f, 70f), 30f, ink.color, TextAlignmentOptions.Left);
            AddText(canvas, "Row2", "02   ТУРБОНАСОС", new Vector3(0f, 40f, 0f), new Vector2(1500f, 70f), 30f, ink.color, TextAlignmentOptions.Left);
            AddText(canvas, "Row3", "03   ГАЗОГЕНЕРАТОР", new Vector3(0f, -100f, 0f), new Vector2(1500f, 70f), 30f, ink.color, TextAlignmentOptions.Left);
            AddText(canvas, "Row4", "04   СОПЛО", new Vector3(0f, -240f, 0f), new Vector2(1500f, 70f), 30f, ink.color, TextAlignmentOptions.Left);

            GameObject highlight = Box(root.transform, "Highlight", new Vector3(0.82f, 0.18f, 0.085f), new Vector3(0.045f, 0.07f, 0.012f), brass, false);
            CutawayPanel panel = root.AddComponent<CutawayPanel>();
            panel.highlight = highlight.transform;
            panel.rowY = new[] { 0.18f, 0.04f, -0.10f, -0.24f };
            panel.index = 0;

            AddPoint(root.transform, "PanelLight", new Vector3(0f, 0.2f, 1.0f), new Color(1f, 0.78f, 0.52f), 0.55f, 2.6f);

            GameObject button = new GameObject("CutawayButton");
            button.transform.SetParent(room, false);
            button.transform.localPosition = new Vector3(-5.45f, 0f, 2.40f);
            button.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            Box(button.transform, "Stand", new Vector3(0f, 0.45f, 0f), new Vector3(0.18f, 0.90f, 0.18f), brass, true);
            Box(button.transform, "Base", new Vector3(0f, 0.03f, 0f), new Vector3(0.36f, 0.06f, 0.36f), dark, false);
            GameObject click = Box(button.transform, "Click", new Vector3(0f, 0.98f, 0.02f), new Vector3(0.36f, 0.10f, 0.05f), brass, false);
            XRSimpleInteractable xr = click.AddComponent<XRSimpleInteractable>();
            CutawayNextButton next = click.AddComponent<CutawayNextButton>();
            next.panel = panel;
            Transform buttonCanvas = CreateCanvasRoot(button.transform, "Label", new Vector3(0f, 0.98f, 0.055f), new Vector2(360f, 100f), Quaternion.identity).transform;
            AddText(buttonCanvas, "Text", "ДАЛЬШЕ", Vector3.zero, new Vector2(340f, 90f), 24f, cream.color, TextAlignmentOptions.Center);
            AddPoint(button.transform, "ButtonLight", new Vector3(0f, 1.15f, 0.35f), new Color(1f, 0.80f, 0.58f), 0.35f, 1.2f);
        }

        private static void BuildVostokOrbit(Material wood, Material woodLight, Material brass, Material paper, Material ink, Material cream, Material earth, Material green, Material dark, Material lineBrass)
        {
            Transform room = GameObject.Find("MUSEUM/Exhibits/Room_Vostok") != null
                ? GameObject.Find("MUSEUM/Exhibits/Room_Vostok").transform
                : null;
            if (room == null) return;

            Transform old = room.Find("Vostok_Orbit");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject root = new GameObject("Vostok_Orbit");
            root.transform.SetParent(room, false);
            root.transform.localPosition = new Vector3(-3.50f, 0f, 2.20f);
            root.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            Cylinder(root.transform, "Plinth", new Vector3(0f, 0.10f, 0f), new Vector3(0.80f, 0.10f, 0.80f), dark, true);
            Cylinder(root.transform, "PlinthTrim", new Vector3(0f, 0.20f, 0f), new Vector3(0.72f, 0.015f, 0.72f), brass, false);
            Cylinder(root.transform, "Support", new Vector3(0f, 0.75f, 0f), new Vector3(0.035f, 0.55f, 0.035f), brass, false);
            Sphere(root.transform, "Globe", new Vector3(0f, 1.32f, 0f), 0.46f, earth, false);
            Sphere(root.transform, "Land1", new Vector3(-0.08f, 1.38f, 0.22f), 0.16f, green, false).transform.localScale = new Vector3(0.18f, 0.09f, 0.02f);
            Sphere(root.transform, "Land2", new Vector3(0.10f, 1.22f, 0.22f), 0.13f, green, false).transform.localScale = new Vector3(0.13f, 0.07f, 0.02f);

            GameObject orbit = new GameObject("OrbitPivot");
            orbit.transform.SetParent(root.transform, false);
            orbit.transform.localPosition = new Vector3(0f, 1.32f, 0.02f);
            Sphere(orbit.transform, "VostokMarker", new Vector3(0.55f, 0f, 0f), 0.08f, cream, false);
            Cylinder(orbit.transform, "MarkerBody", new Vector3(0.55f, 0.02f, 0f), new Vector3(0.032f, 0.055f, 0.032f), brass, false);

            LineRenderer ring = CreateOrbitLine(root.transform, "OrbitLine", 0.55f, lineBrass, 0.012f);
            ring.transform.localPosition = new Vector3(0f, 1.32f, 0.02f);

            VostokOrbit orbitComp = root.AddComponent<VostokOrbit>();
            orbitComp.pivot = orbit.transform;
            orbitComp.speed = 18f;
            orbitComp.active = false;

            AddPoint(root.transform, "GlobeLight", new Vector3(0f, 1.80f, 0.42f), new Color(1f, 0.78f, 0.54f), 1.4f, 2.6f);

            GameObject button = new GameObject("OrbitButton");
            button.transform.SetParent(root.transform, false);
            button.transform.localPosition = new Vector3(0f, 0.86f, 0.46f);
            Box(button.transform, "Click", Vector3.zero, new Vector3(0.42f, 0.10f, 0.05f), brass, false);
            XRSimpleInteractable xr = button.AddComponent<XRSimpleInteractable>();
            VostokOrbitButton orbitButton = button.AddComponent<VostokOrbitButton>();
            orbitButton.orbit = orbitComp;
            Transform canvas = CreateCanvasRoot(button.transform, "Label", new Vector3(0f, 0f, 0.035f), new Vector2(420f, 100f), Quaternion.identity).transform;
            AddText(canvas, "Text", "ВИТОК", Vector3.zero, new Vector2(400f, 90f), 24f, cream.color, TextAlignmentOptions.Center);
            AddPoint(button.transform, "ButtonLight", new Vector3(0f, 1.02f, 0.20f), new Color(1f, 0.80f, 0.58f), 0.35f, 1.2f);

            Box(root.transform, "LabelBack", new Vector3(0f, 1.95f, 0.02f), new Vector3(0.90f, 0.16f, 0.03f), wood, false);
            Transform label = CreateCanvasRoot(root.transform, "LabelCanvas", new Vector3(0f, 1.95f, 0.05f), new Vector2(900f, 140f), Quaternion.identity).transform;
            AddText(label, "Text", "108 МИНУТ · ОДИН ВИТОК", Vector3.zero, new Vector2(880f, 120f), 30f, paper.color, TextAlignmentOptions.Center);
        }

        private static LineRenderer CreateOrbitLine(Transform parent, string name, float radius, Material mat, float width)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            LineRenderer line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 96;
            line.startWidth = width;
            line.endWidth = width;
            line.sharedMaterial = mat;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            for (int i = 0; i < 96; i++)
            {
                float a = i / 96f * Mathf.PI * 2f;
                line.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
            }
            return line;
        }
    }
}
