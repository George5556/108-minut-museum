using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Museum.Editor
{
    public static class MuseumExhibitFixups
    {
        [MenuItem("Museum/Fix Exhibit Details", priority = 30)]
        public static void Fix()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumFixups] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            Sk1Exhibit sk1 = Object.FindObjectOfType<Sk1Exhibit>();
            if (sk1 != null)
            {
                Transform suit = sk1.transform.Find("SK1_Model/Gagarin_Suit");
                if (suit != null)
                {
                    if (sk1.visorPivot == null) sk1.visorPivot = suit.Find("Helmet_Glass");
                    if (sk1.hose == null) sk1.hose = suit.Find("Hose_1");
                    if (sk1.gaugeNeedle == null) sk1.gaugeNeedle = EnsureNeedle(suit.Find("Gauge"));
                }
                if (sk1.visorGlow == null)
                {
                    Transform glow = sk1.transform.Find("SuitFeedback/VisorGlow");
                    if (glow != null) sk1.visorGlow = glow.GetComponent<Light>();
                }
                EditorUtility.SetDirty(sk1);
            }

            int disabled = DisableDuplicateCutawayButtons();

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumFixups] SK-1 references assigned; duplicate cutaway buttons disabled: " + disabled);
        }

        private static Transform EnsureNeedle(Transform gauge)
        {
            if (gauge == null) return null;
            Transform existing = gauge.Find("Needle");
            if (existing != null) return existing;

            GameObject needle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            needle.name = "Needle";
            needle.transform.SetParent(gauge, false);
            needle.transform.localPosition = new Vector3(0f, 0.00012f, 0.0002f);
            needle.transform.localRotation = Quaternion.identity;
            needle.transform.localScale = new Vector3(0.00005f, 0.00025f, 0.00003f);

            Collider collider = needle.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);

            Material material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/M_Hub_BlackMetal.mat");
            if (material != null) needle.GetComponent<Renderer>().sharedMaterial = material;
            return needle.transform;
        }

        private static int DisableDuplicateCutawayButtons()
        {
            GameObject[] all = Object.FindObjectsOfType<GameObject>(true);
            GameObject keep = null;
            int disabled = 0;
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name != "CutawayButton") continue;
                if (keep == null)
                {
                    keep = all[i];
                    continue;
                }
                if (all[i].activeSelf)
                {
                    all[i].SetActive(false);
                    disabled++;
                }
            }
            return disabled;
        }
    }
}
