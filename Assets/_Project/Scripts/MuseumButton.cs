using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    public enum MuseumAction
    {
        None,
        VostokHatch,
        VostokOrient,
        VostokBrake,
        EnginePurge,
        EngineSpin,
        EngineIgnite,
        Sk1Hose,
        Sk1Pressure,
        Sk1Visor,
        FinalLaunch,
        PauseOpen,
        PauseResume,
        PauseRestart,
        PauseQuit,
        GuideQuestion1,
        GuideQuestion2,
        GuideQuestion3,
        GuideQuestion4,
        GuideQuestion5,
        TeleportStart,
        TeleportVostok,
        TeleportSk1,
        TeleportAssembly,
        TeleportHub
    }

    [RequireComponent(typeof(XRSimpleInteractable))]
    public class MuseumButton : MonoBehaviour
    {
        public MuseumAction action;
        public Renderer buttonRenderer;
        public Color idleColor = new Color(0.15f, 0.55f, 0.62f);
        public Color hoverColor = new Color(0.35f, 0.95f, 1f);
        public Color disabledColor = new Color(0.12f, 0.13f, 0.14f);
        public bool startsEnabled = true;

        public VostokExhibit vostok;
        public EngineExhibit engine;
        public Sk1Exhibit sk1;
        public FinaleController finale;
        public PauseMenuManager pauseMenu;
        public GuideController guide;
        public QuestManager quest;
        public RoomTeleporter teleporter;

        private XRSimpleInteractable _interactable;
        private MaterialPropertyBlock _block;
        private bool _enabled;

        public bool IsEnabled { get { return _enabled; } }

        private void Awake()
        {
            _interactable = GetComponent<XRSimpleInteractable>();
            _block = new MaterialPropertyBlock();
            if (buttonRenderer == null) buttonRenderer = GetComponentInChildren<Renderer>();
            _interactable.selectEntered.AddListener(OnSelected);
            _interactable.hoverEntered.AddListener(OnHoverEnter);
            _interactable.hoverExited.AddListener(OnHoverExit);
            SetEnabled(startsEnabled);
        }

        private void OnDestroy()
        {
            if (_interactable == null) return;
            _interactable.selectEntered.RemoveListener(OnSelected);
            _interactable.hoverEntered.RemoveListener(OnHoverEnter);
            _interactable.hoverExited.RemoveListener(OnHoverExit);
        }

        public void SetEnabled(bool value)
        {
            _enabled = value;
            if (_interactable != null) _interactable.enabled = value;
            ApplyColor(value ? idleColor : disabledColor, value ? 0.2f : 0.0f);
        }

        // Editor autopilot and debug tools use the same path as an XR select.
        public void Activate()
        {
            if (_enabled) OnSelected(null);
        }

        private void OnHoverEnter(HoverEnterEventArgs args)
        {
            if (_enabled) ApplyColor(hoverColor, 1.2f);
        }

        private void OnHoverExit(HoverExitEventArgs args)
        {
            if (_enabled) ApplyColor(idleColor, 0.2f);
        }

#if UNITY_EDITOR
        private void OnMouseDown()
        {
            // Editor-only fallback: play mode without a headset can click the 3D buttons.
            if (_enabled) OnSelected(null);
        }
#endif

        private void OnSelected(SelectEnterEventArgs args)
        {
            if (!_enabled) return;
            if (MuseumAudio.Instance != null) MuseumAudio.Instance.Beep();
            switch (action)
            {
                case MuseumAction.VostokHatch:
                    if (vostok != null) vostok.PressHatch();
                    break;
                case MuseumAction.VostokOrient:
                    if (vostok != null) vostok.PressOrient();
                    break;
                case MuseumAction.VostokBrake:
                    if (vostok != null) vostok.PressBrake();
                    break;
                case MuseumAction.EnginePurge:
                    if (engine != null) engine.PressPurge();
                    break;
                case MuseumAction.EngineSpin:
                    if (engine != null) engine.PressSpin();
                    break;
                case MuseumAction.EngineIgnite:
                    if (engine != null) engine.PressIgnite();
                    break;
                case MuseumAction.Sk1Hose:
                    if (sk1 != null) sk1.PressHose();
                    break;
                case MuseumAction.Sk1Pressure:
                    if (sk1 != null) sk1.PressPressure();
                    break;
                case MuseumAction.Sk1Visor:
                    if (sk1 != null) sk1.PressVisor();
                    break;
                case MuseumAction.FinalLaunch:
                    if (finale != null) finale.Launch();
                    break;
                case MuseumAction.PauseOpen:
                    if (pauseMenu != null) pauseMenu.OpenPause();
                    break;
                case MuseumAction.PauseResume:
                    if (pauseMenu != null) pauseMenu.Resume();
                    break;
                case MuseumAction.PauseRestart:
                    if (pauseMenu != null) pauseMenu.Restart();
                    break;
                case MuseumAction.PauseQuit:
                    if (pauseMenu != null) pauseMenu.Quit();
                    break;
                case MuseumAction.GuideQuestion1:
                    if (guide != null) guide.AnswerQuestion(0);
                    break;
                case MuseumAction.GuideQuestion2:
                    if (guide != null) guide.AnswerQuestion(1);
                    break;
                case MuseumAction.GuideQuestion3:
                    if (guide != null) guide.AnswerQuestion(2);
                    break;
                case MuseumAction.GuideQuestion4:
                    if (guide != null) guide.AnswerQuestion(3);
                    break;
                case MuseumAction.GuideQuestion5:
                    if (guide != null) guide.AnswerQuestion(4);
                    break;
                case MuseumAction.TeleportStart:
                case MuseumAction.TeleportVostok:
                case MuseumAction.TeleportSk1:
                case MuseumAction.TeleportAssembly:
                case MuseumAction.TeleportHub:
                    if (teleporter != null) teleporter.Teleport(action);
                    break;
            }
        }

        private void ApplyColor(Color color, float emission)
        {
            if (buttonRenderer == null) return;
            _block.Clear();
            _block.SetColor("_BaseColor", color);
            _block.SetColor("_EmissionColor", color * emission);
            buttonRenderer.SetPropertyBlock(_block);
        }
    }
}
