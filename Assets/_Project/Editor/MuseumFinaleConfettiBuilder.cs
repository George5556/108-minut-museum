using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static class MuseumFinaleConfettiBuilder
    {
        private const string MaterialPath = "Assets/_Project/Materials/M_Confetti.mat";

        [MenuItem("Museum/Fix Finale Confetti", priority = 23)]
        public static void FixFinale()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumConfetti] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MuseumBuilder.ScenePath) == null)
                {
                    Debug.LogError("[MuseumConfetti] Museum scene not found.");
                    return;
                }
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            Material material = EnsureMaterial();
            if (material == null) return;

            FinaleController finale = Object.FindObjectOfType<FinaleController>();
            if (finale == null)
            {
                Debug.LogError("[MuseumConfetti] FinaleController not found.");
                return;
            }

            Transform root = FindDeep("FinaleConfetti");
            if (root == null)
            {
                GameObject rootObject = new GameObject("FinaleConfetti");
                rootObject.transform.position = new Vector3(0f, 6.15f, 4.4f);
                root = rootObject.transform;
            }

            ParticleSystem rain = root.GetComponent<ParticleSystem>();
            if (rain == null) rain = root.gameObject.AddComponent<ParticleSystem>();
            ConfigureRain(rain, material, new Color(0.93f, 0.86f, 0.70f));

            ConfigureBurst(root, "ConfettiBurst_Left", new Vector3(-3.1f, 5.35f, 4.2f),
                new Vector3(-25f, 28f, 0f), material, new Color(0.72f, 0.25f, 0.19f));
            ConfigureBurst(root, "ConfettiBurst_Right", new Vector3(3.1f, 5.35f, 4.2f),
                new Vector3(-25f, -28f, 0f), material, new Color(0.58f, 0.52f, 0.32f));

            finale.confetti = rain;

            if (finale.finalPanel != null)
            {
                finale.finalPanel.SetActive(false);
                if (finale.finalText != null) finale.finalText.text = "";
            }

            EditorUtility.SetDirty(finale);
            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumConfetti] Confetti bursts added; completion panel stays hidden.");
        }

        private static void ConfigureRain(ParticleSystem system, Material material, Color color)
        {
            var main = system.main;
            main.duration = 1.6f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 6.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 2.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.075f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(color);
            main.gravityModifier = 0.55f;
            main.maxParticles = 700;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = system.emission;
            emission.rateOverTime = 70f;
            emission.SetBursts(new ParticleSystem.Burst[0]);

            var shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(5.5f, 0.1f, 2.2f);

            var rotation = system.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-220f, 220f);

            ConfigureRenderer(system, material);
        }

        private static void ConfigureBurst(Transform parent, string name, Vector3 localPosition,
            Vector3 localEuler, Material material, Color color)
        {
            Transform existing = parent.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.Euler(localEuler);

            ParticleSystem system = go.GetComponent<ParticleSystem>();
            if (system == null) system = go.AddComponent<ParticleSystem>();

            var main = system.main;
            main.duration = 0.25f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3.4f, 5.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3.2f, 6.0f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.08f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(color);
            main.gravityModifier = 0.55f;
            main.maxParticles = 400;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = system.emission;
            emission.rateOverTime = 360f;
            emission.SetBursts(new ParticleSystem.Burst[0]);

            var shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 38f;
            shape.radius = 0.18f;

            var rotation = system.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-220f, 220f);

            ConfigureRenderer(system, material);
        }

        private static void ConfigureRenderer(ParticleSystem system, Material material)
        {
            ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.material = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortMode = ParticleSystemSortMode.None;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static Material EnsureMaterial()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                if (!AssetDatabase.CopyAsset("Assets/_Project/Materials/M_Particle_Vapor.mat", MaterialPath))
                {
                    Debug.LogError("[MuseumConfetti] Could not create confetti material.");
                    return null;
                }
                material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            }

            if (material == null) return null;
            Texture2D square = EnsureSquareTexture();
            if (square != null) material.SetTexture("_BaseMap", square);
            material.SetColor("_BaseColor", Color.white);
            material.SetColor("_Color", Color.white);
            material.SetColor("_EmissionColor", Color.black);
            material.SetFloat("_Surface", 0f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", 1f);
            material.SetFloat("_DstBlend", 0f);
            material.SetFloat("_ZWrite", 1f);
            material.SetFloat("_Cull", 2f);
            material.SetFloat("_ColorMode", 0f);
            material.renderQueue = 2000;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Texture2D EnsureSquareTexture()
        {
            const string path = "Assets/_Project/Materials/M_Confetti_Quad.png";
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture != null) return texture;

            Texture2D generated = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[64];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
            generated.SetPixels32(pixels);
            generated.Apply();
            File.WriteAllBytes(path, generated.EncodeToPNG());
            Object.DestroyImmediate(generated);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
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
