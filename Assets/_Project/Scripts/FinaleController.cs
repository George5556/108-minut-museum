using System.Collections;
using TMPro;
using UnityEngine;

namespace Museum
{
    public class FinaleController : MonoBehaviour
    {
        public Transform rocket;
        public ParticleSystem launchFx;
        public GameObject finalPanel;
        public TextMeshProUGUI finalText;
        public GuideController guide;
        public AssemblyPortal portal;
        public RocketAssemblyManager assembly;
        public PortalBurst portalBurst;
        public TextMeshProUGUI buttonLabel;
        public AudioSource explosionAudio;
        public ParticleSystem confetti;
        public ParticleSystem launchSmoke;

        private bool _launched;
        private bool _openingPortal;

        private void Start()
        {
            if (rocket != null) rocket.gameObject.SetActive(false);
            if (finalPanel != null) finalPanel.SetActive(false);
            if (confetti != null) confetti.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (buttonLabel != null) buttonLabel.text = "ОТКРЫТЬ ПОРТАЛ";
        }

        public void Launch()
        {
            if (_launched) return;
            if (QuestManager.Instance == null || !QuestManager.Instance.AllComplete)
            {
                if (guide != null) guide.ShowMessage("Сначала выполните три задачи: двигатель, виток и скафандр.", 5f);
                if (MuseumAudio.Instance != null) MuseumAudio.Instance.Error();
                return;
            }

            if (assembly != null && !assembly.PortalOpen)
            {
                if (!_openingPortal) StartCoroutine(OpenPortalRoutine());
                return;
            }

            if (assembly != null && !assembly.RocketComplete)
            {
                if (guide != null) guide.ShowMessage("Сначала соберите ракету в сборочном цехе.", 5f);
                if (MuseumAudio.Instance != null) MuseumAudio.Instance.Error();
                return;
            }

            StartCoroutine(LaunchRoutine());
        }

        private IEnumerator OpenPortalRoutine()
        {
            _openingPortal = true;
            if (buttonLabel != null) buttonLabel.text = "СБОРКА...";
            if (portalBurst != null) portalBurst.Play();
            if (explosionAudio != null) explosionAudio.Play();
            if (guide != null) guide.ShowMessage("Импульс пошёл. Портал в сборочный цех открывается.", 6f);
            yield return new WaitForSeconds(1.7f);
            if (assembly != null) assembly.OpenPortal();
            _openingPortal = false;
        }

        private IEnumerator LaunchRoutine()
        {
            _launched = true;
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Engine();
            if (rocket != null)
            {
                // The launch model lives outside the panoramic window, not above
                // the console. It rises behind the glass and is hidden by the wall
                // above the window instead of flying through the room.
                rocket.gameObject.SetActive(true);
                rocket.position = new Vector3(-1.8f, -2.5f, 10.5f);
            }
            if (launchFx != null) launchFx.Play(true);
            if (launchSmoke != null) launchSmoke.Play(true);
            if (guide != null) guide.ShowMessage("Пуск! «Поехали!» — сказал Гагарин 12 апреля 1961 года.", 6f);

            float t = 0f;
            while (t < 5.0f)
            {
                t += Time.deltaTime;
                if (rocket != null)
                    rocket.position = new Vector3(-1.8f, Mathf.Lerp(-2.5f, 9.5f, t / 5f), 10.5f);
                yield return null;
            }

            if (finalPanel != null) finalPanel.SetActive(false);
            if (confetti != null) confetti.Play(true);
            if (guide != null)
                guide.ShowMessage("Четыре задачи выполнены. Вы прошли 108 минут первого витка и собрали ракету. Гагарин сказал: «Поехали!»", 12f);
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Success();
        }
    }
}
