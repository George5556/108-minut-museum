using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static class MuseumBlueprintBuilder
    {
        private const string MaterialsPath = "Assets/_Project/Materials";
        private const string TexturesPath = "Assets/_Project/Art/Blueprints";

        [MenuItem("Museum/Add Exhibit Blueprints", priority = 25)]
        public static void AddBlueprints()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumBlueprints] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MuseumBuilder.ScenePath) == null)
                {
                    Debug.LogError("[MuseumBlueprints] Museum scene not found.");
                    return;
                }
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            Material wood = LoadMaterial("M_Hub_Wood");
            Material brass = LoadMaterial("M_Hub_Brass");
            if (wood == null || brass == null)
            {
                Debug.LogError("[MuseumBlueprints] Frame materials not found.");
                return;
            }

            BuildPlate("Room_Start", "BlueprintPlate_Start", "blueprint_rd0109",
                "M_Blueprint_RD0109", new Vector3(5.77f, 1.95f, -2.3f), 1.35f, 1.0125f, wood, brass);
            BuildPlate("Room_Vostok", "BlueprintPlate_Vostok", "blueprint_vostok",
                "M_Blueprint_Vostok", new Vector3(5.77f, 1.95f, -2.3f), 1.35f, 1.0125f, wood, brass);
            BuildPlate("Room_Assembly", "BlueprintPlate_Rocket", "blueprint_rocket",
                "M_Blueprint_Rocket", new Vector3(5.77f, 2.65f, -3.85f), 0.82f, 2.132f, wood, brass);

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumBlueprints] Three technical plates added: RD-0109, Vostok-1, Vostok 8K72K.");
        }

        private static void BuildPlate(string roomName, string plateName, string textureName,
            string materialName, Vector3 localPosition, float width, float height, Material wood, Material brass)
        {
            Transform room = GameObject.Find("MUSEUM/Exhibits/" + roomName)?.transform;
            if (room == null)
            {
                Debug.LogError("[MuseumBlueprints] Room not found: " + roomName);
                return;
            }

            Transform old = room.Find(plateName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            Texture2D texture = EnsureTexture(textureName);
            Material paper = EnsurePaperMaterial(materialName, texture);
            if (paper == null) return;

            GameObject root = new GameObject(plateName);
            root.transform.SetParent(room, false);
            root.transform.localPosition = localPosition;
            root.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            root.transform.localScale = Vector3.one;

            // Dark backing, then the paper face. The paper is a thin box so the
            // image stays readable from the room side and has no single-sided quad
            // normal surprise.
            MakeBox(root.transform, "Backing", new Vector3(0f, 0f, -0.028f),
                new Vector3(width + 0.075f, height + 0.075f, 0.035f), wood);
            MakeBox(root.transform, "Paper", new Vector3(0f, 0f, 0f),
                new Vector3(width, height, 0.018f), paper);

            float bar = 0.038f;
            MakeBox(root.transform, "Frame_Top", new Vector3(0f, height / 2f + bar / 2f, 0.014f),
                new Vector3(width + 0.11f, bar, 0.055f), brass);
            MakeBox(root.transform, "Frame_Bottom", new Vector3(0f, -height / 2f - bar / 2f, 0.014f),
                new Vector3(width + 0.11f, bar, 0.055f), brass);
            MakeBox(root.transform, "Frame_Left", new Vector3(-width / 2f - bar / 2f, 0f, 0.014f),
                new Vector3(bar, height + 0.11f, 0.055f), brass);
            MakeBox(root.transform, "Frame_Right", new Vector3(width / 2f + bar / 2f, 0f, 0.014f),
                new Vector3(bar, height + 0.11f, 0.055f), brass);

            MakeBox(root.transform, "PictureLightBar", new Vector3(0f, height / 2f + 0.105f, 0.15f),
                new Vector3(width * 0.52f, 0.022f, 0.045f), brass);

            GameObject lightObject = new GameObject("PictureLight");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, height / 2f + 0.09f, 0.28f);
            Vector3 target = new Vector3(0f, 0f, 0.025f);
            Vector3 direction = target - lightObject.transform.localPosition;
            if (direction.sqrMagnitude > 0.001f)
                lightObject.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = new Color(1f, 0.84f, 0.64f);
            light.intensity = 2.2f;
            light.range = 3.6f;
            light.spotAngle = 58f;
            light.innerSpotAngle = 38f;
            light.shadows = LightShadows.None;
        }

        private static Texture2D EnsureTexture(string name)
        {
            string path = TexturesPath + "/" + name + ".png";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.maxTextureSize = name == "blueprint_rocket" ? 4096 : 2048;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = true;
                importer.anisoLevel = 4;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material EnsurePaperMaterial(string materialName, Texture2D texture)
        {
            string path = MaterialsPath + "/" + materialName + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null)
                {
                    Debug.LogError("[MuseumBlueprints] URP Unlit shader not found.");
                    return null;
                }
                material = new Material(shader);
                material.name = materialName;
                AssetDatabase.CreateAsset(material, path);
            }

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit != null) material.shader = unlit;
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void MakeBox(Transform parent, string name, Vector3 localPosition,
            Vector3 localScale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
        }

        private static Material LoadMaterial(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/" + name + ".mat");
        }
    }
}
