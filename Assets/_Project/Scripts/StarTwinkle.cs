using UnityEngine;

namespace Museum
{
    public class StarTwinkle : MonoBehaviour
    {
        public float amount = 0.22f;
        public float speed = 0.8f;
        public float phase;

        private Vector3 _baseScale;

        private void Start()
        {
            _baseScale = transform.localScale;
            if (phase == 0f) phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            float k = 1f + Mathf.Sin(Time.time * speed + phase) * amount;
            transform.localScale = _baseScale * k;
        }
    }
}
