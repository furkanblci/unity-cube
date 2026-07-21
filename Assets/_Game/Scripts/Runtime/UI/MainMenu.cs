using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityLearn.Localization;
using UnityLearn.Missions;
using UnityLearn.Progression;

namespace UnityLearn.UI
{
    /// <summary>
    /// Unity Cube ana menüsü: Ana sayfa / Class'lar / Profil sayfaları.
    /// Tam ekran opak katman olarak oyunun üstünde durur; class seçilince gizlenir.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        private static readonly Color32 BgColor = new Color32(20, 21, 25, 255);
        private static readonly Color32 CardColor = new Color32(35, 36, 41, 255);
        private static readonly Color32 AccentBlue = new Color32(14, 99, 156, 255);
        private static readonly Color32 ButtonGray = new Color32(58, 58, 62, 255);
        private static readonly Color32 TextGray = new Color32(170, 170, 175, 255);
        private static readonly Color32 Green = new Color32(80, 200, 120, 255);

        /// <summary>Class kartlarının üst vurgu şeridi renkleri (sırayla).</summary>
        private static readonly Color32[] CardAccents =
        {
            new Color32(80, 170, 240, 255),   // mavi
            new Color32(150, 110, 240, 255),  // mor
            new Color32(240, 156, 60, 255),   // turuncu
            new Color32(96, 200, 120, 255),   // yeşil
        };

        /// <summary>Seçilen class ile oyunu başlatır (GameBootstrap bağlar).</summary>
        public Action<Course> OnStartCourse;

        private TMP_FontAsset _uiFont;
        private TMP_FontAsset _monoFont;

        private GameObject _root;
        private GameObject _homePage;
        private GameObject _coursesPage;
        private GameObject _profilePage;
        private GameObject _achievementsPage;
        private readonly List<(string id, Image icon, TextMeshProUGUI title)> _achievementRows =
            new List<(string, Image, TextMeshProUGUI)>();

        private AvatarView _homeAvatar;
        private TextMeshProUGUI _homeName;
        private TextMeshProUGUI _homeRank;
        private TextMeshProUGUI _homeStats;
        private AvatarView _profileAvatar;
        private TMP_InputField _nameInput;
        private TextMeshProUGUI _faceLabel;
        private TextMeshProUGUI _hatLabel;

        private int _colorIndex, _faceIndex, _hatIndex;
        private bool _firstRun;

        // ------------------------------------------------------------ kurulum

