using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        private static void BuildExhibits(Transform root)
        {
            Transform startRoom = CreateRoom(root, "Room_Start", new Vector3(40f, 0f, 0f), "ЗАЛ «СТАРТ»", "РД-0109 · КБХА", MOrange, MWall);
            StartSpawn = CreateRoomSpawn(startRoom);
            Engine = BuildEngine(startRoom, Vector3.zero);
            BuildReturnKiosk(startRoom);

            Transform vostokRoom = CreateRoom(root, "Room_Vostok", new Vector3(-40f, 0f, 0f), "ЗАЛ «ВИТОК»", "«ВОСТОК-1» · 108 МИНУТ", MGold, MCream);
            VostokSpawn = CreateRoomSpawn(vostokRoom);
            Vostok = BuildVostok(vostokRoom, Vector3.zero);
            BuildReturnKiosk(vostokRoom);

            Transform sk1Room = CreateRoom(root, "Room_SK1", new Vector3(0f, 0f, 40f), "ЗАЛ «ВОЗВРАЩЕНИЕ»", "СКАФАНДР СК-1", MCyan, MCream);
            Sk1Spawn = CreateRoomSpawn(sk1Room);
            Sk1 = BuildSk1(sk1Room, Vector3.zero);
            BuildReturnKiosk(sk1Room);
        }

        private static VostokExhibit BuildVostok(Transform parent, Vector3 localPosition)
        {
            GameObject exhibit = new GameObject("Exhibit_Vostok");
            exhibit.transform.SetParent(parent, false);
            exhibit.transform.localPosition = localPosition;

            Cylinder(exhibit.transform, "Pedestal", new Vector3(0f, 0.14f, 0f), new Vector3(1.45f, 0.14f, 1.45f), MDark, true);
            Cylinder(exhibit.transform, "PedestalTrim", new Vector3(0f, 0.28f, 0f), new Vector3(1.52f, 0.015f, 1.52f), MTrim, false);

            GameObject model = ImportModel(
                "Assets/_Project/Art/Blender/SM_Vostok.fbx",
                "Vostok_Model",
                exhibit.transform,
                new Vector3(0f, 0.3f, 0f),
                Quaternion.Euler(0f, 180f, 0f),
                2.7f);

            VostokExhibit component = exhibit.AddComponent<VostokExhibit>();
            component.shipVisual = model != null ? model.transform : exhibit.transform;
            component.hatchPivot = model != null ? MuseumUtil.FindDeep(model.transform, "PIV_Vostok_Hatch") : null;

            TextMeshProUGUI status;
            Renderer[] lights;
            BuildControlPanel(
                exhibit.transform,
                "ПАНЕЛЬ «ВОСТОКА»",
                new[] { "1 ЛЮК", "2 ОРИЕНТ.", "3 ТОРМОЗ" },
                new[] { MuseumAction.VostokHatch, MuseumAction.VostokOrient, MuseumAction.VostokBrake },
                out status,
                out lights,
                new Vector3(2.2f, 0.78f, -0.9f));

            component.statusText = status;
            component.stageLights = lights;

            component.brakeFx = CreateFlame(exhibit.transform, "VostokBrakeFx", new Vector3(0f, 0.4f, 0.15f), Quaternion.Euler(90f, 0f, 0f), 0.18f, 2.0f, 0.22f, 35);
            component.brakeLight = AddPoint(exhibit.transform, "VostokBrakeLight", new Vector3(0f, 0.9f, -0.3f), new Color(1f, 0.45f, 0.15f), 0f, 5f);
            component.brakeLight.enabled = false;

            AddExhibitSign(exhibit.transform, "ВОСТОК-1", "СПУСКАЕМЫЙ АППАРАТ · Ø 2,3 М", new Vector3(0f, 3.15f, -0.2f), MCyan);
            return component;
        }

        private static EngineExhibit BuildEngine(Transform parent, Vector3 localPosition)
        {
            GameObject exhibit = new GameObject("Exhibit_RD0109");
            exhibit.transform.SetParent(parent, false);
            exhibit.transform.localPosition = localPosition;

            Box(exhibit.transform, "Stand", new Vector3(0f, 0.5f, 0f), new Vector3(2.3f, 1.0f, 2.3f), MPanel, true);
            Box(exhibit.transform, "StandTrim", new Vector3(0f, 1.02f, 0f), new Vector3(2.4f, 0.06f, 2.4f), MTrim, false);
            Cylinder(exhibit.transform, "StandPost", new Vector3(0f, 1.05f, 0f), new Vector3(0.35f, 0.1f, 0.35f), MDark, false);

            GameObject model = ImportModel(
                "Assets/_Project/Art/Blender/SM_RD0109_Engine.fbx",
                "RD0109_Model",
                exhibit.transform,
                new Vector3(0f, 1.08f, 0f),
                Quaternion.Euler(0f, 180f, 0f),
                1.94f);

            EngineExhibit component = exhibit.AddComponent<EngineExhibit>();
            component.turbopump = model != null ? MuseumUtil.FindDeep(model.transform, "SM_RD0109_Turbopump") : null;
            if (component.turbopump != null)
            {
                component.turbopumpRotator = component.turbopump.gameObject.AddComponent<Rotator>();
                component.turbopumpRotator.axis = Vector3.up;
                component.turbopumpRotator.speed = 720f;
                component.turbopumpRotator.active = false;
            }

            TextMeshProUGUI status;
            Renderer[] lights;
            BuildControlPanel(
                exhibit.transform,
                "ПАНЕЛЬ РД-0109",
                new[] { "1 ПРОДУВКА", "2 ТНА", "3 ЗАЖИГАНИЕ" },
                new[] { MuseumAction.EnginePurge, MuseumAction.EngineSpin, MuseumAction.EngineIgnite },
                out status,
                out lights,
                new Vector3(2.2f, 0.78f, -0.9f));

            component.statusText = status;
            component.stageLights = lights;
            component.flame = CreateFlame(exhibit.transform, "EngineFlame", new Vector3(0f, 1.15f, 0f), Quaternion.Euler(90f, 0f, 0f), 0.3f, 3.2f, 0.35f, 90);
            component.flameLight = AddPoint(exhibit.transform, "EngineFlameLight", new Vector3(0f, 1.0f, 0f), new Color(1f, 0.4f, 0.08f), 0f, 7f);
            component.flameLight.enabled = false;

            AddEngineFeedback(component);

            AddExhibitSign(exhibit.transform, "РД-0109", "ЖРД ТРЕТЬЕЙ СТУПЕНИ «ВОСТОКА» · КБХА", new Vector3(0f, 3.25f, -0.35f), MOrange);
            return component;
        }

        private static Sk1Exhibit BuildSk1(Transform parent, Vector3 localPosition)
        {
            GameObject exhibit = new GameObject("Exhibit_SK1");
            exhibit.transform.SetParent(parent, false);
            exhibit.transform.localPosition = localPosition;

            Cylinder(exhibit.transform, "Platform", new Vector3(0f, 0.1f, 0f), new Vector3(1.2f, 0.1f, 1.2f), MDark, true);
            Cylinder(exhibit.transform, "PlatformTrim", new Vector3(0f, 0.21f, 0f), new Vector3(1.26f, 0.012f, 1.26f), MGold, false);

            GameObject model = ImportModel(
                "Assets/_Project/Art/Blender/SM_SK1.fbx",
                "SK1_Model",
                exhibit.transform,
                new Vector3(0f, 0.22f, 0f),
                Quaternion.Euler(0f, 180f, 0f),
                1.97f);

            Sk1Exhibit component = exhibit.AddComponent<Sk1Exhibit>();
            component.visorPivot = model != null ? MuseumUtil.FindDeep(model.transform, "PIV_SK1_Visor") : null;
            component.gaugeNeedle = model != null ? MuseumUtil.FindDeep(model.transform, "SM_SK1_GaugeNeedle") : null;
            component.hose = model != null ? MuseumUtil.FindDeep(model.transform, "INT_SK1_Hose") : null;

            TextMeshProUGUI status;
            Renderer[] lights;
            BuildControlPanel(
                exhibit.transform,
                "ПАНЕЛЬ СК-1",
                new[] { "1 ШЛАНГ", "2 ДАВЛЕНИЕ", "3 ВИЗОР" },
                new[] { MuseumAction.Sk1Hose, MuseumAction.Sk1Pressure, MuseumAction.Sk1Visor },
                out status,
                out lights,
                new Vector3(2.2f, 0.78f, -0.9f));

            component.statusText = status;
            component.stageLights = lights;

            AddSk1Feedback(component);

            AddExhibitSign(exhibit.transform, "СК-1", "ПЕРВЫЙ КОСМИЧЕСКИЙ СКАФАНДР · 1961", new Vector3(0f, 3.0f, -0.2f), MGold);
            return component;
        }

        private static void BuildControlPanel(Transform parent, string title, string[] labels, MuseumAction[] actions, out TextMeshProUGUI status, out Renderer[] lights, Vector3 localPos)
        {
            GameObject panel = new GameObject(title + "_Root");
            panel.transform.SetParent(parent, false);
            panel.transform.localPosition = localPos;
            panel.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            Box(panel.transform, "Back", Vector3.zero, new Vector3(1.9f, 0.9f, 0.08f), MDark, false);
            Box(panel.transform, "TopGlow", new Vector3(0f, 0.44f, 0.05f), new Vector3(1.7f, 0.025f, 0.02f), MCyan, false);
            Box(panel.transform, "Support", new Vector3(0f, -0.43f, -0.05f), new Vector3(0.09f, 0.86f, 0.09f), MTrim, false);
            Box(panel.transform, "Foot", new Vector3(0f, -0.83f, 0.02f), new Vector3(0.42f, 0.04f, 0.36f), MDark, false);

            Transform canvas = CreateCanvasRoot(panel.transform, "Canvas", new Vector3(0f, 0f, 0.055f), new Vector2(1800f, 850f), Quaternion.identity).transform;
            AddText(canvas, "Title", title, new Vector3(0f, 300f, 0f), new Vector2(1700f, 160f), 32f, new Color(0.7f, 0.85f, 0.9f), TextAlignmentOptions.Center);
            status = AddText(canvas, "Status", "ГОТОВО К РАБОТЕ", new Vector3(0f, -300f, 0f), new Vector2(1700f, 240f), 26f, new Color(0.9f, 0.75f, 0.4f), TextAlignmentOptions.Center);

            MuseumButton[] buttons = new MuseumButton[3];
            // The panel is rotated 180 so its front faces the visitor; mirror the
            // local X positions to keep buttons 1-2-3 left-to-right in world space.
            float[] xs = { 0.58f, 0f, -0.58f };
            for (int i = 0; i < 3; i++)
            {
                buttons[i] = CreateButton(
                    panel.transform,
                    "Button_" + i,
                    new Vector3(xs[i], 0.08f, 0.07f),
                    Quaternion.identity,
                    new Vector3(0.54f, 0.2f, 0.06f),
                    labels[i],
                    actions[i],
                    MCyan.color);
            }

            lights = new Renderer[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject light = Sphere(panel.transform, "StageLight_" + i, new Vector3(0.55f + i * 0.11f, 0.36f, 0.07f), 0.065f, MRed, false);
                lights[i] = light.GetComponent<Renderer>();
            }
        }

        private static Transform CreateRoom(Transform parent, string name, Vector3 localPosition, string title, string subtitle, Material accent, Material wallMaterial)
        {
            GameObject room = new GameObject(name);
            room.transform.SetParent(parent, false);
            room.transform.localPosition = localPosition;

            GameObject floor = Box(room.transform, "Floor", new Vector3(0f, -0.1f, 0f), new Vector3(12f, 0.2f, 9f), MFloor, true);
            Box(room.transform, "Ceiling", new Vector3(0f, 5.4f, 0f), new Vector3(12f, 0.2f, 9f), MDark, false);
            Box(room.transform, "Wall_North", new Vector3(0f, 2.7f, 4.5f), new Vector3(12f, 5.4f, 0.3f), wallMaterial, true);
            Box(room.transform, "Wall_South", new Vector3(0f, 2.7f, -4.5f), new Vector3(12f, 5.4f, 0.3f), wallMaterial, true);
            Box(room.transform, "Wall_East", new Vector3(6f, 2.7f, 0f), new Vector3(0.3f, 5.4f, 9f), wallMaterial, true);
            Box(room.transform, "Wall_West", new Vector3(-6f, 2.7f, 0f), new Vector3(0.3f, 5.4f, 9f), wallMaterial, true);

            // Panels and a brass line keep the room from looking like a bare box.
            for (int i = -2; i <= 2; i++)
            {
                float z = i * 1.7f;
                Box(room.transform, "WallPanel_L_" + i, new Vector3(-5.82f, 2.5f, z), new Vector3(0.08f, 3.6f, 1.45f), MPanel, false);
                Box(room.transform, "WallPanel_R_" + i, new Vector3(5.82f, 2.5f, z), new Vector3(0.08f, 3.6f, 1.45f), MPanel, false);
            }
            Box(room.transform, "BrassLine_L", new Vector3(-5.76f, 1.2f, 0f), new Vector3(0.04f, 0.04f, 8.4f), MTrim, false);
            Box(room.transform, "BrassLine_R", new Vector3(5.76f, 1.2f, 0f), new Vector3(0.04f, 0.04f, 8.4f), MTrim, false);

            AddWallSign(room.transform, "RoomHeader", title, subtitle, new Vector3(0f, 4.35f, 4.34f), Quaternion.Euler(0f, 180f, 0f), accent, true);

            AddSpot(room.transform, "RoomSpot", new Vector3(0f, 5.0f, -2.0f), room.transform.TransformPoint(new Vector3(0f, 1.2f, 0f)), new Color(1f, 0.86f, 0.68f), 18f, 10f, 60f);
            AddPoint(room.transform, "RoomFill", new Vector3(-4.4f, 3.0f, -1.4f), new Color(1f, 0.72f, 0.48f), 2.6f, 7f);
            AddPoint(room.transform, "RoomRim", new Vector3(4.4f, 3.0f, -1.4f), new Color(0.55f, 0.72f, 1f), 2.2f, 7f);
            AddPoint(room.transform, "RoomCenterLight", new Vector3(0f, 3.4f, -0.8f), new Color(1f, 0.82f, 0.62f), 2.4f, 7f);

            Cylinder(room.transform, "Pendant", new Vector3(-2.5f, 5.05f, -1.2f), new Vector3(0.1f, 0.16f, 0.1f), MWhite, false);
            AddPoint(room.transform, "PendantLight", new Vector3(-2.5f, 4.75f, -1.2f), new Color(1f, 0.74f, 0.45f), 1.8f, 4f);

            TeleportationArea area = floor.AddComponent<TeleportationArea>();
            area.interactionManager = Object.FindObjectOfType<XRInteractionManager>();
            return room.transform;
        }

        private static Transform CreateRoomSpawn(Transform room)
        {
            GameObject spawn = new GameObject("Spawn_Player");
            spawn.transform.SetParent(room, false);
            spawn.transform.localPosition = new Vector3(0f, 0f, -3.4f);
            spawn.transform.localRotation = Quaternion.identity;
            return spawn.transform;
        }

        private static void BuildReturnKiosk(Transform room)
        {
            GameObject kiosk = new GameObject("ReturnKiosk");
            kiosk.transform.SetParent(room, false);
            kiosk.transform.localPosition = new Vector3(2.55f, 0f, -3.0f);
            kiosk.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            Box(kiosk.transform, "Base", new Vector3(0f, 0.5f, 0f), new Vector3(0.65f, 1.0f, 0.42f), MPanel, true);
            Box(kiosk.transform, "Top", new Vector3(0f, 1.03f, 0f), new Vector3(0.72f, 0.06f, 0.5f), MTrim, false);
            CreateButton(kiosk.transform, "Return", new Vector3(-0.12f, 1.14f, 0.02f), Quaternion.identity, new Vector3(0.45f, 0.13f, 0.35f), "В ФОЙЕ", MuseumAction.TeleportHub, MCyan.color);
            CreateButton(kiosk.transform, "Pause", new Vector3(0.28f, 1.14f, 0.02f), Quaternion.identity, new Vector3(0.22f, 0.13f, 0.35f), "II", MuseumAction.PauseOpen, MOrange.color);
        }

        private static void AddExhibitSign(Transform parent, string title, string subtitle, Vector3 localPos, Material accent)
        {
            GameObject root = new GameObject("Sign_" + title);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;
            root.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            Box(root.transform, "Back", Vector3.zero, new Vector3(2.7f, 0.72f, 0.06f), MDark, false);
            Box(root.transform, "Accent", new Vector3(0f, -0.32f, 0.035f), new Vector3(2.6f, 0.035f, 0.02f), accent, false);
            Transform canvas = CreateCanvasRoot(root.transform, "Canvas", new Vector3(0f, 0f, 0.045f), new Vector2(2600f, 650f), Quaternion.identity).transform;
            AddText(canvas, "Title", title, new Vector3(0f, 80f, 0f), new Vector2(2500f, 300f), 56f, new Color(0.93f, 0.88f, 0.77f), TextAlignmentOptions.Center);
            AddText(canvas, "Subtitle", subtitle, new Vector3(0f, -150f, 0f), new Vector2(2500f, 180f), 24f, new Color(0.76f, 0.73f, 0.66f), TextAlignmentOptions.Center);
        }
    }
}
