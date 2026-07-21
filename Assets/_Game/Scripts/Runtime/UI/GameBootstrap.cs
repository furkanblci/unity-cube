using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityLearn.CodeRunner;
using UnityLearn.Localization;
using UnityLearn.Missions;
using UnityLearn.Progression;

namespace UnityLearn.UI
{
    /// <summary>
    /// Oyun sahnesini çalışma zamanında kurar: kod editörü, görev paneli,
    /// konsol ve ilerleme göstergesi. Sahneye tek başına eklenmesi yeterlidir.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        private static readonly Color32 TopBarColor = new Color32(45, 45, 48, 255);
        private static readonly Color32 PanelColor = new Color32(37, 37, 38, 255);
        private static readonly Color32 RunButtonColor = new Color32(14, 99, 156, 255);
        private static readonly Color32 StopButtonColor = new Color32(190, 55, 50, 255);
        private static readonly Color32 ResetButtonColor = new Color32(70, 70, 74, 255);
        private static readonly Color32 TextColor = new Color32(212, 212, 212, 255);
        private static readonly Color32 RunningGreen = new Color32(80, 200, 120, 255);

        private const int MaxConsoleLines = 100;
        private const int VisibleConsoleLines = 14;

        private TMP_FontAsset _uiFont;
        private TMP_FontAsset _monoFont;

        private CodeEditor _codeEditor;
        private TextMeshProUGUI _missionTitle;
        private TextMeshProUGUI _missionDescription;
        private TextMeshProUGUI _consoleText;
        private TextMeshProUGUI _xpText;
        private TextMeshProUGUI _observeLabel;
        private TextMeshProUGUI _viewToggleLabel;
        private CanvasGroup _panelsGroup;
        private Button _runButton;

        private Course _course;
        private MainMenu _menu;
        private TextMeshProUGUI _rankText;
        private int _lastLevel;

        // Faz 3: yıldızlar + başarımlar
        private static readonly Color32 StarGold = new Color32(240, 200, 80, 255);
        private static readonly Color32 StarEmpty = new Color32(58, 58, 62, 255);
        private readonly Image[] _starPips = new Image[3];
        private readonly HashSet<string> _sessionFailed = new HashSet<string>();
        private TextMeshProUGUI _solutionLabel;
        private CanvasGroup _toastGroup;
        private TextMeshProUGUI _toastText;
        private Coroutine _toastRoutine;
        private TextMeshProUGUI _gameHud;
        private Application.LogCallback _hudCapture;

        // Kutlama katmanı (görev geçince)
        private CanvasGroup _celebrationGroup;
        private TextMeshProUGUI _celebrationTitle;
        private TextMeshProUGUI _celebrationXp;
        private readonly Image[] _celebrationStars = new Image[3];
        private Coroutine _celebrationRoutine;

        private Mission _mission;
        private GameObject _missionTarget;
        private bool _sceneViewActive;
        private bool _samplingInProgress;
        /// <summary>Oyuncunun sahnede halen çalışan MonoBehaviour'u (Durdur'a kadar yaşar).</summary>
        private Component _activeStudentComponent;
        private TextMeshProUGUI _runButtonLabel;
        private Image _runButtonImage;
        private TextMeshProUGUI _runningIndicator;
        private ScrollRect _consoleScroll;
        private Transform _canvasRoot;
        private RectTransform _progressFill;
        private TextMeshProUGUI _progressText;
        private readonly List<string> _consoleLines = new List<string>();

        private void Awake()
        {
            // Roslyn'in ilk derleme maliyetini oyuncu beklemeden arka planda öde.
            System.Threading.Tasks.Task.Run(() => UnityLearn.CodeRunner.CompileService.WarmUp());

            // Prosedürel ses motoru (tüm efektler koddan sentezlenir).
            var audio = gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            Sfx.Init(audio);

            _uiFont = UiFactory.CreateUiFont();
            _monoFont = UiFactory.CreateMonoFont();

            EnsureEventSystem();
            BuildUi();

            _lastLevel = LevelSystem.LevelFor(ProgressService.Current.Xp);
            UpdateXpLabel();

            AppendConsole($"<color=#4CAF50>{Loc.Get("ui.title")} hazır. İlk görevin seni bekliyor!</color>");

            // İlk kez oynayan için mini yönlendirme (arkadaş testleri için önemli).
            if (ProgressService.Current.CompletedMissions.Count == 0)
            {
                AppendConsole("<color=#808080>Solda görev anlatımı, sağda kod editörü: kodu yaz, Çalıştır'a bas.</color>");
                AppendConsole("<color=#808080>Takılırsan sağ alttaki Çözümü Göster hep yanında. Bol şans!</color>");
            }

            // Başarım açılınca toast + konsol duyurusu
            Achievements.OnUnlocked += OnAchievementUnlocked;

            // Ana menü en üstte açılır; class seçilince oyun başlar.
            var menuGo = new GameObject("MainMenu");
            menuGo.transform.SetParent(_canvasRoot, false);
            _menu = menuGo.AddComponent<MainMenu>();
            _menu.OnStartCourse = StartCourse;
            _menu.Build(_canvasRoot, _uiFont, _monoFont);
        }

        private void OnDestroy()
        {
            Achievements.OnUnlocked -= OnAchievementUnlocked;
        }

        private void OnAchievementUnlocked(Achievements.Achievement achievement)
        {
            Sfx.Play(Sfx.Id.Achievement);
            ShowToast($"<b>BAŞARIM: {achievement.Title}</b>\n<size=14>{achievement.Description}</size>");
            AppendConsole($"<color=#50C878>— Başarım açıldı: <b>{achievement.Title}</b></color>");
        }

        /// <summary>Menüden class seçilince: son class kaydedilir, sıradaki görev yüklenir.</summary>
        private void StartCourse(Course course)
        {
            _course = course;
            ProgressService.Current.LastCourseId = course.Id;
            ProgressService.Save();

            var next = course.Missions.FirstOrDefault(
                           m => !ProgressService.Current.CompletedMissions.Contains(m.Id))
                       ?? course.Missions.Last();
            LoadMission(next);
            UpdateProgressBar();
            _menu.Hide();
        }

