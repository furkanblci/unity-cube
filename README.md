# 🧊 Unity Cube

**Unity ve C#'ı, oyunun içinde GERÇEK kod yazarak öğreten açık kaynak bir oyun.**

Unity Cube'da sahte bir "kodlama dili" yok: oyuncu gerçek C# yazar, kodu Roslyn ile
oyun içinde derlenir, gerçek derleyici hatalarını görür ve yazdığı `MonoBehaviour`
sahnedeki gerçek nesneleri yönetir. Değişkenlerden başlayıp kendi Flappy Bird
prototipini yazmaya uzanan, class (ders) tabanlı bir öğrenme yolculuğu.

> made by **Furkan Balcı** — Claude (Anthropic) ile birlikte geliştirildi.

## Özellikler

- 🎓 **3 oynanabilir class, 48 görev**: Temel Kodlama (30), Temel Kodlama 2 (10), Flappy Bird (8) — ve yol haritasında 12 class daha
- ⚙️ **Gerçek C# + gerçek Unity**: Roslyn ile çalışma zamanı derleme, davranışsal doğrulama (kod ne yapıyorsa o test edilir), gizli senaryo testleri
- 📝 **Oyun içi kod editörü**: satır numaraları, canlı hata denetimi, sözdizimi renklendirme, Tab tamamlama, Ctrl+Z/Y, Ctrl+D, otomatik parantez, 4 renk teması (VS Koyu / Monokai / Dracula / Açık)
- 🛡️ **Güvenlik**: API beyaz listesi + sözdizimi taraması + sonsuz döngü koruması
- 🏆 **Oyunlaştırma**: XP, level, rütbeler, 1-3 yıldız, başarımlar, konfeti, prosedürel ses efektleri (ses dosyası yok — hepsi koddan sentez!)
- 👤 **Profil**: isim + özelleştirilebilir küp avatar

## Başlarken

1. **Unity 6000.3.x** kurun (proje 6000.3.10f1 ile geliştirildi; URP).
2. Depoyu klonlayın ve Unity Hub'dan açın.
3. `Assets/_Game/Scenes/Game.unity` sahnesini açıp **Play**'e basın.
   (Sahne yoksa: menüden `Unity Learn > Oyun Sahnesini Oluştur`.)
4. Windows build almak için: `Unity Learn > Windows Build Al`
   (**Mono backend zorunludur** — Roslyn IL2CPP'de çalışmaz; build menüsü bunu otomatik ayarlar.)

## Mimari

Tüm oyun kodu `Assets/_Game/Scripts/` altındadır; arayüz dahil her şey koddan üretilir
(prefab/sprite bağımlılığı yoktur):

| Klasör | Sorumluluk |
|---|---|
| `Runtime/CodeRunner/` | Roslyn derleme hattı: `CompileService` (derleme + canlı analiz), `SecurityScanner` (API beyaz listesi), `LoopGuardRewriter` + `Guard` (sonsuz döngü koruması), `StudentCodeExecutor` |
| `Runtime/Missions/` | `Mission`/`Course` modelleri, `MissionRunner` (çalıştırma + davranışsal doğrulama), ders içerikleri (`MissionCatalog`, `TemelKodlama2Course`, `FlappyBirdCourse`), `Support/` (görev kurulum bileşenleri) |
| `Runtime/UI/` | `GameBootstrap` (oyun akışı + tüm oyun içi UI), `MainMenu`, `CodeEditor` (editör özellikleri + temalar), `UiFactory`, `AvatarView`, `Sfx` (prosedürel ses) |
| `Runtime/Progression/` | `ProgressService` (JSON kayıt), `LevelSystem` (level/rütbe), `Achievements` |
| `Runtime/Localization/` | `Loc` — TR metin tablosu (çok dilli yapıya hazır) |
| `Editor/` | Sahne oluşturma ve build menüleri, TMP kaynak importu |

Vizyon ve yol haritası: [PLAN.md](PLAN.md) • Görev müfredatı: [MUFREDAT.md](MUFREDAT.md)

## Katkıda Bulunma

Yeni görev/ders eklemek şaşırtıcı derecede kolay — [CONTRIBUTING.md](CONTRIBUTING.md)
dosyasında 5 dakikalık rehber var. Hata bildirimi ve fikirler için issue açın.

## Lisans

[MIT](LICENSE) — dilediğiniz gibi kullanın, geliştirin, paylaşın.

Üçüncü taraf bileşenler:
- [Roslyn](https://github.com/dotnet/roslyn) (MIT) — `Assets/Plugins/Roslyn/`
- [JetBrains Mono](https://www.jetbrains.com/lp/mono/) ve [Open Sans](https://github.com/googlefonts/opensans) fontları (SIL OFL 1.1) — lisans metinleri `Assets/_Game/Resources/Fonts/` içindedir
