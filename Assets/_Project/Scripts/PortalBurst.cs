using System.Collections;
using UnityEngine;

namespace Museum
{
    public class PortalBurst : MonoBehaviour
    {
        public Light flash;
        public ParticleSystem sparks;
        public ParticleSystem smoke;
        public Transform ring;
        public AudioSource boom;
        public float duration = 1.8f;

        private Coroutine _routine;

        public void Play()
        {
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(Burst());
        }

        private IEnumerator Burst()
        {
            if (flash != null) flash.enabled = true;
            if (sparks != null) sparks.Play();
            if (smoke != null) smoke.Play();
            if (boom != null) boom.Play();
            if (ring != null) ring.gameObject.SetActive(true);

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                if (flash != null) flash.intensity = Mathf.Lerp(9f, 0f, k);
                if (ring != null)
                {
                    float s = Mathf.Lerp(0.15f, 3.2f, Mathf.Sqrt(k));
                    ring.localScale = new Vector3(s, s, 1f);
                }
                yield return null;
            }

            if (flash != null) flash.enabled = false;
            if (ring != null) ring.gameObject.SetActive(false);
            _routine = null;
        }
    }
}