        private void OpenMenu()
        {
            if (_samplingInProgress) return;
            StopStudentCode(false);
            SetSceneView(false);
            _menu.Show();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;

            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            go.transform.SetSiblingIndex(0);
        }

        private void BuildUi()
        {
            var canvasGo = new GameObject("GameCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var root = canvasGo.transform;
            _canvasRoot = root;

            // ---- Ana paneller kabı: Sahne görünümünde topluca gizlenir.
            var panelsGo = new GameObject("MainPanels", typeof(RectTransform), typeof(CanvasGroup));
            panelsGo.transform.SetParent(root, false);
            var panelsRt = panelsGo.GetComponent<RectTransform>();
            UiFactory.Stretch(panelsRt, Vector2.zero, Vector2.zero);
            _panelsGroup = panelsGo.GetComponent<CanvasGroup>();
            var panels = panelsGo.transform;

            // ---- Üst bar (her görünümde kalır)
            var topBar = UiFactory.CreatePanel("TopBar", root, TopBarColor);
            topBar.anchorMin = new Vector2(0, 1);
            topBar.anchorMax = new Vector2(1, 1);
            topBar.pivot = new Vector2(0.5f, 1);
            topBar.offsetMin = new Vector2(0, -56);
            topBar.offsetMax = new Vector2(0, 0);

            // Üst barın altında ince mavi vurgu çizgisi
            var accent = UiFactory.CreatePanel("Accent", topBar, RunButtonColor);
            accent.anchorMin = new Vector2(0, 0);
            accent.anchorMax = new Vector2(1, 0);
            accent.pivot = new Vector2(0.5f, 0);
            accent.offsetMin = new Vector2(0, 0);
            accent.offsetMax = new Vector2(0, 2);

            // Menü butonu (sol uç)
            var menuButton = UiFactory.CreateButton("MenuButton", topBar, _uiFont, Loc.Get("menu.to_menu"), ResetButtonColor, OpenMenu);
            var menuRt = menuButton.GetComponent<RectTransform>();
            menuRt.anchorMin = new Vector2(0, 0);
            menuRt.anchorMax = new Vector2(0, 1);
            menuRt.pivot = new Vector2(0, 0.5f);
            menuRt.offsetMin = new Vector2(10, 9);
            menuRt.offsetMax = new Vector2(100, -9);
            menuButton.GetComponentInChildren<TextMeshProUGUI>().fontSize = 17;

            var gameTitle = UiFactory.CreateLabel("GameTitle", topBar, _uiFont, 21, Color.white, TextAlignmentOptions.Left);
            gameTitle.textWrappingMode = TextWrappingModes.NoWrap;
            UiFactory.Stretch(gameTitle.rectTransform, new Vector2(116, 24), new Vector2(-1400, -2));
            gameTitle.text = $"<b>{Loc.Get("ui.title")}</b>";

            // Rütbe/level (başlığın altında ince satır)
            _rankText = UiFactory.CreateLabel("RankLabel", topBar, _uiFont, 13, RunningGreen, TextAlignmentOptions.Left);
            _rankText.textWrappingMode = TextWrappingModes.NoWrap;
            UiFactory.Stretch(_rankText.rectTransform, new Vector2(116, 4), new Vector2(-1400, -30));

            _xpText = UiFactory.CreateLabel("XpLabel", topBar, _uiFont, 24, new Color32(255, 200, 60, 255), TextAlignmentOptions.Right);
            UiFactory.Stretch(_xpText.rectTransform, new Vector2(20, 0), new Vector2(-20, 0));

            // Sahne/Kod görünüm düğmesi (XP'nin solunda)
            var viewToggle = UiFactory.CreateButton("ViewToggle", topBar, _uiFont,
                Loc.Get("ui.scene_view"), ResetButtonColor, OnViewToggleClicked);
            var toggleRt = viewToggle.GetComponent<RectTransform>();
            toggleRt.anchorMin = new Vector2(1, 0);
            toggleRt.anchorMax = new Vector2(1, 1);
            toggleRt.pivot = new Vector2(1, 0.5f);
            toggleRt.offsetMin = new Vector2(-280, 8);
            toggleRt.offsetMax = new Vector2(-140, -8);
            _viewToggleLabel = viewToggle.GetComponentInChildren<TextMeshProUGUI>();
            _viewToggleLabel.fontSize = 18;

            // İlerleme çubuğu: tamamlanan görev oranı (başarım hissi!)
            var progressBg = UiFactory.CreatePanel("ProgressBar", topBar, new Color32(24, 24, 24, 255), true);
            progressBg.anchorMin = new Vector2(0.34f, 0.5f);
            progressBg.anchorMax = new Vector2(0.56f, 0.5f);
            progressBg.offsetMin = new Vector2(0, -9);
            progressBg.offsetMax = new Vector2(0, 9);

            _progressFill = UiFactory.CreatePanel("Fill", progressBg, RunningGreen, true);
            _progressFill.anchorMin = Vector2.zero;
            _progressFill.anchorMax = new Vector2(0f, 1f);
            _progressFill.offsetMin = new Vector2(2, 2);
            _progressFill.offsetMax = new Vector2(-2, -2);

            _progressText = UiFactory.CreateLabel("ProgressText", progressBg, _uiFont, 14,
                Color.white, TextAlignmentOptions.Center);
            UiFactory.Stretch(_progressText.rectTransform, Vector2.zero, Vector2.zero);

            // ÇALIŞIYOR göstergesi: oyuncu kodu sahnedeyken yanıp söner.
            _runningIndicator = UiFactory.CreateLabel("RunningIndicator", topBar, _uiFont, 19,
                RunningGreen, TextAlignmentOptions.Right);
            var indicatorRt = _runningIndicator.rectTransform;
            indicatorRt.anchorMin = new Vector2(1, 0);
            indicatorRt.anchorMax = new Vector2(1, 1);
            indicatorRt.pivot = new Vector2(1, 0.5f);
            indicatorRt.offsetMin = new Vector2(-540, 0);
            indicatorRt.offsetMax = new Vector2(-292, 0);
            _runningIndicator.text = $"<b>{Loc.Get("ui.running")}</b>";
            _runningIndicator.gameObject.SetActive(false);

            // İzleme bildirimi (sahne görevinde kod çalışırken görünür)
            _observeLabel = UiFactory.CreateLabel("ObserveLabel", root, _uiFont, 26,
                new Color32(255, 216, 102, 255), TextAlignmentOptions.Center);
            var observeRt = _observeLabel.rectTransform;
            observeRt.anchorMin = new Vector2(0.5f, 1);
            observeRt.anchorMax = new Vector2(0.5f, 1);
            observeRt.pivot = new Vector2(0.5f, 1);
            observeRt.anchoredPosition = new Vector2(0, -76);
            observeRt.sizeDelta = new Vector2(900, 44);
            _observeLabel.gameObject.SetActive(false);

            // Oyun HUD'ı: oyuncunun "Skor:"/"Oyun bitti" logları ekranda dev yazı olur.
            _gameHud = UiFactory.CreateLabel("GameHud", root, _uiFont, 46, Color.white, TextAlignmentOptions.Center);
            _gameHud.fontStyle = FontStyles.Bold;
            var hudRt = _gameHud.rectTransform;
            hudRt.anchorMin = hudRt.anchorMax = new Vector2(0.5f, 1);
            hudRt.pivot = new Vector2(0.5f, 1);
            hudRt.anchoredPosition = new Vector2(0, -130);
            hudRt.sizeDelta = new Vector2(900, 64);
            _gameHud.gameObject.SetActive(false);

            // ---- Sol: görev paneli
            var missionPanel = UiFactory.CreatePanel("MissionPanel", panels, PanelColor, true);
            UiFactory.Place(missionPanel, new Vector2(0, 0), new Vector2(0.32f, 1f), 8);
            missionPanel.offsetMax = new Vector2(missionPanel.offsetMax.x, -64);

            _missionTitle = UiFactory.CreateLabel("MissionTitle", missionPanel, _uiFont, 26, Color.white, TextAlignmentOptions.TopLeft);
            _missionTitle.rectTransform.anchorMin = new Vector2(0, 1);
            _missionTitle.rectTransform.anchorMax = new Vector2(1, 1);
            _missionTitle.rectTransform.pivot = new Vector2(0.5f, 1);
            _missionTitle.rectTransform.offsetMin = new Vector2(16, -60);
            _missionTitle.rectTransform.offsetMax = new Vector2(-104, -12);

            // Görevler arası gezinme okları (test ve tekrar için serbest)
            var prevButton = UiFactory.CreateButton("PrevMission", missionPanel, _uiFont, "<", ResetButtonColor, OnPrevMission);
            var prevRt = prevButton.GetComponent<RectTransform>();
            prevRt.anchorMin = prevRt.anchorMax = new Vector2(1, 1);
            prevRt.pivot = new Vector2(1, 1);
            prevRt.offsetMin = new Vector2(-96, -52);
            prevRt.offsetMax = new Vector2(-56, -14);

            var nextButton = UiFactory.CreateButton("NextMission", missionPanel, _uiFont, ">", ResetButtonColor, OnNextMission);
            var nextRt = nextButton.GetComponent<RectTransform>();
            nextRt.anchorMin = nextRt.anchorMax = new Vector2(1, 1);
            nextRt.pivot = new Vector2(1, 1);
            nextRt.offsetMin = new Vector2(-50, -52);
            nextRt.offsetMax = new Vector2(-10, -14);

            // Yıldız pipleri: bu görevdeki en iyi dereceniz (küp temalı mini kareler)
            for (var i = 0; i < 3; i++)
            {
                var pip = UiFactory.CreatePanel($"StarPip{i}", missionPanel, StarEmpty, true);
                pip.anchorMin = pip.anchorMax = new Vector2(1, 1);
                pip.pivot = new Vector2(1, 1);
                pip.sizeDelta = new Vector2(16, 16);
                pip.anchoredPosition = new Vector2(-108 - (2 - i) * 22, -24);
                _starPips[i] = pip.GetComponent<Image>();
            }

            // Görev başlığının altında vurgu çizgisi
            var titleAccent = UiFactory.CreatePanel("TitleAccent", missionPanel, RunButtonColor);
            titleAccent.anchorMin = new Vector2(0, 1);
            titleAccent.anchorMax = new Vector2(1, 1);
            titleAccent.pivot = new Vector2(0.5f, 1);
            titleAccent.offsetMin = new Vector2(16, -62);
            titleAccent.offsetMax = new Vector2(-16, -60);

            _missionDescription = UiFactory.CreateLabel("MissionDescription", missionPanel, _uiFont, 21, TextColor, TextAlignmentOptions.TopLeft);
            UiFactory.Stretch(_missionDescription.rectTransform, new Vector2(16, 12), new Vector2(-16, -70));

            // ---- Sağ üst: kod editörü
            _codeEditor = UiFactory.CreateCodeField("CodeEditor", panels, _monoFont);
            var editorRt = _codeEditor.GetComponent<RectTransform>();
            UiFactory.Place(editorRt, new Vector2(0.32f, 0.36f), new Vector2(1f, 1f), 8);
            editorRt.offsetMax = new Vector2(editorRt.offsetMax.x, -64);

            // ---- Sağ orta: buton satırı
            var buttonRow = UiFactory.CreatePanel("ButtonRow", panels, new Color(0, 0, 0, 0));
            UiFactory.Place(buttonRow, new Vector2(0.32f, 0.29f), new Vector2(1f, 0.36f), 8);

            var runButton = UiFactory.CreateButton("RunButton", buttonRow, _uiFont, Loc.Get("ui.run"), RunButtonColor, OnRunClicked);
            _runButton = runButton;
            _runButtonLabel = runButton.GetComponentInChildren<TextMeshProUGUI>();
            _runButtonImage = runButton.GetComponent<Image>();
            var runRt = runButton.GetComponent<RectTransform>();
            runRt.anchorMin = new Vector2(0, 0);
            runRt.anchorMax = new Vector2(0, 1);
            runRt.pivot = new Vector2(0, 0.5f);
            runRt.offsetMin = new Vector2(0, 4);
            runRt.offsetMax = new Vector2(180, -4);

            var resetButton = UiFactory.CreateButton("ResetButton", buttonRow, _uiFont, Loc.Get("ui.reset"), ResetButtonColor, OnResetClicked);
            var resetRt = resetButton.GetComponent<RectTransform>();
            resetRt.anchorMin = new Vector2(0, 0);
            resetRt.anchorMax = new Vector2(0, 1);
            resetRt.pivot = new Vector2(0, 0.5f);
            resetRt.offsetMin = new Vector2(192, 4);
            resetRt.offsetMax = new Vector2(372, -4);

            // Çözüm butonu: küçük ve en sağda — kaza ile basılmasın, göz önünde durmasın.
            var solutionButton = UiFactory.CreateButton("SolutionButton", buttonRow, _uiFont, Loc.Get("ui.solution"), ResetButtonColor, OnSolutionClicked);
            var solutionRt = solutionButton.GetComponent<RectTransform>();
            solutionRt.anchorMin = new Vector2(1, 0);
            solutionRt.anchorMax = new Vector2(1, 1);
            solutionRt.pivot = new Vector2(1, 0.5f);
            solutionRt.offsetMin = new Vector2(-150, 10);
            solutionRt.offsetMax = new Vector2(0, -10);
            _solutionLabel = solutionButton.GetComponentInChildren<TextMeshProUGUI>();
            _solutionLabel.fontSize = 16;

            // Başarım bildirimi (toast): sağ üstte belirir, kendiliğinden kaybolur
            var toast = UiFactory.CreatePanel("Toast", root, new Color32(30, 40, 34, 245), true);
            toast.anchorMin = toast.anchorMax = new Vector2(1, 1);
            toast.pivot = new Vector2(1, 1);
            toast.sizeDelta = new Vector2(400, 70);
            toast.anchoredPosition = new Vector2(-16, -70);
            _toastGroup = toast.gameObject.AddComponent<CanvasGroup>();
            _toastGroup.blocksRaycasts = false;

            var toastAccent = UiFactory.CreatePanel("Accent", toast, RunningGreen, true);
            toastAccent.anchorMin = new Vector2(0, 0);
            toastAccent.anchorMax = new Vector2(0, 1);
            toastAccent.pivot = new Vector2(0, 0.5f);
            toastAccent.offsetMin = new Vector2(0, 0);
            toastAccent.offsetMax = new Vector2(6, 0);

            _toastText = UiFactory.CreateLabel("ToastText", toast, _uiFont, 17, Color.white, TextAlignmentOptions.Left);
            UiFactory.Stretch(_toastText.rectTransform, new Vector2(20, 6), new Vector2(-12, -6));
            toast.gameObject.SetActive(false);

            // Kutlama katmanı: görev geçilince ekran ortasında yıldızlı şölen
            var celebration = UiFactory.CreatePanel("Celebration", root, new Color32(16, 18, 22, 235), true);
            celebration.anchorMin = celebration.anchorMax = new Vector2(0.5f, 0.55f);
            celebration.sizeDelta = new Vector2(560, 240);
            _celebrationGroup = celebration.gameObject.AddComponent<CanvasGroup>();
            _celebrationGroup.blocksRaycasts = false;

            var celebrationAccent = UiFactory.CreatePanel("Accent", celebration, StarGold, true);
            celebrationAccent.anchorMin = new Vector2(0, 1);
            celebrationAccent.anchorMax = new Vector2(1, 1);
            celebrationAccent.pivot = new Vector2(0.5f, 1);
            celebrationAccent.offsetMin = new Vector2(0, -6);
            celebrationAccent.offsetMax = new Vector2(0, 0);

            _celebrationTitle = UiFactory.CreateLabel("Title", celebration, _uiFont, 34, Color.white, TextAlignmentOptions.Center);
            _celebrationTitle.fontStyle = FontStyles.Bold;
            _celebrationTitle.rectTransform.anchorMin = new Vector2(0, 1);
            _celebrationTitle.rectTransform.anchorMax = new Vector2(1, 1);
            _celebrationTitle.rectTransform.pivot = new Vector2(0.5f, 1);
            _celebrationTitle.rectTransform.offsetMin = new Vector2(16, -76);
            _celebrationTitle.rectTransform.offsetMax = new Vector2(-16, -18);

            for (var i = 0; i < 3; i++)
            {
                var star = UiFactory.CreatePanel($"Star{i}", celebration, StarEmpty, true);
                star.anchorMin = star.anchorMax = new Vector2(0.5f, 0.45f);
                star.sizeDelta = new Vector2(52, 52);
                star.anchoredPosition = new Vector2((i - 1) * 76, 0);
                _celebrationStars[i] = star.GetComponent<Image>();
            }

            _celebrationXp = UiFactory.CreateLabel("Xp", celebration, _uiFont, 24, StarGold, TextAlignmentOptions.Center);
            _celebrationXp.rectTransform.anchorMin = new Vector2(0, 0);
            _celebrationXp.rectTransform.anchorMax = new Vector2(1, 0);
            _celebrationXp.rectTransform.pivot = new Vector2(0.5f, 0);
            _celebrationXp.rectTransform.offsetMin = new Vector2(16, 14);
            _celebrationXp.rectTransform.offsetMax = new Vector2(-16, 54);

            celebration.gameObject.SetActive(false);

            // ---- Sağ alt: konsol
            var consolePanel = UiFactory.CreatePanel("ConsolePanel", panels, new Color32(24, 24, 24, 255), true);
            UiFactory.Place(consolePanel, new Vector2(0.32f, 0f), new Vector2(1f, 0.29f), 8);

            // Başlık şeridi: "Konsol" + Temizle
            var consoleHeader = UiFactory.CreatePanel("ConsoleHeader", consolePanel, new Color32(45, 45, 48, 255));
            consoleHeader.anchorMin = new Vector2(0, 1);
            consoleHeader.anchorMax = new Vector2(1, 1);
            consoleHeader.pivot = new Vector2(0.5f, 1);
            consoleHeader.offsetMin = new Vector2(0, -32);
            consoleHeader.offsetMax = new Vector2(0, 0);

            var consoleCaption = UiFactory.CreateLabel("Caption", consoleHeader, _uiFont, 18,
                new Color32(160, 160, 160, 255), TextAlignmentOptions.Left);
            UiFactory.Stretch(consoleCaption.rectTransform, new Vector2(12, 0), new Vector2(-12, 0));
            consoleCaption.text = Loc.Get("ui.console").ToUpperInvariant();

            var clearButton = UiFactory.CreateButton("ClearButton", consoleHeader, _uiFont,
                Loc.Get("ui.clear"), ResetButtonColor, OnClearConsoleClicked);
            var clearRt = clearButton.GetComponent<RectTransform>();
            clearRt.anchorMin = new Vector2(1, 0);
            clearRt.anchorMax = new Vector2(1, 1);
            clearRt.pivot = new Vector2(1, 0.5f);
            clearRt.offsetMin = new Vector2(-110, 3);
            clearRt.offsetMax = new Vector2(-4, -3);
            clearButton.GetComponentInChildren<TextMeshProUGUI>().fontSize = 16;

            // Metin alanı: maske + ScrollRect — tekerlekle geçmişe kaydırılabilir.
            var consoleViewport = new GameObject("ConsoleViewport", typeof(RectTransform), typeof(RectMask2D));
            consoleViewport.transform.SetParent(consolePanel, false);
            var consoleViewportRt = consoleViewport.GetComponent<RectTransform>();
            UiFactory.Stretch(consoleViewportRt, new Vector2(12, 8), new Vector2(-12, -36));

            // Tekerlek kaydırması için görünmez tıklama yüzeyi (etiketler raycast almaz).
            var scrollSurface = consoleViewport.AddComponent<Image>();
            scrollSurface.color = Color.clear;

            _consoleText = UiFactory.CreateLabel("ConsoleText", consoleViewport.transform, _monoFont, 18,
                TextColor, TextAlignmentOptions.TopLeft);
            var consoleTextRt = _consoleText.rectTransform;
            consoleTextRt.anchorMin = new Vector2(0, 1);
            consoleTextRt.anchorMax = new Vector2(1, 1);
            consoleTextRt.pivot = new Vector2(0.5f, 1);
            consoleTextRt.offsetMin = new Vector2(0, 0);
            consoleTextRt.offsetMax = new Vector2(0, 0);
            _consoleText.gameObject.AddComponent<ContentSizeFitter>().verticalFit =
                ContentSizeFitter.FitMode.PreferredSize;

            _consoleScroll = consoleViewport.AddComponent<ScrollRect>();
            _consoleScroll.content = consoleTextRt;
            _consoleScroll.viewport = consoleViewportRt;
            _consoleScroll.horizontal = false;
            _consoleScroll.vertical = true;
            _consoleScroll.movementType = ScrollRect.MovementType.Clamped;
            _consoleScroll.scrollSensitivity = 25f;
        }

        private void OnClearConsoleClicked()
        {
            _consoleLines.Clear();
            _consoleText.text = "";
        }

        private void Update()
        {
            // Oyuncu kodu sahnede yaşadığı sürece döngü koruması bütçesini her
            // kare tazele: tek karede takılan sonsuz döngü yine yakalanır ama
            // uzun süre çalışmak ceza yemez.
            if (_activeStudentComponent != null)
            {
                Guard.BeginRun();

                // ÇALIŞIYOR göstergesi nefes alır gibi yanıp söner.
                var pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 5f);
                var c = _runningIndicator.color;
                c.a = pulse;
                _runningIndicator.color = c;
            }
        }

