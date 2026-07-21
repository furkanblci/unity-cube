using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityLearn.Progression
{
    /// <summary>
    /// Başarım tanımları ve kilit açma servisi. Kilitler PlayerProgress'te
    /// saklanır; açılışta OnUnlocked olayı yayınlanır (UI toast gösterir).
    /// </summary>
    public static class Achievements
    {
        public class Achievement
        {
            public string Id;
            public string Title;
            public string Description;
        }

        public static readonly List<Achievement> All = new List<Achievement>
        {
            new Achievement { Id = "ilk-adim", Title = "İlk Adım",
                Description = "İlk görevini tamamladın — yolculuk başladı!" },
            new Achievement { Id = "merhaba-hata", Title = "Merhaba, Hata!",
                Description = "İlk derleme hatanı aldın. Hatalar düşman değil, öğretmendir." },
            new Achievement { Id = "sonsuz-dongucu", Title = "Sonsuz Döngücü",
                Description = "Döngü korumasını tetikledin. Her programcının başına gelir!" },
            new Achievement { Id = "seri-uretici", Title = "Seri Üretici",
                Description = "10 görev tamamladın." },
            new Achievement { Id = "temel-saglam", Title = "Temeli Sağlam",
                Description = "Temel Kodlama class'ını bitirdin!" },
            new Achievement { Id = "yildiz-avcisi", Title = "Yıldız Avcısı",
                Description = "5 görevde 3 yıldız aldın." },
            new Achievement { Id = "dekorator", Title = "Dekoratör",
                Description = "Editör temasını değiştirdin. Stil de kodun parçası." },
            new Achievement { Id = "fizikci", Title = "Fizikçi",
                Description = "İlk fizik görevini tamamladın — yerçekimi artık emrinde." },
        };

        /// <summary>Yeni bir başarım açıldığında tetiklenir (UI dinler).</summary>
        public static event Action<Achievement> OnUnlocked;

        public static bool Has(string id) => ProgressService.Current.Achievements.Contains(id);

        public static int UnlockedCount() => ProgressService.Current.Achievements.Count;

        /// <summary>Başarımı açar; zaten açıksa sessizce false döner.</summary>
        public static bool Unlock(string id)
        {
            if (Has(id)) return false;

            var achievement = All.FirstOrDefault(a => a.Id == id);
            if (achievement == null) return false;

            ProgressService.Current.Achievements.Add(id);
            ProgressService.Save();
            OnUnlocked?.Invoke(achievement);
            return true;
        }
    }
}
