using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    // Replaces the stylised Iskra hologram with the uniformed Gagarin figure and
    // puts the spacesuit Gagarin on the SK-1 platform. The visor stays clear until
    // the third panel button, then fogs over so the face disappears behind glass.
    public static class MuseumGagarinBuilder
    {
        private const string UniformPath = "Assets/_Project/Art/Imported/Gagarin_Uniform.fbx";
        private const string SuitPath = "Assets/_Project/Art/Imported/Gagarin_Suit.fbx";
        private const string VisorMaterialPath = "Assets/_Project/Materials/M_Gagarin_VisorGlass.mat";
        private const string GlassSourcePath = "Assets/_Project/Materials/M_Vitrine_Glass.mat";

        [MenuItem("Museum/Replace Guide and SK-1 with Gagarin", priority = 13)]
        public static void ReplaceWithGagarin()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumGagarin] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MuseumBuilder.ScenePath) == null)
                {
                    Debug.LogError("[MuseumGagarin] Museum scene not found: " + MuseumBuilder.ScenePath);
                    return;
                }
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            GameObject guideRoot = GameObject.Find("MUSEUM/Guide/Guide_Iskra");
            GameObject exhibit = GameObject.Find("MUSEUM/Exhibits/Room_SK1/Exhibit_SK1");
            GameObject uniformPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(UniformPath);
            GameObject suitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SuitPath);

            if (guideRoot == null || exhibit == null)
            {
                Debug.LogError("[MuseumGagarin] Guide or SK-1 exhibit not found.");
                return;
            }
            if (uniformPrefab == null || suitPrefab == null)
            {
                Debug.LogError("[MuseumGagarin] Gagarin FBX files are missing. Import them first.");
                return;
            }

            Material visorMaterial = EnsureVisorMaterial();
            if (visorMaterial == null) return;

            TuneUniformMaterials();

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Replace guide and SK-1 with Gagarin");

            // ---------- foyer guide ----------
            Transform oldIskra = guideRoot.transform.Find("Iskra_Model");
            if (oldIskra != null) Undo.DestroyObjectImmediate(oldIskra.gameObject);
            Transform oldGuide = guideRoot.transform.Find("Gagarin_Model");
            if (oldGuide != null) Undo.DestroyObjectImmediate(oldGuide.gameObject);

            GameObject guideHolder = new GameObject("Gagarin_Model");
            Undo.RegisterCreatedObjectUndo(guideHolder, "Create Gagarin guide");
            guideHolder.transform.SetParent(guideRoot.transform, false);
            guideHolder.transform.localPosition = new Vector3(0f, -0.05f, 0f);
            guideHolder.transform.localRotation = Quaternion.identity;
            guideHolder.transform.localScale = Vector3.one;

            GameObject guideSuit = (GameObject)PrefabUtility.InstantiatePrefab(uniformPrefab, guideHolder.transform);
            guideSuit.name = "Gagarin_Uniform";
            guideSuit.transform.localPosition = Vector3.zero;

            GuideController guide = guideRoot.GetComponent<GuideController>();
            if (guide != null)
            {
                guide.modelRoot = guideHolder.transform;
                if (guide.questions != null && guide.questions.Length > 2)
                    guide.questions[2] = "Почему вы в форме?";
                if (guide.answers != null && guide.answers.Length > 2)
                {
                    guide.answers[2] =
                        "Это парадная офицерская форма Военно-воздушных сил. 12 апреля 1961 года я летел в скафандре, " +
                        "а после полёта надел форму для встреч и докладов. На груди — знаки за службу и космический полёт.";
                }
                guide.SnapToHome();
                EditorUtility.SetDirty(guide);
            }

            Transform guideLight = guideRoot.transform.Find("GuideLight");
            if (guideLight != null)
            {
                guideLight.localPosition = new Vector3(0.32f, 2.08f, 0.62f);
                Light light = guideLight.GetComponent<Light>();
                if (light != null)
                {
                    light.intensity = 1.6f;
                    light.range = 4.5f;
                }
            }

            Transform guideRootParent = guideRoot.transform.parent;
            Transform guideKey = guideRootParent != null ? guideRootParent.Find("GuideKey") : null;
            if (guideKey == null)
            {
                Transform oldKey = guideRoot.transform.Find("GuideKey");
                if (oldKey != null)
                {
                    guideKey = oldKey;
                }
                else
                {
                    GameObject keyObject = new GameObject("GuideKey");
                    Undo.RegisterCreatedObjectUndo(keyObject, "Create guide key light");
                    guideKey = keyObject.transform;
                }
            }

            if (guideRootParent != null)
                guideKey.SetParent(guideRootParent, true);
            guideKey.position = new Vector3(-1.55f, 3.0f, -0.55f);
            Vector3 keyTarget = guideRoot.transform.position + Vector3.up * 1.18f;
            Vector3 keyDirection = keyTarget - guideKey.position;
            if (keyDirection.sqrMagnitude > 0.001f)
                guideKey.rotation = Quaternion.LookRotation(keyDirection.normalized, Vector3.up);

            Light key = guideKey.GetComponent<Light>();
            if (key == null) key = guideKey.gameObject.AddComponent<Light>();
            key.type = LightType.Spot;
            key.color = new Color(1f, 0.84f, 0.66f);
            key.intensity = 20f;
            key.range = 8f;
            key.spotAngle = 55f;
            key.innerSpotAngle = 35f;
            key.shadows = LightShadows.Soft;
            key.shadowStrength = 0.35f;

            Transform boardTitle = guideRoot.transform.Find("QuestionBoard/TitleCanvas/Title");
            if (boardTitle != null)
            {
                TextMeshProUGUI title = boardTitle.GetComponent<TextMeshProUGUI>();
                if (title != null) title.text = "СПРОСИТЕ ГАГАРИНА";
            }

            Transform questionTwo = guideRoot.transform.Find("QuestionBoard/Question_2");
            if (questionTwo != null)
            {
                TextMeshProUGUI label = questionTwo.GetComponentInChildren<TextMeshProUGUI>(true);
                if (label != null) label.text = "Почему вы в форме?";
            }

            // ---------- SK-1 room ----------
            Transform oldSuit = exhibit.transform.Find("SK1_Model");
            if (oldSuit != null) Undo.DestroyObjectImmediate(oldSuit.gameObject);

            GameObject suitHolder = new GameObject("SK1_Model");
            Undo.RegisterCreatedObjectUndo(suitHolder, "Create SK-1 Gagarin");
            suitHolder.transform.SetParent(exhibit.transform, false);
            suitHolder.transform.localPosition = new Vector3(0f, 0.22f, 0f);
            suitHolder.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            suitHolder.transform.localScale = Vector3.one;

            GameObject suit = (GameObject)PrefabUtility.InstantiatePrefab(suitPrefab, suitHolder.transform);
            suit.name = "Gagarin_Suit";
            suit.transform.localPosition = Vector3.zero;

            Renderer glass = suit.GetComponentsInChildren<Renderer>(true)
                .FirstOrDefault(r => r.name == "Helmet_Glass");
            if (glass != null)
            {
                glass.sharedMaterial = visorMaterial;
                glass.shadowCastingMode = ShadowCastingMode.Off;
                glass.receiveShadows = false;
            }

            Sk1Exhibit sk1 = exhibit.GetComponent<Sk1Exhibit>();
            if (sk1 != null)
            {
                sk1.visorPivot = null;
                sk1.gaugeNeedle = null;
                sk1.hose = null;
                sk1.helmetRing = FindDeep(suit.transform, "NeckRing");
                sk1.torso = FindDeep(suit.transform, "Torso");
                sk1.visorGlass = glass;
                sk1.visorGlow = null;
                EditorUtility.SetDirty(sk1);
            }

            Transform hosePuff = exhibit.transform.Find("SuitFeedback/HosePuff");
            if (hosePuff != null)
                hosePuff.localPosition = new Vector3(0.22f, 1.48f, -0.24f);

            Transform visorGlow = exhibit.transform.Find("SuitFeedback/VisorGlow");
            if (visorGlow != null)
            {
                visorGlow.localPosition = new Vector3(0f, 1.79f, -0.30f);
                Light glow = visorGlow.GetComponent<Light>();
                if (glow != null)
                {
                    glow.color = new Color(0.74f, 0.82f, 0.90f);
                    glow.range = 1.25f;
                    glow.intensity = 0f;
                    glow.enabled = false;
                }
            }

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Undo.CollapseUndoOperations(undoGroup);

            Debug.Log("[MuseumGagarin] Foyer guide and SK-1 exhibit now use Gagarin. Visor fogs on the third step.");
        }

        private static void TuneUniformMaterials()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(UniformPath);
            foreach (Object asset in assets)
            {
                Material material = asset as Material;
                if (material == null) continue;

                switch (material.name)
                {
                    case "Uniform_Navy":
                        material.SetColor("_BaseColor", new Color(0.17f, 0.27f, 0.47f, 1f));
                        break;
                    case "Uniform_NavyDark":
                        material.SetColor("_BaseColor", new Color(0.10f, 0.16f, 0.30f, 1f));
                        break;
                    case "BlackLeather":
                        material.SetColor("_BaseColor", new Color(0.16f, 0.16f, 0.18f, 1f));
                        break;
                    case "Dark":
                        material.SetColor("_BaseColor", new Color(0.30f, 0.31f, 0.33f, 1f));
                        break;
                    default:
                        continue;
                }
                EditorUtility.SetDirty(material);
            }
        }

        private static Material EnsureVisorMaterial()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(VisorMaterialPath);
            if (material == null)
            {
                if (!AssetDatabase.CopyAsset(GlassSourcePath, VisorMaterialPath))
                {
                    Debug.LogError("[MuseumGagarin] Could not create " + VisorMaterialPath);
                    return null;
                }
                material = AssetDatabase.LoadAssetAtPath<Material>(VisorMaterialPath);
            }

            if (material == null)
            {
                Debug.LogError("[MuseumGagarin] Visor material missing.");
                return null;
            }

            material.SetColor("_BaseColor", new Color(0.62f, 0.72f, 0.75f, 0.08f));
            material.SetFloat("_Smoothness", 0.92f);
            material.SetFloat("_Metallic", 0.08f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Transform FindDeep(Transform root, string name)
        {
            return root.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t => t.name == name);
        }
    }
}
