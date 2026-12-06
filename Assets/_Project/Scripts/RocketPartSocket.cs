using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    public class RocketPartSocket : MonoBehaviour
    {
        public RocketPartId partId = RocketPartId.Stage1;
        public string partName = "";
        public GameObject installedPart;
        public RocketAssemblyManager manager;
        public Light socketLight;
        public AudioSource installAudio;
        public GameObject hint;
        public float installedLightIntensity = 2.2f;

        public bool IsInstalled { get; private set; }

        private XRSocketInteractor _socketInteractor;

        private void Awake()
        {
            _socketInteractor = GetComponent<XRSocketInteractor>();
            if (_socketInteractor != null)
                _socketInteractor.selectEntered.AddListener(OnSocketSelect);
        }

        private void OnDestroy()
        {
            if (_socketInteractor != null)
                _socketInteractor.selectEntered.RemoveListener(OnSocketSelect);
        }

        private void OnSocketSelect(SelectEnterEventArgs args)
        {
            if (args.interactableObject == null) return;
            RocketPartGrab grab = args.interactableObject.transform.GetComponent<RocketPartGrab>();
            if (grab == null || grab.partId != partId)
            {
                // Do not let a wrong module occupy the socket; release it.
                if (_socketInteractor != null && _socketInteractor.interactionManager != null)
                    _socketInteractor.interactionManager.SelectExit(_socketInteractor, args.interactableObject);
                return;
            }

            if (_socketInteractor != null && _socketInteractor.interactionManager != null)
                _socketInteractor.interactionManager.SelectExit(_socketInteractor, args.interactableObject);

            grab.Hide();
            Install();
        }

        public void Install()
        {
            if (IsInstalled) return;
            IsInstalled = true;

            // Old horizontal assembly: the stage proxy appears on the stand
            // as soon as its module is installed.
            if (installedPart != null)
            {
                installedPart.SetActive(true);
                StartCoroutine(Appear());
            }
            if (hint != null) hint.SetActive(false);
            if (socketLight != null)
            {
                socketLight.enabled = true;
                socketLight.intensity = installedLightIntensity;
            }
            if (installAudio != null) installAudio.Play();
            if (manager != null) manager.OnPartInstalled(this);
        }

        private IEnumerator Appear()
        {
            Transform t = installedPart.transform;
            Vector3 target = t.localScale;
            float time = 0f;
            while (time < 0.28f)
            {
                time += Time.deltaTime;
                float k = Mathf.Clamp01(time / 0.28f);
                t.localScale = target * Mathf.Lerp(0.94f, 1f, k);
                yield return null;
            }
            t.localScale = target;
        }
    }
}
