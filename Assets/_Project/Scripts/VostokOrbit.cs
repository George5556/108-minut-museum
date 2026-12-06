using UnityEngine;

namespace Museum
{
    public class VostokOrbit : MonoBehaviour
    {
        public Transform pivot;
        public float speed = 18f;
        public bool active;

        public void Toggle()
        {
            active = !active;
        }

        private void Update()
        {
            if (!active || pivot == null) return;
            pivot.Rotate(Vector3.forward, speed * Time.deltaTime, Space.Self);
        }
    }
}
