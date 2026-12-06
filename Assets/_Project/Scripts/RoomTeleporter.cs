using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

namespace Museum
{
    public class RoomTeleporter : MonoBehaviour
    {
#if UNITY_EDITOR
        private void Update()
        {
            if (Keyboard.current == null) return;
            if (Keyboard.current.digit1Key.wasPressedThisFrame) Teleport(MuseumAction.TeleportStart);
            if (Keyboard.current.digit2Key.wasPressedThisFrame) Teleport(MuseumAction.TeleportVostok);
            if (Keyboard.current.digit3Key.wasPressedThisFrame) Teleport(MuseumAction.TeleportSk1);
            if (Keyboard.current.digit4Key.wasPressedThisFrame) Teleport(MuseumAction.TeleportAssembly);
            if (Keyboard.current.digit5Key.wasPressedThisFrame && QuestManager.Instance != null)
            {
                for (int i = 0; i < 3; i++) QuestManager.Instance.CompleteStage(i);
            }
            if (Keyboard.current.digit0Key.wasPressedThisFrame) Teleport(MuseumAction.TeleportHub);
        }
#endif

        public Transform xrOrigin;
        public Transform hubSpawn;
        public Transform startSpawn;
        public Transform vostokSpawn;
        public Transform sk1Spawn;
        public Transform assemblySpawn;
        public GuideController guide;
        public TeleportFade fade;

        public void Teleport(MuseumAction action)
        {
            Transform target = null;
            switch (action)
            {
                case MuseumAction.TeleportStart: target = startSpawn; break;
                case MuseumAction.TeleportVostok: target = vostokSpawn; break;
                case MuseumAction.TeleportSk1: target = sk1Spawn; break;
                case MuseumAction.TeleportAssembly: target = assemblySpawn; break;
                case MuseumAction.TeleportHub: target = hubSpawn; break;
            }
            if (target == null) return;

            if (fade != null)
                fade.Play(delegate { MoveTo(target); });
            else
                MoveTo(target);
        }

        private void MoveTo(Transform target)
        {
            if (xrOrigin == null)
            {
                GameObject origin = GameObject.Find("XR Origin (XR Rig)");
                if (origin != null) xrOrigin = origin.transform;
            }
            if (xrOrigin == null) return;

            CharacterController controller = xrOrigin.GetComponent<CharacterController>();
            if (controller == null) controller = xrOrigin.GetComponentInChildren<CharacterController>();
            if (controller != null) controller.enabled = false;

            Camera head = Camera.main;
            if (head != null)
            {
                // The player stands somewhere inside the room-scale play area, so the
                // head is usually offset from the rig root. Move the rig so the head
                // lands on the spawn, not the root. Otherwise a step back in the real
                // room puts the visitor behind the room wall.
                float deltaYaw = target.eulerAngles.y - head.transform.eulerAngles.y;
                xrOrigin.rotation = Quaternion.Euler(0f, xrOrigin.eulerAngles.y + deltaYaw, 0f);

                Vector3 headOffset = head.transform.position - xrOrigin.position;
                xrOrigin.position = new Vector3(
                    target.position.x - headOffset.x,
                    target.position.y,
                    target.position.z - headOffset.z);
            }
            else
            {
                xrOrigin.SetPositionAndRotation(target.position, target.rotation);
            }

            if (controller != null) controller.enabled = true;
            Physics.SyncTransforms();

            if (guide != null) guide.SnapToHome();
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(520f, 0.08f);
        }
    }
}
