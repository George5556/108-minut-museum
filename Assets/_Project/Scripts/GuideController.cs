using System.Collections;
using TMPro;
using UnityEngine;

namespace Museum
{
    public class GuideController : MonoBehaviour
    {
        public Transform player;
        public Transform modelRoot;
        public GameObject speechRoot;
        public TextMeshProUGUI speechText;
        public Vector3 followOffset = new Vector3(-1.8f, 0f, 1.8f);
        public float followDeadzone = 0.45f;
        public bool stayInFoyer = true;
        public Vector3 foyerHome = new Vector3(-2.4f, 0.05f, -1.8f);

        public string[] questions =
        {
            "Что такое КБХА?",
            "Кто такой Косберг?",
            "Почему вы в форме?",
            "Как работает ЖРД?",
            "Что было дальше?"
        };

        public string[] answers =
        {
            "АО «КБХА» — Конструкторское бюро химавтоматики в Воронеже. Оно создаёт жидкостные ракетные двигатели и участвует в космических программах с 1941 года. Здесь сделали РД-0109 для «Востока» и РД-0124 для «Союза-2».",
            "Семён Ариевич Косберг — главный конструктор ОКБ-154, создатель двигателей РД-0105 и РД-0109. Именно третья ступень с РД-0109 довывела Гагарина на орбиту. После её включения Гагарин передал: «Косберг сработал!»",
            "Это парадная офицерская форма Военно-воздушных сил. 12 апреля 1961 года я летел в скафандре, а после полёта надел форму для встреч и докладов. На груди — знаки за службу и космический полёт.",
            "ЖРД подаёт жидкий кислород и керосин в камеру сгорания. Насосы создают давление, топливо горит, а раскалённый газ выходит через сопло и создаёт тягу. В РД-0109 — открытая схема с газогенератором.",
            "После «Востока» КБХА сделало РД-0110 для «Союза», РД-0124 с удельным импульсом 359 секунд и РД-0146 для «Ангары». Двигатели КБХА поднимают космонавтов до сих пор."
        };

        private Coroutine _hideRoutine;
        private bool _subscribed;

        private void Start()
        {
            if (player == null && Camera.main != null) player = Camera.main.transform;
            if (stayInFoyer) transform.position = foyerHome;
            if (speechRoot != null) speechRoot.SetActive(false);
            StartCoroutine(IntroRoutine());
        }

        private void Update()
        {
            if (!_subscribed)
            {
                _subscribed = true;
                if (QuestManager.Instance != null)
                {
                    QuestManager.Instance.onStageCompleted.AddListener(OnStageCompleted);
                    QuestManager.Instance.onQuestCompleted.AddListener(OnQuestCompleted);
                }
            }

            if (player == null) return;

            if (stayInFoyer)
            {
                // The guide is the foyer's host: he stays at the question panel
                // and only turns towards the visitor while they are in the hub.
                // Once the visitor goes into a hall, he stays behind.
                transform.position = Vector3.Lerp(transform.position, foyerHome, Time.deltaTime * 2f);
                bool playerInHub = Mathf.Abs(player.position.x) <= 9.6f && Mathf.Abs(player.position.z) <= 7.6f;
                Vector3 foyerLook = playerInHub
                    ? player.position - transform.position
                    : new Vector3(0f, 0.05f, -6.2f) - transform.position;
                foyerLook.y = 0f;
                if (foyerLook.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(foyerLook), Time.deltaTime * 2.5f);
                return;
            }

            // Fixed world-space offset: the guide trails smoothly and never swings
            // left/right when the visitor only turns their head.
            Vector3 target = player.position + followOffset;
            target.y = 0.05f;
            float distance = Vector3.Distance(transform.position, target);
            if (distance > 6f)
            {
                transform.position = target;
            }
            else if (distance > followDeadzone)
            {
                transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * 1.6f);
            }

            Vector3 look = player.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 2.5f);
        }

        private void OnDestroy()
        {
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.onStageCompleted.RemoveListener(OnStageCompleted);
                QuestManager.Instance.onQuestCompleted.RemoveListener(OnQuestCompleted);
            }
        }

        private IEnumerator IntroRoutine()
        {
            yield return new WaitForSeconds(1.2f);
            while (TutorialVideoController.IsShowing)
                yield return null;
            yield return new WaitForSeconds(0.35f);
            ShowMessage("Здравствуйте. Я Юрий Гагарин, гид музея «108 минут». В фойе три зала: «Старт», «Виток» и «Возвращение». Выполните в них задания — тогда финальный пульт у окна откроет портал в сборочный цех. Вопросы — на панели рядом со мной.", 30f);
        }

        public void SnapToPlayer()
        {
            if (player == null) return;
            if (stayInFoyer)
            {
                SnapToHome();
                return;
            }
            Vector3 target = player.position + followOffset;
            target.y = 0.05f;
            transform.position = target;
            Vector3 look = player.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(look);
        }

        public void SnapToHome()
        {
            transform.position = foyerHome;
            if (player == null) return;
            bool playerInHub = Mathf.Abs(player.position.x) <= 9.6f && Mathf.Abs(player.position.z) <= 7.6f;
            Vector3 look = playerInHub
                ? player.position - transform.position
                : new Vector3(0f, 0.05f, -6.2f) - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(look);
        }

        public void ShowMessage(string message, float duration = 7f)
        {
            if (speechText != null) speechText.text = message;
            if (speechRoot != null) speechRoot.SetActive(true);
            if (_hideRoutine != null) StopCoroutine(_hideRoutine);
            if (duration > 0f) _hideRoutine = StartCoroutine(HideRoutine(duration));
        }

        public void AnswerQuestion(int index)
        {
            if (answers == null || index < 0 || index >= answers.Length) return;
            ShowMessage(answers[index], 20f);
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(640f, 0.08f);
        }

        private IEnumerator HideRoutine(float duration)
        {
            yield return new WaitForSeconds(duration);
            if (speechRoot != null) speechRoot.SetActive(false);
        }

        private void OnStageCompleted(int stage)
        {
            if (stage == 0)
                ShowMessage("Зал «Старт» пройден. Вернитесь в фойе и выберите следующий зал.", 12f);
            else if (stage == 1)
                ShowMessage("Зал «Виток» пройден. Вернитесь в фойе и выберите следующий зал.", 12f);
            else if (stage == 2)
                ShowMessage("Зал «Возвращение» пройден. Все три задачи выполнены. Вернитесь в фойе, к финальному пульту.", 15f);
        }

        private void OnQuestCompleted()
        {
            ShowMessage("Все задачи выполнены. Финальный пульт у панорамы Земли активирован — он откроет портал в сборочный цех.", 10f);
        }
    }
}
