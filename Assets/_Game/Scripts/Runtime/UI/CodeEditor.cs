using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityLearn.CodeRunner;
using UnityLearn.Progression;

namespace UnityLearn.UI
{
    /// <summary>
    /// TMP_InputField'i kod editörüne dönüştürür: satır numaraları, canlı
    /// sözdizimi renklendirme, Tab ile girinti, Enter'da otomatik girinti ve
    /// hatalı satır işaretleme. Görünen metin renkli katmandır; input'un
    /// kendi metni şeffaftır (imleç ve seçim input'tan gelir).
    /// </summary>
    public class CodeEditor : MonoBehaviour
    {
        private const string IndentUnit = "    ";

        private static readonly HashSet<string> Keywords = new HashSet<string>
        {
            "using", "namespace", "public", "private", "protected", "internal", "static",
            "void", "class", "struct", "interface", "enum", "new", "return", "if", "else",
            "for", "foreach", "while", "do", "switch", "case", "default", "break", "continue",
            "int", "float", "double", "bool", "string", "char", "long", "true", "false",
            "null", "var", "this", "base", "readonly", "const", "override", "virtual",
            "abstract", "in", "out", "ref", "params", "get", "set", "is", "as", "try",
            "catch", "finally", "throw",
        };

        private static readonly HashSet<string> KnownTypes = new HashSet<string>
        {
            "Debug", "Vector2", "Vector3", "Quaternion", "Mathf", "Time", "Random",
            "GameObject", "Transform", "MonoBehaviour", "Rigidbody", "Collider",
            "Color", "Input", "KeyCode", "Object", "Keyboard", "Mouse", "Renderer",
            "Material", "PrimitiveType", "Physics", "Application",
        };

        /// <summary>IDE renk teması: yüzey renkleri + sözdizimi renk etiketleri.</summary>
        public class CodeTheme
        {
            public string Name;
            public Color32 EditorBg, PanelBg, TextColor, Caret;
            public Color Selection;
            public string Keyword, Type, Method, Str, Comment, Number, LineNumber, Error;
        }

        public static readonly CodeTheme[] Themes =
        {
            new CodeTheme
            {
                Name = "VS Koyu",
                EditorBg = new Color32(30, 30, 30, 255), PanelBg = new Color32(37, 37, 38, 255),
                TextColor = new Color32(212, 212, 212, 255), Caret = new Color32(255, 216, 102, 255),
                Selection = new Color(0.2f, 0.45f, 0.85f, 0.45f),
                Keyword = "#569CD6", Type = "#4EC9B0", Method = "#DCDCAA", Str = "#CE9178",
                Comment = "#6A9955", Number = "#B5CEA8", LineNumber = "#6E7681", Error = "#F44747",
            },
            new CodeTheme
            {
                Name = "Monokai",
                EditorBg = new Color32(39, 40, 34, 255), PanelBg = new Color32(50, 51, 44, 255),
                TextColor = new Color32(248, 248, 242, 255), Caret = new Color32(248, 248, 240, 255),
                Selection = new Color(0.35f, 0.35f, 0.30f, 0.6f),
                Keyword = "#F92672", Type = "#66D9EF", Method = "#A6E22E", Str = "#E6DB74",
                Comment = "#75715E", Number = "#AE81FF", LineNumber = "#90918B", Error = "#F92672",
            },
            new CodeTheme
            {
                Name = "Dracula",
                EditorBg = new Color32(40, 42, 54, 255), PanelBg = new Color32(49, 51, 66, 255),
                TextColor = new Color32(248, 248, 242, 255), Caret = new Color32(248, 248, 242, 255),
                Selection = new Color(0.27f, 0.29f, 0.45f, 0.7f),
                Keyword = "#FF79C6", Type = "#8BE9FD", Method = "#50FA7B", Str = "#F1FA8C",
                Comment = "#6272A4", Number = "#BD93F9", LineNumber = "#6272A4", Error = "#FF5555",
            },
            new CodeTheme
            {
                Name = "Açık",
                EditorBg = new Color32(250, 250, 250, 255), PanelBg = new Color32(236, 236, 236, 255),
                TextColor = new Color32(31, 35, 40, 255), Caret = new Color32(40, 40, 40, 255),
                Selection = new Color(0.25f, 0.5f, 0.9f, 0.3f),
                Keyword = "#0000FF", Type = "#267F99", Method = "#795E26", Str = "#A31515",
                Comment = "#008000", Number = "#098658", LineNumber = "#9AA0A6", Error = "#CD3131",
            },
        };

