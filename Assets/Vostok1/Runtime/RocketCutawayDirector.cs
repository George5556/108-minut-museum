using UnityEngine;

// Camera director for the cutaway showcase. The rocket disassembles, then the
// camera cuts to the engine, the opened tank, the descent module and back out.
[RequireComponent(typeof(Camera))]
public class RocketCutawayDirector : MonoBehaviour
{
    struct Shot
    {
        public float start;
        public float end;
        public Vector3 from;
        public Vector3 to;
        public Vector3 targetFrom;
        public Vector3 targetTo;
        public float fovFrom;
        public float fovTo;
        public string label;

        public Shot(float start, float end,
                    Vector3 from, Vector3 to,
                    Vector3 targetFrom, Vector3 targetTo,
                    float fovFrom, float fovTo, string label)
        {
            this.start = start;
            this.end = end;
            this.from = from;
            this.to = to;
            this.targetFrom = targetFrom;
            this.targetTo = targetTo;
            this.fovFrom = fovFrom;
            this.fovTo = fovTo;
            this.label = label;
        }
    }

    public float startDelay = 0.4f;
    public float timeOverride = -1f;

    Camera cam;
    Shot[] shots;
    Texture2D bar;
    GUIStyle labelStyle;

    float ShowTime => timeOverride >= 0f ? timeOverride : Time.time - startDelay;

    void Awake()
    {
        cam = GetComponent<Camera>();
        shots = new[]
        {
            new Shot(0.0f, 4.5f,
                     new Vector3(34f, 24f, 78f), new Vector3(32f, 23f, 74f),
                     new Vector3(0f, 18f, 0f), new Vector3(0f, 18f, 0f),
                     41f, 40f, "ВОСТОК-К · 8К72К"),
            new Shot(4.5f, 7.5f,
                     new Vector3(-10.5f, 6.2f, 13.5f), new Vector3(-9.2f, 5.2f, 11.8f),
                     new Vector3(-5.3f, 3.0f, 2.2f), new Vector3(-5.3f, 3.2f, 2.2f),
                     39f, 37f, "ТОПЛИВНЫЙ БАК И КАМЕРА СГОРАНИЯ"),
            new Shot(7.5f, 10.5f,
                     new Vector3(7.2f, -0.8f, 7.0f), new Vector3(6.2f, -1.3f, 6.0f),
                     new Vector3(3.3f, -3.5f, 1.2f), new Vector3(3.3f, -3.6f, 1.2f),
                     34f, 32f, "ДВИГАТЕЛЬНАЯ УСТАНОВКА РД-108"),
            new Shot(10.5f, 14.0f,
                     new Vector3(5.8f, 42.8f, 7.2f), new Vector3(4.9f, 42.2f, 6.2f),
                     new Vector3(3.2f, 41.7f, -0.3f), new Vector3(3.2f, 41.6f, -0.3f),
                     35f, 33f, "СПАСАТЕЛЬНАЯ КАПСУЛА «ВОСТОК»"),
            new Shot(14.0f, 18.0f,
                     new Vector3(34f, 24f, 78f), new Vector3(31f, 22.5f, 72f),
                     new Vector3(0f, 18f, 0f), new Vector3(0f, 18f, 0f),
                     41f, 40f, "ЧЕТЫРЕ ОТСЕКА · РАЗРЕЗ"),
        };

        bar = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        bar.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.62f));
        bar.Apply();
    }

    void Update()
    {
        float t = ShowTime;
        if (t < 0f) t = 0f;

        int index = shots.Length - 1;
        for (int i = 0; i < shots.Length; i++)
        {
            if (t < shots[i].end)
            {
                index = i;
                break;
            }
        }

        var s = shots[index];
        float k = Mathf.Clamp01((t - s.start) / Mathf.Max(0.001f, s.end - s.start));
        k = Mathf.SmoothStep(0f, 1f, k);

        cam.transform.position = Vector3.Lerp(s.from, s.to, k);
        Vector3 target = Vector3.Lerp(s.targetFrom, s.targetTo, k);
        cam.transform.rotation = Quaternion.LookRotation(target - cam.transform.position, Vector3.up);
        cam.fieldOfView = Mathf.Lerp(s.fovFrom, s.fovTo, k);
    }

    void OnGUI()
    {
        float t = ShowTime;
        if (t < 0f) return;

        int index = shots.Length - 1;
        for (int i = 0; i < shots.Length; i++)
        {
            if (t < shots[i].end)
            {
                index = i;
                break;
            }
        }

        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Max(16, Mathf.RoundToInt(Screen.height * 0.027f)),
                fontStyle = FontStyle.Bold,
                wordWrap = false
            };
        }

        const float barHeight = 64f;
        var rect = new Rect(0f, Screen.height - barHeight, Screen.width, barHeight);
        GUI.DrawTexture(rect, bar);

        labelStyle.normal.textColor = new Color(0.92f, 0.94f, 1f, 0.95f);
        GUI.Label(new Rect(20f, Screen.height - barHeight + 6f,
                           Screen.width - 40f, barHeight - 12f),
                  shots[index].label, labelStyle);

        float progress = Mathf.Clamp01((t - shots[index].start) /
                                      Mathf.Max(0.001f, shots[index].end - shots[index].start));
        var line = new Rect(40f, Screen.height - 10f,
                            (Screen.width - 80f) * progress, 2f);
        GUI.color = new Color(0.55f, 0.8f, 1f, 0.9f);
        GUI.DrawTexture(line, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
