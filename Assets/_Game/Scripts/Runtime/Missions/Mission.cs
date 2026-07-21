using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityLearn.CodeRunner;

namespace UnityLearn.Missions
{
    public enum MissionKind
    {
        /// <summary>Statik bir metot çağrılır, çıktısı incelenir (konsol görevleri).</summary>
        StaticMethod,
        /// <summary>Oyuncunun MonoBehaviour'u sahnedeki hedef nesneye takılır ve izlenir.</summary>
        SceneBehaviour,
    }

    /// <summary>
    /// Tek bir görevin tanımı. MVP'de görevler kodda tanımlanır (MissionCatalog);
    /// içerik büyüyünce ScriptableObject/JSON'a taşınacak.
    /// NOT: Şablon kodlardaki tanımlayıcılar (class/metot adları) her zaman İngilizce.
    /// </summary>
    public class Mission
    {
        public string Id;
        public string Title;
        /// <summary>Oyuncuya gösterilen açıklama; TMP zengin metin destekler.</summary>
        public string Description;
        /// <summary>Kod editörüne ilk yüklenen şablon.</summary>
        public string StarterCode;
        /// <summary>"Çözümü Göster" ile yüklenen örnek çözüm.</summary>
        public string SolutionCode;
        public MissionKind Kind = MissionKind.StaticMethod;
        /// <summary>StaticMethod görevlerinde çağrılacak giriş noktası.</summary>
        public string EntryType;
        public string EntryMethod;
        /// <summary>SceneBehaviour görevlerinde sahneyi kurar, hedef nesneyi döndürür.
        /// Görev yüklenirken çağrılır; oyuncu nesneyi kod yazarken görür.</summary>
        public Func<GameObject> SetupScene;
        /// <summary>SceneBehaviour görevlerinde oyuncu kodunun izleneceği süre (sn).</summary>
        public float ObserveSeconds = 2.5f;
        /// <summary>Gözlem sırasında ekranda gösterilecek mesaj (boşsa varsayılan).</summary>
        public string ObserveMessage;
        /// <summary>Görev değişiminde/sıfırlamada sahneye saçılan nesneleri temizler
        /// (ör. oyuncunun döngüyle yarattığı küpler).</summary>
        public Action CleanupScene;
        /// <summary>Çalıştır'a basılınca, oyuncu kodu takılmadan hemen önce çağrılır —
        /// yüklenme anında uykuda bekletilen fiziği uyandırmak gibi işler için.</summary>
        public Action<GameObject> PrepareRun;
        public int XpReward = 50;
        /// <summary>Çalıştırma sonrası doğrulama; başarı/ipucu döndürür.</summary>
        public Func<MissionContext, ValidationOutcome> Validate;
        /// <summary>3. yıldızın görevine özel koşulu (boşsa: hatasız temiz geçiş).</summary>
        public Func<MissionContext, bool> BonusCheck;
        /// <summary>Bonus kaçırılınca gösterilen ipucu.</summary>
        public string BonusHint;
    }

    /// <summary>Doğrulama fonksiyonuna verilen çalıştırma bağlamı.</summary>
    public class MissionContext
    {
        /// <summary>Oyuncu kodunun çalışması sırasında yakalanan Debug.Log satırları.</summary>
        public List<string> ConsoleLines = new List<string>();
        public ExecutionResult Execution;
        public Assembly Assembly;
        /// <summary>Oyuncunun yazdığı kaynak kod (kalite ipuçları için).</summary>
        public string SourceCode;

        // SceneBehaviour görevleri için sahne durumu
        public GameObject Target;
        public Quaternion InitialRotation;
        public Vector3 InitialPosition;
        /// <summary>Gözlem boyunca kare kare biriktirilen toplam dönüş (derece).
        /// Son açıya bakmak yanıltıcı: hızlı dönüş tam tur atıp başa dönebilir.</summary>
        public float TotalRotation;
        /// <summary>Gözlem boyunca biriktirilen toplam yer değiştirme (birim).</summary>
        public float TotalMovement;
        /// <summary>Gözlem boyunca biriktirilen toplam boyut (localScale) değişimi.</summary>
        public float TotalScaleChange;
        /// <summary>Gözlem boyunca hedefin ulaştığı en yüksek y (sınır kontrolleri için).</summary>
        public float MaxY = float.MinValue;
    }

    public struct ValidationOutcome
    {
        public bool Passed;
        /// <summary>Başarıda kutlama, başarısızlıkta yol gösteren ipucu.</summary>
        public string Feedback;

        public static ValidationOutcome Pass(string feedback) =>
            new ValidationOutcome { Passed = true, Feedback = feedback };

        public static ValidationOutcome Fail(string feedback) =>
            new ValidationOutcome { Passed = false, Feedback = feedback };
    }
}
