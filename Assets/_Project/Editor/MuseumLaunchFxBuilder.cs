using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static class MuseumLaunchFxBuilder
    {
        private const string MaterialsPath = "Assets/_Project/Materials";

        [MenuItem("Museum/Build Launch Particles", priority = 26)]
        public static void BuildLaunchFx()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumLaunchFx] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MuseumBuilder.ScenePath) == null)
                {
                    Debug.LogError("[MuseumLaunchFx] Museum scene not found.");
                    return;
                }
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            FinaleController finale = Object.FindObjectOfType<FinaleController>();
            Transform rocket = finale != null && finale.rocket != null
                ? finale.rocket
                : FindDeep("LaunchRocketOutside");
            if (rocket == null)
            {
                Debug.LogError("[MuseumLaunchFx] LaunchRocketOutside not found.");
                return;
            }
            Material flameMat = EnsureFlameMaterial();
            Material smokeMat = EnsureSmokeMaterial();
            if (flameMat == null || smokeMat == null)
            {
                Debug.LogError("[MuseumLaunchFx] Particle materials missing.");
                return;
            }

            // Remove the old one-shot flame; it stays at the launch point while
            // the rocket climbs, which reads as a small puff, not an engine.
            Transform oldFlame = rocket.Find("LaunchFlameOutside");
            if (oldFlame != null) Object.DestroyImmediate(oldFlame.gameObject);
            Transform oldEngine = rocket.Find("LaunchEngineFx");
            if (oldEngine != null) Object.DestroyImmediate(oldEngine.gameObject);

            Transform oldPad = rocket.parent != null ? rocket.parent.Find("LaunchPadFx") : null;
            if (oldPad != null) Object.DestroyImmediate(oldPad.gameObject);

            // Engine group follows the rocket. Root = hot core; children add the
            // outer flame, sparks and a world-space smoke trail.
            GameObject engineRoot = new GameObject("LaunchEngineFx");
            engineRoot.transform.SetParent(rocket, false);
            engineRoot.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            engineRoot.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            ParticleSystem core = AddSystem(engineRoot.transform, "FlameCore", flameMat,
                5f, 0.22f, 0.40f, 9f, 13f, 0.09f, 0.17f, 0f, 420,
                ParticleSystemSimulationSpace.Local, 240f, 7f, 0.07f,
                new Color(2.4f, 2.1f, 1.35f), new Color(2.2f, 1.2f, 0.30f), true);
            ConfigureFlameColor(core);
            ConfigureJet(core, 0.09f, 1.5f);

            ParticleSystem outer = AddSystem(core.transform, "FlameOuter", flameMat,
                5f, 0.42f, 0.75f, 6f, 9.5f, 0.18f, 0.36f, 0f, 320,
                ParticleSystemSimulationSpace.Local, 100f, 16f, 0.11f,
                new Color(1.8f, 0.85f, 0.20f), new Color(1.4f, 0.32f, 0.05f), true);
            ConfigureFlameColor(outer);
            ConfigureJet(outer, 0.12f, 1.8f);

            ParticleSystem sparks = AddSystem(core.transform, "Sparks", flameMat,
                5f, 0.55f, 1.25f, 6f, 11f, 0.02f, 0.05f, 0.9f, 260,
                ParticleSystemSimulationSpace.World, 65f, 22f, 0.10f,
                new Color(1f, 0.92f, 0.55f), new Color(1f, 0.25f, 0.03f), false);
            ConfigureSparkColor(sparks);

            ParticleSystem trail = AddSystem(core.transform, "SmokeTrail", smokeMat,
                5f, 2.2f, 4.2f, 1.2f, 2.8f, 0.40f, 0.90f, -0.03f, 220,
                ParticleSystemSimulationSpace.World, 26f, 24f, 0.15f,
                new Color(0.48f, 0.44f, 0.39f, 1f), new Color(0.32f, 0.30f, 0.28f, 1f), false);
            ConfigureSmokeColor(trail);

            // Pad smoke stays at the launch point and rolls up into the window.
            GameObject padRoot = new GameObject("LaunchPadFx");
            padRoot.transform.SetParent(rocket.parent, false);
            padRoot.transform.localPosition = new Vector3(-1.8f, -2.3f, 10.5f);
            padRoot.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

            ParticleSystem pad = AddSystem(padRoot.transform, "PadSmoke", smokeMat,
                2.6f, 3.5f, 6.0f, 1.0f, 2.6f, 0.80f, 1.80f, -0.04f, 180,
                ParticleSystemSimulationSpace.World, 42f, 38f, 0.45f,
                new Color(0.52f, 0.48f, 0.43f, 0.95f), new Color(0.35f, 0.33f, 0.30f, 0.95f), false);
            ConfigureSmokeColor(pad);

            ParticleSystem dust = AddSystem(pad.transform, "PadDust", smokeMat,
                1.0f, 1.2f, 2.4f, 3.0f, 5.5f, 0.35f, 0.8f, 0.25f, 120,
                ParticleSystemSimulationSpace.World, 0f, 55f, 0.55f,
                new Color(0.55f, 0.47f, 0.37f, 0.85f), new Color(0.38f, 0.32f, 0.26f, 0.85f), false);
            dust.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, new ParticleSystem.MinMaxCurve(70f)) });
            ConfigureSmokeColor(dust);

            if (finale != null)
            {
                finale.launchFx = core;
                finale.launchSmoke = pad;
                EditorUtility.SetDirty(finale);
            }

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumLaunchFx] Continuous flame, sparks, trail and pad smoke added.");
        }

        private static ParticleSystem AddSystem(Transform parent, string name, Material material,
            float duration, float lifeMin, float lifeMax, float speedMin, float speedMax,
            float sizeMin, float sizeMax, float gravity, int max, ParticleSystemSimulationSpace space,
            float rate, float coneAngle, float radius, Color colorA, Color colorB, bool local)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            ParticleSystem ps = go.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.duration = duration;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
            main.gravityModifier = gravity;
            main.maxParticles = max;
            main.simulationSpace = space;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = rate;
            emission.SetBursts(new ParticleSystem.Burst[0]);

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = coneAngle;
            shape.radius = radius;

            var rotation = ps.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-140f, 140f);

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortMode = ParticleSystemSortMode.None;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return ps;
        }

        private static void ConfigureFlameColor(ParticleSystem ps)
        {
            var color = ps.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1f, 0.94f, 0.55f), 0f),
                    new GradientColorKey(new Color(1f, 0.45f, 0.08f), 0.55f),
                    new GradientColorKey(new Color(0.45f, 0.04f, 0.01f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(1f, 0.08f),
                    new GradientAlphaKey(0.7f, 0.6f),
                    new GradientAlphaKey(0f, 1f)
                });
            color.color = new ParticleSystem.MinMaxGradient(gradient);
        }

        private static void ConfigureJet(ParticleSystem ps, float velocityScale, float lengthScale)
        {
            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = velocityScale;
            renderer.lengthScale = lengthScale;

            var rotation = ps.rotationOverLifetime;
            rotation.enabled = false;
        }

        private static void ConfigureSparkColor(ParticleSystem ps)
        {
            var color = ps.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(new Color(1f, 0.9f, 0.5f), 0f), new GradientColorKey(new Color(1f, 0.25f, 0.03f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);
        }

        private static void ConfigureSmokeColor(ParticleSystem ps)
        {
            var color = ps.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(new Color(0.42f, 0.39f, 0.35f), 0f), new GradientColorKey(new Color(0.24f, 0.22f, 0.20f), 1f) },
                new[] { new GradientAlphaKey(0.38f, 0f), new GradientAlphaKey(0.16f, 0.45f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);
        }

        private static Texture2D EnsureParticleTexture(string name, bool softEdge)
        {
            string path = MaterialsPath + "/" + name + ".png";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.mipmapEnabled = true;
                importer.anisoLevel = 2;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                if (softEdge) importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material EnsureFlameMaterial()
        {
            string path = MaterialsPath + "/M_LaunchFlame.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                if (!AssetDatabase.CopyAsset(MaterialsPath + "/M_Particle_Vapor.mat", path)) return null;
                material = AssetDatabase.LoadAssetAtPath<Material>(path);
            }
            if (material == null) return null;

            material.SetTexture("_BaseMap", EnsureParticleTexture("M_ParticleSoft", true));
            material.SetColor("_BaseColor", Color.white);
            material.SetColor("_Color", Color.white);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 2f);
            material.SetFloat("_SrcBlend", 5f);
            material.SetFloat("_DstBlend", 1f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", 2f);
            material.SetFloat("_ColorMode", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = 3000;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material EnsureSmokeMaterial()
        {
            string path = MaterialsPath + "/M_LaunchSmoke.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                if (!AssetDatabase.CopyAsset(MaterialsPath + "/M_Particle_Vapor.mat", path)) return null;
                material = AssetDatabase.LoadAssetAtPath<Material>(path);
            }
            if (material == null) return null;

            material.SetTexture("_BaseMap", EnsureParticleTexture("M_ParticleSmoke", false));
            material.SetColor("_BaseColor", Color.white);
            material.SetColor("_Color", Color.white);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", 5f);
            material.SetFloat("_DstBlend", 10f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", 2f);
            material.SetFloat("_ColorMode", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = 3000;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material LoadMaterial(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/" + name + ".mat");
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
