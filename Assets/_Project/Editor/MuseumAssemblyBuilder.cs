using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        private const string AssemblyRoomName = "Room_Assembly";
        private const string AssemblyPortalName = "Portal_Assembly";
        private const string AssemblyManagersName = "AssemblyManagers";
        private const string AssemblyRocketPath = "Assets/Vostok1/Prefabs/Rocket_Cutaway.prefab";
        private const float AssemblyRocketScale = 0.14f;

        public static Transform AssemblySpawn;
        public static AssemblyPortal AssemblyPortal;
        public static RocketAssemblyManager AssemblyManager;
        public static RocketInventory AssemblyInventory;
        public static RocketPartSocket AssemblySocket;
        public static RocketPartPickup AssemblyPickup;
        public static PortalBurst AssemblyPortalBurst;
        public static GameObject AssemblyHeadInstalled;
        public static MuseumButton AssemblyEnterButton;

        [MenuItem("Museum/Add Assembly Hall & Rocket", priority = 10)]
        public static void AddAssemblyHall()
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
                ? GameObject.Find("MUSEUM/Hall").transform : null;
            Transform exhibits = GameObject.Find("MUSEUM/Exhibits") != null
                ? GameObject.Find("MUSEUM/Exhibits").transform : null;
            Transform managers = GameObject.Find("MUSEUM/Managers") != null
                ? GameObject.Find("MUSEUM/Managers").transform : null;
            if (hall == null || exhibits == null || managers == null)
            {
                Debug.LogError("[MuseumBuilder] MUSEUM roots not found.");
                return;
            }

            Font = GetFont();
            CreateMaterials();
            Material wood = LoadOrMat("M_Hub_Wood", new Color(0.19f, 0.125f, 0.08f), 0.1f, 0.35f);
            Material woodLight = LoadOrMat("M_Hub_Wood_Light", new Color(0.38f, 0.27f, 0.16f), 0.05f, 0.32f);
            Material brass = LoadOrMat("M_Hub_Brass", new Color(0.52f, 0.36f, 0.18f), 0.75f, 0.42f);
            Material paper = LoadOrMat("M_Hub_Paper", new Color(0.86f, 0.80f, 0.66f), 0f, 0.10f);
            Material ink = LoadOrMat("M_Hub_Ink", new Color(0.10f, 0.08f, 0.06f), 0f, 0.15f);
            Material cream = LoadOrMat("M_Hub_Cream", new Color(0.85f, 0.78f, 0.64f), 0f, 0.25f);
            Material dark = LoadOrMat("M_Dark", new Color(0.028f, 0.026f, 0.022f), 0.2f, 0.4f);
            Material steel = Mat("M_Assembly_Steel", new Color(0.30f, 0.31f, 0.30f), 0.78f, 0.34f);
            Material rubber = Mat("M_Assembly_Rubber", new Color(0.055f, 0.05f, 0.045f), 0f, 0.22f);
            Material ochre = Mat("M_Assembly_Ochre", new Color(0.55f, 0.40f, 0.16f), 0.1f, 0.38f);
            Material sealedMat = Mat("M_Portal_Sealed", new Color(0.085f, 0.07f, 0.055f), 0.65f, 0.4f);
            Material membrane = HoloMaterial("M_Portal_Membrane", null, new Color(1f, 0.5f, 0.2f));
            Material hot = Mat("M_Assembly_Hot", new Color(1f, 0.62f, 0.24f), 0f, 0.2f, 2.4f);

            BuildAssemblyRoom(exhibits, wood, woodLight, brass, paper, ink, cream, dark, steel, rubber, ochre, hot);
            BuildAssemblyPortal(hall, wood, brass, cream, dark, steel, sealedMat, membrane, hot);
            BuildOutsideLaunchRocket(hall);
            BuildAssemblyManagers(managers, hall, dark, wood, brass, cream, ink, paper);
            WireAssembly(hall);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Assembly hall, rocket stand and portal added.");
        }

        private static void BuildAssemblyRoom(Transform exhibits, Material wood, Material woodLight, Material brass, Material paper, Material ink, Material cream, Material dark, Material steel, Material rubber, Material ochre, Material hot)
        {
            Transform old = exhibits.Find(AssemblyRoomName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            Transform room = CreateRoom(
                exhibits,
                AssemblyRoomName,
                new Vector3(0f, 0f, -40f),
                "СБОРОЧНЫЙ ЦЕХ",
                "СТАПЕЛЬ · ЧЕТЫРЕ МОДУЛЯ",
                MGold,
                MCream);

            AssemblySpawn = CreateRoomSpawn(room);
            BuildReturnKiosk(room);

            Light rim = room.Find("RoomRim") != null ? room.Find("RoomRim").GetComponent<Light>() : null;
            if (rim != null)
            {
                rim.color = new Color(1f, 0.80f, 0.60f);
                rim.intensity = 1.5f;
            }
            Light center = room.Find("RoomCenterLight") != null ? room.Find("RoomCenterLight").GetComponent<Light>() : null;
            if (center != null) center.intensity = 2.8f;

            Transform stand = new GameObject("AssemblyStand").transform;
            stand.SetParent(room, false);
            stand.localPosition = new Vector3(0f, 0f, 1.5f);

            BuildStandFrame(stand, wood, steel, rubber, brass, ochre, cream);
            BuildAssemblyModules(stand, room, wood, woodLight, brass, cream, ink, dark, steel, rubber);
            BuildWorkshopProps(room, wood, woodLight, brass, paper, ink, cream, dark, steel, ochre);
            BuildAssemblyWainscot(room, wood, brass);
            BuildWallVideo(room, wood, brass, cream, ink, dark);
            BuildAssemblyLamp(room, "Lamp_FrontL", new Vector3(-1.6f, 4.35f, 0.1f), brass, dark, hot);
            BuildAssemblyLamp(room, "Lamp_FrontR", new Vector3(1.6f, 4.35f, 0.1f), brass, dark, hot);
            BuildAssemblyLamp(room, "Lamp_BackL", new Vector3(-1.6f, 4.35f, 2.9f), brass, dark, hot);
            BuildAssemblyLamp(room, "Lamp_BackR", new Vector3(1.6f, 4.35f, 2.9f), brass, dark, hot);

            AddSpot(room, "StandSpot", new Vector3(0f, 4.45f, 0f), room.TransformPoint(new Vector3(0f, 1.25f, 1.5f)), new Color(1f, 0.86f, 0.68f), 45f, 13f, 66f);
            AddSpot(room, "StandFront", new Vector3(0f, 2.7f, -2.8f), room.TransformPoint(new Vector3(0f, 1.2f, 1.5f)), new Color(1f, 0.82f, 0.60f), 28f, 8f, 52f);
            AddPoint(room, "AssemblyFill_A", new Vector3(-4.2f, 3.0f, 0.8f), new Color(1f, 0.75f, 0.48f), 3.0f, 7f);
            AddPoint(room, "AssemblyFill_B", new Vector3(4.2f, 3.0f, 2.6f), new Color(1f, 0.78f, 0.56f), 2.6f, 7f);
            AddPoint(room, "RocketFill", new Vector3(0f, 2.6f, 1.5f), new Color(1f, 0.72f, 0.46f), 4.0f, 8f);
            AddPoint(room, "RocketBounce", new Vector3(0f, 1.9f, -0.8f), new Color(1f, 0.72f, 0.46f), 3.0f, 4.8f);
        }

        private static void BuildAssemblyWainscot(Transform room, Material wood, Material brass)
        {
            Box(room, "Wain_N", new Vector3(0f, 0.60f, 4.32f), new Vector3(11.7f, 1.20f, 0.04f), wood, false);
            Box(room, "Wain_N_Cap", new Vector3(0f, 1.22f, 4.30f), new Vector3(11.7f, 0.03f, 0.07f), brass, false);
            Box(room, "Wain_S", new Vector3(0f, 0.60f, -4.32f), new Vector3(11.7f, 1.20f, 0.04f), wood, false);
            Box(room, "Wain_S_Cap", new Vector3(0f, 1.22f, -4.30f), new Vector3(11.7f, 0.03f, 0.07f), brass, false);
            Box(room, "Wain_E", new Vector3(5.77f, 0.60f, 0f), new Vector3(0.04f, 1.20f, 8.7f), wood, false);
            Box(room, "Wain_E_Cap", new Vector3(5.75f, 1.22f, 0f), new Vector3(0.07f, 0.03f, 8.7f), brass, false);
            Box(room, "Wain_W", new Vector3(-5.77f, 0.60f, 0f), new Vector3(0.04f, 1.20f, 8.7f), wood, false);
            Box(room, "Wain_W_Cap", new Vector3(-5.75f, 1.22f, 0f), new Vector3(0.07f, 0.03f, 8.7f), brass, false);
        }

        private static void BuildWallVideo(Transform room, Material wood, Material brass, Material cream, Material ink, Material dark)
        {
            GameObject root = new GameObject("VideoPainting");
            root.transform.SetParent(room, false);
            root.transform.localPosition = new Vector3(-1.6f, 0f, -4.28f);
            root.transform.localRotation = Quaternion.identity;

            Box(root.transform, "FrameBack", new Vector3(0f, 2.55f, 0.02f), new Vector3(2.62f, 1.58f, 0.06f), wood, false);
            Box(root.transform, "ScreenBack", new Vector3(0f, 2.55f, 0.06f), new Vector3(2.46f, 1.42f, 0.02f), dark, false);
            Box(root.transform, "FrameTop", new Vector3(0f, 3.35f, 0.08f), new Vector3(2.62f, 0.05f, 0.04f), brass, false);
            Box(root.transform, "FrameBottom", new Vector3(0f, 1.75f, 0.08f), new Vector3(2.62f, 0.05f, 0.04f), brass, false);
            Box(root.transform, "FrameLeft", new Vector3(-1.29f, 2.55f, 0.08f), new Vector3(0.05f, 1.56f, 0.04f), brass, false);
            Box(root.transform, "FrameRight", new Vector3(1.29f, 2.55f, 0.08f), new Vector3(0.05f, 1.56f, 0.04f), brass, false);

            Transform canvas = CreateCanvasRoot(root.transform, "VideoCanvas", new Vector3(0f, 2.55f, 0.075f), new Vector2(2350f, 1320f), Quaternion.identity).transform;
            GameObject rawGo = new GameObject("VideoImage", typeof(RectTransform), typeof(RawImage));
            rawGo.transform.SetParent(canvas, false);
            RectTransform rect = rawGo.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(2350f, 1320f);
            rect.anchoredPosition = Vector2.zero;
            RawImage raw = rawGo.GetComponent<RawImage>();
            raw.color = new Color(0.02f, 0.02f, 0.025f, 1f);
            raw.raycastTarget = false;

            MuseumWallVideo video = root.AddComponent<MuseumWallVideo>();
            video.image = raw;
            video.fileName = "rocket_cutaway.mp4";

            Box(root.transform, "PlaqueBack", new Vector3(0f, 1.58f, 0.10f), new Vector3(2.40f, 0.29f, 0.04f), wood, false);
            Box(root.transform, "PlaqueTrim", new Vector3(0f, 1.43f, 0.12f), new Vector3(2.40f, 0.02f, 0.01f), brass, false);
            Transform plaque = CreateCanvasRoot(root.transform, "PlaqueCanvas", new Vector3(0f, 1.58f, 0.13f), new Vector2(2400f, 290f), Quaternion.identity).transform;
            AddText(plaque, "Title", "РАЗРЕЗ «ВОСТОКА» · 8К72К", new Vector3(0f, 50f, 0f), new Vector2(2300f, 100f), 34f, cream.color, TextAlignmentOptions.Center);
            AddText(plaque, "Subtitle", "ТОПЛИВНЫЙ БАК · РД-108 · СПУСКАЕМЫЙ АППАРАТ", new Vector3(0f, -50f, 0f), new Vector2(2300f, 80f), 19f, new Color(0.78f, 0.70f, 0.58f), TextAlignmentOptions.Center);

            GameObject bar = Cylinder(root.transform, "PictureLightBar", new Vector3(0f, 3.46f, 0.15f), new Vector3(0.05f, 1.10f, 0.05f), brass, false);
            bar.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            AddPoint(root.transform, "PictureLight", new Vector3(0f, 3.40f, 0.25f), new Color(1f, 0.80f, 0.55f), 0.85f, 2.8f);
        }

        private static void BuildAssemblyLamp(Transform room, string name, Vector3 pos, Material brass, Material dark, Material hot)
        {
            Cylinder(room, name + "_Cord", pos + new Vector3(0f, 0.62f, 0f), new Vector3(0.012f, 0.62f, 0.012f), dark, false);
            Cylinder(room, name + "_Shade", pos, new Vector3(0.36f, 0.10f, 0.36f), brass, false);
            Sphere(room, name + "_Bulb", pos + new Vector3(0f, -0.10f, 0f), 0.16f, hot);
            AddPoint(room, name + "_Light", pos + new Vector3(0f, -0.25f, 0f), new Color(1f, 0.78f, 0.52f), 2.4f, 4.8f);
        }

        private static void BuildStandFrame(Transform stand, Material wood, Material steel, Material rubber, Material brass, Material ochre, Material cream)
        {
            Box(stand, "Beam_L", new Vector3(0f, 0.62f, -0.62f), new Vector3(5.2f, 0.10f, 0.10f), steel, false);
            Box(stand, "Beam_R", new Vector3(0f, 0.62f, 0.62f), new Vector3(5.2f, 0.10f, 0.10f), steel, false);
            Box(stand, "Cross_A", new Vector3(-1.5f, 0.62f, 0f), new Vector3(0.10f, 0.10f, 1.34f), steel, false);
            Box(stand, "Cross_B", new Vector3(0f, 0.62f, 0f), new Vector3(0.10f, 0.10f, 1.34f), steel, false);
            Box(stand, "Cross_C", new Vector3(1.5f, 0.62f, 0f), new Vector3(0.10f, 0.10f, 1.34f), steel, false);

            for (int i = 0; i < 3; i++)
            {
                float x = i == 0 ? -1.5f : (i == 1 ? 0f : 1.5f);
                Box(stand, "Leg_A_" + i, new Vector3(x, 0.31f, -0.62f), new Vector3(0.08f, 0.62f, 0.08f), steel, false);
                Box(stand, "Leg_B_" + i, new Vector3(x, 0.31f, 0.62f), new Vector3(0.08f, 0.62f, 0.08f), steel, false);
            }

            for (int i = 0; i < 3; i++)
            {
                float x = i == 0 ? -1.2f : (i == 1 ? 0.3f : 1.8f);
                Box(stand, "Cradle_" + i, new Vector3(x, 0.74f, 0f), new Vector3(0.22f, 0.08f, 0.72f), rubber, false);
                Box(stand, "CradleArm_A_" + i, new Vector3(x, 0.67f, -0.34f), new Vector3(0.12f, 0.18f, 0.08f), steel, false);
                Box(stand, "CradleArm_B_" + i, new Vector3(x, 0.67f, 0.34f), new Vector3(0.12f, 0.18f, 0.08f), steel, false);
            }

            Box(stand, "Plaque", new Vector3(0f, 0.52f, 0.70f), new Vector3(1.5f, 0.20f, 0.03f), wood, false);
            Box(stand, "PlaqueTrim", new Vector3(0f, 0.52f, 0.72f), new Vector3(1.5f, 0.02f, 0.01f), brass, false);
            Transform plaqueCanvas = CreateCanvasRoot(stand, "PlaqueCanvas", new Vector3(0f, 0.52f, 0.725f), new Vector2(1500f, 200f), Quaternion.identity).transform;
            AddText(plaqueCanvas, "Text", "СТАПЕЛЬ №1 · «ВОСТОК»", Vector3.zero, new Vector2(1450f, 160f), 34f, cream.color, TextAlignmentOptions.Center);

            // Painted safety outline around the work area.
            Box(stand, "Mark_A", new Vector3(-2.9f, 0.012f, 0.9f), new Vector3(0.06f, 0.02f, 4.6f), ochre, false);
            Box(stand, "Mark_B", new Vector3(2.9f, 0.012f, 0.9f), new Vector3(0.06f, 0.02f, 4.6f), ochre, false);
            Box(stand, "Mark_C", new Vector3(0f, 0.012f, -1.4f), new Vector3(5.86f, 0.02f, 0.06f), ochre, false);
            Box(stand, "Mark_D", new Vector3(0f, 0.012f, 3.2f), new Vector3(5.86f, 0.02f, 0.06f), ochre, false);
        }

        private static void BuildRealRocket(Transform stand, Transform room, Material steel, Material brass, Material dark)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssemblyRocketPath);
            if (prefab == null)
            {
                Debug.LogError("[MuseumBuilder] Rocket prefab not found: " + AssemblyRocketPath);
                return;
            }

            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            model.name = "RocketStandModel";
            model.transform.SetParent(stand, false);
            model.transform.localScale = Vector3.one * AssemblyRocketScale;
            // The FBX is vertical, nose up. Lay it along X with the nose to the left.
            model.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            model.transform.localPosition = new Vector3(2.69f, 1.30f, 0f);
            PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            Transform cutawayTank = MuseumUtil.FindDeep(model.transform, "Part_Tank");
            Transform cutawayEngine = MuseumUtil.FindDeep(model.transform, "Part_Engine");
            Transform cutawayCapsule = MuseumUtil.FindDeep(model.transform, "Part_Capsule");
            if (cutawayTank != null) cutawayTank.gameObject.SetActive(false);
            if (cutawayEngine != null) cutawayEngine.gameObject.SetActive(false);
            if (cutawayCapsule != null) cutawayCapsule.gameObject.SetActive(false);

            Transform fairingL = MuseumUtil.FindDeep(model.transform, "Fairing_L");
            Transform fairingR = MuseumUtil.FindDeep(model.transform, "Fairing_R");
            if (fairingL == null || fairingR == null)
            {
                Debug.LogError("[MuseumBuilder] Rocket fairings not found.");
                return;
            }

            Bounds headBounds = UnionBounds(fairingL.gameObject, fairingR.gameObject);

            GameObject installed = new GameObject("HeadInstalled");
            installed.transform.SetParent(room, false);
            installed.transform.position = headBounds.center;
            installed.transform.rotation = Quaternion.identity;
            fairingL.SetParent(installed.transform, true);
            fairingR.SetParent(installed.transform, true);
            installed.SetActive(false);
            AssemblyHeadInstalled = installed;

            Vector3 socketWorld = model.transform.TransformPoint(new Vector3(0f, 31.11f, 0f));
            Vector3 socketAxis = model.transform.TransformDirection(Vector3.up);

            BuildSocket(room, socketWorld, steel, brass, dark);

            // The rocket is held by the cradles; keep a few contact shadows and detail.
            AddPoint(stand, "RocketFill", new Vector3(0f, 1.7f, -0.8f), new Color(1f, 0.78f, 0.56f), 1.2f, 3f);
        }

        private static Bounds UnionBounds(params GameObject[] objects)
        {
            bool has = false;
            Bounds b = new Bounds(Vector3.zero, Vector3.zero);
            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i] == null) continue;
                Renderer[] rs = objects[i].GetComponentsInChildren<Renderer>(true);
                for (int j = 0; j < rs.Length; j++)
                {
                    if (rs[j] == null || !rs[j].enabled || !rs[j].gameObject.activeInHierarchy) continue;
                    if (!has) { b = rs[j].bounds; has = true; }
                    else b.Encapsulate(rs[j].bounds);
                }
            }
            return b;
        }

        private static void BuildSocket(Transform room, Vector3 worldPos, Material steel, Material brass, Material dark)
        {
            GameObject socket = new GameObject("HeadSocket");
            socket.transform.SetParent(room, false);
            socket.transform.position = worldPos;

            for (int i = 0; i < 14; i++)
            {
                float a = i * Mathf.PI * 2f / 14f;
                Vector3 p = new Vector3(0f, Mathf.Cos(a) * 0.195f, Mathf.Sin(a) * 0.195f);
                GameObject seg = Box(socket.transform, "SocketSegment_" + i, p, new Vector3(0.055f, 0.025f, 0.10f), i % 2 == 0 ? brass : steel, false);
                seg.transform.localRotation = Quaternion.Euler(a * Mathf.Rad2Deg, 0f, 0f);
            }

            Box(socket.transform, "SocketBase", new Vector3(-0.035f, 0f, 0f), new Vector3(0.06f, 0.34f, 0.34f), dark, false);
            Box(socket.transform, "SocketLip", new Vector3(0.01f, 0f, 0f), new Vector3(0.03f, 0.40f, 0.40f), brass, false);

            Light light = AddPoint(socket.transform, "SocketLight", new Vector3(0.05f, 0.28f, 0f), new Color(1f, 0.72f, 0.42f), 0.9f, 1.8f);
            AudioSource install = AddAudio(socket, "Assets/_Project/Audio/sfx_materialize.wav", 0.7f, true);

            GameObject hint = new GameObject("SocketHint");
            hint.transform.SetParent(room, false);
            hint.transform.position = worldPos + new Vector3(0f, 0.62f, 0f);
            Box(hint.transform, "Back", Vector3.zero, new Vector3(0.44f, 0.12f, 0.02f), dark, false);
            Transform canvas = CreateCanvasRoot(hint.transform, "Canvas", new Vector3(0f, 0f, 0.015f), new Vector2(900f, 240f), Quaternion.identity).transform;
            AddText(canvas, "Title", "ГОЛОВНОЙ БЛОК", new Vector3(0f, 55f, 0f), new Vector2(880f, 90f), 30f, new Color(0.95f, 0.88f, 0.72f), TextAlignmentOptions.Center);
            AddText(canvas, "Hint", "ПОДНЕСИТЕ РУКУ", new Vector3(0f, -55f, 0f), new Vector2(880f, 90f), 20f, new Color(0.86f, 0.70f, 0.48f), TextAlignmentOptions.Center);
            Billboard billboard = hint.AddComponent<Billboard>();
            billboard.target = Camera.main != null ? Camera.main.transform : null;

            RocketPartSocket partSocket = socket.AddComponent<RocketPartSocket>();
            partSocket.installedPart = AssemblyHeadInstalled;
            partSocket.socketLight = light;
            partSocket.installAudio = install;
            partSocket.hint = hint;
            AssemblySocket = partSocket;
        }

        private static void BuildHeadCart(Transform room, Material wood, Material woodLight, Material steel, Material rubber, Material brass, Material cream, Material ink, Material dark)
        {
            GameObject cart = new GameObject("HeadCart");
            cart.transform.SetParent(room, false);
            cart.transform.localPosition = new Vector3(-3.6f, 0f, -1.0f);

            Box(cart.transform, "Deck", new Vector3(0f, 0.88f, 0f), new Vector3(1.5f, 0.08f, 0.82f), woodLight, true);
            Box(cart.transform, "Frame_A", new Vector3(-0.62f, 0.84f, -0.38f), new Vector3(0.06f, 0.06f, 0.78f), steel, false);
            Box(cart.transform, "Frame_B", new Vector3(0.62f, 0.84f, -0.38f), new Vector3(0.06f, 0.06f, 0.78f), steel, false);
            Box(cart.transform, "Frame_C", new Vector3(-0.62f, 0.84f, 0.38f), new Vector3(0.06f, 0.06f, 0.78f), steel, false);
            Box(cart.transform, "Frame_D", new Vector3(0.62f, 0.84f, 0.38f), new Vector3(0.06f, 0.06f, 0.78f), steel, false);
            for (int i = 0; i < 4; i++)
            {
                float x = i < 2 ? -0.58f : 0.58f;
                float z = i % 2 == 0 ? -0.32f : 0.32f;
                GameObject wheel = Cylinder(cart.transform, "Wheel_" + i, new Vector3(x, 0.16f, z), new Vector3(0.26f, 0.05f, 0.26f), rubber, false);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
            Box(cart.transform, "HandlePost_L", new Vector3(-0.62f, 1.10f, 0.48f), new Vector3(0.05f, 0.5f, 0.05f), steel, false);
            Box(cart.transform, "HandlePost_R", new Vector3(0.62f, 1.10f, 0.48f), new Vector3(0.05f, 0.5f, 0.05f), steel, false);
            Box(cart.transform, "HandleBar", new Vector3(0f, 1.34f, 0.48f), new Vector3(1.3f, 0.05f, 0.05f), steel, false);
            Box(cart.transform, "VBlock_A", new Vector3(-0.35f, 1.05f, 0f), new Vector3(0.12f, 0.18f, 0.46f), rubber, false);
            Box(cart.transform, "VBlock_B", new Vector3(0.35f, 1.05f, 0f), new Vector3(0.12f, 0.18f, 0.46f), rubber, false);

            GameObject plaque = new GameObject("CartPlaque");
            plaque.transform.SetParent(cart.transform, false);
            plaque.transform.localPosition = new Vector3(0f, 0.70f, -0.43f);
            plaque.transform.localRotation = Quaternion.identity;
            Box(plaque.transform, "Back", Vector3.zero, new Vector3(0.88f, 0.16f, 0.02f), dark, false);
            Transform canvas = CreateCanvasRoot(plaque.transform, "Canvas", new Vector3(0f, 0f, 0.015f), new Vector2(1000f, 200f), Quaternion.identity).transform;
            AddText(canvas, "Title", "ГОЛОВНОЙ БЛОК", new Vector3(0f, 48f, 0f), new Vector2(960f, 80f), 28f, cream.color, TextAlignmentOptions.Center);
            AddText(canvas, "Hint", "УДЕРЖИВАЙТЕ 2 С", new Vector3(0f, -50f, 0f), new Vector2(960f, 70f), 18f, new Color(0.86f, 0.70f, 0.48f), TextAlignmentOptions.Center);

            GameObject air = new GameObject("AirSfx");
            air.transform.SetParent(cart.transform, false);
            AudioSource airSource = AddAudio(air, "Assets/_Project/Audio/sfx_air.wav", 0.7f, true);

            GameObject pickup = new GameObject("HeadPickup");
            pickup.transform.SetParent(cart.transform, false);
            pickup.transform.localPosition = new Vector3(0f, 1.35f, 0f);
            pickup.AddComponent<BoxCollider>().size = new Vector3(1.12f, 0.46f, 0.46f);

            GameObject headPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssemblyRocketPath);
            if (headPrefab != null)
            {
                GameObject head = (GameObject)PrefabUtility.InstantiatePrefab(headPrefab);
                head.name = "HeadPickupModel";
                head.transform.SetParent(pickup.transform, false);
                head.transform.localScale = Vector3.one * AssemblyRocketScale;
                head.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                // Put the head centre on the pickup pivot: the fairing sits 34.74 model
                // units up the vertical rocket, so the temporary root goes the other way.
                head.transform.localPosition = new Vector3(34.74f * AssemblyRocketScale, 0f, 0f);
                PrefabUtility.UnpackPrefabInstance(head, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

                Transform headL = MuseumUtil.FindDeep(head.transform, "Fairing_L");
                Transform headR = MuseumUtil.FindDeep(head.transform, "Fairing_R");
                if (headL == null || headR == null)
                {
                    Object.DestroyImmediate(head);
                }
                else
                {
                    // Reparent only the two fairing shells; everything else is the rest
                    // of the rocket and must not travel with the held part.
                    if (headL.parent != null) headL.SetParent(pickup.transform, true);
                    if (headR.parent != null) headR.SetParent(pickup.transform, true);
                    Object.DestroyImmediate(head);
                }
            }

            GameObject ring = new GameObject("ProgressRing");
            ring.transform.SetParent(pickup.transform, false);
            ring.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            LineRenderer line = ring.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = false;
            line.widthMultiplier = 0.012f;
            line.positionCount = 2;
            line.sharedMaterial = Mat("M_Ring_Amber", new Color(1f, 0.62f, 0.24f), 0f, 0.2f, 2.2f);
            ring.SetActive(false);

            XRGrabInteractable grab = pickup.AddComponent<XRGrabInteractable>();
            grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            RocketPartPickup part = pickup.AddComponent<RocketPartPickup>();
            part.visual = pickup.transform;
            part.progressRing = line;
            part.airAudio = airSource;
            part.displayName = "ГОЛОВНОЙ БЛОК";
            part.holdTime = 2f;
            AssemblyPickup = part;

            AddPoint(cart.transform, "CartLight", new Vector3(0f, 1.7f, 0f), new Color(1f, 0.78f, 0.52f), 1.0f, 2.5f);
        }

        private static void BuildWorkshopProps(Transform room, Material wood, Material woodLight, Material brass, Material paper, Material ink, Material cream, Material dark, Material steel, Material ochre)
        {
            // Workbench along the east wall.
            GameObject bench = new GameObject("Workbench");
            bench.transform.SetParent(room, false);
            bench.transform.localPosition = new Vector3(4.9f, 0f, 1.0f);
            Box(bench.transform, "Top", new Vector3(0f, 0.90f, 0f), new Vector3(0.82f, 0.08f, 2.6f), woodLight, true);
            Box(bench.transform, "Leg_A", new Vector3(-0.32f, 0.45f, -1.15f), new Vector3(0.07f, 0.90f, 0.07f), steel, false);
            Box(bench.transform, "Leg_B", new Vector3(0.32f, 0.45f, -1.15f), new Vector3(0.07f, 0.90f, 0.07f), steel, false);
            Box(bench.transform, "Leg_C", new Vector3(-0.32f, 0.45f, 1.15f), new Vector3(0.07f, 0.90f, 0.07f), steel, false);
            Box(bench.transform, "Leg_D", new Vector3(0.32f, 0.45f, 1.15f), new Vector3(0.07f, 0.90f, 0.07f), steel, false);
            Box(bench.transform, "Vise", new Vector3(0f, 0.97f, -0.92f), new Vector3(0.30f, 0.12f, 0.28f), steel, false);
            Box(bench.transform, "Tray", new Vector3(0f, 0.96f, 0.45f), new Vector3(0.46f, 0.05f, 0.34f), brass, false);
            Box(bench.transform, "BenchLampBase", new Vector3(0.22f, 0.95f, 0.92f), new Vector3(0.14f, 0.06f, 0.14f), dark, false);
            Cylinder(bench.transform, "BenchLampArm", new Vector3(0.22f, 1.28f, 0.92f), new Vector3(0.03f, 0.34f, 0.03f), steel, false);
            Cylinder(bench.transform, "BenchLampShade", new Vector3(0.22f, 1.56f, 0.92f), new Vector3(0.24f, 0.10f, 0.24f), brass, false);
            AddPoint(bench.transform, "BenchLampLight", new Vector3(0.22f, 1.48f, 0.92f), new Color(1f, 0.80f, 0.55f), 1.6f, 3f);

            // Tool board on the east wall.
            GameObject tools = new GameObject("ToolBoard");
            tools.transform.SetParent(room, false);
            tools.transform.localPosition = new Vector3(5.82f, 2.35f, 1.0f);
            tools.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            Box(tools.transform, "Back", Vector3.zero, new Vector3(2.4f, 1.2f, 0.06f), wood, false);
            Box(tools.transform, "Edge", new Vector3(0f, 0.57f, 0.035f), new Vector3(2.4f, 0.025f, 0.02f), brass, false);
            for (int i = 0; i < 7; i++)
            {
                float x = -0.90f + i * 0.30f;
                Box(tools.transform, "Hook_" + i, new Vector3(x, 0.38f, 0.05f), new Vector3(0.03f, 0.08f, 0.03f), steel, false);
                Box(tools.transform, "Tool_" + i, new Vector3(x, 0.10f, 0.06f), new Vector3(0.05f, 0.42f, 0.02f), i % 2 == 0 ? steel : brass, false);
            }
            Transform toolCanvas = CreateCanvasRoot(tools.transform, "Canvas", new Vector3(0f, 0.42f, 0.07f), new Vector2(2200f, 400f), Quaternion.identity).transform;
            AddText(toolCanvas, "Text", "СЛЕСАРНЫЙ УЧАСТОК", Vector3.zero, new Vector2(2100f, 160f), 36f, cream.color, TextAlignmentOptions.Center);

            // Chalkboard with the assembly plan.
            GameObject board = new GameObject("AssemblyBoard");
            board.transform.SetParent(room, false);
            board.transform.localPosition = new Vector3(-5.82f, 2.35f, 1.4f);
            board.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            Box(board.transform, "Back", Vector3.zero, new Vector3(2.2f, 1.35f, 0.06f), wood, false);
            Box(board.transform, "Board", new Vector3(0f, 0f, 0.04f), new Vector3(2.05f, 1.2f, 0.02f), dark, false);
            Transform boardCanvas = CreateCanvasRoot(board.transform, "Canvas", new Vector3(0f, 0f, 0.06f), new Vector2(2000f, 1100f), Quaternion.identity).transform;
            AddText(boardCanvas, "Title", "ПЛАН СБОРКИ", new Vector3(0f, 420f, 0f), new Vector2(1900f, 170f), 52f, cream.color, TextAlignmentOptions.Center);
            AddText(boardCanvas, "Lines", "1. 1-Я СТУПЕНЬ — ЖДЁТ\n2. 2-Я СТУПЕНЬ — ЖДЁТ\n3. 3-Я СТУПЕНЬ — ЖДЁТ\n4. ГОЛОВНОЙ БЛОК — ЖДЁТ\n\nСОБРАНО 0 / 4", new Vector3(0f, 60f, 0f), new Vector2(1880f, 700f), 56f, new Color(0.88f, 0.82f, 0.68f), TextAlignmentOptions.Left);

            // Cable spool and crates.
            GameObject spool = new GameObject("CableSpool");
            spool.transform.SetParent(room, false);
            spool.transform.localPosition = new Vector3(-5.2f, 0f, -3.6f);
            GameObject discA = Cylinder(spool.transform, "Disc_A", new Vector3(0f, 0.55f, -0.18f), new Vector3(0.72f, 0.05f, 0.72f), wood, false);
            discA.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            GameObject discB = Cylinder(spool.transform, "Disc_B", new Vector3(0f, 0.55f, 0.18f), new Vector3(0.72f, 0.05f, 0.72f), wood, false);
            discB.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Cylinder(spool.transform, "Core", new Vector3(0f, 0.55f, 0f), new Vector3(0.30f, 0.18f, 0.30f), steel, false).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Box(spool.transform, "Stand_A", new Vector3(-0.44f, 0.16f, 0f), new Vector3(0.10f, 0.32f, 0.42f), steel, false);
            Box(spool.transform, "Stand_B", new Vector3(0.44f, 0.16f, 0f), new Vector3(0.10f, 0.32f, 0.42f), steel, false);

            Box(room, "WorkshopCrate_A", new Vector3(3.4f, 0.30f, -3.7f), new Vector3(0.8f, 0.6f, 0.8f), wood, true);
            Box(room, "WorkshopCrate_B", new Vector3(2.0f, 0.22f, -3.9f), new Vector3(0.55f, 0.44f, 0.55f), wood, true);
            Box(room, "WorkshopCrate_C", new Vector3(-3.0f, 0.26f, 3.9f), new Vector3(0.65f, 0.52f, 0.65f), wood, true);
            Box(room, "WorkshopBarrel", new Vector3(2.8f, 0.38f, 3.9f), new Vector3(0.46f, 0.76f, 0.46f), ochre, true);

            // Overhead gantry beam and hook above the stand.
            Box(room, "GantryBeam", new Vector3(0f, 4.72f, 1.3f), new Vector3(10.4f, 0.18f, 0.18f), steel, false);
            Box(room, "GantryBracket_L", new Vector3(-5.82f, 4.72f, 1.3f), new Vector3(0.12f, 0.4f, 0.4f), dark, false);
            Box(room, "GantryBracket_R", new Vector3(5.82f, 4.72f, 1.3f), new Vector3(0.12f, 0.4f, 0.4f), dark, false);
            Box(room, "Hoist", new Vector3(0.6f, 4.55f, 1.3f), new Vector3(0.28f, 0.18f, 0.28f), brass, false);
            Cylinder(room, "HoistChain", new Vector3(0.6f, 3.65f, 1.3f), new Vector3(0.03f, 0.9f, 0.03f), steel, false);
            Box(room, "HoistHook", new Vector3(0.6f, 2.72f, 1.3f), new Vector3(0.16f, 0.10f, 0.10f), brass, false);
        }

        private static void BuildAssemblyPortal(Transform hall, Material wood, Material brass, Material cream, Material dark, Material steel, Material sealedMat, Material membrane, Material hot)
        {
            Transform old = hall.Find(AssemblyPortalName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject root = new GameObject(AssemblyPortalName);
            root.transform.SetParent(hall, false);
            root.transform.localPosition = new Vector3(-5.75f, 0f, -7.70f);
            root.transform.localRotation = Quaternion.identity;

            Box(root.transform, "Frame_L", new Vector3(-1.12f, 1.55f, 0.12f), new Vector3(0.14f, 3.1f, 0.30f), brass, false);
            Box(root.transform, "Frame_R", new Vector3(1.12f, 1.55f, 0.12f), new Vector3(0.14f, 3.1f, 0.30f), brass, false);
            Box(root.transform, "Frame_Top", new Vector3(0f, 3.10f, 0.12f), new Vector3(2.38f, 0.14f, 0.30f), brass, false);
            Box(root.transform, "Threshold", new Vector3(0f, 0.06f, 0.30f), new Vector3(2.30f, 0.12f, 0.62f), steel, false);

            GameObject panel = Box(root.transform, "GatePanel", new Vector3(0f, 1.55f, 0.08f), new Vector3(2.10f, 2.90f, 0.06f), sealedMat, false);
            for (int i = 0; i < 3; i++)
            {
                Box(root.transform, "GateRib_" + i, new Vector3(0f, 0.85f + i * 0.70f, 0.045f), new Vector3(2.02f, 0.022f, 0.012f), brass, false);
            }
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI * 2f / 16f;
                GameObject seg = Box(root.transform, "GateRing_" + i,
                    new Vector3(Mathf.Cos(a) * 0.42f, 1.55f + Mathf.Sin(a) * 0.42f, 0.045f),
                    new Vector3(0.075f, 0.018f, 0.012f), brass, false);
                seg.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
            }
            for (int i = 0; i < 6; i++)
            {
                float y = 0.45f + i * 0.5f;
                Sphere(root.transform, "Rivet_L_" + i, new Vector3(-1.01f, y, 0.03f), 0.035f, brass);
                Sphere(root.transform, "Rivet_R_" + i, new Vector3(1.01f, y, 0.03f), 0.035f, brass);
            }

            GameObject glow = new GameObject("Glow");
            glow.transform.SetParent(root.transform, false);
            glow.transform.localPosition = new Vector3(0f, 1.55f, 0.10f);
            Box(glow.transform, "Glow_L", new Vector3(-1.0f, 0f, 0f), new Vector3(0.025f, 2.72f, 0.012f), membrane, false);
            Box(glow.transform, "Glow_R", new Vector3(1.0f, 0f, 0f), new Vector3(0.025f, 2.72f, 0.012f), membrane, false);
            Box(glow.transform, "Glow_T", new Vector3(0f, 1.38f, 0f), new Vector3(2.0f, 0.025f, 0.012f), membrane, false);
            Box(glow.transform, "Glow_B", new Vector3(0f, -1.38f, 0f), new Vector3(2.0f, 0.025f, 0.012f), membrane, false);
            glow.SetActive(false);

            Light light = AddPoint(root.transform, "PortalLight", new Vector3(0f, 2.1f, 0.8f), new Color(1f, 0.62f, 0.30f), 0f, 4.5f);
            light.enabled = false;
            AddPoint(root.transform, "GateLamp", new Vector3(0f, 3.05f, 0.55f), new Color(1f, 0.76f, 0.50f), 0.85f, 3.2f);

            // Title plaque.
            Box(root.transform, "TitleBack", new Vector3(0f, 3.58f, 0.05f), new Vector3(2.4f, 0.58f, 0.05f), wood, false);
            Box(root.transform, "TitleTrim", new Vector3(0f, 3.29f, 0.08f), new Vector3(2.4f, 0.02f, 0.01f), brass, false);
            Transform title = CreateCanvasRoot(root.transform, "Title", new Vector3(0f, 3.58f, 0.085f), new Vector2(2400f, 600f), Quaternion.identity).transform;
            AddText(title, "Title", "СБОРОЧНЫЙ ЦЕХ", new Vector3(0f, 100f, 0f), new Vector2(2300f, 220f), 54f, new Color(0.94f, 0.88f, 0.76f), TextAlignmentOptions.Center);
            AddText(title, "Subtitle", "СТАПЕЛЬ · ГОЛОВНОЙ БЛОК", new Vector3(0f, -120f, 0f), new Vector2(2300f, 150f), 24f, new Color(0.78f, 0.70f, 0.58f), TextAlignmentOptions.Center);

            MuseumButton enter = CreateButton(root.transform, "Button_Enter", new Vector3(0f, 1.05f, 0.60f), Quaternion.identity, new Vector3(0.78f, 0.16f, 0.12f), "ВОЙТИ", MuseumAction.TeleportAssembly, MGold.color);
            enter.startsEnabled = false;
            AssemblyEnterButton = enter;

            GameObject burstGo = new GameObject("PortalBurst");
            burstGo.transform.SetParent(root.transform, false);
            burstGo.transform.localPosition = new Vector3(0f, 1.55f, 0.30f);
            Light flash = AddPoint(burstGo.transform, "BurstFlash", new Vector3(0f, 0f, 0.25f), new Color(1f, 0.72f, 0.42f), 0f, 9f);
            flash.enabled = false;
            ParticleSystem sparks = CreateSparks(burstGo.transform, "Sparks", Vector3.zero);
            AudioSource boom = AddAudio(burstGo, "Assets/_Project/Audio/sfx_explosion.wav", 0.9f, true);
            Transform ring = BuildShockRing(burstGo.transform, hot);
            PortalBurst burst = burstGo.AddComponent<PortalBurst>();
            burst.flash = flash;
            burst.sparks = sparks;
            burst.ring = ring;
            burst.boom = boom;
            burst.duration = 1.9f;
            AssemblyPortalBurst = burst;

            AudioSource openAudio = AddAudio(root, "Assets/_Project/Audio/sfx_materialize.wav", 0.65f, true);

            AssemblyPortal portal = root.AddComponent<AssemblyPortal>();
            portal.panel = panel.GetComponent<Renderer>();
            portal.glow = glow;
            portal.portalLight = light;
            portal.enterButton = enter;
            portal.closedMaterial = sealedMat;
            portal.openMaterial = membrane;
            portal.openAudio = openAudio;
            AssemblyPortal = portal;
        }

        private static Transform BuildShockRing(Transform parent, Material hot)
        {
            GameObject ring = new GameObject("ShockRing");
            ring.transform.SetParent(parent, false);
            ring.transform.localScale = Vector3.one * 0.15f;
            int count = 24;
            for (int i = 0; i < count; i++)
            {
                float a = i * Mathf.PI * 2f / count;
                Vector3 p = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                GameObject bar = Box(ring.transform, "Ring_" + i, p, new Vector3(0.055f, 0.018f, 0.018f), hot, false);
                bar.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
            }
            ring.SetActive(false);
            return ring.transform;
        }

        private static ParticleSystem CreateSparks(Transform parent, string name, Vector3 localPos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 0.9f;
            main.startSpeed = 4.6f;
            main.startSize = 0.05f;
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.4f), new Color(1f, 0.22f, 0.03f));
            main.maxParticles = 220;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 120) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 58f;
            shape.radius = 0.12f;

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1f, 0.9f, 0.5f), 0f),
                    new GradientColorKey(new Color(1f, 0.25f, 0.03f), 0.6f),
                    new GradientColorKey(new Color(0.15f, 0.02f, 0f), 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/M_Particle_Flame.mat");
            if (renderer.sharedMaterial == null) renderer.sharedMaterial = MParticle;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return ps;
        }

        private static AudioSource AddAudio(GameObject go, string clipPath, float volume, bool spatial)
        {
            AudioSource source = go.GetComponent<AudioSource>();
            if (source == null) source = go.AddComponent<AudioSource>();
            source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
            source.playOnAwake = false;
            source.volume = volume;
            source.spatialBlend = spatial ? 0.85f : 0f;
            source.minDistance = 1.2f;
            source.maxDistance = 26f;
            source.rolloffMode = AudioRolloffMode.Linear;
            return source;
        }

        private static void BuildAssemblyManagers(Transform managers, Transform hall, Material dark, Material wood, Material brass, Material cream, Material ink, Material paper)
        {
            Transform old = managers.Find(AssemblyManagersName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject go = new GameObject(AssemblyManagersName);
            go.transform.SetParent(managers, false);

            RocketAssemblyManager manager = go.AddComponent<RocketAssemblyManager>();
            RocketInventory inventory = go.AddComponent<RocketInventory>();
            AssemblyManager = manager;
            AssemblyInventory = inventory;

            AudioSource complete = AddAudio(go, "Assets/_Project/Audio/sfx_complete.wav", 0.8f, false);
            manager.completeAudio = complete;

            Transform cameraOffset = Camera.main != null ? Camera.main.transform.parent : null;
            Transform left = cameraOffset != null ? cameraOffset.Find("Left Controller") : null;
            Transform right = cameraOffset != null ? cameraOffset.Find("Right Controller") : null;
            inventory.leftController = left;
            inventory.rightController = right;
            inventory.installDistance = 0.45f;

            BuildWristHud(left, inventory, wood, brass, cream, ink);
        }

        private static void BuildWristHud(Transform leftController, RocketInventory inventory, Material wood, Material brass, Material cream, Material ink)
        {
            if (leftController == null) return;
            Transform old = leftController.Find("WristInventory");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject hud = new GameObject("WristInventory");
            hud.transform.SetParent(leftController, false);
            hud.transform.localPosition = new Vector3(0f, 0.105f, 0.01f);
            hud.transform.localRotation = Quaternion.identity;

            Box(hud.transform, "Back", Vector3.zero, new Vector3(0.24f, 0.095f, 0.006f), cream, false);
            Box(hud.transform, "Edge", new Vector3(0f, 0.048f, 0.004f), new Vector3(0.24f, 0.008f, 0.006f), brass, false);
            Box(hud.transform, "Clip", new Vector3(0f, 0.058f, 0f), new Vector3(0.05f, 0.022f, 0.012f), wood, false);
            Transform canvas = CreateCanvasRoot(hud.transform, "Canvas", new Vector3(0f, 0f, 0.005f), new Vector2(240f, 95f), Quaternion.identity).transform;
            TextMeshProUGUI text = AddText(canvas, "Text", "В ИНВЕНТАРЕ\nГОЛОВНОЙ БЛОК", Vector3.zero, new Vector2(230f, 85f), 18f, ink.color, TextAlignmentOptions.Center);
            text.enableWordWrapping = true;

            Billboard billboard = hud.AddComponent<Billboard>();
            billboard.target = Camera.main != null ? Camera.main.transform : null;

            hud.SetActive(false);
            inventory.wristHud = hud;
            inventory.wristText = text;
        }

        private static void WireAssembly(Transform hall)
        {
            FinaleController finale = Object.FindObjectOfType<FinaleController>();
            QuestManager quest = Object.FindObjectOfType<QuestManager>();
            GuideController guide = Object.FindObjectOfType<GuideController>();
            PauseMenuManager pause = Object.FindObjectOfType<PauseMenuManager>();
            RoomTeleporter teleporter = Object.FindObjectOfType<RoomTeleporter>();
            if (teleporter != null) teleporter.assemblySpawn = AssemblySpawn;

            MuseumButton finalButton = null;
            GameObject console = GameObject.Find("MUSEUM/Hall/FinalConsole");
            if (console != null)
            {
                Transform button = console.transform.Find("Button_Launch");
                if (button != null) finalButton = button.GetComponent<MuseumButton>();
            }
            TextMeshProUGUI finalLabel = finalButton != null ? finalButton.GetComponentInChildren<TextMeshProUGUI>(true) : null;

            if (AssemblyManager != null)
            {
                AssemblyManager.portal = AssemblyPortal;
                AssemblyManager.sockets = AssemblySockets;
                AssemblyManager.finale = finale;
                AssemblyManager.guide = guide;
                AssemblyManager.finalButtonLabel = finalLabel;
                AssemblyManager.counterText = AssemblyCounterText;
            }
            if (AssemblySockets != null)
            {
                for (int i = 0; i < AssemblySockets.Length; i++)
                {
                    if (AssemblySockets[i] != null) AssemblySockets[i].manager = AssemblyManager;
                }
            }
            if (AssemblyInventory != null)
            {
                AssemblyInventory.sockets = AssemblySockets;
            }
            if (AssemblyCollectors != null)
            {
                for (int i = 0; i < AssemblyCollectors.Length; i++)
                {
                    if (AssemblyCollectors[i] == null) continue;
                    AssemblyCollectors[i].inventory = AssemblyInventory;
                    AssemblyCollectors[i].guide = guide;
                }
            }
            if (finale != null)
            {
                finale.portal = AssemblyPortal;
                finale.assembly = AssemblyManager;
                finale.portalBurst = AssemblyPortalBurst;
                finale.buttonLabel = finalLabel;
                finale.guide = guide;
                finale.rocket = LaunchRocketOutside;
                finale.launchFx = LaunchFlameOutside;
            }
            if (quest != null)
            {
                quest.finaleButton = finalButton;
                quest.guide = guide;
            }

            if (AssemblyPortal != null)
            {
                AssemblyPortal.enterButton = AssemblyEnterButton;
            }

            Transform room = GameObject.Find("MUSEUM/Exhibits/" + AssemblyRoomName) != null
                ? GameObject.Find("MUSEUM/Exhibits/" + AssemblyRoomName).transform : null;
            if (room != null)
            {
                MuseumButton[] buttons = room.GetComponentsInChildren<MuseumButton>(true);
                for (int i = 0; i < buttons.Length; i++)
                {
                    buttons[i].teleporter = teleporter;
                    buttons[i].guide = guide;
                    buttons[i].quest = quest;
                    buttons[i].pauseMenu = pause;
                    buttons[i].finale = finale;
                    buttons[i].startsEnabled = true;
                }
            }
            if (AssemblyEnterButton != null)
            {
                AssemblyEnterButton.teleporter = teleporter;
                AssemblyEnterButton.guide = guide;
                AssemblyEnterButton.quest = quest;
                AssemblyEnterButton.pauseMenu = pause;
                AssemblyEnterButton.finale = finale;
                AssemblyEnterButton.startsEnabled = false;
            }
        }
    }
}
