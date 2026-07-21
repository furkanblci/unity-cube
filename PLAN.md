# UNITY CUBE — Master Plan

> Oyunun adı (geçici): **Unity Cube**
> Vizyon: Unity ve C#'ı, oyunun içinde GERÇEK kod yazdırarak öğreten; class (ders) tabanlı,
> profilli, seviyeli, rütbeli bir "oyunlaştırılmış Unity akademisi".

---

## 1. META SİSTEMLER (oyuncu kimliği)

### Profil
- İsim + **minimal küp avatar** (tema ile birebir: avatarın kendisi bir küp!)
  - Özelleştirme: küp rengi, yüz/göz stili, aksesuar (şapka, gözlük...) — az slot, çok kişilik
- Profil sayfası: rütbe, level, istatistikler, bitirilen class'lar

### Level & Rütbe
- XP → Level eğrisi (her level biraz daha pahalı)
- Level eşiklerinde **rütbeler**: Çaylak Küp → Kod Çırağı → Script Kalfası →
  Prototip Ustası → Sahne Hakimi → Motor Mühendisi → Unity Cube Ustası
- Rütbe, profilde ve üst barda görünür

### XP ekonomisi — fikir havuzu (birlikte seçeceğiz)
- ✔ Görev XP'si (mevcut)
- **Yıldız sistemi (1-3⭐)**: çalıştı = 1⭐, temiz/ideal çözüm = 2-3⭐ (kod kalite analizi — ilk günkü vizyon!)
- **Çözümsüz geçme bonusu**: Çözümü Göster'e hiç basmadan geçersen +%50 XP
- **İlk denemede geçme bonusu**
- **Günlük seri (streak)**: üst üste günlerde oynama çarpanı
- **Coin (ayrı para birimi)**: XP = level (harcanmaz), Coin = harcanır →
  avatar kozmetikleri, editör renk temaları, konsol süsleri
- **Başarımlar**: "İlk Hatan 🎉", "Sonsuz Döngücü" (guard'ı tetikle), "Gece Kuşu",
  "Speedrunner", "Çözümsüz Class Bitirme"
- **Class sertifikası**: class bitince paylaşılabilir görsel sertifika (PNG)

---

## 2. CLASS (DERS) MİMARİSİ

Yapı: **Class → 10-30 görev → Final projesi**. Hiyerarşik kilit: level + önkoşul class.

### A) Temeller
| Class | İçerik | Durum |
|---|---|---|
| Temel Kodlama | Mevcut 30 görev (değişken→fizik) | ✅ hazır |
| Temel Kodlama 2 | Diziler, List, foreach, switch, enum, string işleme, class/nesne | 📋 |
| Unity Temelleri | GameObject yaşam döngüsü, component mimarisi, prefab mantığı, sahne yapısı | 📋 |

### B) 2D Prototip Class'ları
Pong (ısınma) → **Flappy Bird** → Snake → Breakout → **Tetris** → **Super Mario tarzı platformer** → Top-down shooter → Endless runner

### C) 3D Prototip Class'ları
**FPS Controller** → **Enemy & AI temelleri** → **Ateş etme mekaniği** → **TPS Controller** → **Parkur** → Araba kontrolü → Tower Defense → Boss savaşı
*(Bu bölüm istediğin gibi çok geniş tutulacak — her mekanik ayrı class)*

### D) Sistem Dersleri
UI yapımı, Ses & müzik, Save/Load, Kamera teknikleri, Coroutine & zamanlama,
Particle efektleri, Animasyon temelleri, Input sistemleri derinlemesine

### E) İleri Seviye
- **Optimizasyon**: object pooling, draw call mantığı, profiling düşüncesi
- **Polish**: screen shake, tween/easing, juice, oyun hissi (tamamen polish odaklı — senin fikrin)
- **Kod Mimarisi**: temiz kod, isimlendirme, refactoring alışkanlıkları

### Kilit ağacı (örnek)
```
Temel Kodlama ──► Temel Kodlama 2 ──► Unity Temelleri ──┬─► 2D hattı (Pong'dan başlar)
                                                        ├─► 3D hattı (FPS'ten başlar)
                                                        └─► Sistem dersleri
2D+3D'den toplam 3 class ──► Optimizasyon, Polish, Mimari
```

---

## 3. SAHTE EDİTÖR ("kendi oyun motorumuz")

Unity'ye birebir benzeyen ama bizim kontrolümüzde, kademeli açılan arayüz:
- **Hierarchy paneli**: sahnedeki nesne ağacı (tıkla-seç)
- **Inspector-lite**: seçili nesnenin Transform + bileşenleri; yalnızca öğretilen alanlar düzenlenebilir
- **Project paneli**: script dosyaları — ileri class'larda BİRDEN ÇOK script dosyası yazılır!
- **Gameplay sahnesi / Test sahnesi ayrımı** ve aralarında geçiş
- **Kademeli açılım = müfredatın parçası**: ilk derslerde sadece kod editörü var;
  Unity Temelleri class'ında Hierarchy açılır, sonra Inspector... Oyuncu arayüzü
  öğrene öğrene kazanır — gerçek Unity'ye geçince her panel tanıdık gelir.

---

## 4. ANA MENÜ & TASARIM YENİLEME

- **Ana menü**: UNITY CUBE logosu + Devam Et / Class'lar / Profil / Ayarlar / Çıkış
  (arkada yavaşça dönen 3D küp sahnesi)
- **Class seçim ekranı**: kart grid'i — her kartta ilerleme %, kilit durumu, rütbe koşulu
- **Görev içi tasarım turu**: ikonlar, boşluk düzeni, geçiş animasyonları, hover'lar
- **Ayarlar**: ses, font boyutu, dil (EN hazırlığı), renk körü dostu paletler

---

## 5. FABLE'IN EKSTRA FİKİRLERİ (fikir havuzuna eklendi)

1. **Kademeli ipucu sistemi**: Çözümü Göster tek adım olmasın → 1) metin ipucu (bedava)
   → 2) kod parçası (küçük XP kesintisi) → 3) tam çözüm (yıldız düşer). Öğrenme korunur.
