using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        public const string ScenePath = "Assets/Scenes/Museum/Museum_Main.unity";
        private const string SampleScenePath = "Assets/Scenes/SampleScene.unity";
        private const string MaterialsPath = "Assets/_Project/Materials";
        private const string FontFolder = "Assets/_Project/Fonts";
        private const string FontSourcePath = "Assets/VRTemplateAssets/Fonts/Inter/Inter-Regular.ttf";

        public static Material MFloor, MWall, MPanel, MTrim, MDark, MWhite, MOrange, MRed, MCyan, MGold, MGlass, MButton, MFlame, MHolo, MEarth, MGreen, MStar, MInterior, MParticle, MHeatShield, MSteel, MEarthHolo, MEarthHoloRays, MCream, MFade;
        public static TMP_FontAsset Font;

        public static Transform MuseumRoot, HallRoot, ExhibitRoot, GuideRoot, UIRoot, ManagersRoot, LightingRoot;
        public static VostokExhibit Vostok;
        public static EngineExhibit Engine;
        public static Sk1Exhibit Sk1;
        public static QuestManager Quest;
        public static PauseMenuManager Pause;
        public static GuideController Guide;
        public static FinaleController Finale;
        public static MuseumAudio Audio;
        public static RoomTeleporter Teleporter;
        public static Transform HubSpawn, StartSpawn, VostokSpawn, Sk1Spawn;
        public static GameObject FinalPanel;
        public static TextMeshProUGUI FinalText;
        public static GameObject Rocket;
        public static ParticleSystem LaunchFx;
        public static GameObject PausePanel;
        public static TextMeshProUGUI QuestProgressText;
        public static TextMeshProUGUI QuestHintText;
        public static MuseumButton FinaleButton;

        [MenuItem("Museum/Build Museum Scene", priority = 1)]
        public static void BuildMuseum()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumBuilder] Stop Play mode before building.");
                return;
            }

            EnsureFolders();
            CreateMaterials();
            Font = GetFont();
            ConfigureUrp();
            SetupModelImporters();

            if (!File.Exists(ScenePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                AssetDatabase.CopyAsset(SampleScenePath, ScenePath);
                AssetDatabase.Refresh();
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject oldRoot = GameObject.Find("MUSEUM");
            if (oldRoot != null) Object.DestroyImmediate(oldRoot);

            // Remove the demo content that came with the VR template. The XR rig stays.
            string[] legacyRoots = { "Interactables", "UI", "Environment", "Teleport Area Setup", "Lighting" };
            for (int i = 0; i < legacyRoots.Length; i++)
            {
                GameObject legacy = GameObject.Find(legacyRoots[i]);
                if (legacy != null) Object.DestroyImmediate(legacy);
            }

            GameObject rig = GameObject.Find("Complete XR Origin Set Up Variant");
            if (rig == null)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/VRTemplateAssets/Prefabs/Setup/Complete XR Origin Set Up Variant.prefab");
                if (prefab != null) rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            }
            if (rig == null)
            {
                Debug.LogError("[MuseumBuilder] XR Origin prefab not found in scene or assets.");
                return;
            }
            rig.transform.position = new Vector3(0f, 0f, -6.2f);
            rig.transform.rotation = Quaternion.identity;

            MuseumRoot = new GameObject("MUSEUM").transform;
            HallRoot = Child(MuseumRoot, "Hall");
            LightingRoot = Child(MuseumRoot, "Lighting");
            ExhibitRoot = Child(MuseumRoot, "Exhibits");
            GuideRoot = Child(MuseumRoot, "Guide");
            UIRoot = Child(MuseumRoot, "UI");
            ManagersRoot = Child(MuseumRoot, "Managers");

            GameObject hubSpawn = new GameObject("Spawn_Hub");
            hubSpawn.transform.SetParent(MuseumRoot, false);
            hubSpawn.transform.localPosition = new Vector3(0f, 0f, -6.2f);
            HubSpawn = hubSpawn.transform;

            SetupCamera();
            BuildHall(HallRoot);
            BuildExhibits(ExhibitRoot);
            BuildGuide(GuideRoot);
            BuildUI(UIRoot);
            BuildManagers(ManagersRoot, rig);
            WireEverything(rig);
            BuildLighting(LightingRoot);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AddSceneToBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Museum scene built: " + ScenePath);
        }

        [MenuItem("Museum/Add Portal Dioramas", priority = 3)]
        public static void AddPortalDioramas()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumBuilder] Stop Play mode first.");
                return;
            }

            Transform hall = GameObject.Find("MUSEUM/Hall") != null
                ? GameObject.Find("MUSEUM/Hall").transform
                : null;
            if (hall == null)
            {
                Debug.LogError("[MuseumBuilder] MUSEUM/Hall not found.");
                return;
            }

            bool hasOldWalls = hall.Find("Wall_Left") != null && hall.Find("Wall_Right") != null;
            bool hasNewWalls = hall.Find("Wall_Left_S") != null;
            if (!hasOldWalls && !hasNewWalls)
            {
                Debug.LogWarning("[MuseumBuilder] Side wall was removed by the user; not restoring it.");
                return;
            }

            string[] portalNames = { "Portal_Start", "Portal_Vostok", "Portal_SK1" };
            for (int i = 0; i < portalNames.Length; i++)
            {
                if (hall.Find(portalNames[i]) == null)
                {
                    Debug.LogWarning("[MuseumBuilder] Portal missing: " + portalNames[i] + ". Not adding dioramas.");
                    return;
                }
            }

            // Rebuild only our generated additions. User objects with other names are untouched.
            string[] generated =
            {
                "Diorama_Start", "Diorama_Vostok", "Diorama_SK1",
                "Wall_Left_S", "Wall_Left_M", "Wall_Left_N",
                "Wall_Right_S", "Wall_Right_N",
                "Lintel_Start", "Lintel_Vostok", "Lintel_SK1"
            };
            for (int i = 0; i < generated.Length; i++)
            {
                Transform t = hall.Find(generated[i]);
                if (t != null) Object.DestroyImmediate(t.gameObject);
            }
            if (hasOldWalls)
            {
                Object.DestroyImmediate(hall.Find("Wall_Left").gameObject);
                Object.DestroyImmediate(hall.Find("Wall_Right").gameObject);
            }

            for (int i = 0; i < portalNames.Length; i++)
            {
                Transform portal = hall.Find(portalNames[i]);
                Transform recess = portal.Find("Recess");
                if (recess != null) Object.DestroyImmediate(recess.gameObject);
                Transform preview = portal.Find("Preview");
                if (preview != null) Object.DestroyImmediate(preview.gameObject);
            }
            for (int i = 0; i < 3; i++)
            {
                GameObject previewCam = GameObject.Find("PortalPreviewCam_" + (i == 0 ? "Start" : i == 1 ? "Vostok" : "SK1"));
                if (previewCam != null) Object.DestroyImmediate(previewCam);
            }

            string[] ribNames = { "Rib_L_-1", "Rib_L_1", "Rib_R_-1" };
            for (int i = 0; i < ribNames.Length; i++)
            {
                Transform rib = hall.Find(ribNames[i]);
                if (rib != null) Object.DestroyImmediate(rib.gameObject);
            }

            CreateMaterials();
            Font = GetFont();
            BuildHubSideWalls(hall);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[MuseumBuilder] Portal dioramas added without rebuilding the scene.");
        }

        [MenuItem("Museum/Apply Museum Materials To FBX", priority = 2)]
        public static void ApplyMaterialsOnly()
        {
            SetupModelImporters();
            ApplyMaterialsToAllModels();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Materials applied to FBX instances in open scene.");
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets/_Project");
            EnsureFolder(MaterialsPath);
            EnsureFolder(FontFolder);
            EnsureFolder("Assets/Scenes/Museum");
            EnsureFolder("Assets/_Project/RenderTextures");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void CreateMaterials()
        {
            MFloor = Mat("M_Hall_Floor", new Color(0.035f, 0.033f, 0.030f), 0.05f, 0.42f);
            MWall = Mat("M_Hall_Wall", new Color(0.14f, 0.13f, 0.115f), 0.05f, 0.35f);
            MPanel = Mat("M_Hall_Panel", new Color(0.20f, 0.185f, 0.16f), 0.2f, 0.35f);
            MTrim = Mat("M_Hall_Trim", new Color(0.45f, 0.33f, 0.20f), 0.75f, 0.35f);
            MDark = Mat("M_Dark", new Color(0.028f, 0.026f, 0.022f), 0.2f, 0.4f);
            MWhite = Mat("M_White", new Color(0.82f, 0.78f, 0.68f), 0.05f, 0.5f);
            MHeatShield = Mat("M_HeatShield", new Color(0.17f, 0.16f, 0.14f), 0.3f, 0.55f);
            MSteel = Mat("M_Steel", new Color(0.38f, 0.39f, 0.38f), 0.85f, 0.32f);
            MCream = Mat("M_Room_Cream", new Color(0.48f, 0.44f, 0.36f), 0.05f, 0.55f);
            MOrange = Mat("M_Orange", new Color(0.66f, 0.38f, 0.16f), 0.15f, 0.48f, 0.12f);
            MRed = Mat("M_Red", new Color(0.38f, 0.10f, 0.05f), 0.1f, 0.4f, 0.1f);
            MCyan = Mat("M_Cyan", new Color(0.20f, 0.36f, 0.35f), 0.15f, 0.35f, 0.12f);
            MGold = Mat("M_Gold", new Color(0.55f, 0.40f, 0.18f), 0.85f, 0.32f);
            MGlass = Mat("M_Glass", new Color(0.02f, 0.08f, 0.12f), 0.3f, 0.12f, 0.05f);
            MButton = Mat("M_Button", new Color(0.22f, 0.25f, 0.22f), 0.1f, 0.4f, 0f);
            MFlame = Mat("M_Flame", new Color(1f, 0.28f, 0.03f), 0.0f, 0.2f, 4f);
            MHolo = Mat("M_Hologram", new Color(0.35f, 0.58f, 0.62f), 0.0f, 0.18f, 1.2f);
            MEarth = Mat("M_Earth", new Color(0.03f, 0.12f, 0.24f), 0.05f, 0.4f, 0.3f);
            MGreen = Mat("M_EarthLand", new Color(0.08f, 0.22f, 0.12f), 0.05f, 0.55f, 0.1f);
            MStar = Mat("M_Star", new Color(0.95f, 0.90f, 0.80f), 0f, 0.2f, 2f);
            MInterior = Mat("M_Interior", new Color(0.45f, 0.42f, 0.34f), 0.05f, 0.75f);
            MParticle = ParticleMat("M_Particle_Flame", new Color(1f, 0.32f, 0.02f), 4f);
            MFade = FadeMaterial("M_TeleportFade");
            CreateEarthHoloMaterials();
        }

        private static Material FadeMaterial(string name)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", (float)CullMode.Off);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 4000;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void CreateEarthHoloMaterials()
        {
            string texPath = "Assets/_Project/Art/Imported/Earth_emission.png";
            AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceSynchronousImport);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null)
            {
                TextureImporter ti = AssetImporter.GetAtPath(texPath) as TextureImporter;
                if (ti != null)
                {
                    ti.maxTextureSize = 2048;
                    ti.sRGBTexture = true;
                    ti.alphaIsTransparency = true;
                    ti.SaveAndReimport();
                    tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
                }
            }

            MEarthHolo = HoloMaterial("M_EarthHologram", tex, new Color(1f, 1f, 1f));
            MEarthHoloRays = HoloMaterial("M_EarthHologramRays", null, new Color(0.1f, 0.65f, 1f));
        }

        private static Material HoloMaterial(string name, Texture2D texture, Color color)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetTexture("_BaseMap", texture);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 2f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.One);
            mat.SetFloat("_DstBlend", (float)BlendMode.One);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", (float)CullMode.Off);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material ParticleMat(string name, Color color, float emission)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_Color", color);
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * emission);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material Mat(string name, Color color, float metallic, float smoothness, float emission = 0f)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Simple Lit");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_Color", color);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            if (emission > 0f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * emission);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.black);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static TMP_FontAsset GetFont()
        {
            if (Font != null) return Font;
            Font source = AssetDatabase.LoadAssetAtPath<Font>(FontSourcePath);
            if (source == null)
            {
                Debug.LogError("[MuseumBuilder] Inter-Regular.ttf not found at " + FontSourcePath);
                return TMP_Settings.defaultFontAsset;
            }

            string assetPath = FontFolder + "/Museum_Inter SDF.asset";
            TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (existing != null)
            {
                Font = existing;
                return Font;
            }

            TMP_FontAsset tmp = TMP_FontAsset.CreateFontAsset(
                source,
                90,
                9,
                GlyphRenderMode.SDFAA,
                2048,
                2048,
                AtlasPopulationMode.Dynamic,
                true);
            tmp.name = "Museum_Inter SDF";
            AssetDatabase.CreateAsset(tmp, assetPath);
            if (tmp.material != null && !AssetDatabase.Contains(tmp.material))
                AssetDatabase.AddObjectToAsset(tmp.material, tmp);
            if (tmp.atlasTextures != null)
            {
                for (int i = 0; i < tmp.atlasTextures.Length; i++)
                {
                    Texture2D tex = tmp.atlasTextures[i];
                    if (tex != null && !AssetDatabase.Contains(tex))
                        AssetDatabase.AddObjectToAsset(tex, tmp);
                }
            }
            tmp.TryAddCharacters("АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя0123456789 .,:;!?—–«»()/%+-");
            EditorUtility.SetDirty(tmp);
            AssetDatabase.SaveAssets();
            Font = tmp;
            return Font;
        }

        private static void ConfigureUrp()
        {
            ConfigureUrpAsset("Assets/Settings/Project Configuration/Performance URP Config.asset");
            ConfigureUrpAsset("Assets/Settings/Project Configuration/Quality URP Config.asset");
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadowDistance = 25f;
        }

        private static void ConfigureUrpAsset(string path)
        {
            UniversalRenderPipelineAsset asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (asset == null) return;
            SerializedObject so = new SerializedObject(asset);
            SetInt(so, "m_AdditionalLightsRenderingMode", 1);
            SetInt(so, "m_AdditionalLightsPerObjectLimit", 4);
            SetFloat(so, "m_ShadowDistance", 25f);
            SetInt(so, "m_MainLightShadowmapResolution", 2048);
            SetBool(so, "m_SupportsHDR", true);
            SetInt(so, "m_MSAA", 4);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void SetInt(SerializedObject so, string name, int value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.intValue = value;
        }

        private static void SetFloat(SerializedObject so, string name, float value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.floatValue = value;
        }

        private static void SetBool(SerializedObject so, string name, bool value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.boolValue = value;
        }

        private static void SetupModelImporters()
        {
            string[] paths =
            {
                "Assets/_Project/Art/Blender/SM_Vostok.fbx",
                "Assets/_Project/Art/Blender/SM_RD0109_Engine.fbx",
                "Assets/_Project/Art/Blender/SM_SK1.fbx",
                "Assets/_Project/Art/Blender/SM_Guide_Iskra.fbx"
            };
            for (int i = 0; i < paths.Length; i++)
            {
                // The SK-1 model is being edited by the user; do not reimport it.
                if (paths[i].EndsWith("SM_SK1.fbx")) continue;
                AssetDatabase.ImportAsset(paths[i], ImportAssetOptions.ForceSynchronousImport);
                ModelImporter importer = AssetImporter.GetAtPath(paths[i]) as ModelImporter;
                if (importer == null) continue;
                importer.globalScale = 1f;
                importer.importNormals = ModelImporterNormals.Import;
                importer.importTangents = ModelImporterTangents.CalculateMikk;
                importer.importAnimation = false;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.SaveAndReimport();
            }

            string[] externalPaths = { "Assets/_Project/Art/Imported/EarthGlobeHologram.fbx" };
            for (int i = 0; i < externalPaths.Length; i++)
            {
                AssetDatabase.ImportAsset(externalPaths[i], ImportAssetOptions.ForceSynchronousImport);
                ModelImporter importer = AssetImporter.GetAtPath(externalPaths[i]) as ModelImporter;
                if (importer == null) continue;
                importer.globalScale = 1f;
                importer.importNormals = ModelImporterNormals.Import;
                importer.importTangents = ModelImporterTangents.CalculateMikk;
                importer.importAnimation = false;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.SaveAndReimport();
            }
        }

        private static void ApplyMaterialsToAllModels()
        {
            GameObject[] all = Object.FindObjectsOfType<GameObject>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name.StartsWith("SM_") || all[i].name.StartsWith("INT_") || all[i].name.StartsWith("PIV_"))
                {
                    Renderer r = all[i].GetComponent<Renderer>();
                    if (r != null) ApplyMaterial(r);
                }
            }
        }

        public static GameObject ImportModel(string path, string name, Transform parent, Vector3 localPos, Quaternion localRot, float targetHeight)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError("[MuseumBuilder] Model not found: " + path);
                return null;
            }
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = name;
            instance.transform.SetParent(parent, false);
            instance.transform.localPosition = localPos;
            // The FBX importer puts a -90 deg X rotation on the model root to convert
            // Blender's Z-up scene to Unity's Y-up scene. Keep it and add our yaw.
            Quaternion importRotation = instance.transform.localRotation;
            instance.transform.localRotation = localRot * importRotation;
            ApplyMaterials(instance);

            Bounds b = GetBounds(instance);
            if (b.size.y > 0.01f && targetHeight > 0.01f)
            {
                float scale = targetHeight / b.size.y;
                if (scale < 0.8f || scale > 1.25f)
                {
                    instance.transform.localScale *= scale;
                    Debug.Log("[MuseumBuilder] " + name + " scaled by " + scale.ToString("0.000") + " (height " + b.size.y.ToString("0.000") + " -> " + targetHeight + ")");
                }
            }
            return instance;
        }

        private static void ApplyMaterials(GameObject instance)
        {
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++) ApplyMaterial(renderers[i]);
        }

        private static void ApplyMaterial(Renderer r)
        {
            Material mapped = MapMaterial(r.gameObject.name, r.sharedMaterial != null ? r.sharedMaterial.name : string.Empty);
            r.sharedMaterials = new Material[] { mapped };
        }

        private static Material MapMaterial(string objectName, string materialName)
        {
            string obj = objectName.ToLowerInvariant();
            string n = (objectName + " " + materialName).ToLowerInvariant();

            if (obj.Contains("earth") || obj.Contains("globe") || n.Contains("hologram")) return MHolo;

            if (obj.Contains("vostok"))
            {
                if (n.Contains("glass")) return MGlass;
                if (n.Contains("interior") || n.Contains("seat")) return MInterior;
                if (n.Contains("panel") || n.Contains("buttonbase")) return MDark;
                if (n.Contains("trim") || n.Contains("ring") || n.Contains("bolt") || n.Contains("antenna") || n.Contains("metal")) return MTrim;
                if (n.Contains("red") || n.Contains("button")) return MRed;
                if (n.Contains("body") || n.Contains("hatch") || n.Contains("heat")) return MHeatShield;
                return MHeatShield;
            }

            if (obj.Contains("rd0109") || obj.Contains("engine"))
            {
                if (n.Contains("glass")) return MGlass;
                if (n.Contains("nozzle") || n.Contains("dark")) return MDark;
                if (n.Contains("gasgenerator") || n.Contains("copper") || n.Contains("gold")) return MGold;
                if (n.Contains("red") || n.Contains("valve") || n.Contains("button") || n.Contains("light")) return MRed;
                if (n.Contains("pump") || n.Contains("chamber") || n.Contains("pipe") || n.Contains("body") || n.Contains("metal") || n.Contains("steel") || n.Contains("silver")) return MSteel;
                return MDark;
            }

            if (obj.Contains("sk1"))
            {
                if (n.Contains("glass") || n.Contains("visor")) return MGlass;
                if (n.Contains("red") || n.Contains("cccp") || n.Contains("needle")) return MRed;
                if (n.Contains("white") || n.Contains("helmet") || n.Contains("glove")) return MWhite;
                if (n.Contains("orange")) return MOrange;
                if (n.Contains("hose") || n.Contains("rubber")) return MDark;
                if (n.Contains("gold") || n.Contains("socket")) return MGold;
                if (n.Contains("platform") || n.Contains("stand") || n.Contains("metal") || n.Contains("gauge")) return MSteel;
                return MOrange;
            }

            if (obj.Contains("guide") || obj.Contains("iskra"))
            {
                if (n.Contains("gold")) return MGold;
                if (n.Contains("cyan") || n.Contains("halo") || n.Contains("collar") || n.Contains("core") || n.Contains("hand") || n.Contains("ring") || n.Contains("face")) return MHolo;
                return MWhite;
            }

            if (n.Contains("glass")) return MGlass;
            if (n.Contains("heatshield") || n.Contains("heat")) return MHeatShield;
            if (n.Contains("interior") || n.Contains("seat")) return MInterior;
            if (n.Contains("red") || n.Contains("button") || n.Contains("light")) return MRed;
            if (n.Contains("gold") || n.Contains("copper") || n.Contains("valve")) return MGold;
            if (n.Contains("orange")) return MOrange;
            if (n.Contains("white") || n.Contains("helmet") || n.Contains("cccp")) return MWhite;
            if (n.Contains("solar")) return MCyan;
            if (n.Contains("rubber") || n.Contains("hose")) return MDark;
            if (n.Contains("dark") || n.Contains("nozzle")) return MDark;
            if (n.Contains("holo") || n.Contains("cyan")) return MHolo;
            if (n.Contains("metal") || n.Contains("steel") || n.Contains("silver") || n.Contains("ring") || n.Contains("antenna") || n.Contains("trim")) return MTrim;
            return MPanel;
        }

        public static Bounds GetBounds(GameObject go)
        {
            Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
            bool has = false;
            Bounds b = new Bounds(go.transform.position, Vector3.zero);
            for (int i = 0; i < rs.Length; i++)
            {
                if (rs[i] == null) continue;
                if (!has) { b = rs[i].bounds; has = true; }
                else b.Encapsulate(rs[i].bounds);
            }
            return b;
        }

        private static void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                Camera[] cameras = Object.FindObjectsOfType<Camera>(true);
                if (cameras.Length > 0) cam = cameras[0];
            }
            if (cam == null) return;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.004f, 0.008f, 0.016f);
            cam.nearClipPlane = 0.04f;
            cam.farClipPlane = 80f;
        }

        private static void AddSceneToBuildSettings()
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        public static Transform Child(Transform parent, string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        public static GameObject Box(Transform parent, string name, Vector3 localPos, Vector3 size, Material mat, bool collider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider)
            {
                BoxCollider bc = go.GetComponent<BoxCollider>();
                if (bc != null) Object.DestroyImmediate(bc);
            }
            return go;
        }

        public static GameObject Cylinder(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat, bool collider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider)
            {
                CapsuleCollider cc = go.GetComponent<CapsuleCollider>();
                if (cc != null) Object.DestroyImmediate(cc);
            }
            return go;
        }

        public static GameObject Sphere(Transform parent, string name, Vector3 localPos, float diameter, Material mat, bool collider = false)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = Vector3.one * diameter;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider)
            {
                SphereCollider sc = go.GetComponent<SphereCollider>();
                if (sc != null) Object.DestroyImmediate(sc);
            }
            return go;
        }

        public static GameObject CreateCanvasRoot(Transform parent, string name, Vector3 localPos, Vector2 size, Quaternion localRot)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            go.transform.localScale = Vector3.one * 0.001f;
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            return go;
        }

        public static TextMeshProUGUI AddText(Transform canvas, string name, string text, Vector3 localPos, Vector2 size, float fontSize, Color color, TextAlignmentOptions alignment)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(canvas, false);
            go.transform.localPosition = localPos;
            // TMP's readable face is -Z; flip so all labels read from the viewer side.
            go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            go.transform.localScale = Vector3.one;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.font = Font != null ? Font : TMP_Settings.defaultFontAsset;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.text = text;
            tmp.raycastTarget = false;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;
            return tmp;
        }

        public static MuseumButton CreateButton(Transform parent, string name, Vector3 localPos, Quaternion localRot, Vector3 size, string label, MuseumAction action, Color color)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;
            root.transform.localRotation = localRot;
            BoxCollider col = root.AddComponent<BoxCollider>();
            col.size = size;
            XRSimpleInteractable xr = root.AddComponent<XRSimpleInteractable>();
            MuseumButton button = root.AddComponent<MuseumButton>();
            button.action = action;
            button.idleColor = color;
            button.hoverColor = Color.Lerp(color, Color.white, 0.55f);

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Visual";
            visual.transform.SetParent(root.transform, false);
            visual.transform.localScale = size;
            Renderer rend = visual.GetComponent<Renderer>();
            rend.sharedMaterial = MButton;
            button.buttonRenderer = rend;
            BoxCollider visualCol = visual.GetComponent<BoxCollider>();
            if (visualCol != null) Object.DestroyImmediate(visualCol);

            Transform canvas = CreateCanvasRoot(root.transform, "Label", new Vector3(0f, 0f, size.z * 0.5f + 0.002f), new Vector2(size.x * 900f, size.y * 900f), Quaternion.identity).transform;
            AddText(canvas, "Text", label, Vector3.zero, new Vector2(size.x * 900f, size.y * 900f), 26f, Color.white, TextAlignmentOptions.Center);

            return button;
        }

        public static Light AddSpot(Transform parent, string name, Vector3 pos, Vector3 target, Color color, float intensity, float range, float angle)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            Light light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.spotAngle = angle;
            light.shadows = LightShadows.Soft;
            Vector3 localTarget = parent.InverseTransformPoint(target);
            Vector3 dir = localTarget - pos;
            if (dir.sqrMagnitude > 0.001f) go.transform.localRotation = Quaternion.LookRotation(dir, Vector3.up);
            return light;
        }

        public static Light AddPoint(Transform parent, string name, Vector3 pos, Color color, float intensity, float range)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            Light light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            return light;
        }

        public static void SetLayerRecursively(GameObject go, int layer)
        {
            if (go == null) return;
            go.layer = layer;
            for (int i = 0; i < go.transform.childCount; i++) SetLayerRecursively(go.transform.GetChild(i).gameObject, layer);
        }
    }
}
