using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Museum
{
    public class PauseMenuManager : MonoBehaviour
    {
        public GameObject panel;
        public Transform head;

        public bool IsPaused { get; private set; }

        private void Start()
        {
            if (head == null && Camera.main != null) head = Camera.main.transform;
            if (panel != null) panel.SetActive(false);
        }

        private void Update()
        {
            if (TutorialVideoController.IsShowing) return;

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
#else
            if (Input.GetKeyDown(KeyCode.Escape))
#endif
            {
                if (IsPaused) Resume(); else OpenPause();
            }
        }

        public void OpenPause()
        {
            if (IsPaused || TutorialVideoController.IsShowing) return;
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(440f, 0.06f);
            IsPaused = true;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            if (panel != null && head != null)
            {
                panel.SetActive(true);
                panel.transform.position = head.position + head.forward * 1.15f;
                Vector3 forward = head.position - panel.transform.position;
                if (forward.sqrMagnitude > 0.001f)
                    panel.transform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
            }
        }

        public void Resume()
        {
            if (!IsPaused) return;
            IsPaused = false;
            if (panel != null) panel.SetActive(false);
            Time.timeScale = 1f;
            AudioListener.pause = false;
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep(660f, 0.06f);
        }

        public void Restart()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Quit()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
