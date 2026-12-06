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
                // Do not let a wrong module occupy the socket; release it
                // immediately and let the player bring the right one.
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

            // The stage proxies are intentionally hidden; the complete rocket is
            // revealed by RocketAssemblyManager at 4/4. Activating each full
            // prefab here stacked three hulls on top of each other.
            if (installedPart != null) installedPart.SetActive(false);
            if (hint != null) hint.SetActive(false);
            if (socketLight != null)
            {
                socketLight.enabled = true;
                socketLight.intensity = installedLightIntensity;
            }
            if (installAudio != null) installAudio.Play();
            if (manager != null) manager.OnPartInstalled(this);
        }
    }
}
