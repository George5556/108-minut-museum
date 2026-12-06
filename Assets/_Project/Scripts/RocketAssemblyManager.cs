using TMPro;
using UnityEngine;

namespace Museum
{
    public class RocketAssemblyManager : MonoBehaviour
    {
        public static RocketAssemblyManager Instance { get; private set; }

        public AssemblyPortal portal;
        public RocketPartSocket[] sockets;
        public FinaleController finale;
        public GuideController guide;
        public TMP_Text finalButtonLabel;
        public TMP_Text counterText;
        public AudioSource completeAudio;
        public GameObject assembledRocket;

        public bool PortalOpen { get; private set; }
        public bool RocketComplete { get; private set; }
        public int InstalledCount { get; private set; }

        public event System.Action onProgressChanged;

        private void Awake()
        {
            Instance = this;
            // The old horizontal stage assembly is the visible rocket. The
            // vertical showcase copy is never used on the stand.
            if (assembledRocket != null) assembledRocket.SetActive(false);
        }

        public void OpenPortal()
        {
            if (PortalOpen) return;
            PortalOpen = true;
            if (portal != null) portal.SetOpen(true);
            if (finalButtonLabel != null) finalButtonLabel.text = "ИДЁТ СБОРКА";
            if (guide != null)
                guide.ShowMessage("Портал в сборочный цех открыт. Он в южной стене, за спиной. В цехе четыре модуля — соберите их по одному.", 9f);
            RefreshQuest();
            if (onProgressChanged != null) onProgressChanged.Invoke();
        }

        public void OnPartInstalled(RocketPartSocket socket)
        {
            InstalledCount = 0;
            if (sockets != null)
            {
                for (int i = 0; i < sockets.Length; i++)
                    if (sockets[i] != null && sockets[i].IsInstalled) InstalledCount++;
            }

            UpdateCounter();

            if (InstalledCount >= 4)
            {
                CompleteAssembly();
                return;
            }

            RefreshQuest();
            if (onProgressChanged != null) onProgressChanged.Invoke();
        }

        public void CompleteAssembly()
        {
            if (RocketComplete) return;
            RocketComplete = true;
            InstalledCount = 4;
            UpdateCounter();

            // Keep the four installed horizontal stage proxies on the stand.
            if (assembledRocket != null) assembledRocket.SetActive(false);

            if (finalButtonLabel != null) finalButtonLabel.text = "ЗАПУСК";
            if (completeAudio != null) completeAudio.Play();
            RefreshQuest();
            if (onProgressChanged != null) onProgressChanged.Invoke();
        }

        private void UpdateCounter()
        {
            if (counterText != null)
                counterText.text = "СОБРАНО " + InstalledCount + " / 4";
        }

        private void RefreshQuest()
        {
            if (QuestManager.Instance != null)
                QuestManager.Instance.RefreshUI();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
