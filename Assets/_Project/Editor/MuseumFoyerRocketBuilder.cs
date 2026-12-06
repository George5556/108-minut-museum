using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static class MuseumFoyerRocketBuilder
    {
        private const string MaterialsPath = "Assets/_Project/Materials";
        private const string RootName = "FoyerCeilingRocket";

        [MenuItem("Museum/Build Foyer Ceiling Rocket", priority = 24)]
        public static void BuildRocket()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumRocket] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MuseumBuilder.ScenePath) == null)
                {
                    Debug.LogError("[MuseumRocket] Museum scene not found.");
                    return;
                }
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            Transform old = FindDeep(RootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            DestroyIfFound("CeilingRocketLight");
            DestroyIfFound("CeilingRocketFill");

            Transform museum = GameObject.Find("MUSEUM") != null
                ? GameObject.Find("MUSEUM").transform
                : null;
            if (museum == null)
            {
                Debug.LogError("[MuseumRocket] MUSEUM root not found.");
                return;
            }

            Material cream = Load("M_Hub_Cream");
            Material brass = Load("M_Hub_Brass");
            Material red = Load("M_Red");
            Material steel = Load("M_Steel");
            Material dark = Load("M_Dark");
            if (cream == null || brass == null || red == null || steel == null) return;

            GameObject root = new GameObject(RootName);
            root.transform.SetParent(museum, false);
            root.transform.position = new Vector3(0f, 5.95f, 0.5f);
            root.transform.rotation = Quaternion.Euler(0f, 22f, 5f);

            GameObject model = new GameObject("RocketModel");
            model.transform.SetParent(root.transform, false);
            model.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            model.transform.localScale = Vector3.one * 1.25f;

            // Core stack.
            Cylinder(model.transform, "Core", new Vector3(0f, 0.05f, 0f), new Vector3(0.32f, 1.0f, 0.32f), cream);
            Cylinder(model.transform, "CoreBand", new Vector3(0f, 0.45f, 0f), new Vector3(0.335f, 0.045f, 0.335f), brass);
            Cylinder(model.transform, "ThirdStage", new Vector3(0f, 1.02f, 0f), new Vector3(0.27f, 0.28f, 0.27f), cream);
            Cylinder(model.transform, "ThirdStageBand", new Vector3(0f, 1.18f, 0f), new Vector3(0.278f, 0.035f, 0.278f), red);
            Cone(model.transform, "Head", new Vector3(0f, 1.58f, 0f), 0.165f, 0.86f, 12, cream);
            Cylinder(model.transform, "HeadBand", new Vector3(0f, 1.27f, 0f), new Vector3(0.17f, 0.035f, 0.17f), brass);

            // Four boosters around the core.
            for (int i = 0; i < 4; i++)
            {
                float angle = 45f + i * 90f;
                float radians = angle * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(Mathf.Cos(radians) * 0.285f, -0.15f, Mathf.Sin(radians) * 0.285f);
                Transform booster = new GameObject("Booster_" + i).transform;
                booster.SetParent(model.transform, false);
                booster.localPosition = offset;
                booster.localRotation = Quaternion.Euler(0f, -angle, 0f);

                Cylinder(booster, "Body", Vector3.zero, new Vector3(0.135f, 0.82f, 0.135f), cream);
                Cylinder(booster, "Band", new Vector3(0f, 0.30f, 0f), new Vector3(0.143f, 0.035f, 0.143f), red);
                Cone(booster, "Nose", new Vector3(0f, 0.95f, 0f), 0.07f, 0.42f, 10, cream);
                Cone(booster, "Tail", new Vector3(0f, -0.98f, 0f), 0.07f, 0.34f, 10, steel, true);
                Box(booster, "Fin", new Vector3(0.0f, -0.65f, 0.0f), new Vector3(0.20f, 0.35f, 0.025f), brass);
            }

            // Suspension cables. They are siblings of the model, so they stay vertical.
            Cylinder(root.transform, "Cable_Front", new Vector3(0f, 0.55f, 1.30f), new Vector3(0.012f, 0.425f, 0.012f), steel);
            Cylinder(root.transform, "Cable_Back", new Vector3(0f, 0.55f, -1.30f), new Vector3(0.012f, 0.425f, 0.012f), steel);
            Cylinder(root.transform, "Ring_Front", new Vector3(0f, 0.18f, 1.30f), new Vector3(0.08f, 0.02f, 0.08f), brass);
            Cylinder(root.transform, "Ring_Back", new Vector3(0f, 0.18f, -1.30f), new Vector3(0.08f, 0.02f, 0.08f), brass);

            // Warm pool on the suspended rocket.
            GameObject lightObject = new GameObject("CeilingRocketLight");
            lightObject.transform.SetParent(museum, false);
            lightObject.transform.position = new Vector3(0f, 6.35f, -3.2f);
            Vector3 target = new Vector3(0f, 5.95f, 0.5f);
            Vector3 direction = target - lightObject.transform.position;
            if (direction.sqrMagnitude > 0.001f)
                lightObject.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = new Color(1f, 0.84f, 0.64f);
            light.intensity = 8.5f;
            light.range = 12f;
            light.spotAngle = 52f;
            light.innerSpotAngle = 30f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.3f;

            GameObject fillObject = new GameObject("CeilingRocketFill");
            fillObject.transform.SetParent(museum, false);
            fillObject.transform.position = new Vector3(0f, 5.45f, -1.4f);
            Light fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = new Color(1f, 0.82f, 0.60f);
            fill.intensity = 2.0f;
            fill.range = 6f;
            fill.shadows = LightShadows.None;

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumRocket] Low-poly Vostok suspended under the foyer ceiling.");
        }

        private static void Cylinder(Transform parent, string name, Vector3 pos, Vector3 scale, Material material)
        {
            GameObject go = MuseumBuilder.Cylinder(parent, name, pos, scale, material, false);
            if (go != null) go.transform.localRotation = Quaternion.identity;
        }

        private static void Box(Transform parent, string name, Vector3 pos, Vector3 size, Material material)
        {
            MuseumBuilder.Box(parent, name, pos, size, material, false);
        }

        private static void Cone(Transform parent, string name, Vector3 pos, float radius, float height,
            int segments, Material material, bool inverted = false)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            if (inverted) go.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);

            Mesh mesh = new Mesh();
            mesh.name = name + "_Mesh";
            Vector3[] vertices = new Vector3[segments + 2];
            vertices[0] = new Vector3(0f, height * 0.5f, 0f);
            vertices[1] = new Vector3(0f, -height * 0.5f, 0f);
            for (int i = 0; i < segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                vertices[i + 2] = new Vector3(Mathf.Cos(a) * radius, -height * 0.5f, Mathf.Sin(a) * radius);
            }

            int[] triangles = new int[segments * 6];
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                int index = i * 6;
                triangles[index] = 0;
                triangles[index + 1] = i + 2;
                triangles[index + 2] = next + 2;
                triangles[index + 3] = 1;
                triangles[index + 4] = next + 2;
                triangles[index + 5] = i + 2;
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static Material Load(string name)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/" + name + ".mat");
            if (material == null) Debug.LogWarning("[MuseumRocket] Missing material " + name);
            return material;
        }

        private static void DestroyIfFound(string name)
        {
            Transform found = FindDeep(name);
            if (found != null) Object.DestroyImmediate(found.gameObject);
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
