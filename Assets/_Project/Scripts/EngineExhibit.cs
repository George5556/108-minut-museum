using System.Collections;
using TMPro;
using UnityEngine;

namespace Museum
{
    public class EngineExhibit : MonoBehaviour
    {
        public Transform turbopump;
        public Rotator turbopumpRotator;
        public ParticleSystem flame;
        public Light flameLight;
        public ParticleSystem purgeFx;
        public Light purgeLight;
        public Transform valveWheel;
        public TextMeshProUGUI statusText;
        public Renderer[] stageLights;

        private int _step;
        private bool _busy;
        private Quaternion _valveStart;

        private void Start()
        {
            if (turbopumpRotator != null) turbopumpRotator.active = false;
            if (flame != null) flame.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (flameLight != null) flameLight.enabled = false;
            if (purgeFx != null) purgeFx.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (purgeLight != null) purgeLight.enabled = false;
            if (valveWheel != null) _valveStart = valveWheel.localRotation;
            SetStatus("1. ПРОДУЙТЕ ТРАКТ", new Color(0.85f, 0.72f, 0.4f));
        }

        public void PressPurge()
        {
            if (_busy) return;
            if (_step != 0) { Error("Тракт уже продув. Раскручивайте ТНА."); return; }
            StartCoroutine(PurgeRoutine());
        }

        public void PressSpin()
        {
            if (_busy) return;
            if (_step == 0) { Error("Сначала продуйте тракт."); return; }
            if (_step > 1) { Error("ТНА уже раскручен. Переходите к зажиганию."); return; }
            StartCoroutine(SpinRoutine());
        }

        public void PressIgnite()
        {
            if (_busy) return;
            if (_step < 2) { Error("Сначала продувка и раскрутка ТНА."); return; }
            if (_step > 2) return;
            StartCoroutine(IgniteRoutine());
        }

        private IEnumerator PurgeRoutine()
        {
            _busy = true;
            SetStatus("ПРОДУВКА ТРАКТА...", new Color(0.4f, 0.9f, 1f));
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(340f, 0.55f, 0.25f);
            if (purgeFx != null)
            {
                purgeFx.Clear();
                purgeFx.Play();
            }
            if (purgeLight != null)
            {
                purgeLight.enabled = true;
                purgeLight.intensity = 0f;
            }
            if (valveWheel != null) _valveStart = valveWheel.localRotation;

            float t = 0f;
            while (t < 1.6f)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / 1.6f);
                if (valveWheel != null)
                    valveWheel.localRotation = _valveStart * Quaternion.Euler(0f, 0f, -180f * Mathf.SmoothStep(0f, 1f, k));
                if (purgeLight != null)
                    purgeLight.intensity = Mathf.Lerp(0.2f, 2.2f, Mathf.Sin(k * Mathf.PI));
                yield return null;
            }

            if (purgeFx != null) purgeFx.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (purgeLight != null) purgeLight.enabled = false;
            _step = 1;
            SetStageLight(0);
            SetStatus("ТРАКТ ПРОДУВ. 2. РАСКРУТИТЕ ТНА", new Color(0.35f, 1f, 0.5f));
            _busy = false;
        }

        private IEnumerator SpinRoutine()
        {
            _busy = true;
            SetStatus("РАСКРУТКА ТУРБОНАСОСА...", new Color(0.4f, 0.9f, 1f));
            if (turbopumpRotator != null)
            {
                turbopumpRotator.active = true;
                turbopumpRotator.speed = 720f;
            }
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(620f, 0.8f, 0.28f);
            yield return new WaitForSeconds(2.0f);
            _step = 2;
            SetStageLight(1);
            SetStatus("ТНА РАСКРУЧЕН. 3. ЗАЖИГАНИЕ", new Color(0.35f, 1f, 0.5f));
            _busy = false;
        }

        private IEnumerator IgniteRoutine()
        {
            _busy = true;
            SetStatus("ЗАЖИГАНИЕ...", new Color(1f, 0.55f, 0.2f));
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Engine();
            if (flame != null) flame.Play();
            if (flameLight != null) flameLight.enabled = true;
            float t = 0f;
            while (t < 2.0f)
            {
                t += Time.deltaTime;
                if (flameLight != null) flameLight.intensity = Mathf.Lerp(2f, 9f, t / 2.0f) + Mathf.Sin(t * 38f) * 0.8f;
                yield return null;
            }
            _step = 3;
            SetStageLight(2);
            SetStatus("ДВИГАТЕЛЬ НА РЕЖИМЕ. ТЯГА 5,56 ТС.", new Color(0.35f, 1f, 0.5f));
            if (QuestManager.Instance != null) QuestManager.Instance.CompleteStage(0);
            _busy = false;
        }

        private void SetStageLight(int index)
        {
            if (stageLights == null || index < 0 || index >= stageLights.Length) return;
            Renderer r = stageLights[index];
            if (r == null) return;
            r.material.SetColor("_BaseColor", new Color(1f, 0.45f, 0.1f));
            r.material.SetColor("_EmissionColor", new Color(1f, 0.35f, 0.05f) * 3f);
        }

        private void SetStatus(string text, Color color)
        {
            if (statusText == null) return;
            statusText.text = text;
            statusText.color = color;
        }

        private void Error(string message)
        {
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Error();
            StartCoroutine(ErrorRoutine(message));
        }

        private IEnumerator ErrorRoutine(string message)
        {
            SetStatus(message, new Color(1f, 0.25f, 0.2f));
            yield return new WaitForSeconds(2.0f);
            if (_step == 0) SetStatus("1. ПРОДУЙТЕ ТРАКТ", new Color(0.85f, 0.72f, 0.4f));
            else if (_step == 1) SetStatus("2. РАСКРУТИТЕ ТНА", new Color(0.85f, 0.72f, 0.4f));
            else if (_step == 2) SetStatus("3. ЗАЖИГАНИЕ", new Color(0.85f, 0.72f, 0.4f));
        }
    }
}
