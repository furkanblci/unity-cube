using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UnityLearn.Progression
{
    /// <summary>Görev karnesi: en iyi yıldız + çözüm kullanımı (kalıcı).</summary>
    [Serializable]
    public class MissionRecord
    {
        public string Id;
        public int Stars;
        public bool UsedSolution;
    }

    [Serializable]
    public class PlayerProgress
    {
        public int Xp;
        public List<string> CompletedMissions = new List<string>();

        // Profil (Faz 1) — eski kayıtlarda alanlar yoksa varsayılanlar gelir.
        public string PlayerName = "";
        public int AvatarColor;
        public int AvatarFace;
        public int AvatarHat;
        public string LastCourseId = "";
        public int ThemeIndex;

        // Faz 3: yıldızlar ve başarımlar
        public List<MissionRecord> Records = new List<MissionRecord>();
        public List<string> Achievements = new List<string>();
    }

    /// <summary>
    /// Oyuncu ilerlemesini persistentDataPath altında JSON olarak saklar.
    /// </summary>
    public static class ProgressService
    {
        private static PlayerProgress _current;

        private static string SavePath => Path.Combine(Application.persistentDataPath, "progress.json");

        public static PlayerProgress Current
        {
            get
            {
                if (_current == null) Load();
                return _current;
            }
        }

        public static bool IsCompleted(string missionId) => Current.CompletedMissions.Contains(missionId);

        /// <summary>Görevi tamamlandı işaretler; ilk tamamlamada XP verir ve kaydeder.</summary>
        public static bool CompleteMission(string missionId, int xpReward)
        {
            if (IsCompleted(missionId)) return false;

            Current.CompletedMissions.Add(missionId);
            Current.Xp += xpReward;
            Save();
            return true;
        }

        private static void Load()
        {
            try
            {
                _current = File.Exists(SavePath)
                    ? JsonUtility.FromJson<PlayerProgress>(File.ReadAllText(SavePath)) ?? new PlayerProgress()
                    : new PlayerProgress();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"İlerleme dosyası okunamadı, sıfırdan başlanıyor: {ex.Message}");
                _current = new PlayerProgress();
            }
        }

        /// <summary>Görevin karnesini bulur, yoksa oluşturur.</summary>
        public static MissionRecord GetRecord(string missionId)
        {
            var record = Current.Records.Find(r => r.Id == missionId);
            if (record == null)
            {
                record = new MissionRecord { Id = missionId };
                Current.Records.Add(record);
            }
            return record;
        }

        /// <summary>Çözüme bakıldı — o görevin "çözümsüz geçiş" yıldızı kalıcı kapanır.</summary>
        public static void MarkSolutionUsed(string missionId)
        {
            GetRecord(missionId).UsedSolution = true;
            Save();
        }

        /// <summary>Yıldızı kaydeder (yalnızca öncekinden iyiyse); saklanan değeri döndürür.</summary>
        public static int RecordStars(string missionId, int stars)
        {
            var record = GetRecord(missionId);
            if (stars > record.Stars) record.Stars = stars;
            Save();
            return record.Stars;
        }

        public static int TotalStars()
        {
            var total = 0;
            foreach (var r in Current.Records) total += r.Stars;
            return total;
        }

        /// <summary>Profil düzenlemeleri gibi dış değişikliklerden sonra çağrılır.</summary>
        public static void Save()
        {
            try
            {
                File.WriteAllText(SavePath, JsonUtility.ToJson(_current, true));
            }
            catch (Exception ex)
            {
                Debug.LogError($"İlerleme kaydedilemedi: {ex.Message}");
            }
        }
    }
}
