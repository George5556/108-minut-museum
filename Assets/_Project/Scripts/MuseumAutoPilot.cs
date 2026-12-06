using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

namespace Museum
{
    // Editor-only smoke test. It drives the same MuseumButton.Activate() path
    // as the XR ray and checks the quest, assembly and finale state after each
    // step. Launch it from Museum/Auto Test/Run Full Pass.
    public class MuseumAutoPilot : MonoBehaviour
    {
        private GuideController _guide;
        private QuestManager _quest;
        private RoomTeleporter _teleporter;
        private RocketAssemblyManager _assembly;
        private FinaleController _finale;
        private RocketInventory _inventory;
        private Sk1Exhibit _sk1;
        private AssemblyPlanBoard _planBoard;
        private TMP_Text _hudText;
        private bool _failed;

        private void Start()
        {
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            yield return SkipTutorial();
            BuildHud();

            float waited = 0f;
            while ((_quest == null || _assembly == null || _inventory == null || _teleporter == null) && waited < 6f)
            {
                _quest = QuestManager.Instance;
                _assembly = RocketAssemblyManager.Instance;
                _inventory = RocketInventory.Instance != null ? RocketInventory.Instance : FindObjectOfType<RocketInventory>();
                _teleporter = FindObjectOfType<RoomTeleporter>();
                _guide = FindObjectOfType<GuideController>();
                _finale = FindObjectOfType<FinaleController>();
                _sk1 = FindObjectOfType<Sk1Exhibit>();
                _planBoard = FindObjectOfType<AssemblyPlanBoard>();
                waited += Time.deltaTime;
                yield return null;
            }

            if (_quest == null || _assembly == null || _inventory == null || _teleporter == null || _guide == null)
            {
                Fail("не найдены менеджеры музея");
                yield break;
            }

            int grabModules = FindObjectsOfType<XRGrabInteractable>()
                .Count(g => g.GetComponent<RocketPartGrab>() != null);
            if (grabModules < 4 || FindObjectsOfType<XRSocketInteractor>().Length < 4)
            {
                Fail("нет четырёх граб-модулей или XR-гнёзд");
                yield break;
            }

            SetStatus("проверяю вопросы гида");
            for (int i = 0; i < 5; i++)
            {
                MuseumAction action = (MuseumAction)((int)MuseumAction.GuideQuestion1 + i);
                MuseumButton button = FindButton(action, null);
                if (button == null)
                {
                    Fail("нет кнопки вопроса " + (i + 1));
                    yield break;
                }

                string before = _guide != null && _guide.speechText != null ? _guide.speechText.text : "";
                button.Activate();
                yield return new WaitForSeconds(0.35f);
                string after = _guide != null && _guide.speechText != null ? _guide.speechText.text : "";
                if (_guide != null && after == before)
                {
                    Fail("вопрос " + (i + 1) + " не открыл ответ");
                    yield break;
                }
            }

            yield return Press(MuseumAction.TeleportStart, null, "портал «Старт»", 2.6f);
            if (_failed) yield break;
            yield return Press(MuseumAction.EnginePurge, "Room_Start", "продувка", 2.3f);
            if (_failed) yield break;
            yield return Press(MuseumAction.EngineSpin, "Room_Start", "турбонасос", 2.4f);
            if (_failed) yield break;
            yield return Press(MuseumAction.EngineIgnite, "Room_Start", "зажигание", 2.8f);
            if (_failed) yield break;
            if (!_quest.IsStageDone(0)) { Fail("зал «Старт» не засчитан"); yield break; }
            yield return TestKiosk("Room_Start", "Старт");
            if (_failed) yield break;

            yield return Press(MuseumAction.TeleportVostok, null, "портал «Виток»", 2.6f);
            if (_failed) yield break;
            yield return Press(MuseumAction.VostokHatch, "Room_Vostok", "люк", 2.3f);
            if (_failed) yield break;
            yield return Press(MuseumAction.VostokOrient, "Room_Vostok", "ориентация", 2.3f);
            if (_failed) yield break;
            yield return Press(MuseumAction.VostokBrake, "Room_Vostok", "торможение", 2.8f);
            if (_failed) yield break;
            if (!_quest.IsStageDone(1)) { Fail("зал «Виток» не засчитан"); yield break; }
            yield return TestKiosk("Room_Vostok", "Виток");
            if (_failed) yield break;

            yield return Press(MuseumAction.TeleportSk1, null, "портал «Возвращение»", 2.6f);
            if (_failed) yield break;
            yield return Press(MuseumAction.Sk1Hose, "Room_SK1", "шланг", 2.3f);
            if (_failed) yield break;
            yield return Press(MuseumAction.Sk1Pressure, "Room_SK1", "давление", 2.4f);
            if (_failed) yield break;
            yield return Press(MuseumAction.Sk1Visor, "Room_SK1", "визор", 2.8f);
            if (_failed) yield break;
            if (!_quest.IsStageDone(2)) { Fail("зал «Возвращение» не засчитан"); yield break; }
            if (_sk1 != null && _sk1.visorGlass != null)
            {
                Material glass = _sk1.visorGlass.material;
                if (glass.HasProperty("_BaseColor") && glass.GetColor("_BaseColor").a < 0.8f)
                {
                    Fail("визор не запотел");
                    yield break;
                }
            }
            yield return TestKiosk("Room_SK1", "Возвращение");
            if (_failed) yield break;

            yield return Press(MuseumAction.FinalLaunch, null, "открыть портал", 2.6f);
            if (_failed) yield break;
            if (!_assembly.PortalOpen) { Fail("портал не открылся"); yield break; }

            _teleporter.Teleport(MuseumAction.TeleportAssembly);
            yield return new WaitForSeconds(2.8f);
            SetStatus("сборочный цех: забираю модули");

            RocketPartId[] ids = { RocketPartId.Stage1, RocketPartId.Stage2, RocketPartId.Stage3, RocketPartId.Head };
            foreach (RocketPartId id in ids)
            {
                RocketPartCollector collector = FindObjectsOfType<RocketPartCollector>(true)
                    .FirstOrDefault(c => c.partId == id && c.gameObject.activeInHierarchy);
                if (collector == null)
                {
                    Fail("нет стенда модуля " + id);
                    yield break;
                }

                int before = _inventory.PartCount;
                SetStatus("забираю " + collector.displayName);
                collector.TryCollect();
                yield return new WaitForSeconds(3.4f);
                if (_inventory.PartCount != before + 1)
                {
                    Fail("модуль " + id + " не попал в инвентарь");
                    yield break;
                }
            }

            SetStatus("устанавливаю модули на стапель");
            int expected = 0;
            foreach (RocketPartId id in ids)
            {
                RocketPartSocket socket = FindObjectsOfType<RocketPartSocket>(true)
                    .FirstOrDefault(s => s.partId == id);
                if (socket == null)
                {
                    Fail("нет гнезда модуля " + id);
                    yield break;
                }

                socket.Install();
                expected++;
                yield return new WaitForSeconds(0.6f);
                if (_assembly.InstalledCount != expected)
                {
                    Fail("гнездо " + id + " не засчитано");
                    yield break;
                }

                if (_planBoard != null && _planBoard.lines != null &&
                    !_planBoard.lines.text.Contains(expected + " / 4"))
                {
                    Fail("план сборки не обновился после " + expected + " модуля");
                    yield break;
                }
            }

            if (!_assembly.RocketComplete) { Fail("ракета не собрана"); yield break; }
            if (_assembly.sockets == null)
            {
                Fail("нет гнёзд сборки");
                yield break;
            }
            for (int i = 0; i < _assembly.sockets.Length; i++)
            {
                RocketPartSocket socket = _assembly.sockets[i];
                if (socket == null || socket.installedPart == null || !socket.installedPart.activeSelf)
                {
                    Fail("модуль " + i + " не появился на стапеле горизонтально");
                    yield break;
                }
            }
            yield return TestKiosk("Room_Assembly", "Сборочный цех");
            if (_failed) yield break;

            yield return Press(MuseumAction.FinalLaunch, null, "запуск ракеты", 0.8f);
            if (_failed) yield break;
            yield return new WaitForSeconds(4.8f);

            if (!_quest.AllComplete) { Fail("квест не завершён"); yield break; }
            if (_finale != null && _finale.finalPanel != null && _finale.finalPanel.activeSelf)
            {
                Fail("финальная панель всё ещё видна");
                yield break;
            }
            if (_finale != null && _finale.confetti != null &&
                (!_finale.confetti.isPlaying || _finale.confetti.particleCount == 0))
            {
                Fail("конфетти не запустилось");
                yield break;
            }

            SetStatus("AUTOTEST PASS · всё работает");
            Debug.Log("[AutoPilot] PASS: guide, 3 rooms, kiosks, portal, 4 modules, plan board, finale and confetti.");
        }