        private CodeTheme _theme = Themes[0];
        private Image _bgImage, _gutterImage, _statusImage, _headerImage, _tabImage;
        private TextMeshProUGUI _themeButtonLabel;

        /// <summary>Yazma durduktan sonra canlı analizin başlama gecikmesi (sn).</summary>
        private const float AnalysisDelay = 0.7f;

        private TMP_InputField _input;
        private TextMeshProUGUI _plainText;
        private TextMeshProUGUI _highlightText;
        private TextMeshProUGUI _gutterText;
        private TextMeshProUGUI _statusText;
        private TextMeshProUGUI _fileLabel;

        private string _lastText = "";
        private bool _suppressCallback;
        private readonly HashSet<int> _errorLines = new HashSet<int>();

        // Canlı analiz durumu
        private bool _analysisQueued;
        private float _lastEditTime;
        private string _analyzedSnapshot;
        private Task<List<CodeDiagnostic>> _analysisTask;

        // Geri al / yinele (TMP_InputField'de yerleşik undo yok)
        private const float UndoCoalesceSeconds = 0.75f;
        private const int MaxUndoStates = 200;
        private readonly List<(string text, int caret)> _undoStack = new List<(string, int)>();
        private readonly List<(string text, int caret)> _redoStack = new List<(string, int)>();
        private float _lastSnapshotTime = -999f;

        // Tab ile kod tamamlama
        private TextMeshProUGUI _suggestionText;
        private string _suggestion;
        private int _suggestionWordStart;
        private int _lastCaretPosition = -1;

        /// <summary>Belgede geçmese de önerilecek sık Unity/C# sözcükleri.</summary>
        private static readonly string[] ApiWords =
        {
            "Debug", "Log", "LogWarning", "LogError",
            "transform", "position", "rotation", "localScale", "Rotate", "Translate",
            "Time", "deltaTime", "time",
            "Vector3", "Vector2", "forward", "back", "left", "right", "up", "down", "zero", "one",
            "GameObject", "CreatePrimitive", "PrimitiveType", "Cube", "Sphere", "Capsule",
            "GetComponent", "Renderer", "material", "color",
            "Color", "HSVToRGB", "red", "green", "blue", "white", "yellow", "black",
            "Mathf", "Sin", "Cos", "Abs", "Clamp", "Round",
            "Keyboard", "current", "isPressed", "wasPressedThisFrame",
            "wKey", "aKey", "sKey", "dKey", "spaceKey",
            "MonoBehaviour", "Update", "Start", "Awake",
            "UnityEngine", "InputSystem", "Quaternion", "Rigidbody",
            "public", "private", "static", "void", "string", "return", "float", "class",
        };

        public TMP_InputField Input => _input;

        public string Text
        {
            get => _input.text;
            set
            {
                _input.SetTextWithoutNotify(value);
                _lastText = value;
                // Yeni belge: eski geçmiş anlamsız.
                _undoStack.Clear();
                _redoStack.Clear();
                ClearErrorLines();
                UpdateVisuals(value);
                QueueAnalysis();
            }
        }

        public void Init(TMP_InputField input, TextMeshProUGUI plainText,
            TextMeshProUGUI highlightText, TextMeshProUGUI gutterText, TextMeshProUGUI statusText,
            TextMeshProUGUI fileLabel, TextMeshProUGUI suggestionText)
        {
            _input = input;
            _plainText = plainText;
            _highlightText = highlightText;
            _gutterText = gutterText;
            _statusText = statusText;
            _fileLabel = fileLabel;
            _suggestionText = suggestionText;

            _input.onValueChanged.AddListener(OnValueChanged);

            // TMP, Tab tuşunda '\t' karakteri ekliyor ve bu tamamlamayı bozuyordu.
            // Sekmeyi kaynağında reddet: Tab'ı tamamen bu sınıf yönetir.
            _input.onValidateInput = (text, pos, ch) => ch == '\t' ? '\0' : ch;

            _lastText = _input.text;
            UpdateVisuals(_lastText);
            QueueAnalysis();
        }

