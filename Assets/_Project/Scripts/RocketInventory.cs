using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Museum
{
    public class RocketInventory : MonoBehaviour
    {
        public static RocketInventory Instance { get; private set; }

        public Transform leftController;
        public Transform rightController;
        public RocketPartSocket[] sockets;
        public GameObject wristHud;
        public TMP_Text wristText;
        public float installDistance = 0.45f;

        private readonly List<RocketPartId> _parts = new List<RocketPartId>();

        public int PartCount { get { return _parts.Count; } }
        public bool HasPart { get { return _parts.Count > 0; } }

        private void Awake()
        {
            Instance = this;
            if (wristHud != null) wristHud.SetActive(false);
        }

        public void SetCarried(RocketPartId part, string displayName)
        {
            if (part == RocketPartId.None || _parts.Contains(part)) return;
            _parts.Add(part);
            UpdateHud();
        }

        public void RemovePart(RocketPartId part)
        {
            if (_parts.Remove(part)) UpdateHud();
        }

        public void Clear()
        {
            _parts.Clear();
            UpdateHud();
        }

        private void UpdateHud()
        {
            if (wristHud != null) wristHud.SetActive(_parts.Count > 0);
            if (wristText == null) return;
            if (_parts.Count == 0)
            {
                wristText.text = "";
                return;
            }

            string list = "";
            for (int i = 0; i < _parts.Count; i++)
            {
                if (i > 0) list += " · ";
                list += ShortName(_parts[i]);
            }
            wristText.text = "В ИНВЕНТАРЕ: " + _parts.Count + "\n" + list;
        }

        private static string ShortName(RocketPartId part)
        {
            switch (part)
            {
                case RocketPartId.Stage1: return "1-Я";
                case RocketPartId.Stage2: return "2-Я";
                case RocketPartId.Stage3: return "3-Я";
                case RocketPartId.Head: return "ГОЛ.";
                default: return "";
            }
        }

        private void Update()
        {
#if UNITY_EDITOR
            // Editor/flat fallback for the click consoles. In a build the
            // modules are installed by XRSocketInteractor only.
            if (_parts.Count == 0 || sockets == null) return;

            for (int i = 0; i < sockets.Length; i++)
            {
                RocketPartSocket socket = sockets[i];
                if (socket == null || socket.IsInstalled) continue;
                if (!_parts.Contains(socket.partId)) continue;
                if (IsNear(leftController, socket.transform.position) ||
                    IsNear(rightController, socket.transform.position))
                {
                    _parts.Remove(socket.partId);
                    UpdateHud();
                    socket.Install();
                    return;
                }
            }
#endif
        }

        private bool IsNear(Transform hand, Vector3 target)
        {
            if (hand == null) return false;
            return Vector3.Distance(hand.position, target) <= installDistance;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
