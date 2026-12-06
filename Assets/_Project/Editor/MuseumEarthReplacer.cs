using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static class MuseumEarthReplacer
    {
        private const string ModelPath = "Assets/_Project/Art/Earth/earth_lowpoly.fbx";
        private const string TexturePath = "Assets/_Project/Art/Earth/earth_flat.png";
        private const string MaterialsPath = "Assets/_Project/Materials";
        private const float ModelDiameter = 1.44f;

        [MenuItem("Museum/Replace Earth Models", priority = 27)]
        public static void ReplaceEarthModels()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumEarth] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MuseumBuilder.ScenePath) == null)
                {
                    Debug.LogError("[MuseumEarth] Museum scene not found.");
                    return;
                }
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
            if (model == null || texture == null)
            {
                Debug.LogError("[MuseumEarth] Model or texture missing.");
                return;
            }

            Material earth = EnsureEarthMaterial(texture);
            Material atmosphere = EnsureAtmosphereMaterial();
            if (earth == null || atmosphere == null)
            {
                Debug.LogError("[MuseumEarth] Materials could not be created.");
                return;
            }

            Transform system = FindDeep("EarthSystem");
            if (system != null)
            {
                Transform old = system.Find("Earth");
                if (old != null)
                {
                    Bounds oldBounds = BoundsOf(old.gameObject);
                    Vector3 center = oldBounds.center;
                    // Keep the original window Earth size on every rerun.
                    const float diameter = 4.4f;

                    Object.DestroyImmediate(old.gameObject);
                    foreach (string name in new[] { "Earth_Land_1", "Earth_Land_2", "Earth_Land_3", "CloudDrift" })
                    {
                        Transform sibling = system.Find(name);
                        if (sibling != null) Object.DestroyImmediate(sibling.gameObject);
                    }

                    GameObject globe = PlaceGlobe(model, system, center, diameter, earth, atmosphere);
                    globe.name = "Earth";
                    Debug.Log("[MuseumEarth] Window Earth replaced at " + center + " diameter " + diameter.ToString("F2"));
                }
            }
            else
            {
                Debug.LogWarning("[MuseumEarth] EarthSystem not found.");
            }

            GameObject orreryObject = GameObject.Find("MUSEUM/Hall/SolarSystemHologram/Orrery/Orbit_Earth/Earth");
            if (orreryObject != null)
            {
                Transform orrery = orreryObject.transform;
                Bounds oldBounds = BoundsOf(orreryObject);
                Vector3 center = oldBounds.center;
                // The original 1 m sphere at scale 0.1 sat under a 1.585x orrery
                // parent, so the intended globe was 0.158 m across. Do not inherit
                // the size of an already replaced globe on reruns.
                const float diameter = 0.158f;

                Transform parent = orrery.parent;
                Object.DestroyImmediate(orreryObject);
                GameObject globe = PlaceGlobe(model, parent, center, diameter, earth, atmosphere);
                globe.name = "Earth";
                Debug.Log("[MuseumEarth] Orrery Earth replaced at " + center + " diameter " + diameter.ToString("F3"));
            }
            else
            {
                Debug.LogWarning("[MuseumEarth] Orrery Earth not found; window Earth only.");
            }

            GameObject orbitGlobe = GameObject.Find("MUSEUM/Exhibits/Room_Vostok/Vostok_Orbit/Globe");
            if (orbitGlobe != null)
            {
                Vector3 center = BoundsOf(orbitGlobe).center;
                Transform parent = orbitGlobe.transform.parent;
                const float diameter = 0.46f;

                Object.DestroyImmediate(orbitGlobe);
                foreach (string name in new[] { "Land1", "Land2" })
                {
                    Transform land = parent.Find(name);
                    if (land != null) Object.DestroyImmediate(land.gameObject);
                }

                GameObject globe = PlaceGlobe(model, parent, center, diameter, earth, atmosphere);
                globe.name = "Globe";
                // Face Africa and Europe toward the hall instead of the Pacific.
                globe.transform.localRotation = Quaternion.Euler(0f, 120f, 0f);
                Debug.Log("[MuseumEarth] Vostok orbit globe replaced at " + center + " diameter " + diameter.ToString("F2"));
            }
            else
            {
                Debug.LogWarning("[MuseumEarth] Vostok orbit globe not found.");
            }

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumEarth] Earth models replaced.");
        }

        private static GameObject PlaceGlobe(GameObject model, Transform parent, Vector3 center,
            float diameter, Material earth, Material atmosphere)
        {
            GameObject globe = Object.Instantiate(model, parent);
            Vector3 parentScale = parent.lossyScale;
            float parentMax = Mathf.Max(Mathf.Abs(parentScale.x),
                Mathf.Max(Mathf.Abs(parentScale.y), Mathf.Abs(parentScale.z)));
            float localScale = diameter / (ModelDiameter * Mathf.Max(0.0001f, parentMax));
            globe.transform.localScale = Vector3.one * localScale;
            globe.transform.localRotation = Quaternion.identity;

            Renderer body = globe.GetComponentsInChildren<Renderer>(true)
                .FirstOrDefault(r => r.name == "Earth");
            if (body != null)
            {
                Vector3 delta = center - body.bounds.center;
                globe.transform.position += delta;
            }

            foreach (Renderer renderer in globe.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer.name == "Earth") renderer.sharedMaterial = earth;
                else if (renderer.name == "Atmosphere") renderer.sharedMaterial = atmosphere;
            }
            return globe;
        }

        private static Material EnsureEarthMaterial(Texture2D texture)
        {
            string path = MaterialsPath + "/M_EarthLowPoly.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null)
                {
                    Debug.LogError("[MuseumEarth] URP Unlit shader not found.");
                    return null;
                }
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", new Color(0.88f, 0.88f, 0.88f, 1f));
            material.SetFloat("_Surface", 0f);
            material.renderQueue = 2000;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material EnsureAtmosphereMaterial()
        {
            string path = MaterialsPath + "/M_EarthAtmosphere.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader shader = Shader.Find("Museum/EarthAtmosphere");
            if (shader == null)
            {
                Debug.LogError("[MuseumEarth] Atmosphere shader not compiled yet.");
                return null;
            }
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            material.SetColor("_Color", new Color(0.30f, 0.58f, 1f, 0.9f));
            material.SetFloat("_Intensity", 1.2f);
            material.SetFloat("_Power", 2.8f);
            material.renderQueue = 3000;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Bounds BoundsOf(GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one * 0.1f);
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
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
