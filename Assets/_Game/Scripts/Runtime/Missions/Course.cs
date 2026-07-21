using System.Collections.Generic;
using System.Linq;

namespace UnityLearn.Missions
{
    /// <summary>
    /// Class (ders): görev paketi. Kilit koşulu level ve/veya önkoşul class'tır;
    /// ComingSoon olanlar menüde görünür ama oynanamaz (vizyonu gösterir).
    /// </summary>
    public class Course
    {
        public string Id;
        public string Title;
        public string Description;
        public int UnlockLevel = 1;
        public bool ComingSoon;
        public List<Mission> Missions = new List<Mission>();
    }

    public static class CourseCatalog
    {
        public static readonly List<Course> All = new List<Course>
        {
            new Course
            {
                Id = "temel-kodlama",
                Title = "Temel Kodlama",
                Description = "Sıfırdan başla: değişkenler, koşullar, döngüler, fonksiyonlar, " +
                              "MonoBehaviour ve fizik. 30 görevlik ilk büyük yolculuk.",
                UnlockLevel = 1,
                Missions = MissionCatalog.All,
            },
            new Course
            {
                Id = "temel-kodlama-2",
                Title = "Temel Kodlama 2",
                Description = "Diziler, List, foreach, switch, enum, string işleme ve KENDİ " +
                              "class'ların — 10 görevde veri yapıları ustası ol.",
                UnlockLevel = 5,
                Missions = TemelKodlama2Course.Missions,
            },
            new Course
            {
                Id = "flappy-bird-2d",
                Title = "Flappy Bird (2D)",
                Description = "İlk gerçek oyun prototipin! Field'lar, çarpışma olayları, trigger " +
                              "kapıları, boru fabrikası — 8 görevde kendi Flappy'ni yap.",
                UnlockLevel = 7,
                Missions = FlappyBirdCourse.Missions,
            },
            new Course
            {
                Id = "fps-controller-3d",
                Title = "FPS Controller (3D)",
                Description = "Birinci şahıs kamera, bakış kontrolü, yürüme-koşma-zıplama. " +
                              "3D hattının kapısı.",
                UnlockLevel = 9,
                ComingSoon = true,
            },

            // ---- Vitrin: planlanan class'lar (içerik sırayla üretilecek) ----
            new Course { Id = "pong-2d", Title = "Pong (2D)", UnlockLevel = 6, ComingSoon = true,
                Description = "İki raket, bir top: oyun tarihinin atası. Sekme fiziği ve basit rakip." },
            new Course { Id = "snake-2d", Title = "Snake (2D)", UnlockLevel = 7, ComingSoon = true,
                Description = "Izgara hareketi, büyüyen gövde, kendi kuyruğuna çarpma — List'in oyunlaşmış hali." },
            new Course { Id = "tetris-2d", Title = "Tetris (2D)", UnlockLevel = 9, ComingSoon = true,
                Description = "Şekil döndürme, satır temizleme, hız eğrisi — 2D dizilerin kralı." },
            new Course { Id = "mario-2d", Title = "Platformer: Mario tarzı (2D)", UnlockLevel = 10, ComingSoon = true,
                Description = "Koş, zıpla, kafa at, blok kır — platform oyunlarının tüm temelleri." },
            new Course { Id = "enemy-ai-3d", Title = "Düşman & AI (3D)", UnlockLevel = 10, ComingSoon = true,
                Description = "Devriye gezen, seni fark eden, kovalayan düşmanlar — ilk yapay zekan." },
            new Course { Id = "shooting-3d", Title = "Ateş Mekaniği (3D)", UnlockLevel = 11, ComingSoon = true,
                Description = "Mermi, raycast, isabet, hasar — nişancı oyunlarının çekirdeği." },
            new Course { Id = "tps-controller-3d", Title = "TPS Controller (3D)", UnlockLevel = 11, ComingSoon = true,
                Description = "Omuz üstü kamera, karakter yönelimi, üçüncü şahıs kontrol." },
            new Course { Id = "parkur-3d", Title = "Parkur (3D)", UnlockLevel = 12, ComingSoon = true,
                Description = "Duvar koşusu, tırmanma, momentum — hareket sistemlerinde ustalaşma." },
            new Course { Id = "ui-dersi", Title = "UI Yapımı", UnlockLevel = 8, ComingSoon = true,
                Description = "Can barı, skor paneli, menüler — Canvas dünyasına giriş." },
            new Course { Id = "ses-dersi", Title = "Ses & Müzik", UnlockLevel = 8, ComingSoon = true,
                Description = "Efektler, müzik, 3D ses — oyununa kulak ver." },
            new Course { Id = "optimizasyon", Title = "Optimizasyon", UnlockLevel = 14, ComingSoon = true,
                Description = "Object pooling, draw call, profiling düşüncesi — oyunun akıcı kalsın." },
            new Course { Id = "polish", Title = "Polish & Oyun Hissi", UnlockLevel = 14, ComingSoon = true,
                Description = "Screen shake, easing, juice — 'iyi' oyunu 'harika' yapan görünmez katman." },
        };

        public static Course GetById(string id) => All.FirstOrDefault(c => c.Id == id);

        /// <summary>Bir class'taki tamamlanmış görev sayısı.</summary>
        public static int CompletedCount(Course course, ICollection<string> completedIds)
        {
            return course.Missions.Count(m => completedIds.Contains(m.Id));
        }
    }
}
