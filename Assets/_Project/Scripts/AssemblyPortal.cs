using UnityEngine;

namespace Museum
{
    public class AssemblyPortal : MonoBehaviour
    {
        public Renderer panel;
        public GameObject glow;
        public Light portalLight;
        public MuseumButton enterButton;
        public Material closedMaterial;
        public Material openMaterial;
        public AudioSource openAudio;

        public bool IsOpen { get; private set; }

        public void SetOpen(bool open)
        {
            if (IsOpen == open) return;
            IsOpen = open;
            if (panel != null)
                panel.sharedMaterial = open ? openMaterial : closedMaterial;
            if (glow != null) glow.SetActive(open);
            if (portalLight != null) portalLight.enabled = open;
            if (enterButton != null) enterButton.SetEnabled(open);
            if (open && openAudio != null) openAudio.Play();
        }
    }
}
