using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        private static void BuildHall(Transform root)
        {
            // Main volume 20 x 16 x 7 m.
            GameObject floor = Box(root, "Floor", new Vector3(0f, -0.1f, 0f), new Vector3(20f, 0.2f, 16f), MFloor, true);
            Box(root, "Ceiling", new Vector3(0f, 7.1f, 0f), new Vector3(20f, 0.2f, 16f), MDark, false);

            BuildHubSideWalls(root);

            // South wall with a 3 m entrance.
            Box(root, "Wall_South_L", new Vector3(-5.75f, 3.5f, -8f), new Vector3(8.5f, 7f, 0.3f), MWall, true);
            Box(root, "Wall_South_R", new Vector3(5.75f, 3.5f, -8f), new Vector3(8.5f, 7f, 0.3f), MWall, true);
            Box(root, "Wall_South_Top", new Vector3(0f, 5.35f, -8f), new Vector3(3f, 3.3f, 0.3f), MWall, true);

            // North wall with a 10 x 3.6 m panoramic window.
            Box(root, "Wall_North_L", new Vector3(-7.5f, 3.5f, 8f), new Vector3(5f, 7f, 0.3f), MWall, true);
            Box(root, "Wall_North_R", new Vector3(7.5f, 3.5f, 8f), new Vector3(5f, 7f, 0.3f), MWall, true);
            Box(root, "Wall_North_Bottom", new Vector3(0f, 1.1f, 8f), new Vector3(10f, 2.2f, 0.3f), MWall, true);
            Box(root, "Wall_North_Top", new Vector3(0f, 6.4f, 8f), new Vector3(10f, 1.2f, 0.3f), MWall, true);

            // Window frame.
            Box(root, "WindowFrame_L", new Vector3(-5.05f, 4f, 7.9f), new Vector3(0.18f, 3.8f, 0.35f), MTrim, false);
            Box(root, "WindowFrame_R", new Vector3(5.05f, 4f, 7.9f), new Vector3(0.18f, 3.8f, 0.35f), MTrim, false);
            Box(root, "WindowFrame_B", new Vector3(0f, 2.15f, 7.9f), new Vector3(10.2f, 0.18f, 0.35f), MTrim, false);
            Box(root, "WindowFrame_T", new Vector3(0f, 5.85f, 7.9f), new Vector3(10.2f, 0.18f, 0.35f), MTrim, false);
            Box(root, "WindowFrame_Mid", new Vector3(0f, 4f, 7.94f), new Vector3(0.08f, 3.6f, 0.15f), MTrim, false);

            BuildSpaceView(root);
            BuildEarthHologram(root);

            // Entrance portal.
            Box(root, "Portal_L", new Vector3(-1.85f, 1.8f, -7.8f), new Vector3(0.35f, 3.6f, 0.45f), MTrim, false);
            Box(root, "Portal_R", new Vector3(1.85f, 1.8f, -7.8f), new Vector3(0.35f, 3.6f, 0.45f), MTrim, false);
            Box(root, "Portal_Top", new Vector3(0f, 3.6f, -7.8f), new Vector3(4f, 0.3f, 0.45f), MTrim, false);
            Box(root, "Portal_Glow_L", new Vector3(-1.6f, 1.8f, -7.55f), new Vector3(0.04f, 3.3f, 0.04f), MOrange, false);
            Box(root, "Portal_Glow_R", new Vector3(1.6f, 1.8f, -7.55f), new Vector3(0.04f, 3.3f, 0.04f), MOrange, false);

            // Floor guidance strips and red carpet.
            Box(root, "Aisle_Runner", new Vector3(0f, 0.012f, -2.4f), new Vector3(1.4f, 0.015f, 10.8f), MPanel, false);
            Box(root, "Aisle_Edge_L", new Vector3(-1.1f, 0.014f, -2.4f), new Vector3(0.035f, 0.02f, 10.8f), MTrim, false);
            Box(root, "Aisle_Edge_R", new Vector3(1.1f, 0.014f, -2.4f), new Vector3(0.035f, 0.02f, 10.8f), MTrim, false);

            // Ceiling trusses and wall ribs.
            for (int i = -3; i <= 3; i++)
            {
                float z = i * 2.7f;
                Box(root, "Truss_" + i, new Vector3(0f, 6.85f, z), new Vector3(20f, 0.22f, 0.22f), MTrim, false);
                // Leave the wall clear where the two left portals and the right portal sit.
                if (i != -1 && i != 1)
                    Box(root, "Rib_L_" + i, new Vector3(-9.78f, 3.5f, z), new Vector3(0.25f, 7f, 0.3f), MPanel, false);
                if (i != -1)
                    Box(root, "Rib_R_" + i, new Vector3(9.78f, 3.5f, z), new Vector3(0.25f, 7f, 0.3f), MPanel, false);
            }

            // Ceiling light bars.
            for (int i = -2; i <= 2; i++)
            {
                Box(root, "CeilingLight_" + i, new Vector3(0f, 6.72f, i * 3.2f), new Vector3(7f, 0.04f, 0.12f), MWhite, false);
            }

            // Warm/cool wall accents.
            Box(root, "WallAccent_L", new Vector3(-9.7f, 1.1f, -2.5f), new Vector3(0.06f, 0.08f, 7f), MOrange, false);
            Box(root, "WallAccent_R", new Vector3(9.7f, 1.1f, -2.5f), new Vector3(0.06f, 0.08f, 7f), MCyan, false);

            // The hub is a junction: three themed halls branch off the side walls.
            BuildHubPortals(root);

            AddWallSign(root, "Sign_Entrance", "108", "ПЕРВЫЙ ВИТОК", new Vector3(0f, 5.7f, -7.68f), Quaternion.Euler(0f, 0f, 0f), MOrange, true);
            AddWallSign(root, "Sign_Clock", "108:00", "ПЕРВЫЙ ВИТОК", new Vector3(0f, 6.2f, 7.68f), Quaternion.Euler(0f, 180f, 0f), MWhite, true);

            // Decorative crates and cables along the walls.
            AddCrate(root, new Vector3(-8.9f, 0.3f, -5.5f), 0.6f);
            AddCrate(root, new Vector3(-8.2f, 0.22f, -5.2f), 0.45f);
            AddCrate(root, new Vector3(8.9f, 0.3f, -5.3f), 0.6f);
            AddCrate(root, new Vector3(8.2f, 0.22f, 5.6f), 0.45f);
            for (int i = 0; i < 6; i++)
            {
                Cylinder(root, "Cable_" + i, new Vector3(-9.2f + i * 0.12f, 0.08f, -4.2f), new Vector3(0.04f, 3.2f, 0.04f), MDark, false);
            }

            BuildFinalConsole(root);

            TeleportationArea teleport = floor.AddComponent<TeleportationArea>();
            teleport.interactionManager = Object.FindObjectOfType<XRInteractionManager>();
        }

        private static void BuildHubSideWalls(Transform root)
        {
            // Left wall: two 2.2 m openings for the Start and Vostok doors.
            Box(root, "Wall_Left_S", new Vector3(-10f, 3.5f, -6.05f), new Vector3(0.3f, 7f, 3.9f), MWall, true);
            Box(root, "Wall_Left_M", new Vector3(-10f, 3.5f, -0.7f), new Vector3(0.3f, 7f, 2.4f), MWall, true);
            Box(root, "Wall_Left_N", new Vector3(-10f, 3.5f, 5.35f), new Vector3(0.3f, 7f, 5.3f), MWall, true);
            Box(root, "Lintel_Start", new Vector3(-10f, 5f, -3f), new Vector3(0.3f, 4f, 2.2f), MWall, true);
            Box(root, "Lintel_Vostok", new Vector3(-10f, 5f, 1.6f), new Vector3(0.3f, 4f, 2.2f), MWall, true);

            // Right wall: one opening for the SK-1 door.
            Box(root, "Wall_Right_S", new Vector3(10f, 3.5f, -6.05f), new Vector3(0.3f, 7f, 3.9f), MWall, true);
            Box(root, "Wall_Right_N", new Vector3(10f, 3.5f, 3.05f), new Vector3(0.3f, 7f, 9.9f), MWall, true);
            Box(root, "Lintel_SK1", new Vector3(10f, 5f, -3f), new Vector3(0.3f, 4f, 2.2f), MWall, true);

            BuildDiorama(root, "Diorama_Start", -1, new Vector3(-12.5f, 0f, -3f), "СТАРТ", "РД-0109 · КБХА", "Assets/_Project/Art/Blender/SM_RD0109_Engine.fbx", 1.1f, MOrange);
            BuildDiorama(root, "Diorama_Vostok", -1, new Vector3(-12.5f, 0f, 1.6f), "ВИТОК", "«ВОСТОК-1» · 108 МИНУТ", "Assets/_Project/Art/Blender/SM_Vostok.fbx", 1.1f, MGold);
            BuildDiorama(root, "Diorama_SK1", 1, new Vector3(12.5f, 0f, -3f), "ВОЗВРАЩЕНИЕ", "СКАФАНДР СК-1", "Assets/_Project/Art/Blender/SM_SK1.fbx", 1.1f, MCyan);
        }

        private static void BuildDiorama(Transform hub, string name, int side, Vector3 localPosition, string title, string subtitle, string modelPath, float modelHeight, Material accent)
        {
            GameObject diorama = new GameObject(name);
            diorama.transform.SetParent(hub, false);
            diorama.transform.localPosition = localPosition;

            Box(diorama.transform, "Floor", new Vector3(0f, -0.1f, 0f), new Vector3(4.4f, 0.2f, 3.2f), MFloor, true);
            Box(diorama.transform, "Ceiling", new Vector3(0f, 3.0f, 0f), new Vector3(4.4f, 0.2f, 3.2f), MDark, false);
            Box(diorama.transform, "Back", new Vector3(side * 2.2f, 1.5f, 0f), new Vector3(0.2f, 3f, 3.2f), MWall, true);
            Box(diorama.transform, "Side_A", new Vector3(0f, 1.5f, 1.6f), new Vector3(4.4f, 3f, 0.2f), MWall, true);
            Box(diorama.transform, "Side_B", new Vector3(0f, 1.5f, -1.6f), new Vector3(4.4f, 3f, 0.2f), MWall, true);

            // Invisible barrier at the threshold; the actual trip happens by button.
            GameObject barrier = new GameObject("ThresholdBarrier");
            barrier.transform.SetParent(diorama.transform, false);
            barrier.transform.localPosition = new Vector3(side * -2.15f, 1.45f, 0f);
            BoxCollider bc = barrier.AddComponent<BoxCollider>();
            bc.size = new Vector3(0.1f, 2.9f, 2.2f);

            float modelX = side * 0.45f;
            Cylinder(diorama.transform, "MiniStand", new Vector3(modelX, 0.15f, 0f), new Vector3(0.55f, 0.15f, 0.55f), MDark, false);
            ImportModel(modelPath, "Mini_" + name, diorama.transform, new Vector3(modelX, 0.3f, 0f), Quaternion.Euler(0f, side == -1 ? 90f : -90f, 0f), modelHeight);

            AddWallSign(diorama.transform, "Banner", title, subtitle, new Vector3(side * 2.08f, 2.35f, 0f), Quaternion.Euler(0f, side == -1 ? 90f : -90f, 0f), accent, true);
            AddSpot(diorama.transform, "DioramaSpot", new Vector3(0f, 2.8f, 0f), diorama.transform.TransformPoint(new Vector3(0f, 1.0f, 0f)), new Color(1f, 0.82f, 0.62f), 8f, 5f, 60f);
            AddPoint(diorama.transform, "DioramaFill", new Vector3(0f, 2.2f, 0f), new Color(1f, 0.72f, 0.48f), 1.5f, 4f);
        }

        private static void BuildSpaceView(Transform root)
        {
            Box(root, "SpaceBackdrop", new Vector3(0f, 4.5f, 12f), new Vector3(32f, 15f, 0.2f), MDark, false);
            System.Random rng = new System.Random(1961);
            for (int i = 0; i < 55; i++)
            {
                float x = -12f + (float)rng.NextDouble() * 24f;
                float y = 1.5f + (float)rng.NextDouble() * 8f;
                float z = 11.7f;
                float d = 0.025f + (float)rng.NextDouble() * 0.045f;
                Sphere(root, "Star_" + i, new Vector3(x, y, z), d, MStar, false);
            }

            // Earth behind the window.
            Sphere(root, "Earth", new Vector3(6.2f, 4.4f, 13.2f), 4.4f, MEarth, false);
            Sphere(root, "Earth_Land_1", new Vector3(5.2f, 4.9f, 12.3f), 1.2f, MGreen, false).transform.localScale = new Vector3(1.2f, 0.55f, 0.12f);
            Sphere(root, "Earth_Land_2", new Vector3(7.1f, 4.0f, 12.4f), 1.5f, MGreen, false).transform.localScale = new Vector3(0.9f, 1.2f, 0.12f);
            Sphere(root, "Earth_Land_3", new Vector3(6.0f, 3.2f, 12.2f), 0.9f, MGreen, false).transform.localScale = new Vector3(1.1f, 0.6f, 0.12f);
            Sphere(root, "Earth_Cloud_1", new Vector3(6.0f, 5.2f, 12.15f), 0.9f, MWhite, false).transform.localScale = new Vector3(1.4f, 0.16f, 0.1f);
            Sphere(root, "Moon", new Vector3(-8.2f, 5.6f, 14.2f), 1.4f, MPanel, false);
        }

        private static void BuildEarthHologram(Transform root)
        {
            GameObject holo = ImportModel(
                "Assets/_Project/Art/Imported/EarthGlobeHologram.fbx",
                "Earth_Hologram",
                root,
                new Vector3(0f, 3.4f, 4.6f),
                Quaternion.Euler(0f, 20f, 0f),
                2.2f);
            if (holo == null) return;

            Renderer[] renderers = holo.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                string n = renderers[i].gameObject.name.ToLowerInvariant();
                renderers[i].sharedMaterial = n.Contains("ray") ? MEarthHoloRays : MEarthHolo;
            }

            Rotator rotator = holo.AddComponent<Rotator>();
            rotator.axis = Vector3.up;
            rotator.speed = 10f;
            FloatBob bob = holo.AddComponent<FloatBob>();
            bob.amplitude = 0.035f;
            bob.speed = 0.9f;
            bob.rotationSpeed = 0f;

            Cylinder(root, "HoloProjector", new Vector3(0f, 0.08f, 4.6f), new Vector3(0.72f, 0.04f, 0.72f), MDark, false);
            Cylinder(root, "HoloProjectorRing", new Vector3(0f, 0.125f, 4.6f), new Vector3(0.66f, 0.012f, 0.66f), MCyan, false);
            Cylinder(root, "HoloBeam", new Vector3(0f, 1.15f, 4.6f), new Vector3(0.045f, 1.15f, 0.045f), MEarthHoloRays, false);
            AddPoint(root, "EarthHoloGlow", new Vector3(0f, 3.4f, 4.6f), new Color(0.1f, 0.6f, 1f), 4f, 6f);

            AddTextLabel(root, "EarthHoloLabel", "ЗЕМЛЯ · ГОЛОГРАММА", new Vector3(0f, 1.55f, 4.6f), 1.0f);
        }

        private static void AddTextLabel(Transform parent, string name, string text, Vector3 pos, float width)
        {
            GameObject label = new GameObject(name);
            label.transform.SetParent(parent, false);
            label.transform.localPosition = pos;
            label.transform.localRotation = Quaternion.identity;
            Transform canvas = CreateCanvasRoot(label.transform, "Canvas", Vector3.zero, new Vector2(width * 1000f, 120f), Quaternion.identity).transform;
            AddText(canvas, "Text", text, Vector3.zero, new Vector2(width * 1000f, 120f), 20f, new Color(0.35f, 0.85f, 1f), TextAlignmentOptions.Center);
            Billboard billboard = label.AddComponent<Billboard>();
            billboard.target = Camera.main != null ? Camera.main.transform : null;
        }

        private static void AddCrate(Transform parent, Vector3 pos, float size)
        {
            GameObject crate = Box(parent, "Crate", pos, new Vector3(size, size, size), MPanel, false);
            Box(crate.transform, "CrateTrim", Vector3.zero, new Vector3(1.04f, 0.08f, 0.08f), MTrim, false);
        }

        private static void AddWallSign(Transform parent, string name, string title, string subtitle, Vector3 pos, Quaternion rot, Material accent, bool large = false)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = pos;
            root.transform.localRotation = rot;

            float w = large ? 3.2f : 2.7f;
            float h = large ? 1.3f : 1.0f;
            Box(root.transform, "Back", Vector3.zero, new Vector3(w, h, 0.06f), MDark, false);
            Box(root.transform, "Accent", new Vector3(0f, -h * 0.5f + 0.06f, 0.035f), new Vector3(w, 0.04f, 0.02f), accent, false);

            Transform canvas = CreateCanvasRoot(root.transform, "Canvas", new Vector3(0f, 0f, 0.04f), new Vector2(w * 1000f, h * 1000f), Quaternion.identity).transform;
            AddText(canvas, "Title", title, new Vector3(0f, h * 0.12f * 1000f, 0f), new Vector2(w * 1000f, h * 0.55f * 1000f), large ? 128f : 84f, new Color(0.93f, 0.88f, 0.77f), TextAlignmentOptions.Center);
            AddText(canvas, "Subtitle", subtitle, new Vector3(0f, -h * 0.22f * 1000f, 0f), new Vector2(w * 1000f, h * 0.3f * 1000f), large ? 36f : 28f, new Color(0.76f, 0.73f, 0.66f), TextAlignmentOptions.Center);
        }

        private static void BuildHubPortals(Transform root)
        {
            BuildPortal(root, "Portal_Start", new Vector3(-9.85f, 0f, -3.0f), Quaternion.Euler(0f, 90f, 0f), "ЗАЛ «СТАРТ»", "ДВИГАТЕЛИ КБХА · РД-0109", MuseumAction.TeleportStart, MOrange);
            BuildPortal(root, "Portal_Vostok", new Vector3(-9.85f, 0f, 1.6f), Quaternion.Euler(0f, 90f, 0f), "ЗАЛ «ВИТОК»", "«ВОСТОК-1» · ПЕРВЫЙ ВИТОК · 108 МИНУТ", MuseumAction.TeleportVostok, MGold);
            BuildPortal(root, "Portal_SK1", new Vector3(9.85f, 0f, -3.0f), Quaternion.Euler(0f, -90f, 0f), "ЗАЛ «ВОЗВРАЩЕНИЕ»", "СКАФАНДР СК-1 · ВОЗВРАЩЕНИЕ НА ЗЕМЛЮ", MuseumAction.TeleportSk1, MCyan);
        }

        private static void BuildPortal(Transform parent, string name, Vector3 localPosition, Quaternion localRotation, string title, string subtitle, MuseumAction action, Material accent)
        {
            GameObject portal = new GameObject(name);
            portal.transform.SetParent(parent, false);
            portal.transform.localPosition = localPosition;
            portal.transform.localRotation = localRotation;

            Box(portal.transform, "Frame_L", new Vector3(-1.05f, 1.45f, 0.06f), new Vector3(0.12f, 2.9f, 0.2f), MTrim, false);
            Box(portal.transform, "Frame_R", new Vector3(1.05f, 1.45f, 0.06f), new Vector3(0.12f, 2.9f, 0.2f), MTrim, false);
            Box(portal.transform, "Frame_Top", new Vector3(0f, 2.9f, 0.06f), new Vector3(2.22f, 0.12f, 0.2f), MTrim, false);
            Box(portal.transform, "Threshold", new Vector3(0f, 0.04f, 0.4f), new Vector3(2.2f, 0.08f, 0.65f), MTrim, false);
            Box(portal.transform, "Step", new Vector3(0f, 0.1f, 0.7f), new Vector3(2.0f, 0.04f, 0.7f), MPanel, false);
            Box(portal.transform, "ButtonStand", new Vector3(0f, 0.5f, 0.72f), new Vector3(0.16f, 1.0f, 0.16f), MTrim, true);
            Box(portal.transform, "ButtonFoot", new Vector3(0f, 0.035f, 0.72f), new Vector3(0.44f, 0.07f, 0.44f), MDark, false);
            Box(portal.transform, "PlaquePost", new Vector3(0f, 1.2f, 0.72f), new Vector3(0.06f, 0.42f, 0.06f), MTrim, false);
            Box(portal.transform, "PlaqueBack", new Vector3(0f, 1.48f, 0.72f), new Vector3(1.4f, 0.38f, 0.04f), MDark, false);
            Transform plaque = CreateCanvasRoot(portal.transform, "Plaque", new Vector3(0f, 1.48f, 0.745f), new Vector2(1400f, 380f), Quaternion.identity).transform;
            AddText(plaque, "Title", title, new Vector3(0f, 70f, 0f), new Vector2(1320f, 150f), 28f, new Color(0.93f, 0.88f, 0.77f), TextAlignmentOptions.Center);
            AddText(plaque, "Subtitle", subtitle, new Vector3(0f, -85f, 0f), new Vector2(1320f, 140f), 16f, new Color(0.76f, 0.73f, 0.66f), TextAlignmentOptions.Center);

            Transform canvas = CreateCanvasRoot(portal.transform, "Title", new Vector3(0f, 3.42f, 0.1f), new Vector2(2600f, 820f), Quaternion.identity).transform;
            AddText(canvas, "Title", title, new Vector3(0f, 220f, 0f), new Vector2(2500f, 260f), 64f, new Color(0.93f, 0.88f, 0.77f), TextAlignmentOptions.Center);
            AddText(canvas, "Subtitle", subtitle, new Vector3(0f, -150f, 0f), new Vector2(2500f, 240f), 26f, new Color(0.76f, 0.73f, 0.66f), TextAlignmentOptions.Center);

            CreateButton(portal.transform, "Enter", new Vector3(0f, 1.05f, 0.72f), Quaternion.identity, new Vector3(0.62f, 0.14f, 0.08f), "ВОЙТИ", action, accent.color);
            AddPoint(portal.transform, "PortalLight", new Vector3(0f, 2.2f, 0.8f), new Color(1f, 0.72f, 0.45f), 3.0f, 6f);
        }

        private static void WirePortalPreviews(Transform hallRoot)
        {
            AddPortalPreview(hallRoot.Find("Portal_Start"), GameObject.Find("Room_Start").transform, "Start");
            AddPortalPreview(hallRoot.Find("Portal_Vostok"), GameObject.Find("Room_Vostok").transform, "Vostok");
            AddPortalPreview(hallRoot.Find("Portal_SK1"), GameObject.Find("Room_SK1").transform, "SK1");
        }

        private static void AddPortalPreview(Transform portal, Transform room, string key)
        {
            if (portal == null || room == null) return;

            string rtPath = "Assets/_Project/RenderTextures/RT_Portal_" + key + ".renderTexture";
            RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rtPath);
            if (rt == null)
            {
                rt = new RenderTexture(512, 512, 24, RenderTextureFormat.ARGB32);
                rt.name = "RT_Portal_" + key;
                AssetDatabase.CreateAsset(rt, rtPath);
            }
            rt.Create();

            string matPath = MaterialsPath + "/M_PortalPreview_" + key + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.SetTexture("_BaseMap", rt);
            mat.SetColor("_BaseColor", new Color(0.9f, 0.88f, 0.82f));
            mat.SetFloat("_Cull", (float)CullMode.Off);
            mat.renderQueue = 2000;
            EditorUtility.SetDirty(mat);

            GameObject preview = GameObject.CreatePrimitive(PrimitiveType.Cube);
            preview.name = "Preview";
            preview.transform.SetParent(portal, false);
            preview.transform.localPosition = new Vector3(0f, 1.45f, 0.075f);
            preview.transform.localScale = new Vector3(1.98f, 2.7f, 0.02f);
            preview.GetComponent<Renderer>().sharedMaterial = mat;
            Collider previewCollider = preview.GetComponent<Collider>();
            if (previewCollider != null) Object.DestroyImmediate(previewCollider);

            GameObject camGo = new GameObject("PortalPreviewCam_" + key);
            camGo.transform.SetParent(room, false);
            camGo.transform.localPosition = new Vector3(0f, 2.2f, -3.0f);
            camGo.transform.LookAt(room.TransformPoint(new Vector3(0f, 1.35f, 0f)));
            Camera cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt;
            cam.fieldOfView = 52f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 30f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.035f, 0.03f, 0.025f);
            UniversalAdditionalCameraData data = camGo.GetComponent<UniversalAdditionalCameraData>();
            if (data == null) data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;
            cam.enabled = true;
            if (!Application.isPlaying) cam.Render();
        }

        private static void BuildFinalConsole(Transform root)
        {
            GameObject console = new GameObject("FinalConsole");
            console.transform.SetParent(root, false);
            console.transform.localPosition = new Vector3(0f, 0f, 5.4f);

            Box(console.transform, "Base", new Vector3(0f, 0.5f, 0f), new Vector3(2.2f, 1.0f, 1.2f), MPanel, true);
            Box(console.transform, "Top", new Vector3(0f, 1.04f, 0.05f), new Vector3(2.0f, 0.12f, 1.0f), MDark, false);
            Box(console.transform, "Glow", new Vector3(0f, 1.12f, 0.45f), new Vector3(1.6f, 0.035f, 0.06f), MCyan, false);

            Transform canvas = CreateCanvasRoot(console.transform, "ConsoleCanvas", new Vector3(0f, 1.55f, 0.1f), new Vector2(2200f, 500f), Quaternion.Euler(0f, 180f, 0f)).transform;
            AddText(canvas, "Title", "ФИНАЛЬНЫЙ ПУЛЬТ", Vector3.zero, new Vector2(2200f, 300f), 44f, MOrange.color, TextAlignmentOptions.Center);
            AddText(canvas, "Hint", "Выполните 3 задачи, чтобы активировать пуск", new Vector3(0f, -180f, 0f), new Vector2(2200f, 200f), 24f, new Color(0.8f, 0.85f, 0.85f), TextAlignmentOptions.Center);

            FinaleButton = CreateButton(console.transform, "Button_Launch", new Vector3(0f, 1.25f, 0.15f), Quaternion.identity, new Vector3(0.7f, 0.12f, 0.45f), "ЗАПУСК", MuseumAction.FinalLaunch, MRed.color);
            FinaleButton.startsEnabled = false;

            // Holographic rocket above the console, launched by FinaleController.
            GameObject rocketRoot = new GameObject("Rocket");
            rocketRoot.transform.SetParent(console.transform, false);
            rocketRoot.transform.localPosition = new Vector3(0f, 0.9f, 1.0f);
            Cylinder(rocketRoot.transform, "Body", Vector3.zero, new Vector3(0.35f, 0.9f, 0.35f), MWhite, false);
            Sphere(rocketRoot.transform, "Nose", new Vector3(0f, 1.0f, 0f), 0.55f, MRed, false);
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f;
                GameObject fin = Box(rocketRoot.transform, "Fin_" + i, new Vector3(Mathf.Cos(a) * 0.32f, -0.62f, Mathf.Sin(a) * 0.32f), new Vector3(0.5f, 0.55f, 0.06f), MRed, false);
                fin.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
            }
            Box(rocketRoot.transform, "Window", new Vector3(0f, 0.28f, -0.34f), new Vector3(0.16f, 0.16f, 0.03f), MCyan, false);
            rocketRoot.SetActive(false);
            Rocket = rocketRoot;

            LaunchFx = CreateFlame(rocketRoot.transform, "LaunchFlame", new Vector3(0f, -0.92f, 0f), Quaternion.Euler(90f, 0f, 0f), 0.25f, 4f, 0.35f, 90);
        }

        public static ParticleSystem CreateFlame(Transform parent, string name, Vector3 localPos, Quaternion localRot, float radius, float speed, float size, short burst)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 0.75f;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.9f, 0.4f), new Color(1f, 0.15f, 0.02f));
            main.maxParticles = 300;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, burst) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 16f;
            shape.radius = radius;

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.85f, 0.35f), 0f), new GradientColorKey(new Color(1f, 0.18f, 0.02f), 0.65f), new GradientColorKey(new Color(0.2f, 0.02f, 0.0f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.6f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = MParticle;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return ps;
        }
    }
}
