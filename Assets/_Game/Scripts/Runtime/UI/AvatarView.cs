using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnityLearn.UI
{
    /// <summary>
    /// Minimal küp avatar: renkli yuvarlak gövde + yazıyla çizilen yüz + şapka.
    /// Tamamen koddan üretilir; profil ve üst bar aynı bileşeni kullanır.
    /// </summary>
    public class AvatarView : MonoBehaviour
    {
        public static readonly Color32[] Colors =
        {
            new Color32(233, 84, 84, 255),   // kırmızı
            new Color32(240, 156, 60, 255),  // turuncu
            new Color32(240, 208, 80, 255),  // sarı
            new Color32(96, 200, 120, 255),  // yeşil
            new Color32(80, 170, 240, 255),  // mavi
            new Color32(150, 110, 240, 255), // mor
            new Color32(240, 110, 190, 255), // pembe
            new Color32(120, 130, 145, 255), // gri
        };

        public static readonly string[] Faces = { "• •", "^ ^", "o o", "– –", "> <", "u u" };

        public const int HatCount = 3; // 0: yok, 1: kep, 2: anten

        private Image _body;
        private TextMeshProUGUI _face;
        private GameObject _cap;
        private GameObject _antenna;

        public static AvatarView Create(string name, Transform parent, TMP_FontAsset monoFont, float size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(size, size);

            var view = go.AddComponent<AvatarView>();

            // Gövde
            var body = new GameObject("Body", typeof(RectTransform), typeof(Image));
            body.transform.SetParent(go.transform, false);
            view._body = body.GetComponent<Image>();
            UiFactory.Round(view._body);
            UiFactory.Stretch(body.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);

            // Yüz (yazıyla çizilir — monospace fontla hizalı durur)
            view._face = UiFactory.CreateLabel("Face", go.transform, monoFont,
                size * 0.30f, new Color32(30, 30, 32, 255), TextAlignmentOptions.Center);
            UiFactory.Stretch(view._face.rectTransform, Vector2.zero, Vector2.zero);
            view._face.fontStyle = FontStyles.Bold;

            // Kep: gövdenin üstüne oturan koyu bant
            view._cap = new GameObject("Cap", typeof(RectTransform), typeof(Image));
            view._cap.transform.SetParent(go.transform, false);
            var capImage = view._cap.GetComponent<Image>();
            capImage.color = new Color32(40, 42, 48, 255);
            UiFactory.Round(capImage);
            var capRt = view._cap.GetComponent<RectTransform>();
            capRt.anchorMin = new Vector2(0.5f, 1f);
            capRt.anchorMax = new Vector2(0.5f, 1f);
            capRt.pivot = new Vector2(0.5f, 0.5f);
            capRt.sizeDelta = new Vector2(size * 0.85f, size * 0.2f);
            capRt.anchoredPosition = new Vector2(0, -size * 0.02f);

            // Anten: ince çubuk + tepede yeşil top
            view._antenna = new GameObject("Antenna", typeof(RectTransform));
            view._antenna.transform.SetParent(go.transform, false);
            var antennaRt = view._antenna.GetComponent<RectTransform>();
            antennaRt.anchorMin = antennaRt.anchorMax = new Vector2(0.5f, 1f);
            antennaRt.pivot = new Vector2(0.5f, 0f);
            antennaRt.sizeDelta = new Vector2(size * 0.3f, size * 0.28f);
            antennaRt.anchoredPosition = new Vector2(0, -size * 0.04f);

            var stick = new GameObject("Stick", typeof(RectTransform), typeof(Image));
            stick.transform.SetParent(view._antenna.transform, false);
            stick.GetComponent<Image>().color = new Color32(40, 42, 48, 255);
            var stickRt = stick.GetComponent<RectTransform>();
            stickRt.anchorMin = new Vector2(0.5f, 0f);
            stickRt.anchorMax = new Vector2(0.5f, 0.7f);
            stickRt.sizeDelta = new Vector2(size * 0.05f, 0);

            var ball = new GameObject("Ball", typeof(RectTransform), typeof(Image));
            ball.transform.SetParent(view._antenna.transform, false);
            var ballImage = ball.GetComponent<Image>();
            ballImage.color = new Color32(80, 200, 120, 255);
            UiFactory.Round(ballImage);
            var ballRt = ball.GetComponent<RectTransform>();
            ballRt.anchorMin = ballRt.anchorMax = new Vector2(0.5f, 0.85f);
            ballRt.sizeDelta = new Vector2(size * 0.16f, size * 0.16f);

            view.Apply(0, 0, 0);
            return view;
        }

        public void Apply(int colorIndex, int faceIndex, int hatIndex)
        {
            _body.color = Colors[Mathf.Clamp(colorIndex, 0, Colors.Length - 1)];
            _face.text = Faces[Mathf.Clamp(faceIndex, 0, Faces.Length - 1)];
            _cap.SetActive(hatIndex == 1);
            _antenna.SetActive(hatIndex == 2);
        }
    }
}
