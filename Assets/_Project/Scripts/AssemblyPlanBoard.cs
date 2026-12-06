using System.Text;
using TMPro;
using UnityEngine;

namespace Museum
{
    // Live four-step plan on the assembly hall chalkboard. The old board was a
    // static three-line label and never reflected the sockets.
    public class AssemblyPlanBoard : MonoBehaviour
    {
        public RocketAssemblyManager assembly;
        public TMP_Text lines;

        public string[] stepLabels =
        {
            "1. 1-Я СТУПЕНЬ",
            "2. 2-Я СТУПЕНЬ",
            "3. 3-Я СТУПЕНЬ",
            "4. ГОЛОВНОЙ БЛОК"
        };

        public Color doneColor = new Color(0.56f, 0.75f, 0.48f);
        public Color currentColor = new Color(0.88f, 0.72f, 0.45f);
        public Color waitingColor = new Color(0.55f, 0.50f, 0.42f);
        public Color counterColor = new Color(0.93f, 0.88f, 0.76f);

        private readonly StringBuilder _builder = new StringBuilder(256);

        private void Start()
        {
            if (assembly == null) assembly = FindObjectOfType<RocketAssemblyManager>();
            if (lines == null) lines = GetComponentInChildren<TMP_Text>();
            if (assembly != null) assembly.onProgressChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (assembly != null) assembly.onProgressChanged -= Refresh;
        }

        public void Refresh()
        {
            if (lines == null) return;

            bool[] installed = new bool[4];
            int count = 0;
            if (assembly != null && assembly.sockets != null)
            {
                for (int i = 0; i < installed.Length && i < assembly.sockets.Length; i++)
                {
                    installed[i] = assembly.sockets[i] != null && assembly.sockets[i].IsInstalled;
                    if (installed[i]) count++;
                }
            }

            int current = -1;
            for (int i = 0; i < installed.Length; i++)
            {
                if (!installed[i])
                {
                    current = i;
                    break;
                }
            }

            _builder.Length = 0;
            for (int i = 0; i < stepLabels.Length; i++)
            {
                string state;
                Color color;
                if (installed[i])
                {
                    state = "ГОТОВО";
                    color = doneColor;
                }
                else if (i == current)
                {
                    state = "СЕЙЧАС";
                    color = currentColor;
                }
                else
                {
                    state = "ЖДЁТ";
                    color = waitingColor;
                }

                _builder.Append("<color=#");
                _builder.Append(ColorUtility.ToHtmlStringRGB(color));
                _builder.Append('>');
                _builder.Append(stepLabels[i]);
                _builder.Append(" — ");
                _builder.Append(state);
                _builder.Append("</color>");
                if (i < stepLabels.Length - 1) _builder.Append('\n');
            }

            _builder.Append("\n\n<color=#");
            _builder.Append(ColorUtility.ToHtmlStringRGB(counterColor));
            _builder.Append(">СОБРАНО ");
            _builder.Append(count);
            _builder.Append(" / 4</color>");

            lines.text = _builder.ToString();
        }
    }
}
