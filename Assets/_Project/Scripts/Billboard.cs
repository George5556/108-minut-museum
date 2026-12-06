using UnityEngine;

namespace Museum
{
    public class Billboard : MonoBehaviour
    {
        public Transform target;
        public bool lockY = false;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 direction = target.position - transform.position;
            if (lockY) direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }
    }
}
