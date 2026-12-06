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
        private const string RedesignRootName = "HubRedesign";

        [MenuItem("Museum/Redesign Hub (Human Voice)", priority = 5)]
        public static void RedesignHub()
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

            Material plaster = Mat("M_Hub_Plaster", new Color(0.66f, 0.58f, 0.46f), 0f, 0.20f);
            Material plasterLight = Mat("M_Hub_Plaster_Light", new Color(0.72f, 0.64f, 0.51f), 0f, 0.18f);
            Material wood = Mat("M_Hub_Wood", new Color(0.19f, 0.125f, 0.08f), 0.1f, 0.35f);
            Material woodLight = Mat("M_Hub_Wood_Light", new Color(0.38f, 0.27f, 0.16f), 0.05f, 0.32f);
            Material brass = Mat("M_Hub_Brass", new Color(0.52f, 0.36f, 0.18f), 0.75f, 0.42f);
            Material brassDark = Mat("M_Hub_Brass_Dark", new Color(0.30f, 0.20f, 0.10f), 0.7f, 0.35f);
            Material floorMat = Mat("M_Hub_Floor", new Color(0.42f, 0.38f, 0.32f), 0.05f, 0.30f);
            Material ceilingMat = Mat("M_Hub_Ceiling", new Color(0.14f, 0.12f, 0.10f), 0.05f, 0.20f);
            Material runner = Mat("M_Hub_Runner", new Color(0.36f, 0.18f, 0.13f), 0f, 0.12f);
            Material upholstery = Mat("M_Hub_Upholstery", new Color(0.18f, 0.26f, 0.20f), 0f, 0.22f);
            Material cream = Mat("M_Hub_Cream", new Color(0.85f, 0.78f, 0.64f), 0f, 0.25f);
            Material warmGlass = Mat("M_Hub_WarmGlass", new Color(1f, 0.72f, 0.42f), 0f, 0.40f, 1.2f);
            Material lightBar = Mat("M_Hub_LightBar", new Color(1f, 0.80f, 0.55f), 0f, 0.35f, 0.55f);
            Material holoWarm = Mat("M_Hub_HoloWarm", new Color(0.55f, 0.30f, 0.12f), 0f, 0.25f, 0.6f);
            Material holoCore = Mat("M_Hub_HoloCore", new Color(0.90f, 0.62f, 0.32f), 0f, 0.20f, 1.0f);
            Material paper = Mat("M_Hub_Paper", new Color(0.86f, 0.80f, 0.66f), 0f, 0.10f);
            Material ink = Mat("M_Hub_Ink", new Color(0.10f, 0.08f, 0.06f), 0f, 0.15f);
            Material blackMetal = Mat("M_Hub_BlackMetal", new Color(0.055f, 0.05f, 0.045f), 0.6f, 0.30f);
            Material lampShade = Mat("M_Hub_LampShade", new Color(0.45f, 0.32f, 0.20f), 0f, 0.30f, 0.15f);
            Material buttonMat = Mat("M_Hub_Button", new Color(0.32f, 0.23f, 0.13f), 0.3f, 0.35f);
            Material rug = Mat("M_Hub_Rug", new Color(0.20f, 0.17f, 0.13f), 0f, 0.15f);

            Transform oldRoot = hall.Find(RedesignRootName);
            if (oldRoot != null) Object.DestroyImmediate(oldRoot.gameObject);

            // The old cyan Earth projection duplicated the real Earth in the window.
            string[] remove = { "Earth_Hologram", "HoloProjector", "HoloProjectorRing", "HoloBeam", "EarthHoloGlow", "EarthHoloLabel", "Sign_Entrance", "Sign_Clock" };
            for (int i = 0; i < remove.Length; i++)
            {
                Transform t = hall.Find(remove[i]);
                if (t != null) Object.DestroyImmediate(t.gameObject);
            }

            // Broad palette pass.
            ReplaceMaterial(hall, "M_Hall_Wall", plaster);
            ReplaceMaterial(hall, "M_Hall_Floor", floorMat);
            ReplaceMaterial(hall, "M_Hall_Panel", woodLight);
            ReplaceMaterial(hall, "M_Orange", runner);
            ReplaceMaterial(hall, "M_Cyan", brass);
            ReplaceMaterial(hall, "M_Button", buttonMat);

            SetPath(hall, "Floor", floorMat);
            SetPath(hall, "Ceiling", ceilingMat);
            SetPath(hall, "Aisle_Runner", runner);
            SetPath(hall, "FinalConsole/Base", wood);
            SetPath(hall, "FinalConsole/Top", woodLight);
            SetPath(hall, "FinalConsole/Glow", warmGlass);
            SetPath(hall, "Portal_Glow_L", warmGlass);
            SetPath(hall, "Portal_Glow_R", warmGlass);

            for (int i = 0; i < hall.childCount; i++)
            {
                Transform c = hall.GetChild(i);
                string n = c.name;
                if (n.StartsWith("Truss_") || n.StartsWith("Rib_")) SetPath(hall, n, wood);
                else if (n.StartsWith("WindowFrame_")) SetPath(hall, n, n == "WindowFrame_Mid" ? brass : wood);
                else if (n == "Portal_L" || n == "Portal_R" || n == "Portal_Top") SetPath(hall, n, brass);
                else if (n.StartsWith("Aisle_Edge_")) SetPath(hall, n, brass);
                else if (n.StartsWith("CeilingLight_")) SetPath(hall, n, wood);
                else if (n == "Crate") SetPath(hall, n, woodLight);
                else if (n == "CrateTrim") SetPath(hall, n, brass);
                else if (n.StartsWith("Cable_")) SetPath(hall, n, blackMetal);
            }

            string[] portalNames = { "Portal_Start", "Portal_Vostok", "Portal_SK1" };
            for (int i = 0; i < portalNames.Length; i++)
            {
                Transform p = hall.Find(portalNames[i]);
                if (p == null) continue;
                SetPath(p, "Frame_L", wood);
                SetPath(p, "Frame_R", wood);
                SetPath(p, "Frame_Top", wood);
                SetPath(p, "Threshold", brass);
                SetPath(p, "ButtonStand", brass);
                SetPath(p, "PlaquePost", brass);
                SetPath(p, "Step", floorMat);
                SetPath(p, "ButtonFoot", wood);
                SetPath(p, "PlaqueBack", wood);
            }

            string[] dioramaNames = { "Diorama_Start", "Diorama_Vostok", "Diorama_SK1" };
            for (int i = 0; i < dioramaNames.Length; i++)
            {
                Transform d = hall.Find(dioramaNames[i]);
                if (d == null) continue;
                SetPath(d, "Floor", floorMat);
                SetPath(d, "Ceiling", wood);
                SetPath(d, "Back", plaster);
                SetPath(d, "Side_A", plasterLight);
                SetPath(d, "Side_B", plasterLight);
                SetPath(d, "MiniStand", wood);
                SetPath(d, "Banner/Back", wood);
                SetPath(d, "Banner/Accent", brass);
            }

            Transform solar = hall.Find("SolarSystemHologram");
            if (solar != null)
            {
                SetPath(solar, "Base", wood);
                SetPath(solar, "BaseTrim", brass);
                SetPath(solar, "BaseRing", brass);
                SetPath(solar, "Emitter", brass);
                SetPath(solar, "EmitterCap", blackMetal);
            }

            Transform guide = GameObject.Find("MUSEUM/Guide/Guide_Iskra") != null
                ? GameObject.Find("MUSEUM/Guide/Guide_Iskra").transform
                : null;
            if (guide != null)
            {
                ReplaceMaterial(guide, "M_Hologram", holoWarm);
                ReplaceMaterial(guide, "M_White", cream);
                ReplaceMaterial(guide, "M_Cyan", brass);
                ReplaceMaterial(guide, "M_Dark", wood);
                ReplaceMaterial(guide, "M_Button", buttonMat);
                SetRendererByName(guide, "SM_Guide_Core", holoCore);
                SetRendererByName(guide, "SM_Guide_Halo", holoCore);
                SetRendererByName(guide, "SM_Guide_Face", holoCore);
                SetPath(guide, "SpeechBubble/Back", wood);
                SetPath(guide, "SpeechBubble/Edge", brass);

                foreach (TMP_Text t in guide.GetComponentsInChildren<TMP_Text>(true))
                    t.color = new Color(0.96f, 0.91f, 0.80f);
            }

            Transform final = hall.Find("FinalConsole");
            if (final != null)
            {
                foreach (TMP_Text t in final.GetComponentsInChildren<TMP_Text>(true))
                    t.color = new Color(0.92f, 0.85f, 0.72f);
            }

            Transform questBoard = GameObject.Find("MUSEUM/UI/QuestBoard") != null
                ? GameObject.Find("MUSEUM/UI/QuestBoard").transform
                : null;
            if (questBoard != null)
                StyleQuestBoard(questBoard, wood, paper, brass, ink, cream, buttonMat);

            GameObject redesign = new GameObject(RedesignRootName);
            redesign.transform.SetParent(hall, false);

            BuildWainscot(redesign.transform, new Vector3(-9.82f, 0.60f, -6.05f), new Vector3(0.04f, 1.20f, 3.60f), new Vector3(0.06f, 0.03f, 3.60f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(-9.82f, 0.60f, -0.70f), new Vector3(0.04f, 1.20f, 2.10f), new Vector3(0.06f, 0.03f, 2.10f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(-9.82f, 0.60f, 5.35f), new Vector3(0.04f, 1.20f, 5.00f), new Vector3(0.06f, 0.03f, 5.00f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(9.82f, 0.60f, -6.05f), new Vector3(0.04f, 1.20f, 3.60f), new Vector3(0.06f, 0.03f, 3.60f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(9.82f, 0.60f, 3.05f), new Vector3(0.04f, 1.20f, 9.60f), new Vector3(0.06f, 0.03f, 9.60f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(-5.75f, 0.60f, -7.82f), new Vector3(8.10f, 1.20f, 0.04f), new Vector3(8.10f, 0.03f, 0.06f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(5.75f, 0.60f, -7.82f), new Vector3(8.10f, 1.20f, 0.04f), new Vector3(8.10f, 0.03f, 0.06f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(-7.50f, 0.60f, 7.82f), new Vector3(4.80f, 1.20f, 0.04f), new Vector3(4.80f, 0.03f, 0.06f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(7.50f, 0.60f, 7.82f), new Vector3(4.80f, 1.20f, 0.04f), new Vector3(4.80f, 0.03f, 0.06f), wood, brass);
            BuildWainscot(redesign.transform, new Vector3(0f, 0.60f, 7.82f), new Vector3(9.70f, 1.20f, 0.04f), new Vector3(9.70f, 0.03f, 0.06f), wood, brass);

            for (int i = -2; i <= 2; i++)
                Box(redesign.transform, "CeilingStrip_" + i, new Vector3(0f, 6.69f, i * 3.2f), new Vector3(6.80f, 0.012f, 0.035f), lightBar, false);

            BuildTitleSign(redesign.transform, wood, brass);
            BuildRouteMap(redesign.transform, wood, paper, brass, ink, cream);
            BuildGuestBook(redesign.transform, wood, woodLight, paper, cream, brass, blackMetal, lampShade, warmGlass, warmGlass);
            BuildBench(redesign.transform, wood, woodLight, upholstery, brass, blackMetal, rug, paper, cream);
            BuildPendant(redesign.transform, "Pendant_Guest", new Vector3(-8.80f, 5.40f, -5.70f), 0.48f, 0.28f, lampShade, brass, blackMetal, warmGlass, new Color(1f, 0.78f, 0.55f), 2.6f, 4.8f);
            BuildPendant(redesign.transform, "Pendant_Console", new Vector3(0f, 5.40f, 4.70f), 0.52f, 0.30f, lampShade, brass, blackMetal, warmGlass, new Color(1f, 0.78f, 0.55f), 2.4f, 5.0f);
            BuildFloorLamp(redesign.transform, wood, blackMetal, lampShade, warmGlass, new Color(1f, 0.76f, 0.50f));
            BuildMapLight(redesign.transform, brass, brassDark, new Color(1f, 0.78f, 0.55f));
            BuildConsoleLamp(redesign.transform, brass, brassDark, lampShade, warmGlass, new Color(1f, 0.78f, 0.55f));

            SetLight("GuideLight", new Color(1f, 0.70f, 0.42f), 0.9f, 3.5f);
            SetLight("GuideGlow", new Color(1f, 0.66f, 0.38f), 0.45f, 3.0f);
            SetLight("Pendant_A", new Color(1f, 0.76f, 0.50f), 1.1f, 6f);
            SetLight("Pendant_B", new Color(1f, 0.76f, 0.50f), 1.1f, 6f);
            SetLight("Pendant_C", new Color(1f, 0.76f, 0.50f), 1.1f, 6f);
            SetLight("Pendant_D", new Color(1f, 0.76f, 0.50f), 1.1f, 6f);
            SetLight("Spot_HubCenter", new Color(1f, 0.82f, 0.60f), 12f, 14f, 80f);
            SetLight("WindowGlow", new Color(0.32f, 0.44f, 0.62f), 1.2f, 8f);
            SetLight("EntranceGlow", new Color(1f, 0.72f, 0.45f), 1.8f, 5f);
            SetLight("SolarGlow", new Color(1f, 0.70f, 0.42f), 3.2f, 5.5f);
            Light finalSpot = FindLight("Spot_Final");
            if (finalSpot != null) finalSpot.enabled = false;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.26f, 0.22f, 0.18f);
            RenderSettings.ambientEquatorColor = new Color(0.21f, 0.18f, 0.15f);
            RenderSettings.ambientGroundColor = new Color(0.13f, 0.115f, 0.10f);
            RenderSettings.ambientIntensity = 1.20f;
            RenderSettings.reflectionIntensity = 0.8f;

            WarmButtons(hall);
            if (guide != null) WarmButtons(guide);
            Transform ui = GameObject.Find("MUSEUM/UI") != null ? GameObject.Find("MUSEUM/UI").transform : null;
            if (ui != null) WarmButtons(ui);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Hub redesigned with warm museum palette.");
        }

        private static void BuildWainscot(Transform parent, Vector3 pos, Vector3 size, Vector3 capSize, Material wood, Material brass)
        {
            Box(parent, "Wainscot", pos, size, wood, false);
            Box(parent, "WainscotCap", pos + new Vector3(0f, size.y * 0.5f + 0.015f, 0f), capSize, brass, false);
        }

        private static void BuildTitleSign(Transform parent, Material wood, Material brass)
        {
            GameObject root = new GameObject("Sign_HubTitle");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0f, 5.55f, -7.58f);
            root.transform.localRotation = Quaternion.identity;

            Box(root.transform, "Back", Vector3.zero, new Vector3(4.20f, 1.50f, 0.06f), wood, false);
            Box(root.transform, "Accent", new Vector3(0f, -0.69f, 0.035f), new Vector3(4.20f, 0.04f, 0.02f), brass, false);

            Transform canvas = CreateCanvasRoot(root.transform, "Canvas", new Vector3(0f, 0f, 0.04f), new Vector2(4200f, 1500f), Quaternion.identity).transform;
            AddText(canvas, "Title", "МУЗЕЙ КОСМОНАВТИКИ", new Vector3(0f, 160f, 0f), new Vector2(4100f, 700f), 150f, new Color(0.94f, 0.88f, 0.76f), TextAlignmentOptions.Center);
            AddText(canvas, "Subtitle", "108 МИНУТ · ТРИ ЗАЛА", new Vector3(0f, -320f, 0f), new Vector2(4100f, 260f), 58f, new Color(0.76f, 0.70f, 0.58f), TextAlignmentOptions.Center);
        }

        private static void BuildRouteMap(Transform parent, Material wood, Material paper, Material brass, Material ink, Material cream)
        {
            GameObject root = new GameObject("Sign_Route");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(9.79f, 2.35f, -5.40f);
            root.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);

            Box(root.transform, "Back", Vector3.zero, new Vector3(2.40f, 1.20f, 0.06f), wood, false);
            Box(root.transform, "Paper", new Vector3(0f, 0f, 0.045f), new Vector3(2.20f, 1.00f, 0.02f), paper, false);
            Box(root.transform, "TopTrim", new Vector3(0f, 0.57f, 0.06f), new Vector3(2.40f, 0.035f, 0.02f), brass, false);
            Box(root.transform, "BottomTrim", new Vector3(0f, -0.57f, 0.06f), new Vector3(2.40f, 0.035f, 0.02f), brass, false);

            Transform canvas = CreateCanvasRoot(root.transform, "Canvas", new Vector3(0f, 0f, 0.065f), new Vector2(2200f, 1000f), Quaternion.identity).transform;
            AddText(canvas, "Title", "ТРИ ЗАЛА", new Vector3(0f, 300f, 0f), new Vector2(2100f, 220f), 92f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Subtitle", "МАРШРУТ", new Vector3(0f, 165f, 0f), new Vector2(2100f, 120f), 38f, new Color(0.30f, 0.24f, 0.17f), TextAlignmentOptions.Center);
            AddText(canvas, "Line1", "СТАРТ · ЛЕВЫЙ ЗАЛ", new Vector3(0f, 20f, 0f), new Vector2(2100f, 130f), 48f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Line2", "ВИТОК · ЛЕВЫЙ ЗАЛ", new Vector3(0f, -110f, 0f), new Vector2(2100f, 130f), 48f, ink.color, TextAlignmentOptions.Center);
            AddText(canvas, "Line3", "ВОЗВРАЩЕНИЕ · ПРАВЫЙ ЗАЛ", new Vector3(0f, -240f, 0f), new Vector2(2100f, 130f), 46f, ink.color, TextAlignmentOptions.Center);
        }

        private static void BuildGuestBook(Transform parent, Material wood, Material woodLight, Material paper, Material cream, Material brass, Material blackMetal, Material lampShade, Material warmGlass, Material glow)
        {
            Vector3 center = new Vector3(-9.55f, 0f, -5.70f);
            Box(parent, "GuestBook_Top", center + new Vector3(0f, 0.88f, 0f), new Vector3(0.42f, 0.06f, 1.10f), woodLight, true);
            Box(parent, "GuestBook_Leg_1", center + new Vector3(-0.14f, 0.44f, -0.44f), new Vector3(0.05f, 0.88f, 0.05f), blackMetal, false);
            Box(parent, "GuestBook_Leg_2", center + new Vector3(-0.14f, 0.44f, 0.44f), new Vector3(0.05f, 0.88f, 0.05f), blackMetal, false);
            Box(parent, "GuestBook_Leg_3", center + new Vector3(0.14f, 0.44f, -0.44f), new Vector3(0.05f, 0.88f, 0.05f), blackMetal, false);
            Box(parent, "GuestBook_Leg_4", center + new Vector3(0.14f, 0.44f, 0.44f), new Vector3(0.05f, 0.88f, 0.05f), blackMetal, false);

            Box(parent, "GuestBook_Page_L", center + new Vector3(0f, 0.925f, -0.095f), new Vector3(0.28f, 0.012f, 0.17f), paper, false);
            Box(parent, "GuestBook_Page_R", center + new Vector3(0f, 0.925f, 0.095f), new Vector3(0.28f, 0.012f, 0.17f), paper, false);
            Box(parent, "GuestBook_Spine", center + new Vector3(0f, 0.921f, 0f), new Vector3(0.28f, 0.016f, 0.015f), wood, false);
            Cylinder(parent, "GuestBook_Pen", center + new Vector3(0.02f, 0.945f, 0.12f), new Vector3(0.008f, 0.08f, 0.008f), blackMetal, false).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            GameObject plaque = new GameObject("GuestBook_Plaque");
            plaque.transform.SetParent(parent, false);
            plaque.transform.localPosition = new Vector3(-9.32f, 0.82f, -5.70f);
            plaque.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            Box(plaque.transform, "Back", Vector3.zero, new Vector3(0.70f, 0.14f, 0.02f), wood, false);
            Transform canvas = CreateCanvasRoot(plaque.transform, "Canvas", new Vector3(0f, 0f, 0.015f), new Vector2(700f, 140f), Quaternion.identity).transform;
            AddText(canvas, "Text", "ГОСТЕВАЯ КНИГА", Vector3.zero, new Vector2(680f, 120f), 40f, cream.color, TextAlignmentOptions.Center);
        }

        private static void BuildBench(Transform parent, Material wood, Material woodLight, Material upholstery, Material brass, Material blackMetal, Material rug, Material paper, Material cream)
        {
            Box(parent, "Bench_Rug", new Vector3(5.85f, 0.015f, 2.55f), new Vector3(1.50f, 0.02f, 3.20f), rug, false);

            Box(parent, "Bench_Seat", new Vector3(5.85f, 0.44f, 2.55f), new Vector3(0.62f, 0.08f, 2.00f), woodLight, true);
            Box(parent, "Bench_Cushion", new Vector3(5.82f, 0.515f, 2.55f), new Vector3(0.54f, 0.09f, 1.86f), upholstery, false);
            Box(parent, "Bench_Back", new Vector3(6.16f, 0.72f, 2.55f), new Vector3(0.07f, 0.45f, 2.00f), wood, true);
            Box(parent, "Bench_BackCap", new Vector3(6.16f, 0.955f, 2.55f), new Vector3(0.09f, 0.03f, 2.00f), brass, false);
            Box(parent, "Bench_Leg_1", new Vector3(5.62f, 0.22f, 1.67f), new Vector3(0.06f, 0.44f, 0.06f), blackMetal, false);
            Box(parent, "Bench_Leg_2", new Vector3(5.62f, 0.22f, 3.43f), new Vector3(0.06f, 0.44f, 0.06f), blackMetal, false);
            Box(parent, "Bench_Leg_3", new Vector3(6.08f, 0.22f, 1.67f), new Vector3(0.06f, 0.44f, 0.06f), blackMetal, false);
            Box(parent, "Bench_Leg_4", new Vector3(6.08f, 0.22f, 3.43f), new Vector3(0.06f, 0.44f, 0.06f), blackMetal, false);

            Box(parent, "Bench_Throw", new Vector3(5.82f, 0.575f, 2.97f), new Vector3(0.52f, 0.025f, 0.46f), cream, false).transform.localRotation = Quaternion.Euler(0f, 7f, 0f);

            Box(parent, "BenchTable_Top", new Vector3(6.00f, 0.50f, 4.00f), new Vector3(0.52f, 0.05f, 0.52f), wood, true);
            Box(parent, "BenchTable_Leg_1", new Vector3(5.79f, 0.25f, 3.79f), new Vector3(0.04f, 0.50f, 0.04f), blackMetal, false);
            Box(parent, "BenchTable_Leg_2", new Vector3(5.79f, 0.25f, 4.21f), new Vector3(0.04f, 0.50f, 0.04f), blackMetal, false);
            Box(parent, "BenchTable_Leg_3", new Vector3(6.21f, 0.25f, 3.79f), new Vector3(0.04f, 0.50f, 0.04f), blackMetal, false);
            Box(parent, "BenchTable_Leg_4", new Vector3(6.21f, 0.25f, 4.21f), new Vector3(0.04f, 0.50f, 0.04f), blackMetal, false);
            Cylinder(parent, "BenchTable_Bowl", new Vector3(6.00f, 0.565f, 4.00f), new Vector3(0.24f, 0.06f, 0.24f), cream, false);
            Box(parent, "BenchTable_Brochure_1", new Vector3(6.00f, 0.535f, 3.88f), new Vector3(0.26f, 0.012f, 0.17f), paper, false).transform.localRotation = Quaternion.Euler(0f, 8f, 0f);
            Box(parent, "BenchTable_Brochure_2", new Vector3(5.98f, 0.545f, 3.90f), new Vector3(0.25f, 0.012f, 0.16f), paper, false).transform.localRotation = Quaternion.Euler(0f, -4f, 0f);
        }

        private static void BuildPendant(Transform parent, string name, Vector3 pos, float shadeDiameter, float shadeHeight, Material shadeMat, Material brass, Material blackMetal, Material warmGlass, Color color, float intensity, float range)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = pos;

            Cylinder(root.transform, "Cord", new Vector3(0f, 0.75f, 0f), new Vector3(0.012f, 0.75f, 0.012f), blackMetal, false);
            Cylinder(root.transform, "Shade", new Vector3(0f, 0.15f, 0f), new Vector3(shadeDiameter, shadeHeight * 0.5f, shadeDiameter), shadeMat, false);
            Cylinder(root.transform, "ShadeTop", new Vector3(0f, 0.15f + shadeHeight * 0.5f, 0f), new Vector3(shadeDiameter * 0.35f, 0.02f, shadeDiameter * 0.35f), brass, false);
            Cylinder(root.transform, "Bulb", new Vector3(0f, -0.02f, 0f), new Vector3(0.12f, 0.06f, 0.12f), warmGlass, false);
            AddPoint(root.transform, "PendantLight", new Vector3(0f, -0.18f, 0f), color, intensity, range);
        }

        private static void BuildFloorLamp(Transform parent, Material wood, Material blackMetal, Material lampShade, Material warmGlass, Color color)
        {
            Vector3 pos = new Vector3(6.35f, 0f, 4.55f);
            Cylinder(parent, "FloorLamp_Base", pos + new Vector3(0f, 0.025f, 0f), new Vector3(0.34f, 0.025f, 0.34f), blackMetal, true);
            Cylinder(parent, "FloorLamp_Stem", pos + new Vector3(0f, 0.78f, 0f), new Vector3(0.025f, 0.75f, 0.025f), blackMetal, false);
            Cylinder(parent, "FloorLamp_Shade", pos + new Vector3(0f, 1.58f, 0f), new Vector3(0.38f, 0.16f, 0.38f), lampShade, false);
            Cylinder(parent, "FloorLamp_Bulb", pos + new Vector3(0f, 1.52f, 0f), new Vector3(0.16f, 0.05f, 0.16f), warmGlass, false);
            AddPoint(parent, "FloorLampLight", pos + new Vector3(0f, 1.45f, 0f), color, 2.2f, 4.4f);
        }

        private static void BuildMapLight(Transform parent, Material brass, Material brassDark, Color color)
        {
            Box(parent, "MapLight_Arm", new Vector3(9.62f, 3.12f, -5.40f), new Vector3(0.28f, 0.035f, 0.035f), brass, false);
            Cylinder(parent, "MapLight_Shade", new Vector3(9.34f, 3.06f, -5.40f), new Vector3(0.16f, 0.05f, 0.16f), brassDark, false);
            AddPoint(parent, "MapLight", new Vector3(9.30f, 3.00f, -5.40f), color, 1.2f, 3.0f);
        }

        private static void BuildConsoleLamp(Transform parent, Material brass, Material brassDark, Material lampShade, Material warmGlass, Color color)
        {
            Vector3 p = new Vector3(0.78f, 1.05f, 5.42f);
            Cylinder(parent, "ConsoleLamp_Base", p + new Vector3(0f, 0.01f, 0f), new Vector3(0.16f, 0.015f, 0.16f), brass, false);
            Cylinder(parent, "ConsoleLamp_Stem", p + new Vector3(0f, 0.17f, 0f), new Vector3(0.015f, 0.16f, 0.015f), brassDark, false);
            Cylinder(parent, "ConsoleLamp_Shade", p + new Vector3(0f, 0.35f, 0f), new Vector3(0.20f, 0.08f, 0.20f), lampShade, false);
            Cylinder(parent, "ConsoleLamp_Bulb", p + new Vector3(0f, 0.30f, 0f), new Vector3(0.10f, 0.04f, 0.10f), warmGlass, false);
            AddPoint(parent, "ConsoleLampLight", p + new Vector3(0f, 0.25f, 0f), color, 1.2f, 2.6f);
        }

        private static void StyleQuestBoard(Transform board, Material wood, Material paper, Material brass, Material ink, Material cream, Material buttonMat)
        {
            SetPath(board, "Stand", wood);
            SetPath(board, "Back", wood);
            SetPath(board, "Edge", brass);
            SetPath(board, "Button_Pause/Visual", buttonMat);

            Transform oldSkin = board.Find("Skin");
            if (oldSkin != null) Object.DestroyImmediate(oldSkin.gameObject);
            GameObject skin = new GameObject("Skin");
            skin.transform.SetParent(board, false);
            Box(skin.transform, "Paper", new Vector3(0f, 1.55f, 0.035f), new Vector3(1.36f, 1.55f, 0.012f), paper, false);
            Box(skin.transform, "TopRule", new Vector3(0f, 2.35f, 0.045f), new Vector3(1.36f, 0.035f, 0.02f), brass, false);
            Box(skin.transform, "BottomRule", new Vector3(0f, 0.78f, 0.045f), new Vector3(1.36f, 0.02f, 0.02f), brass, false);
            Cylinder(skin.transform, "LampArm", new Vector3(0f, 2.44f, 0.10f), new Vector3(0.026f, 0.10f, 0.026f), brass, false);
            Cylinder(skin.transform, "LampShade", new Vector3(0f, 2.36f, 0.20f), new Vector3(0.16f, 0.035f, 0.16f), brass, false);
            AddPoint(skin.transform, "QuestBoardLight", new Vector3(0f, 2.38f, 0.46f), new Color(1f, 0.80f, 0.58f), 0.9f, 2.2f);

            TMP_Text title = board.Find("Canvas/Title") != null ? board.Find("Canvas/Title").GetComponent<TMP_Text>() : null;
            if (title != null)
            {
                title.text = "МАРШРУТ ЭКСКУРСИИ";
                title.fontSize = 40f;
                title.color = ink.color;
                title.alignment = TextAlignmentOptions.Center;
                title.rectTransform.sizeDelta = new Vector2(1300f, 110f);
                title.rectTransform.anchoredPosition = new Vector2(0f, 380f);
            }

            TMP_Text progress = board.Find("Canvas/Progress") != null ? board.Find("Canvas/Progress").GetComponent<TMP_Text>() : null;
            if (progress != null)
            {
                progress.fontSize = 32f;
                progress.color = ink.color;
                progress.alignment = TextAlignmentOptions.TopLeft;
                progress.rectTransform.sizeDelta = new Vector2(1200f, 600f);
                progress.rectTransform.anchoredPosition = new Vector2(0f, 10f);
            }

            TMP_Text hint = board.Find("Canvas/Hint") != null ? board.Find("Canvas/Hint").GetComponent<TMP_Text>() : null;
            if (hint != null)
            {
                hint.fontSize = 26f;
                hint.color = new Color(0.45f, 0.28f, 0.14f);
                hint.alignment = TextAlignmentOptions.Center;
                hint.rectTransform.sizeDelta = new Vector2(1200f, 180f);
                hint.rectTransform.anchoredPosition = new Vector2(0f, -400f);
            }

            TMP_Text pauseLabel = board.Find("Button_Pause/Label/Text") != null ? board.Find("Button_Pause/Label/Text").GetComponent<TMP_Text>() : null;
            if (pauseLabel != null)
            {
                pauseLabel.text = "ПАУЗА";
                pauseLabel.fontSize = 22f;
                pauseLabel.color = cream.color;
            }

            QuestManager quest = Object.FindObjectOfType<QuestManager>();
            if (quest != null) quest.SendMessage("UpdateUI", SendMessageOptions.DontRequireReceiver);
        }

        private static void WarmButtons(Transform root)
        {
            MuseumButton[] buttons = root.GetComponentsInChildren<MuseumButton>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].idleColor = new Color(0.62f, 0.45f, 0.26f);
                buttons[i].hoverColor = new Color(0.95f, 0.78f, 0.52f);
                buttons[i].disabledColor = new Color(0.16f, 0.14f, 0.12f);
            }
        }

        private static void SetPath(Transform root, string path, Material mat)
        {
            Transform t = root.Find(path);
            if (t == null) return;
            Renderer r = t.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
        }

        private static void ReplaceMaterial(Transform root, string oldName, Material mat)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Material m = renderers[i].sharedMaterial;
                if (m != null && m.name == oldName) renderers[i].sharedMaterial = mat;
            }
        }

        private static void SetRendererByName(Transform root, string name, Material mat)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i].gameObject.name == name) renderers[i].sharedMaterial = mat;
        }

        private static Light FindLight(string name)
        {
            Light[] lights = Object.FindObjectsOfType<Light>();
            for (int i = 0; i < lights.Length; i++)
                if (lights[i].name == name) return lights[i];
            return null;
        }

        private static void SetLight(string name, Color color, float intensity, float range, float spotAngle = 0f)
        {
            Light[] lights = Object.FindObjectsOfType<Light>();
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].name != name) continue;
                lights[i].color = color;
                lights[i].intensity = intensity;
                lights[i].range = range;
                if (spotAngle > 0f && lights[i].type == LightType.Spot) lights[i].spotAngle = spotAngle;
            }
        }
    }
}
