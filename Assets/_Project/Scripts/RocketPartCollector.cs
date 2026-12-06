using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class RocketPartCollector : MonoBehaviour
    {
        public RocketInventory inventory;
        public GuideController guide;
        public RocketPartId partId = RocketPartId.Stage1;
        public string displayName = "1-Я СТУПЕНЬ";
        public Transform visual;
        public LineRenderer progressRing;
        public Light moduleLight;
        public AudioSource humAudio;
        public AudioSource airAudio;
        public Renderer buttonRenderer;
        public float duration = 3f;
        public float rise = 0.18f;

        private XRSimpleInteractable _interactable;
        private MaterialPropertyBlock _block;
        private bool _taken;
        private bool _running;
        private Vector3 _startLocal;
        private Quaternion _startRotation;
        private Vector3 _startScale;

        private void Awake()
        {
            // In a build the modules are taken with XRGrabInteractable and
            // installed through XRSocketInteractor. The click console remains
            // as an editor/flat-mode fallback only.
            if (!Application.isEditor)
            {
                gameObject.SetActive(false);
                return;
            }

            _interactable = GetComponent<XRSimpleInteractable>();
            _interactable.selectEntered.AddListener(OnSelected);
            _block = new MaterialPropertyBlock();

            if (visual != null)
            {
                _startLocal = visual.localPosition;
                _startRotation = visual.localRotation;
                _startScale = visual.localScale;
            }
            if (progressRing != null) progressRing.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_interactable != null) _interactable.selectEntered.RemoveListener(OnSelected);
        }

        private void OnSelected(SelectEnterEventArgs args)
        {
            TryCollect();
        }

        private void OnMouseDown()
        {
            // Editor fallback: click the button without a headset.
            TryCollect();
        }

        public void TryCollect()
        {
            if (_taken || _running) return;
            StartCoroutine(CollectRoutine());
        }

        private IEnumerator CollectRoutine()
        {
            _running = true;
            if (humAudio != null) humAudio.Play();
            if (progressRing != null) progressRing.gameObject.SetActive(true);

            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float k = Mathf.Clamp01(time / duration);

                if (visual != null)
                {
                    visual.localPosition = _startLocal + Vector3.up * (rise * k);
                    visual.localRotation = _startRotation * Quaternion.Euler(0f, 120f * k, 0f);
                }
                if (moduleLight != null)
                    moduleLight.intensity = Mathf.Lerp(1.1f, 2.4f, Mathf.PingPong(k * 4f, 1f));

                UpdateRing(k);
                yield return null;
            }

            if (airAudio != null) airAudio.Play();

            float shrink = 0f;
            while (shrink < 0.28f)
            {
                shrink += Time.deltaTime;
                if (visual != null)
                    visual.localScale = Vector3.Lerp(_startScale, Vector3.zero, shrink / 0.28f);
                yield return null;
            }

            if (visual != null) visual.gameObject.SetActive(false);
            if (progressRing != null) progressRing.gameObject.SetActive(false);
            if (moduleLight != null) moduleLight.intensity = 0.4f;
            if (buttonRenderer != null)
            {
                _block.Clear();
                _block.SetColor("_BaseColor", new Color(0.10f, 0.10f, 0.09f));
                _block.SetColor("_EmissionColor", Color.black);
                buttonRenderer.SetPropertyBlock(_block);
            }

            if (inventory != null) inventory.SetCarried(partId, displayName);

            _taken = true;
            _running = false;
            if (_interactable != null) _interactable.enabled = false;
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
                progressRing.SetPosition(i, new Vector3(Mathf.Cos(a) * 0.55f, Mathf.Sin(a) * 0.55f, 0f));
            }
        }
    }
}