        /// <summary>Metni ve imleci tek noktadan güncelleyip tüm görselleri tazeler.</summary>
        private void ApplyEdit(string newText, int newCaret)
        {
            _suppressCallback = true;
            _input.SetTextWithoutNotify(newText);
            _input.stringPosition = Mathf.Clamp(newCaret, 0, newText.Length);
            _suppressCallback = false;

            _lastText = newText;
            ClearErrorLines();
            UpdateVisuals(newText);
            QueueAnalysis();
            UpdateSuggestion();
        }

        /// <summary>Editör sekmesinde gösterilen dosya adını günceller.</summary>
        public void SetFileName(string fileName)
        {
            if (_fileLabel != null) _fileLabel.text = fileName;
        }

        /// <summary>Tema uygulanacak yüzeyleri bağlar ve kayıtlı temayı yükler.</summary>
        public void SetThemeSurfaces(Image bg, Image gutter, Image status, Image header, Image tab,
            TextMeshProUGUI themeButtonLabel)
        {
            _bgImage = bg;
            _gutterImage = gutter;
            _statusImage = status;
            _headerImage = header;
            _tabImage = tab;
            _themeButtonLabel = themeButtonLabel;

            ApplyTheme(ProgressService.Current.ThemeIndex);
        }

        /// <summary>Tema butonundan: sıradaki temaya geç ve kaydet.</summary>
        public void CycleTheme()
        {
            var next = (ProgressService.Current.ThemeIndex + 1) % Themes.Length;
            ProgressService.Current.ThemeIndex = next;
            ProgressService.Save();
            ApplyTheme(next);
            Achievements.Unlock("dekorator");
        }

        private void ApplyTheme(int index)
        {
            _theme = Themes[Mathf.Clamp(index, 0, Themes.Length - 1)];

            if (_bgImage != null) _bgImage.color = _theme.EditorBg;
            if (_gutterImage != null) _gutterImage.color = _theme.PanelBg;
            if (_statusImage != null) _statusImage.color = _theme.PanelBg;
            if (_headerImage != null) _headerImage.color = _theme.PanelBg;
            if (_tabImage != null) _tabImage.color = _theme.EditorBg;

            _highlightText.color = _theme.TextColor;
            if (_fileLabel != null) _fileLabel.color = _theme.TextColor;
            if (_themeButtonLabel != null) _themeButtonLabel.text = _theme.Name;

            _input.caretColor = _theme.Caret;
            _input.selectionColor = _theme.Selection;

            UpdateVisuals(_input.text); // renklendirme ve satır numaraları yeni temayla
        }

        /// <summary>Derleme hatası olan satırların numaralarını kırmızı işaretler.</summary>
        public void SetErrorLines(IEnumerable<int> lines)
        {
            _errorLines.Clear();
            foreach (var line in lines) _errorLines.Add(line);
            UpdateGutter(_input.text);
        }