        private void LoadMission(Mission mission)
        {
            StopStudentCode(false);

            // Önceki görevin izlerini temizle (çalışan kod, saçılan nesneler, hedef).
            _mission?.CleanupScene?.Invoke();
            if (_missionTarget != null) Destroy(_missionTarget);

            _mission = mission;
            UpdateMissionTitle();
            _missionDescription.text = mission.Description;
            _codeEditor.Text = mission.StarterCode;

            // Editör sekmesine dosya adı: şablondaki class adından türetilir.
            var match = System.Text.RegularExpressions.Regex.Match(mission.StarterCode, @"class\s+(\w+)");
            _codeEditor.SetFileName(match.Success ? match.Groups[1].Value + ".cs" : "Script.cs");

            _missionTarget = mission.SetupScene != null ? mission.SetupScene() : null;

            // Görev değişti: yıldız pipleri tazelenir.
            UpdateStarPips();
        }

        /// <summary>Başlık: "Görev 3/30: Hasar Hesabı" — tamamlananlar yeşil.</summary>
        private void UpdateMissionTitle()
        {
            if (_course == null || _mission == null) return;

            var index = _course.Missions.IndexOf(_mission);
            var completed = ProgressService.IsCompleted(_mission.Id);
            _missionTitle.text = $"{Loc.Get("ui.mission")} {index + 1}/{_course.Missions.Count}: {_mission.Title}";
            _missionTitle.color = completed ? (Color)RunningGreen : Color.white;
        }

