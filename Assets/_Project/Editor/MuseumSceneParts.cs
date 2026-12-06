using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        private static void BuildGuide(Transform root)
        {
            GameObject guide = new GameObject("Guide_Iskra");
            guide.transform.SetParent(root, false);
            guide.transform.localPosition = new Vector3(-2.4f, 0f, -1.8f);
            guide.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            GameObject model = ImportModel(
                "Assets/_Project/Art/Blender/SM_Guide_Iskra.fbx",
                "Iskra_Model",
                guide.transform,
                Vector3.zero,
                Quaternion.identity,
                1.8f);

            if (model != null)
            {
                FloatBob bob = model.AddComponent<FloatBob>();
                // Keep the hologram bob at 6 cm in world space regardless of FBX import scale.
                float modelScale = Mathf.Max(0.001f, model.transform.lossyScale.y);
                bob.amplitude = 0.06f / modelScale;
                bob.speed = 1.3f;
                bob.rotationSpeed = 0f;
            }

            AddPoint(guide.transform, "GuideLight", new Vector3(0f, 1.7f, 0f), new Color(0.1f, 0.75f, 1f), 2.2f, 5f);

            GuideController controller = guide.AddComponent<GuideController>();
            controller.modelRoot = model != null ? model.transform : guide.transform;
            controller.player = Camera.main != null ? Camera.main.transform : null;
            controller.followOffset = new Vector3(-2.4f, 0f, 4.4f);

            // Speech bubble.
            GameObject speech = new GameObject("SpeechBubble");
            speech.transform.SetParent(guide.transform, false);
            speech.transform.localPosition = new Vector3(0f, 2.5f, 0f);
            Box(speech.transform, "Back", Vector3.zero, new Vector3(2.8f, 1.25f, 0.04f), MDark, false);
            Box(speech.transform, "Edge", new Vector3(0f, -0.66f, 0.025f), new Vector3(2.7f, 0.03f, 0.01f), MCyan, false);
            Transform speechCanvas = CreateCanvasRoot(speech.transform, "Canvas", new Vector3(0f, 0f, 0.03f), new Vector2(2700f, 1250f), Quaternion.identity).transform;
            TextMeshProUGUI speechText = AddText(speechCanvas, "Text", "", Vector3.zero, new Vector2(2600f, 1150f), 96f, new Color(0.97f, 0.93f, 0.84f), TextAlignmentOptions.Center);
            speechText.enableWordWrapping = true;
            Billboard speechBillboard = speech.AddComponent<Billboard>();
            speechBillboard.target = Camera.main != null ? Camera.main.transform : null;
            speech.SetActive(false);
            controller.speechRoot = speech;
            controller.speechText = speechText;

            // Question board.
            GameObject board = new GameObject("QuestionBoard");
            board.transform.SetParent(guide.transform, false);
            board.transform.localPosition = new Vector3(-1.35f, 0.9f, 0f);
            Box(board.transform, "Back", Vector3.zero, new Vector3(1.35f, 1.05f, 0.05f), MDark, false);
            Box(board.transform, "Edge", new Vector3(0f, 0.52f, 0.03f), new Vector3(1.25f, 0.025f, 0.01f), MCyan, false);
            Transform boardCanvas = CreateCanvasRoot(board.transform, "TitleCanvas", new Vector3(0f, 0.38f, 0.04f), new Vector2(1300f, 180f), Quaternion.identity).transform;
            AddText(boardCanvas, "Title", "СПРОСИТЕ «ИСКРУ»", Vector3.zero, new Vector2(1250f, 160f), 26f, new Color(0.7f, 0.9f, 1f), TextAlignmentOptions.Center);

            string[] shortQuestions = { "КБХА", "КОСБЕРГ", "ГИД", "ЖРД", "ДАЛЬШЕ" };
            MuseumAction[] actions =
            {
                MuseumAction.GuideQuestion1,
                MuseumAction.GuideQuestion2,
                MuseumAction.GuideQuestion3,
                MuseumAction.GuideQuestion4,
                MuseumAction.GuideQuestion5
            };
            for (int i = 0; i < 5; i++)
            {
                CreateButton(
                    board.transform,
                    "Question_" + i,
                    new Vector3(0f, 0.25f - i * 0.135f, 0.06f),
                    Quaternion.identity,
                    new Vector3(1.1f, 0.11f, 0.055f),
                    shortQuestions[i],
                    actions[i],
                    MCyan.color);
            }

            Billboard boardBillboard = board.AddComponent<Billboard>();
            boardBillboard.target = Camera.main != null ? Camera.main.transform : null;

            Guide = controller;
        }

        private static void BuildUI(Transform root)
        {
            BuildQuestBoard(root);
            BuildFinalPanel(root);
            BuildPausePanel(root);
        }

        private static void BuildQuestBoard(Transform root)
        {
            Vector3 pos = new Vector3(4.3f, 0f, -5.6f);
            GameObject board = new GameObject("QuestBoard");
            board.transform.SetParent(root, false);
            board.transform.localPosition = pos;
            Vector3 toSpawn = new Vector3(0f, 0f, -6.2f) - pos;
            board.transform.localRotation = Quaternion.LookRotation(toSpawn.normalized, Vector3.up);

            Box(board.transform, "Stand", new Vector3(0f, 0.45f, 0f), new Vector3(0.18f, 0.9f, 0.18f), MTrim, true);
            Box(board.transform, "Back", new Vector3(0f, 1.55f, 0f), new Vector3(1.55f, 1.85f, 0.06f), MDark, false);
            Box(board.transform, "Edge", new Vector3(0f, 0.61f, 0.035f), new Vector3(1.45f, 0.035f, 0.02f), MCyan, false);

            Transform canvas = CreateCanvasRoot(board.transform, "Canvas", new Vector3(0f, 1.82f, 0.045f), new Vector2(1500f, 1200f), Quaternion.identity).transform;
            AddText(canvas, "Title", "ПУЛЬТ ЭКСКУРСИИ", new Vector3(0f, 520f, 0f), new Vector2(1400f, 120f), 30f, new Color(0.75f, 0.9f, 1f), TextAlignmentOptions.Center);
            QuestProgressText = AddText(canvas, "Progress", "", new Vector3(0f, 180f, 0f), new Vector2(1350f, 650f), 28f, new Color(0.86f, 0.9f, 0.85f), TextAlignmentOptions.Top);
            QuestHintText = AddText(canvas, "Hint", "", new Vector3(0f, -340f, 0f), new Vector2(1350f, 220f), 22f, new Color(0.95f, 0.62f, 0.28f), TextAlignmentOptions.Center);

            MuseumButton pauseButton = CreateButton(
                board.transform,
                "Button_Pause",
                new Vector3(0f, 0.72f, 0.06f),
                Quaternion.identity,
                new Vector3(1.1f, 0.16f, 0.06f),
                "II  ПАУЗА",
                MuseumAction.PauseOpen,
                MOrange.color);
            pauseButton.startsEnabled = true;
        }

        private static void BuildFinalPanel(Transform root)
        {
            GameObject panel = new GameObject("FinalPanel");
            panel.transform.SetParent(root, false);
            panel.transform.localPosition = new Vector3(0f, 3.9f, 7.55f);
            panel.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Box(panel.transform, "Back", Vector3.zero, new Vector3(4.6f, 1.75f, 0.06f), MDark, false);
            Box(panel.transform, "Glow", new Vector3(0f, -0.83f, 0.035f), new Vector3(4.4f, 0.04f, 0.02f), MOrange, false);

            Transform canvas = CreateCanvasRoot(panel.transform, "Canvas", new Vector3(0f, 0f, 0.045f), new Vector2(4500f, 1650f), Quaternion.identity).transform;
            FinalText = AddText(canvas, "FinalText", "", Vector3.zero, new Vector2(4300f, 1550f), 56f, new Color(1f, 0.85f, 0.55f), TextAlignmentOptions.Center);
            panel.SetActive(false);
            FinalPanel = panel;
        }

        private static void BuildPausePanel(Transform root)
        {
            GameObject panel = new GameObject("PausePanel");
            panel.transform.SetParent(root, false);
            panel.transform.localPosition = new Vector3(0f, 1.6f, 3f);
            panel.transform.localRotation = Quaternion.identity;

            Box(panel.transform, "Back", Vector3.zero, new Vector3(1.15f, 0.78f, 0.05f), MDark, false);
            Box(panel.transform, "Edge", new Vector3(0f, 0.36f, 0.03f), new Vector3(1.05f, 0.025f, 0.02f), MCyan, false);

            Transform canvas = CreateCanvasRoot(panel.transform, "Canvas", new Vector3(0f, 0.2f, 0.035f), new Vector2(1100f, 320f), Quaternion.identity).transform;
            AddText(canvas, "Title", "ПАУЗА", new Vector3(0f, 80f, 0f), new Vector2(1000f, 100f), 40f, new Color(0.75f, 0.9f, 1f), TextAlignmentOptions.Center);
            AddText(canvas, "Subtitle", "МИР ОСТАНОВЛЕН", new Vector3(0f, -30f, 0f), new Vector2(1000f, 70f), 18f, new Color(0.6f, 0.7f, 0.72f), TextAlignmentOptions.Center);

            CreateButton(panel.transform, "PauseResume", new Vector3(0f, 0.12f, 0.06f), Quaternion.identity, new Vector3(0.9f, 0.12f, 0.05f), "ПРОДОЛЖИТЬ", MuseumAction.PauseResume, MCyan.color);
            CreateButton(panel.transform, "PauseRestart", new Vector3(0f, -0.04f, 0.06f), Quaternion.identity, new Vector3(0.9f, 0.12f, 0.05f), "НАЧАТЬ ЗАНОВО", MuseumAction.PauseRestart, MOrange.color);
            CreateButton(panel.transform, "PauseQuit", new Vector3(0f, -0.20f, 0.06f), Quaternion.identity, new Vector3(0.9f, 0.12f, 0.05f), "ВЫХОД", MuseumAction.PauseQuit, MRed.color);

            panel.SetActive(false);
            PausePanel = panel;
        }

        private static void BuildManagers(Transform root, GameObject rig)
        {
            Audio = root.gameObject.AddComponent<MuseumAudio>();

            Quest = root.gameObject.AddComponent<QuestManager>();
            Quest.progressText = QuestProgressText;
            Quest.hintText = QuestHintText;
            Quest.finaleButton = FinaleButton;
            Quest.guide = Guide;

            Pause = root.gameObject.AddComponent<PauseMenuManager>();
            Pause.panel = PausePanel;
            Pause.head = Camera.main != null ? Camera.main.transform : null;

            Teleporter = root.gameObject.AddComponent<RoomTeleporter>();
            Teleporter.xrOrigin = rig != null ? rig.transform : null;
            Teleporter.hubSpawn = HubSpawn;
            Teleporter.startSpawn = StartSpawn;
            Teleporter.vostokSpawn = VostokSpawn;
            Teleporter.sk1Spawn = Sk1Spawn;
            Teleporter.guide = Guide;

            GameObject oldFade = GameObject.Find("TeleportFadeScreen");
            if (oldFade != null) Object.DestroyImmediate(oldFade);
            Camera cam = Camera.main;
            if (cam != null)
            {
                GameObject fadeQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                fadeQuad.name = "TeleportFadeScreen";
                fadeQuad.transform.SetParent(cam.transform, false);
                fadeQuad.transform.localPosition = new Vector3(0f, 0f, 0.12f);
                fadeQuad.transform.localRotation = Quaternion.identity;
                fadeQuad.transform.localScale = new Vector3(0.55f, 0.5f, 1f);
                Renderer fadeRenderer = fadeQuad.GetComponent<Renderer>();
                fadeRenderer.sharedMaterial = MFade;
                fadeRenderer.enabled = false;
                Collider fadeCollider = fadeQuad.GetComponent<Collider>();
                if (fadeCollider != null) Object.DestroyImmediate(fadeCollider);

                TeleportFade fade = root.gameObject.AddComponent<TeleportFade>();
                fade.fadeRenderer = fadeRenderer;
                Teleporter.fade = fade;
            }

            Finale = root.gameObject.AddComponent<FinaleController>();
            Finale.rocket = Rocket != null ? Rocket.transform : null;
            Finale.launchFx = LaunchFx;
            Finale.finalPanel = FinalPanel;
            Finale.finalText = FinalText;
            Finale.guide = Guide;

            if (FinaleButton != null)
            {
                FinaleButton.finale = Finale;
                FinaleButton.quest = Quest;
                FinaleButton.startsEnabled = false;
            }
        }

        private static void WireEverything(GameObject rig)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                if (Guide != null) Guide.player = cam.transform;
                if (Pause != null) Pause.head = cam.transform;
            }

            MuseumButton[] buttons = Object.FindObjectsOfType<MuseumButton>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                MuseumButton b = buttons[i];
                b.vostok = Vostok;
                b.engine = Engine;
                b.sk1 = Sk1;
                b.guide = Guide;
                b.pauseMenu = Pause;
                b.finale = Finale;
                b.quest = Quest;
                b.teleporter = Teleporter;
                if (b.action == MuseumAction.FinalLaunch) b.startsEnabled = false;
            }

            if (Quest != null)
            {
                Quest.finaleButton = FinaleButton;
                Quest.guide = Guide;
            }
        }

        private static void BuildLighting(Transform root)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.14f, 0.12f, 0.10f);
            RenderSettings.ambientEquatorColor = new Color(0.10f, 0.09f, 0.08f);
            RenderSettings.ambientGroundColor = new Color(0.04f, 0.035f, 0.03f);
            RenderSettings.ambientIntensity = 1.25f;
            RenderSettings.fog = false;

            GameObject sunGo = new GameObject("Sun");
            sunGo.transform.SetParent(root, false);
            sunGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.84f, 0.66f);
            sun.intensity = 0.18f;
            sun.shadows = LightShadows.Soft;
            RenderSettings.sun = sun;

            // Practical light in the hub: four warm pendants over the visitor route.
            AddPoint(root, "Pendant_A", new Vector3(-4.2f, 5.9f, -2.6f), new Color(1f, 0.72f, 0.45f), 2.4f, 6f);
            AddPoint(root, "Pendant_B", new Vector3(4.2f, 5.9f, -2.6f), new Color(1f, 0.72f, 0.45f), 2.4f, 6f);
            AddPoint(root, "Pendant_C", new Vector3(-4.2f, 5.9f, 2.6f), new Color(1f, 0.72f, 0.45f), 2.4f, 6f);
            AddPoint(root, "Pendant_D", new Vector3(4.2f, 5.9f, 2.6f), new Color(1f, 0.72f, 0.45f), 2.4f, 6f);
            AddSpot(root, "Spot_HubCenter", new Vector3(0f, 6.2f, 0f), new Vector3(0f, 1.2f, -1.6f), new Color(1f, 0.82f, 0.62f), 10f, 12f, 70f);

            AddSpot(root, "Spot_Final", new Vector3(0f, 6.2f, 7.2f), new Vector3(0f, 1.2f, 5.4f), new Color(0.62f, 0.78f, 1f), 8f, 8f, 55f);
            AddPoint(root, "GuideGlow", new Vector3(-2.4f, 2.2f, -1.8f), new Color(0.35f, 0.62f, 0.68f), 1.2f, 4.5f);
            AddPoint(root, "WindowGlow", new Vector3(0f, 4.2f, 7.2f), new Color(0.2f, 0.35f, 0.6f), 2.5f, 10f);
            AddPoint(root, "EntranceGlow", new Vector3(0f, 2.8f, -5.6f), new Color(1f, 0.62f, 0.38f), 1.4f, 5f);
            AddPoint(root, "FinalFill", new Vector3(0f, 2.4f, 3.6f), new Color(1f, 0.7f, 0.45f), 1.6f, 6f);
        }
    }
}