        private IEnumerator SkipTutorial()
        {
            float wait = 0f;
            TutorialVideoController tutorial = null;
            while (tutorial == null && wait < 3f)
            {
                tutorial = FindObjectOfType<TutorialVideoController>();
                wait += Time.deltaTime;
                yield return null;
            }
            if (tutorial != null)
            {
                tutorial.Skip();
                yield return new WaitForSeconds(0.4f);
            }
        }

        private void BuildHud()
        {
            Camera camera = Camera.main;
            if (camera == null) return;

            GameObject root = new GameObject("AutoPilotHUD");
            root.transform.SetParent(camera.transform, false);
            root.transform.localPosition = new Vector3(0f, 0.22f, 1.4f);
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = new Vector3(-1f, 1f, 1f);

            GameObject canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(RawImage));
            canvasGo.transform.SetParent(root.transform, false);
            canvasGo.transform.localPosition = Vector3.zero;
            canvasGo.transform.localScale = Vector3.one * 0.001f;
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 300;
            RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(760f, 120f);
            RawImage background = canvasGo.GetComponent<RawImage>();
            background.texture = Texture2D.whiteTexture;
            background.color = new Color(0.055f, 0.045f, 0.035f, 0.88f);
            background.raycastTarget = false;

            GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(canvasGo.transform, false);
            textGo.transform.localPosition = Vector3.zero;
            textGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            RectTransform textRect = textGo.GetComponent<RectTransform>();
            textRect.sizeDelta = new Vector2(730f, 100f);
            _hudText = textGo.GetComponent<TextMeshProUGUI>();
            TMP_FontAsset font = null;
            GuideController guide = FindObjectOfType<GuideController>();
            if (guide != null && guide.speechText != null) font = guide.speechText.font;
            if (font == null)
            {
                TextMeshProUGUI existing = FindObjectOfType<TextMeshProUGUI>();
                if (existing != null) font = existing.font;
            }
            if (font == null) font = TMP_Settings.defaultFontAsset;
            _hudText.font = font;
            _hudText.fontSize = 26f;
            _hudText.color = new Color(0.95f, 0.90f, 0.79f);
            _hudText.alignment = TextAlignmentOptions.Center;
            _hudText.enableWordWrapping = true;
            _hudText.raycastTarget = false;
            Shadow shadow = textGo.AddComponent<Shadow>();
            shadow.effectColor = Color.black;
            shadow.effectDistance = new Vector2(1f, -1f);
        }

