using System.Collections.Generic;

namespace UnityLearn.Localization
{
    /// <summary>
    /// Basit anahtar→metin lokalizasyon tablosu. MVP'de yalnızca Türkçe;
    /// İngilizce eklenirken bu sınıf dil seçimli hale getirilecek.
    /// </summary>
    public static class Loc
    {
        private static readonly Dictionary<string, string> Tr = new Dictionary<string, string>
        {
            { "ui.title", "Unity Cube" },
            { "menu.continue", "Devam Et" },
            { "menu.courses", "Class'lar" },
            { "menu.profile", "Profil" },
            { "menu.quit", "Çıkış" },
            { "menu.back", "< Geri" },
            { "menu.save", "Kaydet" },
            { "menu.coming_soon", "YAKINDA" },
            { "menu.create_profile", "Profilini oluştur ve maceraya başla!" },
            { "menu.name_placeholder", "Adını yaz..." },
            { "menu.color", "Renk" },
            { "menu.face", "Yüz" },
            { "menu.hat", "Şapka" },
            { "menu.to_menu", "Menü" },
            { "menu.achievements", "Başarımlar" },
            { "run.level_up", "LEVEL ATLADIN!" },
            { "run.new_rank", "Yeni rütben:" },
            { "ui.run", "Çalıştır" },
            { "ui.reset", "Sıfırla" },
            { "ui.xp", "XP" },
            { "ui.console", "Konsol" },
            { "ui.clear", "Temizle" },
            { "ui.mission", "Görev" },
            { "run.compiling", "Derleniyor..." },
            { "run.compile_failed", "Derleme başarısız — hataları düzeltip tekrar dene:" },
            { "run.security_blocked", "Güvenlik engeli:" },
            { "run.runtime_error", "Çalışma hatası:" },
            { "run.mission_complete", "GÖREV TAMAMLANDI!" },
            { "run.mission_already", "Bu görevi zaten tamamlamıştın — yine de bravo!" },
            { "run.try_again", "Henüz olmadı — ipucunu oku ve tekrar dene." },
            { "run.observing", "Kodun sahnede çalışıyor — izle!" },
            { "run.no_monobehaviour", "Kodunda MonoBehaviour'dan türeyen bir sınıf bulunamadı. " +
                "Sınıf tanımın şöyle olmalı: public class CubeSpinner : MonoBehaviour" },
            { "run.next_mission", "Yeni görev yüklendi:" },
            { "run.next_hint", "Hazır olduğunda görev panelindeki > okuyla sonraki göreve geçebilirsin." },
            { "run.solution_loaded", "Örnek çözüm yüklendi — incele, üzerinde oyna, Çalıştır ile dene." },
            { "ui.solution", "Çözümü Göster" },
            { "ui.scene_view", "Sahne" },
            { "ui.code_view", "Kod" },
            { "ui.stop", "Durdur" },
            { "ui.running", "● KOD SAHNEDE ÇALIŞIYOR" },
            { "run.stopped", "Kod durduruldu ve nesneden söküldü." },
            { "run.still_running", "Kodun sahnede çalışmaya devam ediyor — Sahne'den izleyebilir, Durdur ile kapatabilirsin." },
        };

        public static string Get(string key)
        {
            return Tr.TryGetValue(key, out var value) ? value : key;
        }
    }
}
