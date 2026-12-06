using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Museum
{
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { get; private set; }

        public TextMeshProUGUI progressText;
        public TextMeshProUGUI hintText;
        public MuseumButton finaleButton;
        public GuideController guide;

        public UnityEvent<int> onStageCompleted;
        public UnityEvent onQuestCompleted;

        private readonly bool[] _done = new bool[3];
        private readonly string[] _stageNames =
        {
            "ЗАПУСТИТЬ РД-0109",
            "ЗАВЕРШИТЬ ВИТОК «ВОСТОКА»",
            "ПОДГОТОВИТЬ СКАФАНДР СК-1"
        };

        public bool AllComplete
        {
            get { return _done[0] && _done[1] && _done[2]; }
        }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (finaleButton != null) finaleButton.SetEnabled(false);
            UpdateUI();
        }

        public bool IsStageDone(int index)
        {
            return index >= 0 && index < _done.Length && _done[index];
        }

        public void CompleteStage(int index)
        {
            if (index < 0 || index >= _done.Length || _done[index]) return;
            _done[index] = true;
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Success();
            UpdateUI();
            if (onStageCompleted != null) onStageCompleted.Invoke(index);

            if (AllComplete)
            {
                if (finaleButton != null) finaleButton.SetEnabled(true);
                if (onQuestCompleted != null) onQuestCompleted.Invoke();
            }
        }

        private void UpdateUI()
        {
            int count = 0;
            for (int i = 0; i < _done.Length; i++) if (_done[i]) count++;

            RocketAssemblyManager assembly = RocketAssemblyManager.Instance;
            bool assembled = assembly != null && assembly.RocketComplete;
            int installed = assembly != null ? assembly.InstalledCount : 0;
            int total = count + (assembled ? 1 : 0);

            if (progressText != null)
            {
                progressText.text =
                    "ВЫПОЛНЕНО: " + total + " / 4\n\n" +
                    (_done[0] ? "1. СТАРТ — ГОТОВО\n" : "1. СТАРТ — ЗАДАНИЕ\n") +
                    "   РД-0109\n\n" +
                    (_done[1] ? "2. ВИТОК — ГОТОВО\n" : "2. ВИТОК — ЗАДАНИЕ\n") +
                    "   «Восток-1»\n\n" +
                    (_done[2] ? "3. ВОЗВРАЩЕНИЕ — ГОТОВО\n" : "3. ВОЗВРАЩЕНИЕ — ЗАДАНИЕ\n") +
                    "   скафандр СК-1\n\n" +
                    (assembled ? "4. СБОРКА — ГОТОВО\n" : "4. СБОРКА — " + installed + " / 4\n") +
                    "   модули на стапель";
            }

            if (hintText != null)
            {
                if (AllComplete)
                {
                    if (assembly == null)
                        hintText.text = "Все задачи выполнены. Подойдите к пульту у панорамы и запустите «Восток».";
                    else if (!assembly.PortalOpen)
                        hintText.text = "Все задачи выполнены. Нажмите «ОТКРЫТЬ ПОРТАЛ» на пульте у окна.";
                    else if (!assembly.RocketComplete)
                        hintText.text = "Портал открыт. Соберите 4 модуля на стендах и установите на стапель. Собрано " + installed + " / 4.";
                    else
                        hintText.text = "Ракета собрана. Вернитесь к пульту у окна и запустите.";
                }
                else
                {
                    int next = 0;
                    while (next < _done.Length && _done[next]) next++;
                    hintText.text = "Следующая задача: " + _stageNames[Mathf.Clamp(next, 0, _stageNames.Length - 1)];
                }
            }
        }

        public void RefreshUI()
        {
            UpdateUI();
        }
    }
}
