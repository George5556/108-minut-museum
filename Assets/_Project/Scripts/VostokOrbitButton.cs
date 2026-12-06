using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class VostokOrbitButton : MonoBehaviour
    {
        public VostokOrbit orbit;

        private void Awake()
        {
            XRSimpleInteractable interactable = GetComponent<XRSimpleInteractable>();
            interactable.selectEntered.AddListener(OnSelected);
        }

        private void OnSelected(SelectEnterEventArgs args)
        {
            if (orbit != null) orbit.Toggle();
        }

        private void OnMouseDown()
        {
            if (orbit != null) orbit.Toggle();
        }
    }
}
