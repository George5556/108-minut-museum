using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    [RequireComponent(typeof(XRGrabInteractable))]
    public class RocketPartGrab : MonoBehaviour
    {
        public RocketPartId partId = RocketPartId.Stage1;

        private XRGrabInteractable _grab;

        private void Awake()
        {
            _grab = GetComponent<XRGrabInteractable>();
            _grab.selectEntered.AddListener(OnGrabbed);
        }

        private void OnDestroy()
        {
            if (_grab != null) _grab.selectEntered.RemoveListener(OnGrabbed);
        }

        private void OnGrabbed(SelectEnterEventArgs args)
        {
            RocketPartCollector[] collectors = FindObjectsOfType<RocketPartCollector>(true);
            for (int i = 0; i < collectors.Length; i++)
            {
                if (collectors[i].visual != transform.parent) continue;
                XRSimpleInteractable button = collectors[i].GetComponent<XRSimpleInteractable>();
                if (button != null) button.enabled = false;
                collectors[i].enabled = false;
            }

            Rotator[] rotators = GetComponentsInParent<Rotator>(true);
            for (int i = 0; i < rotators.Length; i++) rotators[i].enabled = false;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
