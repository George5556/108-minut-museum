using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    [RequireComponent(typeof(XRGrabInteractable))]
    public class RocketPartPickup : MonoBehaviour
    {
        public RocketInventory inventory;
        public string displayName = "ГОЛОВНОЙ БЛОК";
        public Transform visual;
        public LineRenderer progressRing;
        public AudioSource airAudio;
        public float holdTime = 2f;

        private XRGrabInteractable _grab;
        private Coroutine _routine;
        private bool _taken;
        private Vector3 _startPos;
        private Quaternion _startRot;

        private void Awake()
        {
            _grab = GetComponent<XRGrabInteractable>();
            _grab.throwOnDetach = false;
            _grab.trackPosition = true;
            _grab.trackRotation = true;
            _grab.selectEntered.AddListener(OnSelected);
            _grab.selectExited.AddListener(OnReleased);
            if (progressRing != null) progressRing.useWorldSpace = false;
            _startPos = transform.position;
            _startRot = transform.rotation;
            if (progressRing != null) progressRing.gameObject.SetActive(false);
        }

        private void OnSelected(SelectEnterEventArgs args)
        {
            if (_taken) return;
            _routine = StartCoroutine(HoldRoutine());
        }

        private void OnReleased(SelectExitEventArgs args)
        {
            if (_taken) return;
            if (_routine != null) StopCoroutine(_routine);
            _routine = null;
            transform.position = _startPos;
            transform.rotation = _startRot;
            if (progressRing != null) progressRing.gameObject.SetActive(false);
        }

        private IEnumerator HoldRoutine()
        {
            float t = 0f;
            if (progressRing != null) progressRing.gameObject.SetActive(true);
            while (t < holdTime)
            {
                t += Time.deltaTime;
                UpdateRing(Mathf.Clamp01(t / holdTime));
                yield return null;
            }

            _taken = true;
            if (progressRing != null) progressRing.gameObject.SetActive(false);
            if (airAudio != null) airAudio.Play();

            float shrink = 0f;
            while (shrink < 0.22f)
            {
                shrink += Time.deltaTime;
                if (visual != null)
                    visual.localScale = Vector3.one * Mathf.Lerp(1f, 0.01f, shrink / 0.22f);
                yield return null;
            }

            if (inventory != null) inventory.SetCarried(RocketPartId.Head, displayName);
            gameObject.SetActive(false);
        }

        private void UpdateRing(float progress)
        {
            if (progressRing == null) return;
            int segments = 40;
            int count = Mathf.Max(2, Mathf.RoundToInt(segments * progress) + 1);
            progressRing.positionCount = count;
            float total = progress * Mathf.PI * 2f;
            for (int i = 0; i < count; i++)
            {
                float a = count <= 1 ? 0f : total * (i / (float)(count - 1));
                progressRing.SetPosition(i, new Vector3(Mathf.Cos(a) * 0.18f, Mathf.Sin(a) * 0.18f, 0f));
            }
        }

        private void OnDestroy()
        {
            if (_grab == null) return;
            _grab.selectEntered.RemoveListener(OnSelected);
            _grab.selectExited.RemoveListener(OnReleased);
        }
    }
}
