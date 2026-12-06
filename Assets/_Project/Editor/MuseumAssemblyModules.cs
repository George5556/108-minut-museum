using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        public static RocketPartSocket[] AssemblySockets;
        public static RocketPartCollector[] AssemblyCollectors;
        public static TMP_Text AssemblyCounterText;

        private static void BuildAssemblyModules(Transform stand, Transform room, Material wood, Material woodLight, Material brass, Material cream, Material ink, Material dark, Material steel, Material rubber)
        {
            AssemblySockets = new RocketPartSocket[4];
            AssemblyCollectors = new RocketPartCollector[4];

            GameObject installedStage1 = CreateModuleInstance(stand, "Installed_Stage1", RocketPartId.Stage1, true);
            GameObject installedStage2 = CreateModuleInstance(stand, "Installed_Stage2", RocketPartId.Stage2, true);
            GameObject installedStage3 = CreateModuleInstance(stand, "Installed_Stage3", RocketPartId.Stage3, true);
            GameObject installedHead = CreateModuleInstance(stand, "Installed_Head", RocketPartId.Head, true);

            AssemblySockets[0] = BuildModuleSocket(room, "Socket_Stage1", RocketPartId.Stage1, "1-Я СТУПЕНЬ",
                new Vector3(1.35f, 1.30f, 1.5f), 2.08f, installedStage1, steel, brass, dark);
            AssemblySockets[1] = BuildModuleSocket(room, "Socket_Stage2", RocketPartId.Stage2, "2-Я СТУПЕНЬ",
                new Vector3(2.35f, 1.30f, 1.5f), 1.86f, installedStage2, steel, brass, dark);
            AssemblySockets[2] = BuildModuleSocket(room, "Socket_Stage3", RocketPartId.Stage3, "3-Я СТУПЕНЬ",
                new Vector3(-1.30f, 1.38f, 1.5f), 2.34f, installedStage3, steel, brass, dark);
            AssemblySockets[3] = BuildModuleSocket(room, "Socket_Head", RocketPartId.Head, "ГОЛОВНОЙ БЛОК",
                new Vector3(-1.66f, 1.30f, 1.5f), 1.96f, installedHead, steel, brass, dark);

            AssemblyCollectors[0] = BuildModuleDisplay(room, "Display_Stage1", RocketPartId.Stage1, new Vector3(-4.7f, 0f, -1.6f), 0f,
                "1-Я СТУПЕНЬ", "БОКОВЫЕ БЛОКИ", wood, woodLight, brass, cream, ink, dark, steel);
            AssemblyCollectors[1] = BuildModuleDisplay(room, "Display_Stage2", RocketPartId.Stage2, new Vector3(-4.7f, 0f, 2.6f), 0f,
                "2-Я СТУПЕНЬ", "ЦЕНТРАЛЬНЫЙ БЛОК", wood, woodLight, brass, cream, ink, dark, steel);
            AssemblyCollectors[2] = BuildModuleDisplay(room, "Display_Stage3", RocketPartId.Stage3, new Vector3(4.7f, 0f, -2.6f), 0.9f,
                "3-Я СТУПЕНЬ", "РД-0109", wood, woodLight, brass, cream, ink, dark, steel);
            AssemblyCollectors[3] = BuildModuleDisplay(room, "Display_Head", RocketPartId.Head, new Vector3(4.7f, 0f, 3.2f), 0.6f,
                "ГОЛОВНОЙ БЛОК", "СПУСКАЕМЫЙ АППАРАТ", wood, woodLight, brass, cream, ink, dark, steel);

            // Counter on the front rail of the stand, facing the visitor.
            GameObject counter = new GameObject("AssemblyCounter");
            counter.transform.SetParent(stand, false);
            counter.transform.localPosition = new Vector3(0f, 0.52f, -0.80f);
            counter.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Box(counter.transform, "Back", Vector3.zero, new Vector3(1.10f, 0.25f, 0.03f), wood, false);
            Box(counter.transform, "Edge", new Vector3(0f, -0.11f, 0.02f), new Vector3(1.10f, 0.02f, 0.01f), brass, false);
            Transform counterCanvas = CreateCanvasRoot(counter.transform, "Canvas", new Vector3(0f, 0f, 0.02f), new Vector2(1050f, 240f), Quaternion.identity).transform;
            TMP_Text counterText = AddText(counterCanvas, "Text", "СОБРАНО 0 / 4", Vector3.zero, new Vector2(1000f, 200f), 30f, cream.color, TextAlignmentOptions.Center);
            AssemblyCounterText = counterText;
        }

        private static GameObject CreateModuleInstance(Transform parent, string name, RocketPartId part, bool installed)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssemblyRocketPath);
            if (prefab == null) return null;

            GameObject module = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            module.name = name;
            module.transform.SetParent(parent, false);
            module.transform.localScale = Vector3.one * AssemblyRocketScale;

            if (installed)
            {
                module.transform.localPosition = new Vector3(2.69f, 1.30f, 0f);
                module.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }

            PrefabUtility.UnpackPrefabInstance(module, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            RemoveRocketAnimations(module);
            HideUnrelatedModules(module, part);

            if (installed) module.SetActive(false);
            return module;
        }

        private static void HideUnrelatedModules(GameObject module, RocketPartId keep)
        {
            Transform[] all = module.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                string n = all[i].name;
                if (n == "Part_Tank" || n == "Part_Engine" || n == "Part_Capsule")
                {
                    all[i].gameObject.SetActive(false);
                    continue;
                }

                bool isStage1 = n == "BlokB_Booster" || n == "BlokD_Booster" || n == "BlokG_Booster" || n == "BlokV_Booster";
                bool isStage2 = n == "BlokA_Core" || n == "Main_BottomRing" || n == "Main_BottomPlate" || n.StartsWith("Main_Pusher_");
                bool isStage3 = n == "BlokE_Stage" || n == "Interstage";
                bool isHead = n == "Fairing_L" || n == "Fairing_R";

                if (!isStage1 && !isStage2 && !isStage3 && !isHead) continue;

                bool keepThis =
                    (keep == RocketPartId.Stage1 && isStage1) ||
                    (keep == RocketPartId.Stage2 && isStage2) ||
                    (keep == RocketPartId.Stage3 && isStage3) ||
                    (keep == RocketPartId.Head && isHead);

                all[i].gameObject.SetActive(keepThis);
            }
        }

        private static RocketPartSocket BuildModuleSocket(Transform room, string name, RocketPartId partId, string partName, Vector3 localPos, float hintHeight, GameObject installedPart, Material steel, Material brass, Material dark)
        {
            GameObject socket = new GameObject(name);
            socket.transform.SetParent(room, false);
            socket.transform.localPosition = localPos;

            for (int i = 0; i < 14; i++)
            {
                float a = i * Mathf.PI * 2f / 14f;
                Vector3 p = new Vector3(0f, Mathf.Cos(a) * 0.195f, Mathf.Sin(a) * 0.195f);
                GameObject seg = Box(socket.transform, "Segment_" + i, p, new Vector3(0.055f, 0.025f, 0.10f), i % 2 == 0 ? brass : steel, false);
                seg.transform.localRotation = Quaternion.Euler(a * Mathf.Rad2Deg, 0f, 0f);
            }
            Box(socket.transform, "Base", new Vector3(-0.03f, 0f, 0f), new Vector3(0.05f, 0.32f, 0.32f), dark, false);

            Light light = AddPoint(socket.transform, "SocketLight", new Vector3(0.04f, 0.24f, 0f), new Color(1f, 0.72f, 0.42f), 0.45f, 1.5f);
            AudioSource install = AddAudio(socket, "Assets/_Project/Audio/sfx_materialize.wav", 0.65f, true);

            GameObject hint = new GameObject("Hint");
            hint.transform.SetParent(room, false);
            hint.transform.localPosition = localPos + new Vector3(0f, hintHeight - localPos.y, 0f);
            Box(hint.transform, "Back", Vector3.zero, new Vector3(0.48f, 0.15f, 0.02f), dark, false);
            Transform canvas = CreateCanvasRoot(hint.transform, "Canvas", new Vector3(0f, 0f, 0.015f), new Vector2(1000f, 320f), Quaternion.identity).transform;
            AddText(canvas, "Title", partName, new Vector3(0f, 70f, 0f), new Vector2(980f, 100f), 30f, new Color(0.95f, 0.88f, 0.72f), TextAlignmentOptions.Center);
            AddText(canvas, "Hint", "ПОДНЕСИТЕ РУКУ", new Vector3(0f, -75f, 0f), new Vector2(980f, 80f), 18f, new Color(0.86f, 0.70f, 0.48f), TextAlignmentOptions.Center);
            Billboard billboard = hint.AddComponent<Billboard>();
            billboard.target = Camera.main != null ? Camera.main.transform : null;

            RocketPartSocket partSocket = socket.AddComponent<RocketPartSocket>();
            partSocket.partId = partId;
            partSocket.partName = partName;
            partSocket.installedPart = installedPart;
            partSocket.socketLight = light;
            partSocket.installAudio = install;
            partSocket.hint = hint;
            return partSocket;
        }

        private static RocketPartCollector BuildModuleDisplay(Transform room, string name, RocketPartId partId, Vector3 localPos, float pedestalHeight,
            string title, string subtitle, Material wood, Material woodLight, Material brass, Material cream, Material ink, Material dark, Material steel)
        {
            int side = localPos.x < 0f ? -1 : 1;

            GameObject root = new GameObject(name);
            root.transform.SetParent(room, false);
            root.transform.localPosition = localPos;

            Box(root.transform, "Platform", new Vector3(0f, 0.10f, 0f), new Vector3(1.40f, 0.20f, 1.40f), steel, true);
            Box(root.transform, "PlatformTrim", new Vector3(0f, 0.205f, 0f), new Vector3(1.44f, 0.02f, 1.44f), brass, false);
            if (pedestalHeight > 0.01f)
                Box(root.transform, "Pedestal", new Vector3(0f, 0.20f + pedestalHeight * 0.5f, 0f), new Vector3(0.90f, pedestalHeight, 0.90f), wood, false);

            float spinY = 0.20f + pedestalHeight;
            GameObject spin = new GameObject("ModuleSpin");
            spin.transform.SetParent(root.transform, false);
            spin.transform.localPosition = new Vector3(0f, spinY, 0f);

            GameObject module = CreateModuleInstance(spin.transform, "ModuleVisual", partId, false);
            if (module != null)
            {
                module.transform.localPosition = Vector3.zero;
                module.transform.localRotation = Quaternion.identity;
                module.transform.localScale = Vector3.one * AssemblyRocketScale;
                Bounds b = UnionBounds(module);
                module.transform.position += Vector3.down * (b.min.y - spin.transform.position.y);
            }

            GameObject back = new GameObject("BackFrame");
            back.transform.SetParent(root.transform, false);
            back.transform.localPosition = new Vector3(side * 0.60f, 0f, 0f);
            Box(back.transform, "Post_A", new Vector3(0f, 1.35f, -0.50f), new Vector3(0.07f, 2.7f, 0.07f), steel, false);
            Box(back.transform, "Post_B", new Vector3(0f, 1.35f, 0.50f), new Vector3(0.07f, 2.7f, 0.07f), steel, false);
            Box(back.transform, "Top", new Vector3(0f, 2.70f, 0f), new Vector3(0.07f, 0.07f, 1.07f), steel, false);

            GameObject plaque = new GameObject("Label");
            plaque.transform.SetParent(back.transform, false);
            plaque.transform.localPosition = new Vector3(side * -0.02f, 2.28f, 0f);
            plaque.transform.localRotation = Quaternion.Euler(0f, side < 0 ? 90f : -90f, 0f);
            Box(plaque.transform, "Back", Vector3.zero, new Vector3(1.12f, 0.64f, 0.04f), wood, false);
            Box(plaque.transform, "Trim", new Vector3(0f, -0.31f, 0.025f), new Vector3(1.12f, 0.02f, 0.01f), brass, false);
            Transform plaqueCanvas = CreateCanvasRoot(plaque.transform, "Canvas", new Vector3(0f, 0f, 0.03f), new Vector2(1100f, 620f), Quaternion.identity).transform;
            AddText(plaqueCanvas, "Title", title, new Vector3(0f, 100f, 0f), new Vector2(1060f, 160f), 38f, cream.color, TextAlignmentOptions.Center);
            AddText(plaqueCanvas, "Sub", subtitle, new Vector3(0f, -55f, 0f), new Vector2(1060f, 110f), 22f, new Color(0.78f, 0.70f, 0.58f), TextAlignmentOptions.Center);

            // Collector console on the room-centre side of the stand.
            float consoleX = -side * 0.95f;
            GameObject console = new GameObject("CollectConsole");
            console.transform.SetParent(root.transform, false);
            console.transform.localPosition = new Vector3(consoleX, 0f, 0.15f);
            Box(console.transform, "Post", new Vector3(0f, 0.45f, 0f), new Vector3(0.32f, 0.90f, 0.32f), steel, false);
            Box(console.transform, "Foot", new Vector3(0f, 0.03f, 0f), new Vector3(0.50f, 0.06f, 0.50f), dark, false);
            Box(console.transform, "Top", new Vector3(0f, 0.92f, 0f), new Vector3(0.40f, 0.04f, 0.40f), brass, false);

            GameObject button = GameObject.CreatePrimitive(PrimitiveType.Cube);
            button.name = "CollectButton";
            button.transform.SetParent(console.transform, false);
            button.transform.localPosition = new Vector3(0f, 1.02f, 0f);
            button.transform.localScale = new Vector3(0.44f, 0.14f, 0.20f);
            button.GetComponent<Renderer>().sharedMaterial = MButton;
            button.AddComponent<XRSimpleInteractable>();
            RocketPartCollector collector = button.AddComponent<RocketPartCollector>();
            collector.partId = partId;
            collector.displayName = title;
            collector.visual = spin.transform;
            collector.moduleLight = null;
            collector.buttonRenderer = button.GetComponent<Renderer>();

            Transform buttonCanvas = CreateCanvasRoot(button.transform, "Label", new Vector3(0f, 0f, 0.11f), new Vector2(600f, 160f), Quaternion.identity).transform;
            TextMeshProUGUI label = AddText(buttonCanvas, "Text", "ЗАБРАТЬ", Vector3.zero, new Vector2(580f, 140f), 34f, Color.white, TextAlignmentOptions.Center);
            Billboard billboard = buttonCanvas.gameObject.AddComponent<Billboard>();
            billboard.target = Camera.main != null ? Camera.main.transform : null;

            GameObject ringGo = new GameObject("CollectRing");
            ringGo.transform.SetParent(root.transform, false);
            ringGo.transform.localPosition = new Vector3(0f, spinY + 0.01f, 0f);
            ringGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            LineRenderer ring = ringGo.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = false;
            ring.widthMultiplier = 0.018f;
            ring.positionCount = 2;
            ring.sharedMaterial = Mat("M_CollectRing", new Color(1f, 0.64f, 0.24f), 0f, 0.2f, 2.4f);
            ringGo.SetActive(false);
            collector.progressRing = ring;

            AddSpot(root.transform, "DisplaySpot", new Vector3(0f, 4.15f, 0f),
                room.TransformPoint(localPos + new Vector3(0f, 0.9f + pedestalHeight, 0f)),
                new Color(1f, 0.86f, 0.68f), 16f, 6.5f, 46f);

            Light glow = AddPoint(root.transform, "ModuleGlow", new Vector3(0f, spinY + 0.55f, 0f),
                new Color(1f, 0.74f, 0.46f), 0.9f, 2.6f);
            collector.moduleLight = glow;

            AudioSource hum = AddAudio(console, "Assets/_Project/Audio/sfx_materialize.wav", 0.55f, true);
            AudioSource air = AddAudio(console, "Assets/_Project/Audio/sfx_air.wav", 0.65f, true);
            collector.humAudio = hum;
            collector.airAudio = air;

            // Module display was built from the rocket prefab; keep the plaque above it readable.
            return collector;
        }
    }
}
