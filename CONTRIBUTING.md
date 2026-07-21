# Unity Cube'a Katkı Rehberi

Katkılar çok değerli! En kolay katkı yolu: **yeni görev veya ders (class) eklemek.**

## Kurallar (kısa ve net)

1. **Kod tanımlayıcıları İngilizce, anlatım Türkçe.** Görevlerdeki class/metot/değişken
   adları İngilizce (`HelloWorld`, `CubeSpinner`), açıklamalar ve ipuçları Türkçe.
2. **Sıfırdan öğrenen odaklı:** Bir görevde İLK KEZ görünen büyük kavram sayısı 1'i
   geçmesin. Önceki görevlerde öğretilmemiş hiçbir şeyi açıklamadan kullanmayın.
3. **Mantıkla anlatın, otoriteyle değil.** "Profesyoneller böyle yapar" yerine nedenini
   açıklayın (bkz. `Time.deltaTime` anlatımı, Küpü Döndür görevi).
4. **Başarısızlık mesajları yol gösterir, suçlamaz.** Örnek kod parçası vermekten çekinmeyin.
5. **Doğrulama davranışsaldır:** kodun metnini değil, ne YAPTIĞINI test edin
   (konsol çıktısı, sahnedeki hareket, nesne sayısı...). Gerekiyorsa kodu değiştirilmiş
   girdiyle ikinci kez çalıştırıp iki dalı da sınayın (bkz. Kapı Şifresi, Hava Durumu).

## Yeni görev eklemek

Görevler kodda tanımlanır. Bir `Mission` nesnesi ekleyin
(`MissionCatalog.cs` içine ya da yeni ders dosyanıza):

```csharp
new Mission
{
    Id = "benzersiz_gorev_id",
    Title = "Görev Adı",
    Description = H("KONU") + "..." + H("GÖREVİN") + "..." + H("İPUCU") + "<i>...</i>",
    StarterCode = "...",     // oyuncunun başlangıç şablonu
    SolutionCode = "...",    // Çözümü Göster içeriği (zorunlu!)
    Kind = MissionKind.StaticMethod,          // konsol görevi
    EntryType = "ClassName", EntryMethod = "Run",
    XpReward = 100,
    Validate = ctx => { /* ctx.ConsoleLines, ctx.SourceCode ... */ }
}
```

Sahne görevleri için `Kind = MissionKind.SceneBehaviour` + `SetupScene` (sahneyi kurar,
hedef nesneyi döndürür) + gerekiyorsa `CleanupScene`/`PrepareRun`. Doğrulamada
`ctx.TotalRotation`, `ctx.TotalMovement`, `ctx.TotalScaleChange`, `ctx.MaxY` hazır ölçümlerdir.

## Yeni ders (class) eklemek

1. `FlappyBirdCourse.cs`'i şablon alın: statik sınıf + `List<Mission>`.
2. `Course.cs` içindeki `CourseCatalog.All`'a `Course` kaydı ekleyin
   (`UnlockLevel`, açıklama, `Missions = SizinCourse.Missions`).
3. Vitrindeki bir "Yakında" kartını gerçekleştiriyorsanız ilgili kaydı güncelleyin.

## Teknik notlar

- Oyuncu kodu Roslyn ile derlenir; **yalnızca Mono backend** (IL2CPP asla — build
  menüsü bunu otomatik korur).
- Oyuncu API erişimi `CompileService.AllowedAssemblies` beyaz listesi +
  `SecurityScanner` ile sınırlıdır. Yeni bir Unity modülü açacaksanız ikisini birlikte düşünün.
- Unity Editor konsoluna **emoji loglamayın** (FontEngine şişmesi — bilinen Unity 6 sorunu).
- UI tamamen koddan üretilir (`UiFactory`); prefab eklemek yerine bu kalıba uyun.

## PR süreci

Küçük, odaklı PR'lar > dev PR'lar. Görev eklerken görevden önce/sonra zorluk eğrisini
gözetin. Türkçe metinlerde samimi-cesaretlendirici tonu koruyun.
