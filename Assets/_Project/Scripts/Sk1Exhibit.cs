using System.Collections;
using TMPro;
using UnityEngine;

namespace Museum
{
    public class Sk1Exhibit : MonoBehaviour
    {
        public Transform visorPivot;
        public Transform gaugeNeedle;
        public Transform hose;
        public Transform helmetRing;
        public Transform torso;
        public ParticleSystem hosePuff;
        public Light visorGlow;
        public Renderer visorGlass;
        public TextMeshProUGUI statusText;
        public Renderer[] stageLights;

        private int _step;
        private bool _busy;
        private Quaternion _needleStart;
        private Quaternion _hoseStart;
        private Quaternion _helmetStart;
        private Vector3 _torsoStart;
        private Material _visorMaterial;
        private Color _visorBaseColor;

        private void Start()
        {
            if (gaugeNeedle != null) _needleStart = gaugeNeedle.localRotation;
            if (hose != null) _hoseStart = hose.localRotation;
            if (helmetRing != null) _helmetStart = helmetRing.localRotation;
            if (torso != null) _torsoStart = torso.localScale;
            if (hosePuff != null) hosePuff.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (visorGlow != null) visorGlow.enabled = false;
            if (visorGlass != null)
            {
                _visorMaterial = visorGlass.material;
                if (_visorMaterial != null && _visorMaterial.HasProperty("_BaseColor"))
                    _visorBaseColor = _visorMaterial.GetColor("_BaseColor");
            }
            SetStatus("1. ПОДКЛЮЧИТЕ ШЛАНГ", new Color(0.85f, 0.72f, 0.4f));
        }

        public void PressHose()
        {
            if (_busy) return;
            if (_step != 0) { Error("Шланг уже подключён. Выставьте давление."); return; }
            StartCoroutine(HoseRoutine());
        }

        public void PressPressure()
        {
            if (_busy) return;
            if (_step == 0) { Error("Сначала подключите шланг."); return; }
            if (_step > 1) { Error("Давление уже выставлено. Закройте визор."); return; }
            StartCoroutine(PressureRoutine());
        }

        public void PressVisor()
        {
            if (_busy) return;
            if (_step < 2) { Error("Сначала шланг и давление."); return; }
            if (_step > 2) return;
            StartCoroutine(VisorRoutine());
        }

        private IEnumerator HoseRoutine()
        {
            _busy = true;
            SetStatus("ПОДКЛЮЧЕНИЕ ШЛАНГА...", new Color(0.4f, 0.9f, 1f));
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(440f, 0.18f, 0.3f);
            if (hosePuff != null)
            {
                hosePuff.Clear();
                hosePuff.Play();
            }
            float t = 0f;
            Quaternion target = _hoseStart * Quaternion.Euler(0f, 0f, -18f);
            while (t < 0.9f)
            {
                t += Time.deltaTime;
                if (hose != null) hose.localRotation = Quaternion.Slerp(_hoseStart, target, t / 0.9f);
                yield return null;
            }
            _step = 1;
            SetStageLight(0);
            SetStatus("ШЛАНГ ПОДКЛЮЧЁН. 2. ВЫСТАВЬТЕ 280 гПа", new Color(0.35f, 1f, 0.5f));
            _busy = false;
        }

        private IEnumerator PressureRoutine()
        {
            _busy = true;
            SetStatus("НАДДУВ СКАФАНДРА...", new Color(0.4f, 0.9f, 1f));
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(520f, 0.6f, 0.25f);
            float t = 0f;
            Quaternion target = _needleStart * Quaternion.Euler(0f, 0f, -62f);
            while (t < 1.2f)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / 1.2f);
                if (gaugeNeedle != null) gaugeNeedle.localRotation = Quaternion.Slerp(_needleStart, target, k);
                if (torso != null)
                    torso.localScale = _torsoStart * (1f + 0.03f * Mathf.Sin(k * Mathf.PI));
                yield return null;
            }
            if (torso != null) torso.localScale = _torsoStart;
            _step = 2;
            SetStageLight(1);
            SetStatus("ДАВЛЕНИЕ 280 гПа. 3. ЗАКРОЙТЕ ВИЗОР", new Color(0.35f, 1f, 0.5f));
            _busy = false;
        }

        private IEnumerator VisorRoutine()
        {
            _busy = true;
            SetStatus("ГЕРМЕТИЗАЦИЯ ВИЗОРА...", new Color(0.4f, 0.9f, 1f));
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(760f, 0.35f, 0.28f);
            if (visorGlow != null)
            {
                visorGlow.enabled = true;
                visorGlow.intensity = 0.05f;
            }
            Color fog = new Color(0.50f, 0.57f, 0.60f, 0.90f);
            float t = 0f;
            while (t < 1.1f)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / 1.1f);
                float smooth = Mathf.SmoothStep(0f, 1f, k);
                if (helmetRing != null)
                    helmetRing.localRotation = _helmetStart * Quaternion.Euler(0f, 35f * smooth, 0f);
                if (visorGlow != null)
                    visorGlow.intensity = Mathf.Lerp(0.08f, 0.8f, Mathf.Sin(k * Mathf.PI));
                if (_visorMaterial != null)
                    _visorMaterial.SetColor("_BaseColor", Color.Lerp(_visorBaseColor, fog, smooth));
                yield return null;
            }
            if (visorGlow != null) visorGlow.intensity = 0.28f;
            if (_visorMaterial != null)
                _visorMaterial.SetColor("_BaseColor", fog);
            _step = 3;
            SetStageLight(2);
            SetStatus("СК-1 ГОТОВ. МОЖНО ВОЗВРАЩАТЬСЯ.", new Color(0.35f, 1f, 0.5f));
            if (QuestManager.Instance != null) QuestManager.Instance.CompleteStage(2);
            _busy = false;
        }

        private void SetStageLight(int index)
        {
            if (stageLights == null || index < 0 || index >= stageLights.Length) return;
            Renderer r = stageLights[index];
            if (r == null) return;
            r.material.SetColor("_BaseColor", new Color(0.2f, 0.8f, 1f));
            r.material.SetColor("_EmissionColor", new Color(0.2f, 0.8f, 1f) * 3f);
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
            if (_step == 0) SetStatus("1. ПОДКЛЮЧИТЕ ШЛАНГ", new Color(0.85f, 0.72f, 0.4f));
            else if (_step == 1) SetStatus("2. ВЫСТАВЬТЕ 280 гПа", new Color(0.85f, 0.72f, 0.4f));
            else if (_step == 2) SetStatus("3. ЗАКРОЙТЕ ВИЗОР", new Color(0.85f, 0.72f, 0.4f));
        }
    }
}
