using System.Collections;
using TMPro;
using UnityEngine;

namespace Museum
{
    public class VostokExhibit : MonoBehaviour
    {
        public Transform shipVisual;
        public Transform hatchPivot;
        public ParticleSystem brakeFx;
        public Light brakeLight;
        public TextMeshProUGUI statusText;
        public Renderer[] stageLights;

        private int _step;
        private Quaternion _hatchStart;
        private Quaternion _shipStart;
        private bool _busy;

        private void Start()
        {
            if (hatchPivot != null) _hatchStart = hatchPivot.localRotation;
            if (shipVisual != null) _shipStart = shipVisual.localRotation;
            SetStatus("1. ГЕРМЕТИЗИРУЙТЕ ЛЮК", new Color(0.85f, 0.72f, 0.4f));
        }

        public void PressHatch()
        {
            if (_busy) return;
            if (_step != 0) { Error("Люк уже закрыт. Переходите к ориентации."); return; }
            StartCoroutine(HatchRoutine());
        }

        public void PressOrient()
        {
            if (_busy) return;
            if (_step == 0) { Error("Сначала загерметизируйте люк."); return; }
            if (_step > 1) { Error("Ориентация уже выполнена. Включайте тормозной импульс."); return; }
            StartCoroutine(OrientRoutine());
        }

        public void PressBrake()
        {
            if (_busy) return;
            if (_step < 2) { Error("Сначала завершите герметизацию и ориентацию."); return; }
            if (_step > 2) return;
            StartCoroutine(BrakeRoutine());
        }

        private IEnumerator HatchRoutine()
        {
            _busy = true;
            SetStatus("ГЕРМЕТИЗАЦИЯ...", new Color(0.4f, 0.9f, 1f));
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(480f, 0.12f);
            float t = 0f;
            Quaternion target = _hatchStart * Quaternion.Euler(0f, -115f, 0f);
            while (t < 1.2f)
            {
                t += Time.deltaTime;
                if (hatchPivot != null) hatchPivot.localRotation = Quaternion.Slerp(_hatchStart, target, Mathf.SmoothStep(0f, 1f, t / 1.2f));
                yield return null;
            }
            _step = 1;
            SetStageLight(0);
            SetStatus("ЛЮК ГЕРМЕТИЧЕН. 2. СОРИЕНТИРУЙТЕ КОРАБЛЬ", new Color(0.35f, 1f, 0.5f));
            _busy = false;
        }

        private IEnumerator OrientRoutine()
        {
            _busy = true;
            SetStatus("ОРИЕНТАЦИЯ ПО ГОРИЗОНТУ...", new Color(0.4f, 0.9f, 1f));
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(720f, 0.09f);
            float t = 0f;
            while (t < 1.5f)
            {
                t += Time.deltaTime;
                float angle = Mathf.Sin(t * 3.2f) * 7f * (1f - t / 1.5f);
                if (shipVisual != null) shipVisual.localRotation = _shipStart * Quaternion.Euler(0f, 0f, angle);
                yield return null;
            }
            if (shipVisual != null) shipVisual.localRotation = _shipStart;
            _step = 2;
            SetStageLight(1);
            SetStatus("ОРИЕНТАЦИЯ ОК. 3. ТОРМОЗНОЙ ИМПУЛЬС", new Color(0.35f, 1f, 0.5f));
            _busy = false;
        }

        private IEnumerator BrakeRoutine()
        {
            _busy = true;
            SetStatus("ТОРМОЗНОЙ ИМПУЛЬС...", new Color(1f, 0.5f, 0.2f));
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Engine();
            if (brakeFx != null) brakeFx.Play();
            if (brakeLight != null) brakeLight.enabled = true;
            float t = 0f;
            while (t < 2.2f)
            {
                t += Time.deltaTime;
                if (brakeLight != null) brakeLight.intensity = Mathf.Lerp(8f, 0.5f, t / 2.2f);
                yield return null;
            }
            if (brakeLight != null) brakeLight.enabled = false;
            _step = 3;
            SetStageLight(2);
            SetStatus("ВИТОК ЗАВЕРШЁН. СПУСКАЕМЫЙ АППАРАТ ИДЁТ К ЗЕМЛЕ.", new Color(0.35f, 1f, 0.5f));
            if (QuestManager.Instance != null) QuestManager.Instance.CompleteStage(1);
            _busy = false;
        }

        private void SetStageLight(int index)
        {
            if (stageLights == null || index < 0 || index >= stageLights.Length) return;
            Renderer r = stageLights[index];
            if (r == null) return;
            r.material.SetColor("_BaseColor", new Color(0.2f, 1f, 0.45f));
            r.material.SetColor("_EmissionColor", new Color(0.2f, 1f, 0.45f) * 3f);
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
            Color old = statusText != null ? statusText.color : Color.white;
            SetStatus(message, new Color(1f, 0.25f, 0.2f));
            yield return new WaitForSeconds(2.0f);
            if (_step == 0) SetStatus("1. ГЕРМЕТИЗИРУЙТЕ ЛЮК", new Color(0.85f, 0.72f, 0.4f));
            else if (_step == 1) SetStatus("2. СОРИЕНТИРУЙТЕ КОРАБЛЬ", new Color(0.85f, 0.72f, 0.4f));
            else if (_step == 2) SetStatus("3. ТОРМОЗНОЙ ИМПУЛЬС", new Color(0.85f, 0.72f, 0.4f));
        }
    }
}
