using UnityEngine;

namespace Museum
{
    public class FloatBob : MonoBehaviour
    {
        public float amplitude = 0.06f;
        public float speed = 1.4f;
        public float rotationSpeed = 12f;

        private Vector3 _start;
        private float _phase;

        private void Start()
        {
            _start = transform.localPosition;
            _phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            transform.localPosition = _start + Vector3.up * Mathf.Sin(Time.time * speed + _phase) * amplitude;
            if (rotationSpeed != 0f)
                transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }
}
