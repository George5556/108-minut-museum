using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static class MuseumLightingPolish
    {
        private const string VolumePath = "Assets/_Project/Settings/MuseumPost.asset";
        private const string LightingPath = "Assets/Scenes/Museum/MuseumLighting.lighting";

        [MenuItem("Museum/Polish Lighting", priority = 28)]
        public static void Polish()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumLighting] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            int removed = RemovePrefabInteriorLights();
            int demoted = LimitShadows();
            TuneRoomFills();
            ConfigurePipeline();
            WarmMaterials();
            AddGlobalVolume();
            EnableCameraPost();
            MarkArchitectureStatic();
            CreateLightingSettings();

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumLighting] Removed " + removed + " prefab interior lights; " +
                      demoted + " shadow casters left. Volume, warm palette and static flags applied.");
        }

        private static int RemovePrefabInteriorLights()
        {
            int removed = 0;
            foreach (Light light in Object.FindObjectsOfType<Light>(true))
            {
                string path = PathOf(light.transform);
                bool cutaway = path.Contains("Vostok_Cutaway");
                bool inAssembly = path.Contains("AssemblyStand") || path.Contains("Display_");
                bool inLaunch = path.Contains("LaunchRocketOutside");
                bool interior = light.name == "Cabin Light" || light.name == "Tank Light" ||
                                light.name == "Engine Light" || light.name == "Service Light" ||
                                light.name == "Chamber Light";

                if (cutaway && (inAssembly || inLaunch) && interior)
                {
                    UniversalAdditionalLightData data = light.GetComponent<UniversalAdditionalLightData>();
                    if (data != null) Object.DestroyImmediate(data);
                    Object.DestroyImmediate(light);
                    removed++;
                }
            }
            return removed;
        }

        private static int LimitShadows()
        {
            int left = 0;
            foreach (Light light in Object.FindObjectsOfType<Light>(true))
            {
                string n = light.name;
                bool keep = n == "RoomSpot" || n == "GuideKey" || n == "StandSpot" ||
                            n == "StandFront" || n == "CeilingRocketLight";
                light.shadows = keep ? LightShadows.Soft : LightShadows.None;
                if (n == "StandSpot") light.intensity = 20f;
                if (n == "StandFront") light.intensity = 12f;
                if (keep) left++;
            }
            return left;
        }

        private static void TuneRoomFills()
        {
            foreach (Light light in Object.FindObjectsOfType<Light>(true))
            {
                if (light.name == "RoomFill")
                {
                    light.intensity = 4.0f;
                    light.range = 9f;
                }
                else if (light.name == "RoomCenterLight")
                {
                    light.intensity = 3.2f;
                    light.range = 8f;
                }
                else if (light.name == "RoomRim")
                {
                    light.intensity = 1.1f;
                    light.range = 5f;
                    light.color = new Color(0.72f, 0.78f, 0.90f);
                }
            }
        }

        private static void ConfigurePipeline()
        {
            UniversalRenderPipelineAsset asset =
                GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (asset == null)
            {
                Debug.LogWarning("[MuseumLighting] URP asset not found.");
                return;
            }

            SerializedObject so = new SerializedObject(asset);
            SerializedProperty limit = so.FindProperty("m_AdditionalLightsPerObjectLimit");
            if (limit != null) limit.intValue = 6;
            SerializedProperty shadows = so.FindProperty("m_AdditionalLightShadowsSupported");
            if (shadows != null) shadows.boolValue = true;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(asset);
        }

        private static void WarmMaterials()
        {
            RenderSettings.ambientIntensity = 1.0f;
            SetColor("M_Hall_Floor", new Color(0.130f, 0.110f, 0.090f), 0.34f);
            SetColor("M_Hall_Wall", new Color(0.205f, 0.180f, 0.150f), 0.32f);
            SetColor("M_Hub_Ceiling", new Color(0.085f, 0.072f, 0.060f), 0.22f);
            SetColor("M_Hub_Plaster", new Color(0.480f, 0.410f, 0.330f), 0.22f);
            SetColor("M_Hub_Plaster_Light", new Color(0.580f, 0.500f, 0.400f), 0.20f);
            SetColor("M_Hub_Floor", new Color(0.320f, 0.290f, 0.245f), 0.34f);
            SetColor("M_WhitePaint", new Color(0.780f, 0.750f, 0.680f), 0.32f);
            SetColor("Suit_Orange", new Color(0.380f, 0.170f, 0.050f), 0.28f);
            SetColor("Suit_White", new Color(0.700f, 0.680f, 0.620f), 0.35f);
            SetColor("Suit_WhiteDark", new Color(0.580f, 0.560f, 0.500f), 0.35f);
            SetColor("Metal", new Color(0.550f, 0.550f, 0.530f), 0.55f);
            SetColor("Skin", new Color(0.720f, 0.580f, 0.480f), 0.45f);
        }

        private static void SetColor(string name, Color color, float smoothness)
        {
            string[] guids = AssetDatabase.FindAssets(name + " t:Material");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith("/" + name + ".mat")) continue;
                Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null) continue;
                material.SetColor("_BaseColor", color);
                material.SetFloat("_Smoothness", smoothness);
                EditorUtility.SetDirty(material);
            }
        }

        private static void AddGlobalVolume()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Settings"))
                AssetDatabase.CreateFolder("Assets/_Project", "Settings");

            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VolumePath);
            }

            Tonemapping tonemapping = EnsureProfileComponent<Tonemapping>(profile);
            tonemapping.mode.Override(TonemappingMode.ACES);

            ColorAdjustments color = EnsureProfileComponent<ColorAdjustments>(profile);
            color.postExposure.Override(0.15f);
            color.contrast.Override(12f);
            color.saturation.Override(4f);
            color.colorFilter.Override(new Color(1f, 0.96f, 0.90f));

            Bloom bloom = EnsureProfileComponent<Bloom>(profile);
            bloom.threshold.Override(0.95f);
            bloom.intensity.Override(0.18f);
            bloom.scatter.Override(0.62f);

            Vignette vignette = EnsureProfileComponent<Vignette>(profile);
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.35f);

            LiftGammaGain lift = EnsureProfileComponent<LiftGammaGain>(profile);
            lift.lift.Override(new Vector4(0.015f, 0.008f, 0.0f, 0f));
            lift.gamma.Override(new Vector4(1.0f, 0.99f, 0.965f, 1f));
            lift.gain.Override(new Vector4(1.02f, 1.0f, 0.96f, 1f));

            EditorUtility.SetDirty(profile);

            Transform managers = FindDeep("Managers");
            Transform parent = managers != null ? managers : null;
            GameObject existing = GameObject.Find("MuseumPostVolume");
            GameObject go = existing != null ? existing : new GameObject("MuseumPostVolume");
            if (parent != null) go.transform.SetParent(parent, false);

            Volume volume = go.GetComponent<Volume>();
            if (volume == null) volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            volume.sharedProfile = profile;
        }

        private static T EnsureProfileComponent<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T existing)) return existing;
            T component = profile.Add<T>();
            if (!AssetDatabase.IsSubAsset(component))
                AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        private static void EnableCameraPost()
        {
            foreach (Camera camera in Object.FindObjectsOfType<Camera>(true))
            {
                if (!camera.CompareTag("MainCamera")) continue;
                UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
                data.renderPostProcessing = true;
                data.dithering = true;
                data.stopNaN = true;
                EditorUtility.SetDirty(data);
            }
        }

        private static void MarkArchitectureStatic()
        {
            string[] keys =
            {
                "Wall", "Floor", "Ceiling", "Beam", "Column", "Trim", "Plinth", "Podium",
                "Bench", "Desk", "Case", "Frame", "Panel", "Plaster", "Skirting", "Rail",
                "Step", "Stair", "DoorFrame", "Arch", "Shelf", "Vitrine", "Cabinet", "Table"
            };

            StaticEditorFlags flags = StaticEditorFlags.BatchingStatic |
                                      StaticEditorFlags.ContributeGI |
                                      StaticEditorFlags.OccluderStatic |
                                      StaticEditorFlags.OccludeeStatic |
                                      StaticEditorFlags.ReflectionProbeStatic;

            int marked = 0;
            foreach (Renderer renderer in Object.FindObjectsOfType<Renderer>(true))
            {
                GameObject go = renderer.gameObject;
                if (go.GetComponent<XRGrabInteractable>() != null) continue;
                if (go.GetComponent<Animator>() != null) continue;
                if (go.GetComponent<Rigidbody>() != null) continue;
                if (go.GetComponent<ParticleSystem>() != null) continue;
                if (go.GetComponent<Canvas>() != null) continue;

                string n = go.name;
                bool match = false;
                for (int i = 0; i < keys.Length; i++)
                {
                    if (n.IndexOf(keys[i], System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        match = true;
                        break;
                    }
                }
                if (!match) continue;

                GameObjectUtility.SetStaticEditorFlags(go, flags);
                marked++;
            }
            Debug.Log("[MuseumLighting] Static architecture objects: " + marked);
        }

        private static void CreateLightingSettings()
        {
            Lightmapping.Clear();
            LightingSettings settings = AssetDatabase.LoadAssetAtPath<LightingSettings>(LightingPath);
            if (settings == null)
            {
                settings = new LightingSettings { name = "MuseumLighting" };
                AssetDatabase.CreateAsset(settings, LightingPath);
            }

            settings.bakedGI = true;
            settings.realtimeGI = false;
            settings.autoGenerate = false;
            settings.lightmapMaxSize = 1024;
            settings.lightmapResolution = 10f;
            settings.directSampleCount = 16;
            settings.indirectSampleCount = 32;
            settings.environmentSampleCount = 16;
            Lightmapping.lightingSettings = settings;
            EditorUtility.SetDirty(settings);
        }

        private static string PathOf(Transform transform)
        {
            string path = transform.name;
            Transform parent = transform.parent;
            while (parent != null)
            {
                path = parent.name + "/" + path;
                parent = parent.parent;
            }
            return path;
        }

        private static Transform FindDeep(string name)
        {
            foreach (Transform transform in Object.FindObjectsOfType<Transform>(true))
            {
                if (transform.name == name) return transform;
            }
            return null;
        }
    }
}