        private void OnPrevMission() => NavigateMission(-1);
        private void OnNextMission() => NavigateMission(1);

        private void NavigateMission(int direction)
        {
            if (_samplingInProgress || _course == null) return;

            var index = _course.Missions.IndexOf(_mission) + direction;
            if (index < 0 || index >= _course.Missions.Count) return;

            LoadMission(_course.Missions[index]);
        }

        private void OnRunClicked()
        {
            if (_mission == null || _samplingInProgress) return;

            // Sahnede çalışan kod varken buton "Durdur" işlevindedir.
            if (_activeStudentComponent != null)
            {
                StopStudentCode(true);
                return;
            }

            Sfx.Play(Sfx.Id.RunStart);
            AppendConsole($"<color=#808080>— {Loc.Get("run.compiling")}</color>");

            if (_mission.Kind == MissionKind.SceneBehaviour)
            {
                StartCoroutine(RunSceneMission());
                return;
            }

            HandleReport(MissionRunner.Run(_mission, _codeEditor.Text));
        }

        /// <summary>
        /// Sahne görevi akışı: paneller gizlenir, oyuncu kodun sahneyi yönettiğini
        /// izler; doğrulama örneklemesi bitince paneller döner ama KOD ÇALIŞMAYA
        /// DEVAM EDER — oyuncu Durdur'a basana ya da göreve/sıfırlamaya kadar.
        /// </summary>
        private System.Collections.IEnumerator RunSceneMission()
        {
            // Her çalıştırma TAZE sahneyle başlar: önceki denemenin düşmüş kuşları,
            // eski boruları, dönmüş küpleri temizlenir — tekrarlanabilir test.
            _mission.CleanupScene?.Invoke();
            if (_missionTarget != null) Destroy(_missionTarget);
            _missionTarget = _mission.SetupScene != null ? _mission.SetupScene() : null;
            _mission.PrepareRun?.Invoke(_missionTarget);
            StartHudCapture();

            _samplingInProgress = true;
            _runButton.interactable = false;
            SetSceneView(true);
            _observeLabel.gameObject.SetActive(true);
            _observeLabel.text = string.IsNullOrEmpty(_mission.ObserveMessage)
                ? Loc.Get("run.observing")
                : _mission.ObserveMessage;

            MissionRunner.RunReport report = null;
            Component component = null;
            yield return MissionRunner.RunScene(_mission, _codeEditor.Text, _missionTarget,
                (r, c) => { report = r; component = c; });

            // Başarısız kod sahnede yaşamaya devam etmesin: oyuncu hemen
            // düzeltip tekrar Çalıştır'a basabilsin. Başarılıysa çalışmayı sürdürür.
            if (component != null && !report.Passed)
            {
                Destroy(component);
                component = null;
            }

            _activeStudentComponent = component;
            _observeLabel.gameObject.SetActive(false);
            SetSceneView(false);
            _runButton.interactable = true;
            _samplingInProgress = false;

            var running = component != null;
            _runButtonLabel.text = running ? Loc.Get("ui.stop") : Loc.Get("ui.run");
            _runButtonImage.color = running ? (Color)StopButtonColor : (Color)RunButtonColor;
            _runningIndicator.gameObject.SetActive(running);

            HandleReport(report);

            if (_activeStudentComponent != null)
                AppendConsole($"<color=#808080>— {Loc.Get("run.still_running")}</color>");
            else
                StopHudCapture();
        }

