using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    // Replaces the old two-cube Return/Pause block with a single readable
    // "ФОЙЕ" button and turns each kiosk toward the room's teleport arrival.
    public static class MuseumKioskBuilder
    {
        private const string MaterialsPath = "Assets/_Project/Materials";

        [MenuItem("Museum/Fix Return Kiosks", priority = 22)]
        public static void FixKiosks()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumKiosk] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MuseumBuilder.ScenePath) == null)
                {
                    Debug.LogError("[MuseumKiosk] Museum scene not found.");
                    return;
                }
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            RoomTeleporter teleporter = Object.FindObjectOfType<RoomTeleporter>();
            List<Transform> kiosks = new List<Transform>();
            foreach (Transform transform in Object.FindObjectsOfType<Transform>(true))
            {
                if (transform.name == "ReturnKiosk") kiosks.Add(transform);
            }

            foreach (Transform kiosk in kiosks) FixKiosk(kiosk, teleporter);

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumKiosk] Reworked " + kiosks.Count + " return kiosks.");
        }

        private static void FixKiosk(Transform kiosk, RoomTeleporter teleporter)
        {
            Transform spawn = kiosk.parent != null ? kiosk.parent.Find("Spawn_Player") : null;
            if (spawn != null)
            {
                Vector3 direction = spawn.position - kiosk.position;
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.001f)
                    kiosk.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }

            Transform oldReturn = kiosk.Find("Return");
            if (oldReturn != null) Object.DestroyImmediate(oldReturn.gameObject);
            Transform oldPause = kiosk.Find("Pause");
            if (oldPause != null) Object.DestroyImmediate(oldPause.gameObject);

            if (kiosk.Find("FoyerButton") == null)
                BuildFoyerButton(kiosk, teleporter);

            Transform foyerButton = kiosk.Find("FoyerButton");
            if (foyerButton != null)
            {
                Transform foyerLabel = foyerButton.Find("Label");
                if (foyerLabel != null)
                {
                    foyerLabel.localPosition = new Vector3(0f, 0f, 0.082f);
                    Transform foyerText = foyerLabel.Find("Text");
                    if (foyerText != null)
                    {
                        foyerText.localRotation = Quaternion.identity;
                        foyerText.localScale = new Vector3(-1f, 1f, 1f);
                        TMP_Text tmp = foyerText.GetComponent<TMP_Text>();
                        if (tmp != null) tmp.fontSize = 72f;
                    }
                }
            }

            if (kiosk.Find("KioskLight") == null)
            {
                GameObject lightObject = new GameObject("KioskLight");
                lightObject.transform.SetParent(kiosk, false);
                lightObject.transform.localPosition = new Vector3(0f, 1.38f, 0.38f);
                Light light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.82f, 0.62f);
                light.intensity = 1.35f;
                light.range = 2.5f;
                light.shadows = LightShadows.None;
            }

            if (kiosk.Find("TopGlow") == null)
            {
                Material glow = LoadMaterial("M_Hub_LightBar");
                if (glow != null)
                    MuseumBuilder.Box(kiosk, "TopGlow", new Vector3(0f, 1.005f, 0.235f),
                        new Vector3(0.58f, 0.015f, 0.015f), glow, false);
            }
        }

        private static void BuildFoyerButton(Transform kiosk, RoomTeleporter teleporter)
        {
            Material brass = LoadMaterial("M_Hub_Brass");
            Material cream = LoadMaterial("M_Hub_Cream");
            Material buttonMat = LoadMaterial("M_Hub_Button");
            if (cream == null) cream = buttonMat;
            if (brass == null) brass = cream;
            if (cream == null)
            {
                Debug.LogWarning("[MuseumKiosk] Button materials not found.");
                return;
            }

            GameObject root = new GameObject("FoyerButton");
            root.transform.SetParent(kiosk, false);
            root.transform.localPosition = new Vector3(0f, 0.78f, 0.235f);
            root.transform.localRotation = Quaternion.identity;

            BoxCollider collider = root.AddComponent<BoxCollider>();
            collider.size = new Vector3(0.50f, 0.30f, 0.12f);
            XRSimpleInteractable interactable = root.AddComponent<XRSimpleInteractable>();
            interactable.enabled = true;
            MuseumButton button = root.AddComponent<MuseumButton>();
            button.action = MuseumAction.TeleportHub;
            button.idleColor = new Color(0.55f, 0.40f, 0.18f);
            button.hoverColor = new Color(0.95f, 0.78f, 0.45f);
            button.teleporter = teleporter;

            GameObject bezel = MuseumBuilder.Cylinder(root.transform, "Bezel", Vector3.zero,
                new Vector3(0.50f, 0.030f, 0.50f), brass, false);
            bezel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            GameObject face = MuseumBuilder.Cylinder(root.transform, "Face", new Vector3(0f, 0f, 0.018f),
                new Vector3(0.38f, 0.055f, 0.38f), cream, false);
            face.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            button.buttonRenderer = face.GetComponent<Renderer>();

            Transform canvas = MuseumBuilder.CreateCanvasRoot(root.transform, "Label",
                new Vector3(0f, 0f, 0.082f), new Vector2(460f, 150f), Quaternion.identity).transform;
            TMP_Text label = MuseumBuilder.AddText(canvas, "Text", "ФОЙЕ", Vector3.zero,
                new Vector2(440f, 140f), 72f, new Color(0.10f, 0.08f, 0.06f), TextAlignmentOptions.Center);
            label.transform.localRotation = Quaternion.identity;
            label.transform.localScale = new Vector3(-1f, 1f, 1f);
            label.raycastTarget = false;
        }

        private static Material LoadMaterial(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(MaterialsPath + "/" + name + ".mat");
        }
    }
}
