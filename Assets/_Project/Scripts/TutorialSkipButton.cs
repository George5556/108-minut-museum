using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class TutorialSkipButton : MonoBehaviour
    {
        public TutorialVideoController tutorial;

        private void Awake()
        {
            XRSimpleInteractable interactable = GetComponent<XRSimpleInteractable>();
            interactable.selectEntered.AddListener(OnSelected);
        }

        private void OnSelected(SelectEnterEventArgs args)
        {
            if (tutorial != null) tutorial.Skip();
        }

        private void OnMouseDown()
        {
            if (tutorial != null) tutorial.Skip();
        }
    }
}
