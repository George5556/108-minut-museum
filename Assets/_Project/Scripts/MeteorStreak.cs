using UnityEngine;

namespace Museum
{
    public class MeteorStreak : MonoBehaviour
    {
        public float interval = 24f;
        public float duration = 1.3f;
        public float startX = 12f;
        public float endX = -12f;
        public float z = 11.45f;

        private float _timer;
        private float _t;
        private float _y;
        private bool _flying;

        private void Start()
        {
            _timer = Random.Range(6f, 12f);
            transform.position = new Vector3(20f, 5f, z);
        }

        private void Update()
        {
            if (!_flying)
            {
                _timer -= Time.deltaTime;
                if (_timer <= 0f)
                {
                    _flying = true;
                    _t = 0f;
                    _y = Random.Range(3.2f, 7.0f);
                    transform.position = new Vector3(startX, _y, z);
                }
                return;
            }

            _t += Time.deltaTime / Mathf.Max(0.1f, duration);
            float x = Mathf.Lerp(startX, endX, _t);
            transform.position = new Vector3(x, _y + Mathf.Sin(_t * Mathf.PI) * 0.5f, z);
            if (_t >= 1f)
            {
                _flying = false;
                _timer = interval + Random.Range(-4f, 4f);
                transform.position = new Vector3(20f, 5f, z);
            }
        }
    }
}
