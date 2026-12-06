using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum.Editor
{
    public static class MuseumModuleGrabBuilder
    {
        [MenuItem("Museum/Add Module Grabbing", priority = 29)]
        public static void Build()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[MuseumGrab] Stop Play mode first.");
                return;
            }

            Scene active = SceneManager.GetActiveScene();
            if (!active.isLoaded || active.path != MuseumBuilder.ScenePath)
            {
                EditorSceneManager.OpenScene(MuseumBuilder.ScenePath, OpenSceneMode.Single);
                active = SceneManager.GetActiveScene();
            }

            Transform room = FindDeep("Room_Assembly");
            if (room == null)
            {
                Debug.LogError("[MuseumGrab] Room_Assembly not found.");
                return;
            }

            string[] displays = { "Display_Stage1", "Display_Stage2", "Display_Stage3", "Display_Head" };
            string[] sockets = { "Socket_Stage1", "Socket_Stage2", "Socket_Stage3", "Socket_Head" };
            RocketPartId[] ids = { RocketPartId.Stage1, RocketPartId.Stage2, RocketPartId.Stage3, RocketPartId.Head };

            int grabbable = 0;
            int socketCount = 0;
            for (int i = 0; i < displays.Length; i++)
            {
                Transform display = room.Find(displays[i]);
                if (display == null) continue;
                Transform visual = display.Find("ModuleSpin/ModuleVisual");
                if (visual == null)
                {
                    Debug.LogWarning("[MuseumGrab] Visual missing under " + displays[i]);
                    continue;
                }

                BoxCollider box = visual.GetComponent<BoxCollider>();
                if (box == null) box = visual.gameObject.AddComponent<BoxCollider>();
                Bounds bounds = ActiveBounds(visual.gameObject);
                bounds.Expand(0.06f);
                box.center = visual.InverseTransformPoint(bounds.center);
                box.size = visual.InverseTransformVector(bounds.size);
                box.isTrigger = false;

                Rigidbody body = visual.GetComponent<Rigidbody>();
                if (body == null) body = visual.gameObject.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;

                XRGrabInteractable grab = visual.GetComponent<XRGrabInteractable>();
                if (grab == null) grab = visual.gameObject.AddComponent<XRGrabInteractable>();
                grab.movementType = XRBaseInteractable.MovementType.Kinematic;
                grab.throwOnDetach = false;
                grab.colliders.Clear();
                grab.colliders.Add(box);

                RocketPartGrab marker = visual.GetComponent<RocketPartGrab>();
                if (marker == null) marker = visual.gameObject.AddComponent<RocketPartGrab>();
                marker.partId = ids[i];
                grabbable++;

                Transform socket = room.Find(sockets[i]);
                if (socket != null)
                {
                    SphereCollider trigger = socket.GetComponent<SphereCollider>();
                    if (trigger == null) trigger = socket.gameObject.AddComponent<SphereCollider>();
                    trigger.radius = 0.34f;
                    trigger.isTrigger = true;

                    XRSocketInteractor interactor = socket.GetComponent<XRSocketInteractor>();
                    if (interactor == null) interactor = socket.gameObject.AddComponent<XRSocketInteractor>();
                    interactor.socketActive = true;
                    interactor.showInteractableHoverMeshes = false;
                    socketCount++;
                }
            }

            EditorSceneManager.MarkSceneDirty(active);
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[MuseumGrab] Grabbable modules: " + grabbable + ", XR sockets: " + socketCount);
        }

        private static Bounds ActiveBounds(GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            Bounds bounds = new Bounds(root.transform.position, Vector3.zero);
            bool has = false;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (!renderers[i].gameObject.activeInHierarchy) continue;
                if (!has)
                {
                    bounds = renderers[i].bounds;
                    has = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }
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