2. **Hata Ansiklopedisi**: karşılaşılan her derleyici hatası (CS1002...) TR açıklamalı
   sözlüğe eklenir; konsoldaki hatadan tıklayıp açarsın. "Hatalar düşman değil, öğretmen."
3. **Kod Defterim**: geçtiğin her görevdeki çözümün otomatik arşivi — kendi snippet kitaplığın.
4. **Meydan okuma modu**: bitirdiğin görevleri süreli/kısıtlı tekrar oyna (örn. "Çözümü
   Göster kapalı + 3 dakika") — streamer/rekabet dostu.
5. **Ders arası mini quiz kartları**: 2-3 soruluk hızlı bilgi pekiştirme (XP verir).
6. **İstatistik sayfası**: toplam yazılan satır, düzeltilen hata, en çok yapılan hata tipi,
   toplam oyun süresi — "bak ne kadar yol geldin" hissi.
7. **Sandbox/Creative**: tüm öğrenilen API'ler açık serbest sahne (zaten plandaydı) —
   class finalleri burada sergilenebilir.
8. **"Bugün ne öğrendin?" özeti**: oturum kapanırken mini özet ekranı.
9. Uzak gelecek: topluluk çözümleri (aynı görevi başkaları nasıl çözmüş), online liderlik.

---

## 6. UYGULAMA FAZLARI

| Faz | İçerik | Boyut |
|---|---|---|
| **1** | İsim (Unity Cube) + class veri modeli (30 görev → "Temel Kodlama" class'ı) + level/rütbe sistemi + profil & avatar + ana menü | Büyük |
| **2** | Tasarım yenileme turu (menü + oyun içi görsel kimlik) | Orta |
| **3** | Yıldız sistemi + kademeli ipucu + başarımlar + istatistikler | Orta |
| **4** | İlk prototip class: **Flappy Bird 2D** (küçük kapsam, 2D'ye giriş) | Büyük |
| **5** | Sahte editör panelleri (Hierarchy + Inspector-lite) + Unity Temelleri class'ı | Büyük |
| **6** | FPS Controller class (3D hattı açılır) + sistem dersleri başlangıcı | Büyük |
| 7+ | Kalan class'lar seri üretim + optimizasyon/polish dersleri + creative mode | Sürekli |
