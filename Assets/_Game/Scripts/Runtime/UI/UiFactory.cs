using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnityLearn.UI
{
    /// <summary>
    /// uGUI + TMP öğelerini kodla üreten yardımcılar. MVP'de tüm arayüz
    /// çalışma zamanında kurulur; prefab'a geçiş sonraya bırakıldı.
    /// </summary>
    public static class UiFactory
    {
        /// <summary>Kod alanı için gömülü eşaralıklı (monospace) font.</summary>
        public static TMP_FontAsset CreateMonoFont()
        {
            return CreateEmbeddedFont("Fonts/JetBrainsMono-Regular");
        }

        /// <summary>Arayüz metinleri için gömülü font (tam Türkçe desteği).</summary>
        public static TMP_FontAsset CreateUiFont()
        {
            return CreateEmbeddedFont("Fonts/OpenSans-Regular");
        }

        /// <summary>
        /// Resources altındaki TTF'den dinamik TMP font varlığı üretir.
        /// OS fontları kullanılmaz: TMP font motoru yalnızca verisi gömülü
        /// fontların yüzünü okuyabiliyor.
        /// </summary>
        private static TMP_FontAsset CreateEmbeddedFont(string resourcePath)
        {
            var font = Resources.Load<Font>(resourcePath);
            if (font != null)
            {
                var asset = TMP_FontAsset.CreateFontAsset(font);
                if (asset != null) return asset;
            }

            Debug.LogError($"Gömülü font yüklenemedi: {resourcePath} — TMP varsayılanı denenecek.");
            return TMP_Settings.instance != null ? TMP_Settings.defaultFontAsset : null;
        }

        private static Sprite _roundedSprite;

        /// <summary>
        /// 9-slice yuvarlak köşeli beyaz sprite üretir (bir kez, koddan —
        /// sprite dosyasına ihtiyaç bırakmaz). Image.type = Sliced ile kullanılır.
        /// </summary>
        public static Sprite GetRoundedSprite()
        {
            if (_roundedSprite != null) return _roundedSprite;

            const int size = 32;
            const float radius = 9f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    // Piksel merkezinin en yakın köşe dairesi merkezine uzaklığı
                    var cx = Mathf.Clamp(x + 0.5f, radius, size - radius);
                    var cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                    var dist = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                    var alpha = Mathf.Clamp01(radius - dist + 0.5f); // 1 piksellik yumuşatma
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            texture.wrapMode = TextureWrapMode.Clamp;

            _roundedSprite = Sprite.Create(texture, new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(12, 12, 12, 12));
            return _roundedSprite;
        }

        /// <summary>Image'a yuvarlak köşe uygular.</summary>
        public static void Round(Image image)
        {
            image.sprite = GetRoundedSprite();
            image.type = Image.Type.Sliced;
        }

        public static RectTransform CreatePanel(string name, Transform parent, Color color, bool rounded = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            if (rounded) Round(image);
            return go.GetComponent<RectTransform>();
        }

        public static TextMeshProUGUI CreateLabel(string name, Transform parent, TMP_FontAsset font,
            float size, Color color, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var label = go.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.richText = true;
            // Etiketler tıklama yakalamaz (butonları perdeleme bug'ının kökü buydu)
            // ve sarma her zaman açık (taşma yerine alt satıra iner).
            label.raycastTarget = false;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        public static Button CreateButton(string name, Transform parent, TMP_FontAsset font,
            string text, Color background, Action onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = background;
            Round(image);

            var button = go.GetComponent<Button>();
            button.onClick.AddListener(() =>
            {
                Sfx.Play(Sfx.Id.Click);
                onClick();
            });

            // Fare üstüne gelince belirgin aydınlanma, basınca kararma.
            var colors = button.colors;
            colors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            var label = CreateLabel("Label", go.transform, font, 22, Color.white, TextAlignmentOptions.Center);
            Stretch(label.rectTransform, Vector2.zero, Vector2.zero);
            label.text = text;

            return button;
        }

        /// <summary>
        /// Kod editörünü kurar: satır numarası şeridi + çok satırlı giriş alanı +
        /// canlı renklendirme katmanı. Girişin kendi metni şeffaftır; görünen
        /// metin CodeEditor'ün ürettiği renkli kopyadır.
        /// </summary>
        public static CodeEditor CreateCodeField(string name, Transform parent, TMP_FontAsset monoFont)
        {
            const float gutterWidth = 56f;
            const float statusHeight = 30f;
            const float headerHeight = 40f;

            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rootImage = go.GetComponent<Image>();
            rootImage.color = new Color32(30, 30, 30, 255);
            Round(rootImage);

            // KRİTİK: TMP_InputField, textComponent atanmadan AKTİF oluşturulursa
            // imleç objesini hiç yaratmıyor. Pasif kur → yapılandır → aktifleştir.
            go.SetActive(false);

            // ---- Dosya sekmesi başlığı (üst): gerçek editör hissi
            var header = CreatePanel("Header", go.transform, new Color32(45, 45, 48, 255));
            header.anchorMin = new Vector2(0, 1);
            header.anchorMax = new Vector2(1, 1);
            header.pivot = new Vector2(0.5f, 1);
            header.offsetMin = new Vector2(0, -headerHeight);
            header.offsetMax = new Vector2(0, 0);

            // Aktif dosya sekmesi: kod alanıyla aynı renk, alta bağlı görünür.
            var tab = CreatePanel("FileTab", header, new Color32(30, 30, 30, 255));
            tab.anchorMin = new Vector2(0, 0);
            tab.anchorMax = new Vector2(0, 1);
            tab.pivot = new Vector2(0, 0.5f);
            tab.offsetMin = new Vector2(8, 0);
            tab.offsetMax = new Vector2(228, -6);

            var fileLabel = CreateLabel("FileName", tab, monoFont, 17,
                new Color32(212, 212, 212, 255), TextAlignmentOptions.Center);
            Stretch(fileLabel.rectTransform, new Vector2(8, 0), new Vector2(-8, 0));
            fileLabel.text = "Script.cs";

            // ---- Satır numarası şeridi (sol)
            var gutter = new GameObject("Gutter", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            gutter.transform.SetParent(go.transform, false);
            gutter.GetComponent<Image>().color = new Color32(37, 37, 38, 255);
            var gutterRt = gutter.GetComponent<RectTransform>();
            gutterRt.anchorMin = new Vector2(0, 0);
            gutterRt.anchorMax = new Vector2(0, 1);
            gutterRt.pivot = new Vector2(0, 0.5f);
            gutterRt.offsetMin = new Vector2(0, statusHeight);
            gutterRt.offsetMax = new Vector2(gutterWidth, -headerHeight);

            var gutterText = CreateLabel("GutterText", gutter.transform, monoFont, 20,
                Color.white, TextAlignmentOptions.TopRight);
            gutterText.textWrappingMode = TextWrappingModes.NoWrap;
            gutterText.raycastTarget = false;
            Stretch(gutterText.rectTransform, new Vector2(4, 10), new Vector2(-10, -10));

            // ---- Durum çubuğu (alt): canlı hata denetimi sonucu
            var statusBar = CreatePanel("StatusBar", go.transform, new Color32(37, 37, 38, 255));
            statusBar.anchorMin = new Vector2(0, 0);
            statusBar.anchorMax = new Vector2(1, 0);
            statusBar.pivot = new Vector2(0.5f, 0);
            statusBar.offsetMin = new Vector2(0, 0);
            statusBar.offsetMax = new Vector2(0, statusHeight);

            var statusText = CreateLabel("StatusText", statusBar, monoFont, 16,
                new Color32(160, 160, 160, 255), TextAlignmentOptions.Left);
            statusText.textWrappingMode = TextWrappingModes.NoWrap;
            statusText.raycastTarget = false;
            Stretch(statusText.rectTransform, new Vector2(12, 0), new Vector2(-12, 0));

            // Tab tamamlama önerisi (durum çubuğunun sağı)
            var suggestionText = CreateLabel("SuggestionText", statusBar, monoFont, 16,
                new Color32(86, 156, 214, 255), TextAlignmentOptions.Right);
            suggestionText.textWrappingMode = TextWrappingModes.NoWrap;
            suggestionText.raycastTarget = false;
            Stretch(suggestionText.rectTransform, new Vector2(12, 0), new Vector2(-12, 0));

            // ---- Metin görünümü (sağ)
            var input = go.AddComponent<TMP_InputField>();
            input.targetGraphic = go.GetComponent<Image>();

            var viewport = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(go.transform, false);
            var viewportRt = viewport.GetComponent<RectTransform>();
            Stretch(viewportRt, new Vector2(gutterWidth + 12, statusHeight + 8), new Vector2(-12, -(headerHeight + 10)));

            // Giriş metni: şeffaf (imleç ve seçim bundan gelir, glifleri görünmez).
            var text = CreateLabel("Text", viewport.transform, monoFont, 20,
                new Color(0, 0, 0, 0), TextAlignmentOptions.TopLeft);
            text.richText = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            Stretch(text.rectTransform, Vector2.zero, Vector2.zero);

            // Renkli katman: aynı font/boyut, görünen metin bu.
            var highlight = CreateLabel("Highlight", viewport.transform, monoFont, 20,
                new Color32(212, 212, 212, 255), TextAlignmentOptions.TopLeft);
            highlight.richText = true;
            highlight.textWrappingMode = TextWrappingModes.NoWrap;
            highlight.raycastTarget = false;
            Stretch(highlight.rectTransform, Vector2.zero, Vector2.zero);

            input.textViewport = viewportRt;
            input.textComponent = text;
            input.fontAsset = monoFont;
            input.pointSize = 20;
            input.lineType = TMP_InputField.LineType.MultiLineNewline;
            input.richText = false;
            input.isRichTextEditingAllowed = false;
            input.onFocusSelectAll = false;
            input.scrollSensitivity = 20;
            input.customCaretColor = true;
            input.caretColor = new Color32(255, 216, 102, 255);
            input.caretWidth = 3;
            input.selectionColor = new Color(0.2f, 0.45f, 0.85f, 0.45f);

            var editor = go.AddComponent<CodeEditor>();
            editor.Init(input, text, highlight, gutterText, statusText, fileLabel, suggestionText);

            // Tema butonu (sekme başlığının sağı): tıkladıkça VS Koyu → Monokai → ...
            var themeButton = CreateButton("ThemeButton", header, monoFont, "Tema",
                new Color32(58, 58, 62, 255), () => editor.CycleTheme());
            var themeRt = themeButton.GetComponent<RectTransform>();
            themeRt.anchorMin = new Vector2(1, 0);
            themeRt.anchorMax = new Vector2(1, 1);
            themeRt.pivot = new Vector2(1, 0.5f);
            themeRt.offsetMin = new Vector2(-140, 7);
            themeRt.offsetMax = new Vector2(-8, -7);
            var themeLabel = themeButton.GetComponentInChildren<TextMeshProUGUI>();
            themeLabel.fontSize = 14;

            editor.SetThemeSurfaces(rootImage, gutter.GetComponent<Image>(),
                statusBar.GetComponent<Image>(), header.GetComponent<Image>(),
                tab.GetComponent<Image>(), themeLabel);

            // Yapılandırma bitti; şimdi aktifleşince TMP_InputField imleci düzgün kurar.
            go.SetActive(true);
            return editor;
        }

        /// <summary>Tek satırlık metin girişi (isim alanı vb.).</summary>
        public static TMP_InputField CreateTextInput(string name, Transform parent, TMP_FontAsset font, string placeholder)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var bg = go.GetComponent<Image>();
            bg.color = new Color32(30, 30, 30, 255);
            Round(bg);

            go.SetActive(false); // imleç düzeltmesi: pasif kur → aktifleştir

            var input = go.AddComponent<TMP_InputField>();
            input.targetGraphic = bg;

            var viewport = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(go.transform, false);
            var viewportRt = viewport.GetComponent<RectTransform>();
            Stretch(viewportRt, new Vector2(12, 4), new Vector2(-12, -4));

            var placeholderLabel = CreateLabel("Placeholder", viewport.transform, font, 20,
                new Color32(110, 110, 115, 255), TextAlignmentOptions.Left);
            placeholderLabel.fontStyle = FontStyles.Italic;
            placeholderLabel.text = placeholder;
            Stretch(placeholderLabel.rectTransform, Vector2.zero, Vector2.zero);

            var text = CreateLabel("Text", viewport.transform, font, 20,
                new Color32(220, 220, 220, 255), TextAlignmentOptions.Left);
            text.richText = false;
            Stretch(text.rectTransform, Vector2.zero, Vector2.zero);

            input.textViewport = viewportRt;
            input.textComponent = text;
            input.placeholder = placeholderLabel;
            input.fontAsset = font;
            input.pointSize = 20;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.characterLimit = 16;
            input.customCaretColor = true;
            input.caretColor = new Color32(255, 216, 102, 255);
            input.selectionColor = new Color(0.2f, 0.45f, 0.85f, 0.45f);

            go.SetActive(true);
            return input;
        }

        /// <summary>RectTransform'u ebeveynine tam yayar; offset'lerle kenar boşluğu verir.</summary>
        public static void Stretch(RectTransform rt, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        /// <summary>Oran bazlı yerleşim: anchor aralığı + piksel kenar boşlukları.</summary>
        public static void Place(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, float margin)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = new Vector2(margin, margin);
            rt.offsetMax = new Vector2(-margin, -margin);
        }
    }
}