        private IEnumerator Press(MuseumAction action, string room, string label, float wait)
        {
            MuseumButton button = FindButton(action, room);
            if (button == null)
            {
                Fail("не найдена кнопка: " + label);
                yield break;
            }
            if (!button.IsEnabled)
            {
                Fail("кнопка выключена: " + label);
                yield break;
            }

            SetStatus("нажимаю: " + label);
            button.Activate();
            yield return new WaitForSeconds(wait);
        }

        private IEnumerator TestKiosk(string room, string label)
        {
            yield return Press(MuseumAction.TeleportHub, room, "ФОЙЕ · " + label, 2.8f);
            if (_failed) yield break;

            if (_teleporter != null && _teleporter.hubSpawn != null && Camera.main != null)
            {
                Vector3 head = Camera.main.transform.position;
                Vector3 hub = _teleporter.hubSpawn.position;
                if (Mathf.Abs(head.x - hub.x) > 3f || Mathf.Abs(head.z - hub.z) > 3f)
                    Fail("кнопка ФОЙЕ не вернула в фойе (" + label + ")");
            }
        }

        private MuseumButton FindButton(MuseumAction action, string roomName)
        {
            Transform room = roomName != null
                ? (GameObject.Find("MUSEUM/Exhibits/" + roomName) != null
                    ? GameObject.Find("MUSEUM/Exhibits/" + roomName).transform
                    : null)
                : null;

            foreach (MuseumButton button in FindObjectsOfType<MuseumButton>(true))
            {
                if (button.action != action) continue;
                if (!button.gameObject.activeInHierarchy) continue;
                if (room != null && !button.transform.IsChildOf(room)) continue;
                return button;
            }
            return null;
        }

        private void SetStatus(string message)
        {
            if (_hudText != null)
            {
                _hudText.color = new Color(0.95f, 0.90f, 0.79f);
                _hudText.text = "АВТОТЕСТ · " + message;
            }
            Debug.Log("[AutoPilot] " + message);
        }

        private void Fail(string message)
        {
            _failed = true;
            if (_hudText != null)
            {
                _hudText.color = new Color(1f, 0.45f, 0.35f);
                _hudText.text = "АВТОТЕСТ · FAIL\n" + message;
            }
            Debug.LogError("[AutoPilot] FAIL: " + message);
        }
    }
}