        public void Build(Transform canvasRoot, TMP_FontAsset uiFont, TMP_FontAsset monoFont)
        {
            _uiFont = uiFont;
            _monoFont = monoFont;

            _root = UiFactory.CreatePanel("MenuRoot", canvasRoot, BgColor).gameObject;
            UiFactory.Stretch(_root.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            _root.transform.SetAsLastSibling();

            _homePage = BuildHomePage();
            _coursesPage = BuildCoursesPage();
            _profilePage = BuildProfilePage();
            _achievementsPage = BuildAchievementsPage();

            var progress = ProgressService.Current;
            _firstRun = string.IsNullOrWhiteSpace(progress.PlayerName);

            if (_firstRun) ShowPage(_profilePage);
            else ShowHome();
        }

        public void Show()
        {
            _root.SetActive(true);
            ShowHome();
        }

        public void Hide() => _root.SetActive(false);

        private void ShowPage(GameObject page)
        {
            _homePage.SetActive(page == _homePage);
            _coursesPage.SetActive(page == _coursesPage);
            _profilePage.SetActive(page == _profilePage);
            _achievementsPage.SetActive(page == _achievementsPage);

            if (page == _profilePage) LoadProfileIntoEditor();
            if (page == _achievementsPage) RefreshAchievementRows();
        }

        private void ShowHome()
        {
            RefreshHomeInfo();
            ShowPage(_homePage);
        }

        // ------------------------------------------------------------ ana sayfa

        private GameObject BuildHomePage()
        {
            var page = NewPage("HomePage");

            // Arka plan dokusu: soluk, hafif dönük küp silüetleri
            AddDecorCube(page.transform, new Vector2(0.12f, 0.30f), 380, 18f, new Color(0.31f, 0.66f, 0.94f, 0.05f));
            AddDecorCube(page.transform, new Vector2(0.88f, 0.72f), 300, -14f, new Color(0.59f, 0.43f, 0.94f, 0.05f));
            AddDecorCube(page.transform, new Vector2(0.80f, 0.16f), 200, 28f, new Color(0.38f, 0.78f, 0.47f, 0.05f));

            var title = UiFactory.CreateLabel("Title", page.transform, _uiFont, 84, Color.white, TextAlignmentOptions.Center);
            Place(title.rectTransform, 0.5f, 0.86f, 900, 110);
            title.text = "UNITY <color=#50AAF0>CUBE</color>";
            title.fontStyle = FontStyles.Bold;

            var subtitle = UiFactory.CreateLabel("Subtitle", page.transform, _uiFont, 22, TextGray, TextAlignmentOptions.Center);
            Place(subtitle.rectTransform, 0.5f, 0.78f, 900, 34);
            subtitle.text = "Gerçek kod yaz. Gerçek Unity öğren.";

            // Avatar + isim + rütbe
            _homeAvatar = AvatarView.Create("HomeAvatar", page.transform, _monoFont, 110);
            PlaceRt(_homeAvatar.GetComponent<RectTransform>(), 0.5f, 0.64f);

            _homeName = UiFactory.CreateLabel("HomeName", page.transform, _uiFont, 30, Color.white, TextAlignmentOptions.Center);
            Place(_homeName.rectTransform, 0.5f, 0.55f, 600, 40);

            _homeRank = UiFactory.CreateLabel("HomeRank", page.transform, _uiFont, 20, Green, TextAlignmentOptions.Center);
            Place(_homeRank.rectTransform, 0.5f, 0.51f, 600, 30);

            _homeStats = UiFactory.CreateLabel("HomeStats", page.transform, _uiFont, 16, TextGray, TextAlignmentOptions.Center);
            Place(_homeStats.rectTransform, 0.5f, 0.475f, 700, 26);

            // Butonlar
            CreateMenuButton(page.transform, Loc.Get("menu.continue"), AccentBlue, 0.43f, OnContinueClicked);
            CreateMenuButton(page.transform, Loc.Get("menu.courses"), ButtonGray, 0.355f, () => ShowPage(_coursesPage));
            CreateMenuButton(page.transform, Loc.Get("menu.profile"), ButtonGray, 0.28f, () => ShowPage(_profilePage));
            CreateMenuButton(page.transform, Loc.Get("menu.achievements"), ButtonGray, 0.205f, () => ShowPage(_achievementsPage));
            CreateMenuButton(page.transform, Loc.Get("menu.quit"), ButtonGray, 0.13f, Application.Quit);

            var version = UiFactory.CreateLabel("Version", page.transform, _uiFont, 16, TextGray, TextAlignmentOptions.Center);
            Place(version.rectTransform, 0.5f, 0.05f, 600, 24);
            version.text = "v0.2 — erken test sürümü";

            // İmza (sağ alt köşe)
            var credit = UiFactory.CreateLabel("Credit", page.transform, _uiFont, 16, TextGray, TextAlignmentOptions.Right);
            credit.rectTransform.anchorMin = credit.rectTransform.anchorMax = new Vector2(1f, 0f);
            credit.rectTransform.pivot = new Vector2(1f, 0f);
            credit.rectTransform.anchoredPosition = new Vector2(-24, 18);
            credit.rectTransform.sizeDelta = new Vector2(400, 26);
            credit.text = "made by <b>Furkan Balcı</b>";

            return page;
        }

        private void RefreshHomeInfo()
        {
            var p = ProgressService.Current;
            var level = LevelSystem.LevelFor(p.Xp);
            _homeAvatar.Apply(p.AvatarColor, p.AvatarFace, p.AvatarHat);
            _homeName.text = string.IsNullOrWhiteSpace(p.PlayerName) ? "?" : p.PlayerName;
            _homeRank.text = $"Lv {level} • {LevelSystem.RankFor(level)}";
            _homeStats.text = $"{p.CompletedMissions.Count} görev  •  {ProgressService.TotalStars()} yıldız  •  " +
                              $"{Achievements.UnlockedCount()}/{Achievements.All.Count} başarım  •  {p.Xp} XP";
        }

        private void OnContinueClicked()
        {
            var course = CourseCatalog.GetById(ProgressService.Current.LastCourseId)
                         ?? CourseCatalog.All[0];
            if (course.ComingSoon) course = CourseCatalog.All[0];
            OnStartCourse?.Invoke(course);
        }

        // ------------------------------------------------------------ class'lar

        private GameObject BuildCoursesPage()
        {
            var page = NewPage("CoursesPage");
            AddHeader(page.transform, Loc.Get("menu.courses").ToUpperInvariant());

            // Kaydırmalı 4 sütunlu grid: class sayısı büyüdükçe aşağı uzar.
            const float cardW = 360f, cardH = 300f, gap = 24f;
            const int columns = 4;
            var count = CourseCatalog.All.Count;
            var rows = Mathf.CeilToInt(count / (float)columns);
            var gridW = columns * cardW + (columns - 1) * gap;
            var gridH = rows * cardH + (rows - 1) * gap;

            var viewport = new GameObject("CourseViewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
            viewport.transform.SetParent(page.transform, false);
            viewport.GetComponent<Image>().color = Color.clear; // tekerlek için tıklama yüzeyi
            var viewportRt = viewport.GetComponent<RectTransform>();
            viewportRt.anchorMin = new Vector2(0.5f, 0f);
            viewportRt.anchorMax = new Vector2(0.5f, 1f);
            viewportRt.sizeDelta = new Vector2(gridW + 8, 0);
            viewportRt.offsetMin = new Vector2(-(gridW + 8) / 2f, 40);
            viewportRt.offsetMax = new Vector2((gridW + 8) / 2f, -140);

            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            var contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0.5f, 1f);
            contentRt.anchorMax = new Vector2(0.5f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.sizeDelta = new Vector2(gridW, gridH);

            var scroll = viewport.AddComponent<ScrollRect>();
            scroll.content = contentRt;
            scroll.viewport = viewportRt;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30f;

            for (var i = 0; i < count; i++)
            {
                var col = i % columns;
                var row = i / columns;
                var x = -gridW / 2f + cardW / 2f + col * (cardW + gap);
                var y = -(cardH / 2f + row * (cardH + gap));
                BuildCourseCard(content.transform, CourseCatalog.All[i], x, y, cardW, cardH);
            }

            return page;
        }

        private void BuildCourseCard(Transform parent, Course course, float x, float y, float w, float h)
        {
            var card = UiFactory.CreatePanel($"Card_{course.Id}", parent, CardColor, true);
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 1f);
            card.sizeDelta = new Vector2(w, h);
            card.anchoredPosition = new Vector2(x, y);
            card.gameObject.AddComponent<RectMask2D>(); // içerik ASLA kart dışına taşamaz

            // Üst vurgu şeridi (her class'ın kendi rengi)
            var accentColor = CardAccents[CourseCatalog.All.IndexOf(course) % CardAccents.Length];
            var accent = UiFactory.CreatePanel("Accent", card, accentColor, true);
            accent.anchorMin = new Vector2(0, 1);
            accent.anchorMax = new Vector2(1, 1);
            accent.pivot = new Vector2(0.5f, 1);
            accent.offsetMin = new Vector2(0, -6);
            accent.offsetMax = new Vector2(0, 0);

            var title = UiFactory.CreateLabel("Title", card, _uiFont, 24, Color.white, TextAlignmentOptions.TopLeft);
            title.overflowMode = TextOverflowModes.Ellipsis;
            UiFactory.Stretch(title.rectTransform, new Vector2(20, h - 66), new Vector2(-20, -20));
            title.text = $"<b>{course.Title}</b>";

            var desc = UiFactory.CreateLabel("Desc", card, _uiFont, 17, TextGray, TextAlignmentOptions.TopLeft);
            desc.overflowMode = TextOverflowModes.Ellipsis;
            UiFactory.Stretch(desc.rectTransform, new Vector2(20, 62), new Vector2(-20, -70));
            desc.text = course.Description;

            // Kilit koşulları: içerik hazır değil (Yakında) ya da level yetmiyor.
            var playerLevel = LevelSystem.LevelFor(ProgressService.Current.Xp);
            var levelLocked = !course.ComingSoon && playerLevel < course.UnlockLevel;

            if (course.ComingSoon || levelLocked)
            {
                var chip = UiFactory.CreatePanel("LockChip", card, new Color32(50, 51, 58, 255), true);
                chip.anchorMin = chip.anchorMax = new Vector2(0, 0);
                chip.pivot = new Vector2(0, 0);
                chip.sizeDelta = new Vector2(200, 34);
                chip.anchoredPosition = new Vector2(16, 14);

                var chipText = UiFactory.CreateLabel("ChipText", chip, _uiFont, 15, TextGray, TextAlignmentOptions.Center);
                UiFactory.Stretch(chipText.rectTransform, Vector2.zero, Vector2.zero);
                chipText.text = course.ComingSoon
                    ? $"{Loc.Get("menu.coming_soon")} • Lv {course.UnlockLevel}"
                    : $"KİLİTLİ • Lv {course.UnlockLevel} gerekli";

                var dim = UiFactory.CreatePanel("Dim", card, new Color(0.08f, 0.08f, 0.1f, 0.5f), true);
                UiFactory.Stretch(dim, Vector2.zero, Vector2.zero);
                return;
            }

            // Oynanabilir: ilerleme çubuğu + sayaç
            var completed = CourseCatalog.CompletedCount(course, ProgressService.Current.CompletedMissions);
            var total = course.Missions.Count;

            var barBg = UiFactory.CreatePanel("BarBg", card, new Color32(24, 24, 28, 255), true);
            barBg.anchorMin = new Vector2(0, 0);
            barBg.anchorMax = new Vector2(1, 0);
            barBg.pivot = new Vector2(0.5f, 0);
            barBg.offsetMin = new Vector2(20, 16);
            barBg.offsetMax = new Vector2(-20, 28);

            var fill = UiFactory.CreatePanel("Fill", barBg, Green, true);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(total == 0 ? 0f : (float)completed / total, 1f);
            fill.offsetMin = new Vector2(1, 1);
            fill.offsetMax = new Vector2(-1, -1);

            var footer = UiFactory.CreateLabel("Footer", card, _uiFont, 16, Green, TextAlignmentOptions.BottomLeft);
            UiFactory.Stretch(footer.rectTransform, new Vector2(20, 34), new Vector2(-20, -34));
            footer.text = $"{completed}/{total} görev";

            var button = card.gameObject.AddComponent<Button>();
            button.targetGraphic = card.GetComponent<Image>();
            button.onClick.AddListener(() => OnStartCourse?.Invoke(course));

            var colors = button.colors;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            button.colors = colors;
        }

        // ------------------------------------------------------------ profil

        private GameObject BuildProfilePage()
        {
            var page = NewPage("ProfilePage");
            AddHeader(page.transform, Loc.Get("menu.profile").ToUpperInvariant());

            var hint = UiFactory.CreateLabel("Hint", page.transform, _uiFont, 20, TextGray, TextAlignmentOptions.Center);
            Place(hint.rectTransform, 0.5f, 0.78f, 800, 30);
            hint.text = Loc.Get("menu.create_profile");

            // Sol: büyük avatar önizleme
            _profileAvatar = AvatarView.Create("ProfileAvatar", page.transform, _monoFont, 200);
            PlaceRt(_profileAvatar.GetComponent<RectTransform>(), 0.34f, 0.52f);

            // Sağ: isim + seçenekler
            _nameInput = UiFactory.CreateTextInput("NameInput", page.transform, _uiFont, Loc.Get("menu.name_placeholder"));
            var nameRt = _nameInput.GetComponent<RectTransform>();
            nameRt.anchorMin = nameRt.anchorMax = new Vector2(0.62f, 0.66f);
            nameRt.sizeDelta = new Vector2(320, 52);

            // Renk paleti
            var colorCaption = UiFactory.CreateLabel("ColorCaption", page.transform, _uiFont, 18, TextGray, TextAlignmentOptions.Left);
            Place(colorCaption.rectTransform, 0.62f, 0.575f, 320, 26);
            colorCaption.text = Loc.Get("menu.color");

            for (var i = 0; i < AvatarView.Colors.Length; i++)
            {
                var index = i;
                var swatch = UiFactory.CreatePanel($"Swatch{i}", page.transform, AvatarView.Colors[i], true);
                swatch.anchorMin = swatch.anchorMax = new Vector2(0.62f, 0.52f);
                swatch.sizeDelta = new Vector2(34, 34);
                swatch.anchoredPosition = new Vector2(-160 + 17 + i * 42, 0);

                var b = swatch.gameObject.AddComponent<Button>();
                b.targetGraphic = swatch.GetComponent<Image>();
                b.onClick.AddListener(() => { _colorIndex = index; RefreshPreview(); });
            }

            // Yüz seçici
            _faceLabel = BuildOptionRow(page.transform, Loc.Get("menu.face"), 0.44f,
                () => { _faceIndex = (_faceIndex + AvatarView.Faces.Length - 1) % AvatarView.Faces.Length; RefreshPreview(); },
                () => { _faceIndex = (_faceIndex + 1) % AvatarView.Faces.Length; RefreshPreview(); });

            // Şapka seçici
            _hatLabel = BuildOptionRow(page.transform, Loc.Get("menu.hat"), 0.36f,
                () => { _hatIndex = (_hatIndex + AvatarView.HatCount - 1) % AvatarView.HatCount; RefreshPreview(); },
                () => { _hatIndex = (_hatIndex + 1) % AvatarView.HatCount; RefreshPreview(); });

            // Kaydet
            var save = UiFactory.CreateButton("SaveButton", page.transform, _uiFont, Loc.Get("menu.save"), AccentBlue, OnSaveProfile);
            var saveRt = save.GetComponent<RectTransform>();
            saveRt.anchorMin = saveRt.anchorMax = new Vector2(0.62f, 0.24f);
            saveRt.sizeDelta = new Vector2(320, 54);

            return page;
        }

        /// <summary>"< [etiket: değer] >" biçiminde seçici satırı kurar; değer etiketini döndürür.</summary>
        private TextMeshProUGUI BuildOptionRow(Transform parent, string caption, float y, Action onPrev, Action onNext)
        {
            var prev = UiFactory.CreateButton($"{caption}Prev", parent, _uiFont, "<", ButtonGray, onPrev);
            var prevRt = prev.GetComponent<RectTransform>();
            prevRt.anchorMin = prevRt.anchorMax = new Vector2(0.62f, y);
            prevRt.sizeDelta = new Vector2(44, 44);
            prevRt.anchoredPosition = new Vector2(-138, 0);

            var label = UiFactory.CreateLabel($"{caption}Value", parent, _uiFont, 20, Color.white, TextAlignmentOptions.Center);
            Place(label.rectTransform, 0.62f, y, 180, 40);

            var next = UiFactory.CreateButton($"{caption}Next", parent, _uiFont, ">", ButtonGray, onNext);
            var nextRt = next.GetComponent<RectTransform>();
            nextRt.anchorMin = nextRt.anchorMax = new Vector2(0.62f, y);
            nextRt.sizeDelta = new Vector2(44, 44);
            nextRt.anchoredPosition = new Vector2(138, 0);

            return label;
        }

        // ------------------------------------------------------------ başarımlar

        private GameObject BuildAchievementsPage()
        {
            var page = NewPage("AchievementsPage");
            AddHeader(page.transform, Loc.Get("menu.achievements").ToUpperInvariant());

            var all = Achievements.All;
            for (var i = 0; i < all.Count; i++)
            {
                var achievement = all[i];

                var row = UiFactory.CreatePanel($"Ach_{achievement.Id}", page.transform, CardColor, true);
                row.anchorMin = row.anchorMax = new Vector2(0.5f, 0.8f);
                row.sizeDelta = new Vector2(760, 72);
                row.anchoredPosition = new Vector2(0, -i * 82);

                var icon = UiFactory.CreatePanel("Icon", row, ButtonGray, true);
                icon.anchorMin = new Vector2(0, 0.5f);
                icon.anchorMax = new Vector2(0, 0.5f);
                icon.pivot = new Vector2(0, 0.5f);
                icon.sizeDelta = new Vector2(44, 44);
                icon.anchoredPosition = new Vector2(14, 0);

                var title = UiFactory.CreateLabel("Title", row, _uiFont, 20, Color.white, TextAlignmentOptions.Left);
                UiFactory.Stretch(title.rectTransform, new Vector2(74, 34), new Vector2(-16, -8));
                title.text = $"<b>{achievement.Title}</b>";

                var desc = UiFactory.CreateLabel("Desc", row, _uiFont, 15, TextGray, TextAlignmentOptions.Left);
                desc.overflowMode = TextOverflowModes.Ellipsis;
                UiFactory.Stretch(desc.rectTransform, new Vector2(74, 8), new Vector2(-16, -36));
                desc.text = achievement.Description;

                _achievementRows.Add((achievement.Id, icon.GetComponent<Image>(), title));
            }

            return page;
        }

        private void RefreshAchievementRows()
        {
            foreach (var (id, icon, title) in _achievementRows)
            {
                var unlocked = Achievements.Has(id);
                icon.color = unlocked ? Green : (Color)ButtonGray;
                title.color = unlocked ? Color.white : (Color)TextGray;
            }
        }

        private void LoadProfileIntoEditor()
        {
            var p = ProgressService.Current;
            _colorIndex = p.AvatarColor;
            _faceIndex = p.AvatarFace;
            _hatIndex = p.AvatarHat;
            _nameInput.SetTextWithoutNotify(p.PlayerName);
            RefreshPreview();
        }

        private void RefreshPreview()
        {
            _profileAvatar.Apply(_colorIndex, _faceIndex, _hatIndex);
            _faceLabel.text = $"{Loc.Get("menu.face")}: {AvatarView.Faces[_faceIndex]}";
            _hatLabel.text = $"{Loc.Get("menu.hat")}: {_hatIndex switch { 1 => "Kep", 2 => "Anten", _ => "Yok" }}";
        }

        private void OnSaveProfile()
        {
            var p = ProgressService.Current;
            p.PlayerName = string.IsNullOrWhiteSpace(_nameInput.text) ? "Oyuncu" : _nameInput.text.Trim();
            p.AvatarColor = _colorIndex;
            p.AvatarFace = _faceIndex;
            p.AvatarHat = _hatIndex;
            ProgressService.Save();

            _firstRun = false;
            ShowHome();
        }

        // ------------------------------------------------------------ ortak

        private GameObject NewPage(string name)
        {
            var page = new GameObject(name, typeof(RectTransform));
            page.transform.SetParent(_root.transform, false);
            UiFactory.Stretch(page.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            page.SetActive(false);
            return page;
        }

        private void AddHeader(Transform page, string title)
        {
            var label = UiFactory.CreateLabel("Header", page, _uiFont, 44, Color.white, TextAlignmentOptions.Center);
            Place(label.rectTransform, 0.5f, 0.9f, 800, 60);
            label.text = $"<b>{title}</b>";

            var back = UiFactory.CreateButton("BackButton", page, _uiFont, Loc.Get("menu.back"), ButtonGray, () =>
            {
                // İlk kuruluşta profil kaydedilmeden geri dönülmesin.
                if (_firstRun) return;
                ShowHome();
            });
            var backRt = back.GetComponent<RectTransform>();
            backRt.anchorMin = backRt.anchorMax = new Vector2(0.06f, 0.92f);
            backRt.sizeDelta = new Vector2(120, 48);
            back.GetComponentInChildren<TextMeshProUGUI>().fontSize = 18;
        }

        private void CreateMenuButton(Transform parent, string text, Color color, float y, Action onClick)
        {
            var button = UiFactory.CreateButton($"Btn_{text}", parent, _uiFont, text, color, onClick);
            var rt = button.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, y);
            rt.sizeDelta = new Vector2(300, 58);
        }

        private void AddDecorCube(Transform parent, Vector2 anchor, float size, float rotation, Color color)
        {
            var cube = UiFactory.CreatePanel("DecorCube", parent, color, true);
            cube.anchorMin = cube.anchorMax = anchor;
            cube.sizeDelta = new Vector2(size, size);
            cube.localRotation = Quaternion.Euler(0, 0, rotation);
            cube.GetComponent<Image>().raycastTarget = false;
        }

        private static void Place(RectTransform rt, float ax, float ay, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(ax, ay);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void PlaceRt(RectTransform rt, float ax, float ay)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(ax, ay);
        }
    }
}
