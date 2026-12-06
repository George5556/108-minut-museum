using UnityEngine;

namespace Museum
{
    public class CutawayPanel : MonoBehaviour
    {
        public Transform highlight;
        public float[] rowY = { 0.18f, -0.06f, -0.30f, -0.54f };
        public int index;

        public void Next()
        {
            if (rowY == null || rowY.Length == 0 || highlight == null) return;
            index = (index + 1) % rowY.Length;
            Vector3 p = highlight.localPosition;
            p.y = rowY[index];
            highlight.localPosition = p;
        }
    }
}
