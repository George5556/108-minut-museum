using UnityEngine;

namespace Museum
{
    public class SolarSystemHologram : MonoBehaviour
    {
        public Transform[] orbitPivots;
        public float[] orbitSpeeds;
        public Transform sun;
        public float sunSpin = 6f;
        public Vector3 orbitAxis = Vector3.forward;
        public bool active = true;

        private void Update()
        {
            if (!active) return;

            float dt = Time.deltaTime;
            int count = orbitPivots != null ? orbitPivots.Length : 0;
            if (orbitSpeeds != null && orbitSpeeds.Length < count)
                count = orbitSpeeds.Length;

            for (int i = 0; i < count; i++)
            {
                if (orbitPivots[i] == null) continue;
                orbitPivots[i].Rotate(orbitAxis, orbitSpeeds[i] * dt, Space.Self);
            }

            if (sun != null)
                sun.Rotate(orbitAxis, sunSpin * dt, Space.Self);
        }
    }
}
