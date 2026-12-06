using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Museum
{
    public class TutorialVideoController : MonoBehaviour
    {
        public static bool IsShowing { get; private set; }

        public TMP_FontAsset font;
        public string fileName = "tutorial.mp4";
        public float screenDistance = 2.0f;

        private GameObject _root;
        private RenderTexture _renderTexture;
        private VideoPlayer _player;
        private AudioSource _audio;
        private bool _finished;

        private void Awake()
        {
            IsShowing = true;
        }

        private void Start()
        {
            BuildScreen();
            PlayVideo();
        }

        private void Update()
        {
            // In the headset there is no keyboard, so let A/X or B/Y skip too.
            if (WasSkipButtonPressed(XRNode.LeftHand) || WasSkipButtonPressed(XRNode.RightHand))
            {
                Skip();
                return;
            }
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current == null) return;
            if (Keyboard.current.escapeKey.wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame ||
                Keyboard.current.enterKey.wasPressedThisFrame)
                Skip();
#endif
        }

        private static bool WasSkipButtonPressed(XRNode node)
        {
            UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(node);
            if (!device.isValid) return false;
            bool pressed;
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out pressed) && pressed) return true;
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out pressed) && pressed) return true;
            return false;
        }

        private void BuildScreen()
        {
            Camera cam = Camera.main;
            if (cam == null) cam = FindObjectOfType<Camera>();
            if (cam == null)
            {
                Finish();
                return;
            }

            _root = new GameObject("TutorialVideo");
            _root.transform.SetParent(cam.transform, false);
            _root.transform.localPosition = new Vector3(0f, 0f, screenDistance);
            _root.transform.localRotation = Quaternion.identity;
            // World-space UI faces the camera from its back here; flip the whole
            // screen so the video and labels read normally.
            _root.transform.localScale = new Vector3(-1f, 1f, 1f);

            Material wood = LitMaterial(new Color(0.16f, 0.11f, 0.075f), 0.25f, 0.35f);
            Material brass = LitMaterial(new Color(0.52f, 0.36f, 0.18f), 0.7f, 0.4f);
            Material cream = LitMaterial(new Color(0.92f, 0.86f, 0.74f), 0f, 0.25f);

            // Backing and brass frame.
            GameObject backing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backing.name = "Backing";
            backing.transform.SetParent(_root.transform, false);
            backing.transform.localPosition = new Vector3(0f, 0f, 0.025f);
            backing.transform.localScale = new Vector3(1.40f, 0.84f, 0.025f);
            backing.GetComponent<Renderer>().sharedMaterial = wood;
            Destroy(backing.GetComponent<Collider>());

            AddFrameBar("FrameTop", new Vector3(0f, 0.41f, -0.005f), new Vector3(1.34f, 0.025f, 0.02f), brass);
            AddFrameBar("FrameBottom", new Vector3(0f, -0.41f, -0.005f), new Vector3(1.34f, 0.025f, 0.02f), brass);
            AddFrameBar("FrameLeft", new Vector3(-0.665f, 0f, -0.005f), new Vector3(0.025f, 0.80f, 0.02f), brass);
            AddFrameBar("FrameRight", new Vector3(0.665f, 0f, -0.005f), new Vector3(0.025f, 0.80f, 0.02f), brass);

            _renderTexture = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32);
            _renderTexture.Create();

            GameObject canvasGo = new GameObject("VideoCanvas", typeof(RectTransform), typeof(Canvas));
            canvasGo.transform.SetParent(_root.transform, false);
            canvasGo.transform.localPosition = Vector3.zero;
            canvasGo.transform.localScale = Vector3.one * 0.001f;
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;
            RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(1280f, 720f);

            GameObject rawGo = new GameObject("VideoImage", typeof(RectTransform), typeof(RawImage));
            rawGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rawRect = rawGo.GetComponent<RectTransform>();
            rawRect.sizeDelta = new Vector2(1280f, 720f);
            rawRect.anchoredPosition = Vector2.zero;
            RawImage raw = rawGo.GetComponent<RawImage>();
            raw.texture = _renderTexture;
            // The RenderTexture is sampled mirrored by this world-space setup.
            raw.uvRect = new Rect(1f, 0f, -1f, 1f);
            raw.raycastTarget = false;

            // Title.
            Transform titleCanvas = CreateTextCanvas("TitleCanvas", new Vector3(0f, 0.46f, 0f), new Vector2(1500f, 100f));
            TextMeshProUGUI title = AddText(titleCanvas, "Title", "ОБУЧЕНИЕ · 108 МИНУТ", 40f, new Color(0.94f, 0.88f, 0.76f));
            title.alignment = TextAlignmentOptions.Center;

            // Skip button, a physical 3D target so XR rays can reach it.
            GameObject skip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            skip.name = "SkipButton";
            skip.transform.SetParent(_root.transform, false);
            skip.transform.localPosition = new Vector3(0f, -0.50f, 0.03f);
            skip.transform.localScale = new Vector3(0.62f, 0.13f, 0.05f);
            skip.GetComponent<Renderer>().sharedMaterial = brass;
            XRSimpleInteractable interactable = skip.AddComponent<XRSimpleInteractable>();
            TutorialSkipButton skipButton = skip.AddComponent<TutorialSkipButton>();
            skipButton.tutorial = this;

            Transform skipCanvas = CreateTextCanvas("SkipCanvas", new Vector3(0f, -0.50f, 0.0f), new Vector2(650f, 120f));
            TextMeshProUGUI skipLabel = AddText(skipCanvas, "Label", "ПРОПУСТИТЬ ОБУЧЕНИЕ", 30f, new Color(0.10f, 0.08f, 0.06f));
            skipLabel.alignment = TextAlignmentOptions.Center;

            Transform hintCanvas = CreateTextCanvas("HintCanvas", new Vector3(0f, -0.61f, 0f), new Vector2(1100f, 70f));
            TextMeshProUGUI hint = AddText(hintCanvas, "Hint", "ЛУЧ + ТРИГГЕР · A / X · ESC", 18f, new Color(0.78f, 0.71f, 0.58f));
            hint.alignment = TextAlignmentOptions.Center;
        }

        private void AddFrameBar(string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = name;
            bar.transform.SetParent(_root.transform, false);
            bar.transform.localPosition = localPos;
            bar.transform.localScale = scale;
            bar.GetComponent<Renderer>().sharedMaterial = mat;
            Destroy(bar.GetComponent<Collider>());
        }

        private Transform CreateTextCanvas(string name, Vector3 localPos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas));
            go.transform.SetParent(_root.transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = Vector3.one * 0.001f;
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 101;
            go.GetComponent<RectTransform>().sizeDelta = size;
            return go.transform;
        }

        private TextMeshProUGUI AddText(Transform canvas, string name, string text, float size, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(canvas, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(1400f, 120f);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.font = font != null ? font : TMP_Settings.defaultFontAsset;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.text = text;
            tmp.enableWordWrapping = false;
            tmp.raycastTarget = false;
            return tmp;
        }

        private Material LitMaterial(Color color, float metallic, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_Color", color);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            return mat;
        }

        private void PlayVideo()
        {
            string path = Path.Combine(Application.streamingAssetsPath, fileName);
            if (!File.Exists(path))
            {
                Debug.LogWarning("[Tutorial] Video not found: " + path);
                Finish();
                return;
            }

            _audio = _root.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.spatialBlend = 0f;
            _audio.volume = 1f;

            _player = _root.AddComponent<VideoPlayer>();
            _player.playOnAwake = false;
            _player.isLooping = false;
            _player.renderMode = VideoRenderMode.RenderTexture;
            _player.targetTexture = _renderTexture;
            _player.audioOutputMode = VideoAudioOutputMode.AudioSource;
            _player.EnableAudioTrack(0, true);
            _player.SetTargetAudioSource(0, _audio);
            _player.url = new System.Uri(path).AbsoluteUri;
            _player.prepareCompleted += OnPrepared;
            _player.errorReceived += OnVideoError;
            _player.loopPointReached += OnVideoEnd;
            _player.Prepare();
        }

        private void OnPrepared(VideoPlayer source)
        {
            if (_finished) return;
            source.Play();
        }

        private void OnVideoError(VideoPlayer source, string message)
        {
            Debug.LogWarning("[Tutorial] Video error: " + message);
            Finish();
        }

        private void OnVideoEnd(VideoPlayer source)
        {
            Finish();
        }

        public void Skip()
        {
            Finish();
        }

        private void Finish()
        {
            if (_finished) return;
            _finished = true;
            IsShowing = false;

            if (_player != null)
            {
                _player.Stop();
                _player.prepareCompleted -= OnPrepared;
                _player.errorReceived -= OnVideoError;
                _player.loopPointReached -= OnVideoEnd;
            }
            if (_audio != null) _audio.Stop();
            if (_renderTexture != null)
            {
                _renderTexture.Release();
                Destroy(_renderTexture);
            }
            if (_root != null) Destroy(_root);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            IsShowing = false;
        }
    }
}