        /// <summary>Kutlama konfetisi: renkli mini küpler yukarıdan dönerek yağar.</summary>
        private System.Collections.IEnumerator ConfettiRoutine()
        {
            const int count = 26;
            const float duration = 1.8f;

            var pieces = new List<(RectTransform rt, Image img, float vx, float vy, float spin)>();
            for (var i = 0; i < count; i++)
            {
                var piece = UiFactory.CreatePanel("Confetti", _canvasRoot, AvatarView.Colors[Random.Range(0, AvatarView.Colors.Length)], true);
                piece.anchorMin = piece.anchorMax = new Vector2(0.5f, 0.78f);
                var size = Random.Range(10f, 20f);
                piece.sizeDelta = new Vector2(size, size);
                piece.anchoredPosition = new Vector2(Random.Range(-340f, 340f), Random.Range(-20f, 60f));
                piece.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

                var image = piece.GetComponent<Image>();
                image.raycastTarget = false;

                pieces.Add((piece, image,
                    Random.Range(-70f, 70f),        // yatay savrulma
                    Random.Range(-40f, 60f),        // ilk dikey hız (bazıları önce yükselir)
                    Random.Range(-320f, 320f)));    // dönüş
            }

            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                var fade = Mathf.Clamp01((duration - t) / 0.5f);
                for (var i = 0; i < pieces.Count; i++)
                {
                    var (rt, img, vx, vy, spin) = pieces[i];
                    var fallSpeed = vy - 420f * t; // yerçekimi
                    rt.anchoredPosition += new Vector2(vx, fallSpeed) * Time.deltaTime;
                    rt.Rotate(0, 0, spin * Time.deltaTime);

                    var c = img.color;
                    c.a = fade;
                    img.color = c;
                }
                yield return null;
            }

