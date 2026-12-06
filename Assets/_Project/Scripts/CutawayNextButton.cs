using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class CutawayNextButton : MonoBehaviour
    {
        public CutawayPanel panel;

        private void Awake()
        {
            XRSimpleInteractable interactable = GetComponent<XRSimpleInteractable>();
            interactable.selectEntered.AddListener(OnSelected);
        }

        private void OnSelected(SelectEnterEventArgs args)
        {
            if (panel != null) panel.Next();
        }

        private void OnMouseDown()
        {
            if (panel != null) panel.Next();
        }
    }
}