        public void ClearErrorLines()
        {
            if (_errorLines.Count == 0) return;
            _errorLines.Clear();
            UpdateGutter(_input.text);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (_input != null && _input.isFocused && keyboard != null)
            {
                var ctrl = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
                var shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;

                // Tab: öneri varsa tamamla, yoksa girinti ekle.
                if (keyboard.tabKey.wasPressedThisFrame)
                {
                    if (!TryAcceptSuggestion())
                        InsertAtCaret(IndentUnit);
                }

                // Shift+Enter: normal Enter gibi alt satıra geç (girintiyi koruyarak).
                if (shift && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
                    InsertNewLineWithIndent();

                if (ctrl && keyboard.zKey.wasPressedThisFrame)
                {
                    if (shift) Redo();
                    else Undo();
                }
                else if (ctrl && keyboard.yKey.wasPressedThisFrame)
                {
                    Redo();
                }
                else if (ctrl && keyboard.dKey.wasPressedThisFrame)
                {
                    DuplicateLine();
                }
                else if (ctrl && keyboard.cKey.wasPressedThisFrame && !HasSelection())
                {
                    CopyCurrentLine();
                }

                // İmleç hareket ettiyse (ok tuşları, tıklama) öneriyi tazele.
                if (_input.stringPosition != _lastCaretPosition)
                {
                    _lastCaretPosition = _input.stringPosition;
                    UpdateSuggestion();
                }
            }

            TickLiveAnalysis();
        }

        /// <summary>
        /// Değişiklik öncesi durumu geçmişe kaydeder. Kısa aralıklı tuş
        /// vuruşları tek adımda gruplanır (VS Code davranışı).
        /// </summary>
        private void PushUndoSnapshot(bool force = false)
        {
            if (!force && Time.realtimeSinceStartup - _lastSnapshotTime < UndoCoalesceSeconds) return;

            _lastSnapshotTime = Time.realtimeSinceStartup;
            _undoStack.Add((_lastText, _input.stringPosition));
            if (_undoStack.Count > MaxUndoStates) _undoStack.RemoveAt(0);
            _redoStack.Clear();
        }

        private void Undo()
        {
            if (_undoStack.Count == 0) return;

            _redoStack.Add((_input.text, _input.stringPosition));
            var state = _undoStack[_undoStack.Count - 1];
            _undoStack.RemoveAt(_undoStack.Count - 1);
            ApplyHistoryState(state);
        }

        private void Redo()
        {
            if (_redoStack.Count == 0) return;

            _undoStack.Add((_input.text, _input.stringPosition));
            var state = _redoStack[_redoStack.Count - 1];
            _redoStack.RemoveAt(_redoStack.Count - 1);
            ApplyHistoryState(state);
        }

        private void ApplyHistoryState((string text, int caret) state)
        {
            _suppressCallback = true;
            _input.SetTextWithoutNotify(state.text);
            _input.stringPosition = Mathf.Clamp(state.caret, 0, state.text.Length);
            _suppressCallback = false;

            _lastText = state.text;
            _lastSnapshotTime = -999f; // sonraki düzenleme yeni bir grup başlatsın
            ClearErrorLines();
            UpdateVisuals(state.text);
            QueueAnalysis();
        }

        /// <summary>
        /// Yazma durunca kodu arka planda derleyip hataları anında gösterir.
        /// Roslyn analizi Unity API'sine dokunmadığı için ayrı iş parçacığında koşar.
        /// </summary>
        private void TickLiveAnalysis()
        {
            if (_analysisQueued && _analysisTask == null &&
                Time.realtimeSinceStartup - _lastEditTime >= AnalysisDelay)
            {
                _analysisQueued = false;
                var snapshot = _input.text;
                _analyzedSnapshot = snapshot;
                _analysisTask = Task.Run(() => CompileService.Analyze(snapshot));
            }

            if (_analysisTask == null || !_analysisTask.IsCompleted) return;

            var task = _analysisTask;
            _analysisTask = null;

            // Analiz sürerken kod değiştiyse sonuç bayat — yenisi zaten kuyrukta.
            if (task.IsFaulted || _analyzedSnapshot != _input.text) return;

            ApplyDiagnostics(task.Result);
        }

        private void QueueAnalysis()
        {
            _lastEditTime = Time.realtimeSinceStartup;
            _analysisQueued = true;
            if (_statusText != null)
                _statusText.text = "<color=#808080>kontrol ediliyor...</color>";
        }

        private void ApplyDiagnostics(List<CodeDiagnostic> diagnostics)
        {
            var errors = diagnostics.Where(d => d.IsError).ToList();
            SetErrorLines(errors.Select(e => e.Line));

            if (_statusText == null) return;

            if (errors.Count == 0)
            {
                _statusText.text = "<color=#4CAF50>Hata yok</color>";
                return;
            }

            var first = errors.OrderBy(e => e.Line).First();
            var message = first.Message.Length > 90 ? first.Message.Substring(0, 90) + "…" : first.Message;
            _statusText.text =
                $"<color={_theme.Error}>{errors.Count} hata — Satır {first.Line}: {message}</color>";
        }

        private void LateUpdate()
        {
            if (_plainText == null) return;

            // Girdi alanı kaydıkça renkli katman ve satır numaraları aynı hizada kalsın.
            _highlightText.rectTransform.anchoredPosition = _plainText.rectTransform.anchoredPosition;

            var gutterPos = _gutterText.rectTransform.anchoredPosition;
            gutterPos.y = _plainText.rectTransform.anchoredPosition.y;
            _gutterText.rectTransform.anchoredPosition = gutterPos;
        }

        private void OnValueChanged(string newText)
        {
            if (_suppressCallback) return;

            PushUndoSnapshot();

            // Akıllı silme: backspace bir girinti boşluğunu sildiyse ve imleçten
            // satır başına kadar yalnızca boşluk kaldıysa, hepsini tek seferde sil.
            var backspaceCaret = _input.stringPosition;
            if (newText.Length == _lastText.Length - 1 &&
                backspaceCaret >= 0 && backspaceCaret < _lastText.Length &&
                _lastText[backspaceCaret] == ' ')
            {
                var lineStart = backspaceCaret == 0
                    ? 0
                    : newText.LastIndexOf('\n', Mathf.Max(0, backspaceCaret - 1)) + 1;

                var onlySpaces = backspaceCaret > lineStart;
                for (var i = lineStart; i < backspaceCaret && onlySpaces; i++)
                    if (newText[i] != ' ') onlySpaces = false;

                if (onlySpaces)
                {
                    _suppressCallback = true;
                    newText = newText.Remove(lineStart, backspaceCaret - lineStart);
                    _input.SetTextWithoutNotify(newText);
                    _input.stringPosition = lineStart;
                    _suppressCallback = false;
                }
            }

            // Tek karakterlik ekleme: Enter girintisi, otomatik kapanış, üstünden atlama.
            var caret = _input.stringPosition;
            if (newText.Length == _lastText.Length + 1 && caret > 0)
            {
                var typed = newText[caret - 1];

                if (typed == '\n')
                {
                    // Önceki satırın girintisini (ve '{' sonrası bir kademe) taşı.
                    var indent = ComputeAutoIndent(newText, caret);

                    // "{|}" içinde Enter: bloğu üç satıra aç, imleç ortada kalsın.
                    var insideBraces = caret < newText.Length && newText[caret] == '}' &&
                                       indent.EndsWith(IndentUnit);
                    if (insideBraces)
                    {
                        var baseIndent = indent.Substring(0, indent.Length - IndentUnit.Length);
                        _suppressCallback = true;
                        newText = newText.Insert(caret, indent + "\n" + baseIndent);
                        _input.SetTextWithoutNotify(newText);
                        _input.stringPosition = caret + indent.Length;
                        _suppressCallback = false;
                    }
                    else if (indent.Length > 0)
                    {
                        _suppressCallback = true;
                        newText = newText.Insert(caret, indent);
                        _input.SetTextWithoutNotify(newText);
                        _input.stringPosition = caret + indent.Length;
                        _suppressCallback = false;
                    }
                }
                else if ((typed == '}' || typed == ')' || typed == '"') &&
                         caret < newText.Length && newText[caret] == typed)
                {
                    // Kapanış zaten oradaysa ikinci kez ekleme, üstünden atla.
                    _suppressCallback = true;
                    newText = newText.Remove(caret - 1, 1);
                    _input.SetTextWithoutNotify(newText);
                    _input.stringPosition = caret;
                    _suppressCallback = false;
                }
                else if (typed == '{' || typed == '(')
                {
                    // Açılışla birlikte kapanışı da ekle; imleç arada kalır.
                    var closer = typed == '{' ? "}" : ")";
                    _suppressCallback = true;
                    newText = newText.Insert(caret, closer);
                    _input.SetTextWithoutNotify(newText);
                    _input.stringPosition = caret;
                    _suppressCallback = false;
                }
                else if (typed == '"')
                {
                    _suppressCallback = true;
                    newText = newText.Insert(caret, "\"");
                    _input.SetTextWithoutNotify(newText);
                    _input.stringPosition = caret;
                    _suppressCallback = false;
                }
            }

            _lastText = newText;
            ClearErrorLines();
            UpdateVisuals(newText);
            QueueAnalysis();
            UpdateSuggestion();
        }

        /// <summary>Shift+Enter için: yeni satır + mevcut girintiyi taşı.</summary>
        private void InsertNewLineWithIndent()
        {
            var caret = _input.stringPosition;
            var simulated = _input.text.Insert(caret, "\n");
            var indent = ComputeAutoIndent(simulated, caret + 1);
            InsertAtCaret("\n" + indent);
        }

        private bool HasSelection()
        {
            return _input.selectionStringAnchorPosition != _input.selectionStringFocusPosition;
        }

        private (int start, int end) CurrentLineBounds()
        {
            var text = _input.text;
            var caret = Mathf.Clamp(_input.stringPosition, 0, text.Length);
            var start = caret == 0 ? 0 : text.LastIndexOf('\n', Mathf.Max(0, caret - 1)) + 1;
            var end = text.IndexOf('\n', caret);
            if (end < 0) end = text.Length;
            return (start, end);
        }

        /// <summary>Ctrl+D: imlecin bulunduğu satırı bir alta kopyalar (Rider/VS tarzı).</summary>
        private void DuplicateLine()
        {
            var (start, end) = CurrentLineBounds();
            var text = _input.text;
            var line = text.Substring(start, end - start);
            var newText = text.Insert(end, "\n" + line);

            PushUndoSnapshot(true);
            ApplyEdit(newText, _input.stringPosition + line.Length + 1);
        }

        /// <summary>Seçim yokken Ctrl+C: tüm satırı panoya kopyalar.</summary>
        private void CopyCurrentLine()
        {
            var (start, end) = CurrentLineBounds();
            GUIUtility.systemCopyBuffer = _input.text.Substring(start, end - start) + "\n";
        }

        // ---------------------------------------------------------- Tab tamamlama

        /// <summary>
        /// İmleçten geriye doğru yazılmakta olan sözcüğü bulur; belgede geçen
        /// tanımlayıcılar + bilinen API sözcükleri arasından en kısa eşleşmeyi önerir.
        /// </summary>
        private void UpdateSuggestion()
        {
            _suggestion = null;

            var text = _input.text;
            var caret = Mathf.Clamp(_input.stringPosition, 0, text.Length);

            var start = caret;
            while (start > 0 && (char.IsLetterOrDigit(text[start - 1]) || text[start - 1] == '_'))
                start--;

            var length = caret - start;
            if (length >= 2)
            {
                var word = text.Substring(start, length);
                string best = null;

                // Belgedeki tanımlayıcılar (oyuncunun kendi değişkenleri dahil)
                foreach (System.Text.RegularExpressions.Match m in
                         System.Text.RegularExpressions.Regex.Matches(text, @"[A-Za-z_][A-Za-z0-9_]+"))
                {
                    if (m.Index == start) continue; // yazılmakta olan sözcüğün kendisi
                    Consider(m.Value, word, ref best);
                }

                foreach (var api in ApiWords)
                    Consider(api, word, ref best);

                if (best != null)
                {
                    _suggestion = best;
                    _suggestionWordStart = start;
                }
            }

            if (_suggestionText != null)
                _suggestionText.text = _suggestion != null
                    ? $"{_suggestion} <color=#808080>[Tab]</color>"
                    : "";
        }

        private static void Consider(string candidate, string word, ref string best)
        {
            if (candidate.Length <= word.Length) return;
            if (!candidate.StartsWith(word, System.StringComparison.Ordinal)) return;
            if (best == null || candidate.Length < best.Length) best = candidate;
        }

        /// <summary>Aktif öneriyi kabul eder; öneri yoksa false döner (Tab girintiye düşer).</summary>
        private bool TryAcceptSuggestion()
        {
            UpdateSuggestion(); // imleç konumuna göre taze hesapla
            if (_suggestion == null) return false;

            var caret = _input.stringPosition;
            var newText = _input.text
                .Remove(_suggestionWordStart, caret - _suggestionWordStart)
                .Insert(_suggestionWordStart, _suggestion);

            PushUndoSnapshot(true);
            _suppressCallback = true;
            _input.SetTextWithoutNotify(newText);
            _input.stringPosition = _suggestionWordStart + _suggestion.Length;
            _suppressCallback = false;

            _lastText = newText;
            ClearErrorLines();
            UpdateVisuals(newText);
            QueueAnalysis();
            UpdateSuggestion();
            return true;
        }

        private static string ComputeAutoIndent(string text, int caret)
        {
            // caret-1 konumunda yeni '\n' var; ondan önceki satırın başını bul.
            var prevLineStart = caret >= 2 ? text.LastIndexOf('\n', caret - 2) + 1 : 0;

            var indent = new StringBuilder();
            var i = prevLineStart;
            while (i < caret - 1 && text[i] == ' ')
            {
                indent.Append(' ');
                i++;
            }

            // Önceki satır '{' ile bitiyorsa bir kademe daha gir.
            for (var j = caret - 2; j >= prevLineStart; j--)
            {
                if (text[j] == ' ' || text[j] == '\t') continue;
                if (text[j] == '{') indent.Append(IndentUnit);
                break;
            }

            return indent.ToString();
        }

        private void InsertAtCaret(string insertion)
        {
            PushUndoSnapshot(true);
            var pos = _input.stringPosition;
            var newText = _input.text.Insert(pos, insertion);

            _suppressCallback = true;
            _input.SetTextWithoutNotify(newText);
            _input.stringPosition = pos + insertion.Length;
            _suppressCallback = false;

            _lastText = newText;
            ClearErrorLines();
            UpdateVisuals(newText);
            QueueAnalysis();
        }

        private void UpdateVisuals(string code)
        {
            _highlightText.text = Highlight(code);
            UpdateGutter(code);
        }

        private void UpdateGutter(string code)
        {
            var lineCount = 1;
            foreach (var c in code)
                if (c == '\n') lineCount++;

            var sb = new StringBuilder();
            for (var i = 1; i <= lineCount; i++)
            {
                if (_errorLines.Contains(i))
                    sb.Append("<color=").Append(_theme.Error).Append("><b>").Append(i).Append("</b></color>");
                else
                    sb.Append(i);
                if (i < lineCount) sb.Append('\n');
            }

            _gutterText.text = $"<color={_theme.LineNumber}>{sb}</color>";
        }

        /// <summary>
        /// Tek geçişli basit renklendirici: yorum, string, sayı, keyword, bilinen tip.
        /// Renk etiketleri yerleşimi değiştirmez; şeffaf input metniyle hizalı kalır.
        /// </summary>
        private string Highlight(string code)
        {
            var sb = new StringBuilder(code.Length * 2);
            var i = 0;

            while (i < code.Length)
            {
                var c = code[i];

                // Satır yorumu
                if (c == '/' && i + 1 < code.Length && code[i + 1] == '/')
                {
                    var end = code.IndexOf('\n', i);
                    if (end < 0) end = code.Length;
                    Append(sb, code.Substring(i, end - i), _theme.Comment);
                    i = end;
                    continue;
                }

                // Blok yorumu
                if (c == '/' && i + 1 < code.Length && code[i + 1] == '*')
                {
                    var end = code.IndexOf("*/", i + 2);
                    end = end < 0 ? code.Length : end + 2;
                    Append(sb, code.Substring(i, end - i), _theme.Comment);
                    i = end;
                    continue;
                }

                // String
                if (c == '"')
                {
                    var j = i + 1;
                    while (j < code.Length && code[j] != '"' && code[j] != '\n')
                    {
                        if (code[j] == '\\' && j + 1 < code.Length) j++;
                        j++;
                    }
                    if (j < code.Length && code[j] == '"') j++;
                    Append(sb, code.Substring(i, j - i), _theme.Str);
                    i = j;
                    continue;
                }

                // Sayı
                if (char.IsDigit(c))
                {
                    var j = i;
                    while (j < code.Length && (char.IsLetterOrDigit(code[j]) || code[j] == '.')) j++;
                    Append(sb, code.Substring(i, j - i), _theme.Number);
                    i = j;
                    continue;
                }

                // Tanımlayıcı / keyword / tip / metod
                if (char.IsLetter(c) || c == '_')
                {
                    var j = i;
                    while (j < code.Length && (char.IsLetterOrDigit(code[j]) || code[j] == '_')) j++;
                    var word = code.Substring(i, j - i);

                    // Ardında '(' varsa metod çağrısı/tanımıdır (ör. Debug.Log → Log sarı).
                    var k = j;
                    while (k < code.Length && code[k] == ' ') k++;
                    var isCall = k < code.Length && code[k] == '(';

                    if (Keywords.Contains(word)) Append(sb, word, _theme.Keyword);
                    else if (KnownTypes.Contains(word)) Append(sb, word, _theme.Type);
                    else if (isCall) Append(sb, word, _theme.Method);
                    else sb.Append(word);

                    i = j;
                    continue;
                }

                sb.Append(c);
                i++;
            }

            return sb.ToString();
        }

        private static void Append(StringBuilder sb, string token, string color)
        {
            sb.Append("<color=").Append(color).Append('>').Append(token).Append("</color>");
        }
    }
}