            foreach (var (rt, _, _, _, _) in pieces)
                Destroy(rt.gameObject);
        }

        /// <summary>Çarpışma/ölüm anında kısa ekran sarsıntısı — oyun hissi.</summary>
        private System.Collections.IEnumerator ShakeCameraRoutine()
        {
            var cam = Camera.main;
            if (cam == null) yield break;

            var original = cam.transform.localPosition;
            for (var t = 0f; t < 0.35f; t += Time.deltaTime)
            {
                var strength = Mathf.Lerp(0.18f, 0f, t / 0.35f);
                cam.transform.localPosition = original + (Vector3)(Random.insideUnitCircle * strength);
                yield return null;
            }
            cam.transform.localPosition = original;
        }

        /// <summary>Oyuncu loglarını HUD'a yansıtmaya başlar (Skor / Oyun bitti).</summary>
        private void StartHudCapture()
        {
            StopHudCapture();
            _gameHud.text = "";

            _hudCapture = (condition, stack, type) =>
            {
                if (type != LogType.Log) return;

                if (condition.StartsWith("Skor") || condition.Contains("Oyun bitti"))
                {
                    _gameHud.text = condition;
                    _gameHud.gameObject.SetActive(_sceneViewActive); // yalnız sahnede görünür
                }

                // Çarpışma/ölüm anında ekran sarsıntısı + tok bir "güm"
                if (condition.Contains("Çarpt") || condition.Contains("Oyun bitti"))
                {
                    Sfx.Play(Sfx.Id.Fail);
                    StartCoroutine(ShakeCameraRoutine());
                }
            };
            Application.logMessageReceived += _hudCapture;
        }

        private void StopHudCapture()
        {
            if (_hudCapture != null)
            {
                Application.logMessageReceived -= _hudCapture;
                _hudCapture = null;
            }
            if (_gameHud != null) _gameHud.gameObject.SetActive(false);
        }

        /// <summary>Sahnede çalışan oyuncu kodunu söker.</summary>
        private void StopStudentCode(bool announce)
        {
            StopHudCapture();

            if (_activeStudentComponent != null)
            {
                Destroy(_activeStudentComponent);
                _activeStudentComponent = null;
                Guard.EndRun();
                if (announce)
                    AppendConsole($"<color=#808080>— {Loc.Get("run.stopped")}</color>");
            }

            if (_runButtonLabel != null)
                _runButtonLabel.text = Loc.Get("ui.run");
            if (_runButtonImage != null)
                _runButtonImage.color = RunButtonColor;
            if (_runningIndicator != null)
                _runningIndicator.gameObject.SetActive(false);
        }

        private void HandleReport(MissionRunner.RunReport report)
        {
            _codeEditor.SetErrorLines(report.ErrorLines);

            foreach (var line in report.Lines)
                AppendConsole(line);

            if (!report.Passed)
            {
                _sessionFailed.Add(_mission.Id);
                Sfx.Play(Sfx.Id.Fail);

                if (report.ErrorLines.Count > 0)
                    Achievements.Unlock("merhaba-hata");
                if (report.Lines.Any(l => l.Contains("döngü")))
                    Achievements.Unlock("sonsuz-dongucu");
                return;
            }

            var stars = AwardStars(report);
            CheckMissionAchievements();

            UpdateXpLabel();
            UpdateMissionTitle();
            TryAdvanceMission();

            // Şölen zamanı!
            if (_celebrationRoutine != null) StopCoroutine(_celebrationRoutine);
            _celebrationRoutine = StartCoroutine(CelebrationRoutine(stars, report.XpAwarded, report.FirstCompletion));
        }

        /// <summary>Görev geçme kutlaması: başlık pop + yıldızların tek tek yanması + XP.</summary>
        private System.Collections.IEnumerator CelebrationRoutine(int stars, int xp, bool firstCompletion)
        {
            Sfx.Play(Sfx.Id.Success);
            StartCoroutine(ConfettiRoutine());

            _celebrationGroup.gameObject.SetActive(true);
            _celebrationGroup.alpha = 1f;
            _celebrationTitle.text = "GÖREV TAMAMLANDI!";
            _celebrationXp.text = firstCompletion ? $"+{xp} XP" : "Tekrar tamamlandı!";

            foreach (var star in _celebrationStars)
                star.color = StarEmpty;

            // Başlık pop animasyonu
            var titleRt = _celebrationTitle.rectTransform;
            for (var t = 0f; t < 1f; t += Time.deltaTime / 0.18f)
            {
                titleRt.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, 1f - (1f - t) * (1f - t));
                yield return null;
            }
            titleRt.localScale = Vector3.one;

            // Yıldızlar sırayla yanar — her biri bir üst notayla
            var starSounds = new[] { Sfx.Id.Star1, Sfx.Id.Star2, Sfx.Id.Star3 };
            for (var i = 0; i < stars && i < 3; i++)
            {
                yield return new WaitForSeconds(0.3f);
                Sfx.Play(starSounds[i]);
                _celebrationStars[i].color = StarGold;

                var starRt = _celebrationStars[i].rectTransform;
                for (var t = 0f; t < 1f; t += Time.deltaTime / 0.2f)
                {
                    var scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.5f;
                    starRt.localScale = Vector3.one * scale;
                    yield return null;
                }
                starRt.localScale = Vector3.one;
            }

            yield return new WaitForSeconds(1.4f);

            while (_celebrationGroup.alpha > 0f)
            {
                _celebrationGroup.alpha -= Time.deltaTime * 3f;
                yield return null;
            }
            _celebrationGroup.gameObject.SetActive(false);
        }

        /// <summary>
        /// Yıldız hesabı: 1) geçtin 2) çözüme hiç bakmadan 3) bonus
        /// (görevin özel koşulu; yoksa bu oturumda hiç hata almadan geçiş).
        /// </summary>
        private int AwardStars(MissionRunner.RunReport report)
        {
            var record = ProgressService.GetRecord(_mission.Id);
            var stars = 1;

            var noSolution = !record.UsedSolution;
            if (noSolution) stars++;

            var bonus = _mission.BonusCheck != null
                ? report.Context != null && _mission.BonusCheck(report.Context)
                : !_sessionFailed.Contains(_mission.Id);
            if (bonus) stars++;

            var previous = record.Stars;
            var stored = ProgressService.RecordStars(_mission.Id, stars);

            var detail = $"geçiş +1{(noSolution ? ", çözümsüz +1" : "")}{(bonus ? ", bonus +1" : "")}";
            AppendConsole($"<color=#F0C850>— Yıldız: {stars}/3 ({detail})</color>");

            if (!noSolution)
                AppendConsole("<color=#808080>   Çözüme bakılan görevde 2. yıldız kapalı.</color>");
            if (!bonus && !string.IsNullOrEmpty(_mission.BonusHint))
                AppendConsole($"<color=#808080>   Bonus yıldız için: {_mission.BonusHint}</color>");

            if (stored > previous) UpdateStarPips();
            return stars;
        }

        private void CheckMissionAchievements()
        {
            var completedCount = ProgressService.Current.CompletedMissions.Count;
            Achievements.Unlock("ilk-adim");
            if (completedCount >= 10) Achievements.Unlock("seri-uretici");
            if (_mission.Id.StartsWith("b3_")) Achievements.Unlock("fizikci");

            if (_course != null &&
                CourseCatalog.CompletedCount(_course, ProgressService.Current.CompletedMissions) == _course.Missions.Count &&
                _course.Id == "temel-kodlama")
                Achievements.Unlock("temel-saglam");

            var threeStarCount = ProgressService.Current.Records.Count(r => r.Stars >= 3);
            if (threeStarCount >= 5) Achievements.Unlock("yildiz-avcisi");
        }

        private void UpdateStarPips()
        {
            if (_mission == null) return;
            var stars = ProgressService.GetRecord(_mission.Id).Stars;
            for (var i = 0; i < 3; i++)
                _starPips[i].color = i < stars ? (Color)StarGold : (Color)StarEmpty;
        }

        private void ShowToast(string message)
        {
            _toastText.text = message;
            _toastGroup.gameObject.SetActive(true);
            if (_toastRoutine != null) StopCoroutine(_toastRoutine);
            _toastRoutine = StartCoroutine(ToastRoutine());
        }

        private System.Collections.IEnumerator ToastRoutine()
        {
            _toastGroup.alpha = 1f;
            yield return new WaitForSeconds(3.5f);
            while (_toastGroup.alpha > 0f)
            {
                _toastGroup.alpha -= Time.deltaTime * 2.5f;
                yield return null;
            }
            _toastGroup.gameObject.SetActive(false);
        }

        /// <summary>
        /// Görev geçilince OTOMATİK geçiş yapılmaz: oyuncu kodunu incelemek,
        /// değerlerle oynamak isteyebilir. Sadece yol gösterilir.
        /// </summary>
        private void TryAdvanceMission()
        {
            if (_course == null) return;

            var index = _course.Missions.IndexOf(_mission);
            if (index < _course.Missions.Count - 1)
                AppendConsole($"<color=#569CD6>— {Loc.Get("run.next_hint")}</color>");
            else
                AppendConsole($"<color=#50C878><b>— {_course.Title} class'ının SONUNA geldin! " +
                              "Menüden diğer class'lara göz at.</b></color>");
        }

        private void OnSolutionClicked()
        {
            if (_mission == null || _samplingInProgress) return;

            if (string.IsNullOrEmpty(_mission.SolutionCode))
            {
                AppendConsole("<color=#808080>— Bu görevin örnek çözümü yok.</color>");
                return;
            }

            // Tek tık, anında çözüm — yıldız etkisi sadece bilgi olarak düşülür.
            var firstLook = !ProgressService.GetRecord(_mission.Id).UsedSolution;
            ProgressService.MarkSolutionUsed(_mission.Id);

            StopStudentCode(false);
            _codeEditor.Text = _mission.SolutionCode;
            AppendConsole($"<color=#808080>— {Loc.Get("run.solution_loaded")}</color>");
            if (firstLook)
                AppendConsole("<color=#808080>   (Bu görevin \"çözümsüz geçiş\" yıldızı kapandı — dert etme, öğrenmek esas!)</color>");
        }

        private void OnViewToggleClicked()
        {
            // Kod çalışırken de serbest: oyuncu istediği an sahneyi izleyebilir.
            SetSceneView(!_sceneViewActive);
        }

        /// <summary>Sahne görünümü: paneller gizlenir, yalnızca üst bar kalır.</summary>
        private void SetSceneView(bool sceneView)
        {
            _sceneViewActive = sceneView;
            _panelsGroup.alpha = sceneView ? 0f : 1f;
            _panelsGroup.interactable = !sceneView;
            _panelsGroup.blocksRaycasts = !sceneView;
            _viewToggleLabel.text = sceneView ? Loc.Get("ui.code_view") : Loc.Get("ui.scene_view");

            // Gözlem mesajı ve oyun HUD'ı yalnızca sahne görünümüne aittir —
            // kod görünümüne geçince saklanır, sahneye dönünce geri gelir.
            _observeLabel.gameObject.SetActive(sceneView && _samplingInProgress);
            if (_gameHud != null)
                _gameHud.gameObject.SetActive(
                    sceneView && _hudCapture != null && !string.IsNullOrEmpty(_gameHud.text));

            // Sahne görünümünde UI odağını bırak: WASD kod alanına yazı yazmasın,
            // oyuncu kodundaki Keyboard okumaları temiz çalışsın.
            if (sceneView && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private void OnResetClicked()
        {
            if (_mission == null || _samplingInProgress) return;

            StopStudentCode(false);
            _codeEditor.Text = _mission.StarterCode;

            // Sahneyi başlangıç durumuna döndür (saçılan nesneler dahil).
            _mission.CleanupScene?.Invoke();
            if (_mission.SetupScene != null)
            {
                if (_missionTarget != null) Destroy(_missionTarget);
                _missionTarget = _mission.SetupScene();
            }

            AppendConsole("<color=#808080>— Kod ve sahne başlangıç durumuna döndü.</color>");
        }

        private void UpdateXpLabel()
        {
            var xp = ProgressService.Current.Xp;
            var level = LevelSystem.LevelFor(xp);

            _xpText.text = $"{xp} {Loc.Get("ui.xp")}";
            _rankText.text = $"Lv {level} • {LevelSystem.RankFor(level)}";

            // Level atlama kutlaması (+ yeni rütbe varsa)
            if (level > _lastLevel)
            {
                Sfx.Play(Sfx.Id.LevelUp);
                AppendConsole($"<color=#50C878><b>{Loc.Get("run.level_up")} Seviye {level}</b></color>");
                var rankChanged = LevelSystem.RankFor(level) != LevelSystem.RankFor(_lastLevel);
                if (rankChanged)
                    AppendConsole($"<color=#50C878>{Loc.Get("run.new_rank")} <b>{LevelSystem.RankFor(level)}</b></color>");
                ShowToast(rankChanged
                    ? $"<b>LEVEL {level}!</b>\n<size=14>Yeni rütbe: {LevelSystem.RankFor(level)}</size>"
                    : $"<b>LEVEL {level}!</b>\n<size=14>{LevelSystem.XpToNext(level)} XP sonra sıradaki seviye</size>");
                _lastLevel = level;
            }

            UpdateProgressBar();
        }

        private Coroutine _progressRoutine;

        private void UpdateProgressBar()
        {
            if (_course == null)
            {
                _progressFill.anchorMax = new Vector2(0f, 1f);
                _progressText.text = "";
                return;
            }

            var total = _course.Missions.Count;
            var completed = CourseCatalog.CompletedCount(_course, ProgressService.Current.CompletedMissions);
            _progressText.text = $"{completed}/{total}";

            // Çubuk hedefe yumuşakça dolar — anlık zıplama yok.
            var target = total == 0 ? 0f : (float)completed / total;
            if (_progressRoutine != null) StopCoroutine(_progressRoutine);
            _progressRoutine = StartCoroutine(AnimateProgressBar(target));
        }

        private System.Collections.IEnumerator AnimateProgressBar(float target)
        {
            var start = _progressFill.anchorMax.x;
            for (var t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
            {
                var eased = 1f - (1f - t) * (1f - t); // yavaşlayarak var
                _progressFill.anchorMax = new Vector2(Mathf.Lerp(start, target, eased), 1f);
                yield return null;
            }
            _progressFill.anchorMax = new Vector2(target, 1f);
        }

        private void AppendConsole(string line)
        {
            _consoleLines.Add(line);
            if (_consoleLines.Count > MaxConsoleLines)
                _consoleLines.RemoveRange(0, _consoleLines.Count - MaxConsoleLines);

            _consoleText.text = string.Join("\n", _consoleLines);

            // Yeni satır gelince dibe in (geçmişe kaydırma tekerlekle serbest).
            Canvas.ForceUpdateCanvases();
            _consoleScroll.verticalNormalizedPosition = 0f;
        }
    }
}
