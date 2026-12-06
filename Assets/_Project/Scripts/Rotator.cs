using UnityEngine;

namespace Museum
{
    public class Rotator : MonoBehaviour
    {
        public Vector3 axis = Vector3.up;
        public float speed = 90f;
        public bool active = true;

        private void Update()
        {
            if (active) transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
        }
    }
}
