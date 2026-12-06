using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static partial class MuseumBuilder
    {
        [MenuItem("Museum/Add Exhibit Feedback", priority = 12)]
        public static void AddExhibitFeedback()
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

            EngineExhibit engine = Object.FindObjectOfType<EngineExhibit>();
            Sk1Exhibit sk1 = Object.FindObjectOfType<Sk1Exhibit>();

            if (engine != null) AddEngineFeedback(engine);
            if (sk1 != null) AddSk1Feedback(sk1);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBuilder] Exhibit feedback added: purge vapor, valve wheel, suit hose puff, helmet ring and visor light.");
        }

        private static void AddEngineFeedback(EngineExhibit engine)
        {
            Transform exhibit = engine.transform;
            Transform old = exhibit.Find("EngineFeedback");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject root = new GameObject("EngineFeedback");
            root.transform.SetParent(exhibit, false);

            ParticleSystem vapor = CreateVapor(root.transform, "PurgeVapor",
                new Vector3(0f, 1.15f, 0f), 1.5f, 0.35f, 0.08f, 0.20f, 60, 0.14f);
            Light purgeLight = AddPoint(root.transform, "PurgeLight",
                new Vector3(0f, 1.0f, 0f), new Color(0.80f, 0.90f, 1f), 0f, 4f);
            purgeLight.enabled = false;

            Transform valve = MuseumUtil.FindDeep(exhibit, "PIV_RD0109_Valve");
            if (valve == null) valve = MuseumUtil.FindDeep(exhibit, "INT_RD0109_ValveWheel");

            engine.purgeFx = vapor;
            engine.purgeLight = purgeLight;
            engine.valveWheel = valve;
        }

        private static void AddSk1Feedback(Sk1Exhibit sk1)
        {
            Transform exhibit = sk1.transform;
            Transform old = exhibit.Find("SuitFeedback");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            GameObject root = new GameObject("SuitFeedback");
            root.transform.SetParent(exhibit, false);

            bool gagarinSuit = MuseumUtil.FindDeep(exhibit, "Helmet_Glass") != null;
            Vector3 puffPos;
            if (gagarinSuit)
            {
                puffPos = new Vector3(0.22f, 1.48f, -0.24f);
            }
            else
            {
                Transform socket = MuseumUtil.FindDeep(exhibit, "SM_SK1_Socket");
                puffPos = socket != null
                    ? exhibit.InverseTransformPoint(socket.position)
                    : new Vector3(0f, 1.05f, -0.16f);
            }

            ParticleSystem puff = CreateVapor(root.transform, "HosePuff", puffPos,
                0.9f, 0.12f, 0.035f, 0.09f, 24, 0.10f);
            sk1.hosePuff = puff;

            if (gagarinSuit)
            {
                // The Gagarin visor fogs through its own glass shader. A blue point
                // light in front of the helmet would blow the fog out, so the old
                // stylised glow stays unused.
                sk1.visorGlow = null;
                Transform glass = MuseumUtil.FindDeep(exhibit, "Helmet_Glass");
                if (glass != null && sk1.visorGlass == null)
                    sk1.visorGlass = glass.GetComponent<Renderer>();
                sk1.helmetRing = MuseumUtil.FindDeep(exhibit, "NeckRing");
                sk1.torso = MuseumUtil.FindDeep(exhibit, "Torso");
                return;
            }

            Transform helmet = MuseumUtil.FindDeep(exhibit, "SM_SK1_Helmet");
            Vector3 glowPos = helmet != null
                ? exhibit.InverseTransformPoint(helmet.position) + new Vector3(0f, 0.02f, -0.18f)
                : new Vector3(0f, 1.70f, -0.18f);
            Light visorGlow = AddPoint(root.transform, "VisorGlow", glowPos,
                new Color(0.58f, 0.78f, 1f), 0f, 1.6f);
            visorGlow.enabled = false;

            sk1.visorGlow = visorGlow;
            sk1.helmetRing = MuseumUtil.FindDeep(exhibit, "SM_SK1_HelmetRing");
            sk1.torso = MuseumUtil.FindDeep(exhibit, "SM_SK1_Torso");
        }

        private static ParticleSystem CreateVapor(Transform parent, string name, Vector3 localPos,
            float lifetime, float speed, float sizeMin, float sizeMax, short burst, float radius)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.82f, 0.90f, 1f, 0.75f),
                new Color(0.62f, 0.76f, 0.92f, 0.55f));
            main.maxParticles = 140;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.02f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, burst) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.88f, 0.94f, 1f), 0f),
                    new GradientColorKey(new Color(0.70f, 0.82f, 0.95f), 0.6f),
                    new GradientColorKey(new Color(0.55f, 0.66f, 0.78f), 1f)
                },
                new[] { new GradientAlphaKey(0.7f, 0f), new GradientAlphaKey(0.45f, 0.55f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.6f, 1f, 1.5f));

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = ParticleMat("M_Particle_Vapor", new Color(0.82f, 0.90f, 1f), 0.5f);
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return ps;
        }
    }
}
