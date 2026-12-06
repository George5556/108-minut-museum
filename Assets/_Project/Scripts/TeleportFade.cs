using System;
using System.Collections;
using UnityEngine;

namespace Museum
{
    public class TeleportFade : MonoBehaviour
    {
        public Renderer fadeRenderer;
        public float duration = 0.28f;

        private MaterialPropertyBlock _block;
        private bool _playing;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            SetAlpha(0f);
            if (fadeRenderer != null) fadeRenderer.enabled = false;
        }

        public void Play(Action action)
        {
            if (_playing) return;
            StartCoroutine(FadeRoutine(action));
        }

        private IEnumerator FadeRoutine(Action action)
        {
            _playing = true;
            if (fadeRenderer != null) fadeRenderer.enabled = true;

            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                SetAlpha(Mathf.Clamp01(t / duration));
                yield return null;
            }

            action?.Invoke();
            yield return new WaitForSecondsRealtime(0.06f);

            t = duration;
            while (t > 0f)
            {
                t -= Time.unscaledDeltaTime;
                SetAlpha(Mathf.Clamp01(t / duration));
                yield return null;
            }

            SetAlpha(0f);
            if (fadeRenderer != null) fadeRenderer.enabled = false;
            _playing = false;
        }

        private void SetAlpha(float alpha)
        {
            if (fadeRenderer == null) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            Color color = new Color(1f, 0.97f, 0.92f, alpha);
            _block.Clear();
            _block.SetColor("_BaseColor", color);
            _block.SetColor("_Color", color);
            fadeRenderer.SetPropertyBlock(_block);
        }
    }
}
