using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityLearn.CodeRunner;

namespace UnityLearn.Missions
{
    /// <summary>
    /// Tüm görevlerin tanımlandığı katalog — en temelden gelişmişe.
    /// Kurallar:
    /// - Kod tanımlayıcıları (class/metot/değişken) her zaman İngilizce; anlatım Türkçe.
    /// - Açıklamalar şablonludur: KONU → GÖREVİN → İPUCU (Header/CodeLine yardımcıları).
    /// - TMP zengin metinde &lt; işareti tag başlatır: köşeli ifadeleri noparse ile sar.
    /// </summary>
    public static class MissionCatalog
    {
        private const string Str = "#CE9178";   // kod turuncusu
        private const string Accent = "#4FC3F7"; // bölüm başlığı mavisi

        /// <summary>Bölüm başlığı: "» KONU" gibi.</summary>
        private static string H(string title) =>
            $"<color={Accent}><b>» {title}</b></color>\n";

        /// <summary>Koyu arka planlı tek satır kod örneği.</summary>
        private static string CodeLine(string code) =>
            $"<mark=#0D1117CC> <color={Str}>{code}</color> </mark>";

        public static readonly List<Mission> All = new List<Mission>
        {
            // ================================================== 1) MERHABA DÜNYA
            new Mission
            {
                Id = "b0_m1_merhaba_dunya",
                Title = "Merhaba Dünya",
                Description =
                    H("KONU") +
                    "Her programcının yolculuğu aynı adımla başlar: ekrana ilk mesajını " +
                    "yazdırmak. Unity'de konsola yazmanın yolu:\n" +
                    CodeLine("Debug.Log(\"mesajın\");") +
                    "\n\n" + H("GÖREVİN") +
                    "Run metodunun içine konsola <b>istediğin bir mesajı</b> yazdıran satırı " +
                    "ekle ve <b>Çalıştır</b>'a bas. Gelenek \"Merhaba Dünya!\" der ama söz sende.\n\n" +
                    H("İPUCU") +
                    "<i>Metin çift tırnak içinde olmalı, satır ; ile bitmeli.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class HelloWorld\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // Kodunu buraya yaz\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class HelloWorld\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        Debug.Log(\"Merhaba Dünya!\");\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "HelloWorld",
                EntryMethod = "Run",
                XpReward = 50,
                Validate = ctx =>
                {
                    if (ctx.ConsoleLines.Count == 0)
                        return ValidationOutcome.Fail(
                            "Konsola hiçbir şey yazılmadı. Debug.Log(\"...\") satırını eklemeyi dene.");

                    return ValidationOutcome.Pass(
                        $"\"{ctx.ConsoleLines.Last()}\" — ilk kodun çalıştı! " +
                        "Az önce gerçek C# yazdın ve gerçek Unity API'siyle konsola mesaj bastın.");
                }
            },

            // ================================================== GÖREV GÜNLÜĞÜ (çok satır + yorum)
            new Mission
            {
                Id = "b0_m2_gorev_gunlugu",
                Title = "Görev Günlüğü",
                Description =
                    H("KONU") +
                    "Kod <b>yukarıdan aşağıya, satır satır</b> çalışır. Alt alta yazdığın her " +
                    "Debug.Log sırayla işler.\n" +
                    "Bir de <b>yorum satırları</b> var: // ile başlayan satırları bilgisayar " +
                    "tamamen görmezden gelir — onlar insanlara not bırakmak içindir:\n" +
                    CodeLine("// Bu satır çalışmaz, sadece açıklamadır") +
                    "\n\n" + H("GÖREVİN") +
                    "Bir maceracının günlüğünü yaz: konsola <b>en az 3 satır</b> bas " +
                    "(örn. \"Ormana girdim\", \"Bir sandık buldum\", \"İçinde harita vardı!\") " +
                    "ve kendine en az bir <b>yorum satırı</b> ekle.\n\n" +
                    H("İPUCU") +
                    "<i>Satırların konsoldaki sırasına dikkat et — yazdığın sırayla birebir aynı. " +
                    "Hikâye tamamen senin!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class QuestLog\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // Günlüğünü buraya yaz\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class QuestLog\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // Maceranın ilk günü\n" +
                    "        Debug.Log(\"Ormana girdim.\");\n" +
                    "        Debug.Log(\"Eski bir sandık buldum.\");\n" +
                    "        // En heyecanlı kısım:\n" +
                    "        Debug.Log(\"İçinde bir harita vardı!\");\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "QuestLog",
                EntryMethod = "Run",
                XpReward = 50,
                Validate = ctx =>
                {
                    if (ctx.ConsoleLines.Count < 3)
                        return ValidationOutcome.Fail(
                            $"Şu an {ctx.ConsoleLines.Count} satır var — en az 3 olmalı. " +
                            "Her Debug.Log bir satır yazar, alt alta ekle.");

                    // Şablondaki hazır yorum dışında en az bir yorum daha istiyoruz.
                    var commentCount = System.Text.RegularExpressions.Regex.Matches(ctx.SourceCode, "//").Count;
                    if (commentCount < 2)
                        return ValidationOutcome.Fail(
                            "Kendine bir yorum satırı ekle: // ile başlayan bir not. " +
                            "Bilgisayar okumaz ama gelecekteki sen okur!");

                    return ValidationOutcome.Pass(
                        "Günlük tutuldu! Satırların sırayla işlediğini ve yorumların koda " +
                        "karışmadığını gördün — iki alışkanlık da ömür boyu yanında.");
                }
            },

            // ================================================== 2) DEĞİŞKENLER
            new Mission
            {
                Id = "b0_m3_degiskenler",
                Title = "Karakter Kartı",
                Description =
                    H("KONU") +
                    "<b>Değişkenler</b>, verileri tutan etiketli kutulardır. Her kutunun bir tipi var:\n" +
                    CodeLine("string characterName = \"Aria\";  // metin") + "\n" +
                    CodeLine("int level = 42;                 // tam sayı") + "\n" +
                    CodeLine("float health = 87.5f;           // ondalık (f eki!)") +
                    "\nDeğişkenler metinle <b>+</b> ile birleşir:\n" +
                    CodeLine("Debug.Log(\"Adım: \" + characterName);") +
                    "\n\n" + H("GÖREVİN") +
                    "Kendi oyun karakterini tasarla! En az bir <b>string</b> ve bir <b>int</b> " +
                    "değişken tanımla, karakterini konsolda <b>en az 2 satırla</b> tanıt.\n\n" +
                    H("İPUCU") +
                    "<i>Metodun içindeki değişkenlere \"yerel değişken\" denir — kısa işlerin " +
                    "standart yeri. Sınıf tepesine yazılanları (field) MonoBehaviour " +
                    "görevlerinde öğreneceğiz.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class CharacterCard\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // 1) Değişkenlerini tanımla\n" +
                    "        \n" +
                    "        // 2) Debug.Log ile karakterini tanıt\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class CharacterCard\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        string characterName = \"Aria\";\n" +
                    "        int level = 12;\n" +
                    "        float health = 87.5f;\n" +
                    "        \n" +
                    "        Debug.Log(\"Adım: \" + characterName);\n" +
                    "        Debug.Log(\"Seviye: \" + level);\n" +
                    "        Debug.Log(\"Can: \" + health);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "CharacterCard",
                EntryMethod = "Run",
                XpReward = 60,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    var hasString = System.Text.RegularExpressions.Regex.IsMatch(src, @"string\s+\w+\s*=");
                    var hasNumber = System.Text.RegularExpressions.Regex.IsMatch(src, @"(int|float)\s+\w+\s*=");

                    if (!hasString || !hasNumber)
                        return ValidationOutcome.Fail(
                            "En az bir string ve bir int (ya da float) değişken tanımlamalısın. " +
                            "Örnek: string characterName = \"Aria\";");

                    if (ctx.ConsoleLines.Count < 2)
                        return ValidationOutcome.Fail(
                            "Karakterini en az 2 satırla tanıt — her Debug.Log bir satır yazar. Örnek:\n" +
                            "Debug.Log(\"Adım: \" + characterName);\n" +
                            "Debug.Log(\"Seviye: \" + level);");

                    return ValidationOutcome.Pass(
                        "Karakterin hazır! Değişkenler tanımladın ve onları metinle birleştirip " +
                        "yazdırdın — programlamanın en temel taşı bu.");
                }
            },

            // ================================================== LEVEL ATLAMA (değişkeni güncelleme)
            new Mission
            {
                Id = "b0_m4_level_atlama",
                Title = "Level Atlama",
                Description =
                    H("KONU") +
                    "Değişkenin değeri sonradan <b>değiştirilebilir</b> — kutunun içindekini " +
                    "çıkarıp yenisini koyarsın:\n" +
                    CodeLine("int level = 1;       // başlangıç") + "\n" +
                    CodeLine("level = 2;           // artık 2") + "\n" +
                    CodeLine("level = level + 1;   // kendi değerinin 1 fazlası: 3") +
                    "\nSon satır ilk bakışta tuhaf: <b>= matematikteki eşitlik değil, " +
                    "atamadır</b> — \"sağdakini hesapla, soldaki kutuya koy\" demek.\n\n" +
                    H("GÖREVİN") +
                    "Kahraman 1. seviyeden başlasın. Seviyesini yazdır, sonra " +
                    "<b>level = level + 1</b> ile iki kez seviye atlat — her atlayışta " +
                    "yeni seviyeyi yazdır. Konsolda 1, 2, 3 görmeliyim.\n\n" +
                    H("İPUCU") +
                    "<i>Aynı değişkeni tekrar tekrar yazdırabilirsin — her seferinde " +
                    "o ANKİ değerini gösterir.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class LevelUp\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int level = 1;\n" +
                    "        Debug.Log(\"Seviye: \" + level);\n" +
                    "        \n" +
                    "        // Seviye atla ve yazdır (iki kez!)\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class LevelUp\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int level = 1;\n" +
                    "        Debug.Log(\"Seviye: \" + level);\n" +
                    "        \n" +
                    "        level = level + 1;\n" +
                    "        Debug.Log(\"Seviye: \" + level);\n" +
                    "        \n" +
                    "        level = level + 1;\n" +
                    "        Debug.Log(\"Seviye: \" + level);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "LevelUp",
                EntryMethod = "Run",
                XpReward = 50,
                Validate = ctx =>
                {
                    if (ctx.ConsoleLines.Count < 3)
                        return ValidationOutcome.Fail(
                            "Üç satır görmeliyim: başlangıç seviyesi + iki seviye atlama.");

                    var joined = string.Join(" ", ctx.ConsoleLines);
                    if (!joined.Contains("1") || !joined.Contains("2") || !joined.Contains("3"))
                        return ValidationOutcome.Fail(
                            "Konsolda sırayla 1, 2 ve 3 seviyelerini görmeliyim. " +
                            "level = level + 1 satırını iki kez kullan, her seferinde yazdır.");

                    return ValidationOutcome.Pass(
                        "Seviye 3'e ulaştın! \"level = level + 1\" bilmecesini çözdün: " +
                        "= eşitlik değil atamadır. Sıradaki görevde bunun kısa yolları var.");
                }
            },

            // ================================================== 3) MATEMATİK
            new Mission
            {
                Id = "b0_m4_hasar_hesabi",
                Title = "Hasar Hesabı",
                Description =
                    H("KONU") +
                    "Oyunlardaki her vuruş bir matematik işlemidir. Operatörler:\n" +
                    CodeLine("+  toplama      -  çıkarma") + "\n" +
                    CodeLine("*  çarpma       /  bölme") +
                    "\nÖncelik matematikteki gibi: önce çarpma/bölme, sonra toplama/çıkarma. " +
                    "Parantez her zaman kazanır.\n\n" +
                    H("GÖREVİN") +
                    "Kılıcın kritik vuruş yaptı! Toplam hasarı hesapla:\n" +
                    "<b>(temel hasar × kritik çarpanı) - düşman zırhı</b>\n" +
                    "Sonucu yeni bir değişkende tut ve konsola yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>Hazır değişkenleri kullan, sayıları elle yazma — değerler değişse de " +
                    "kodun doğru kalsın.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class DamageCalculator\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int baseDamage = 20;\n" +
                    "        int critMultiplier = 3;\n" +
                    "        int enemyArmor = 15;\n" +
                    "        \n" +
                    "        // Toplam hasarı hesapla ve yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class DamageCalculator\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int baseDamage = 20;\n" +
                    "        int critMultiplier = 3;\n" +
                    "        int enemyArmor = 15;\n" +
                    "        \n" +
                    "        int totalDamage = baseDamage * critMultiplier - enemyArmor;\n" +
                    "        Debug.Log(\"Toplam hasar: \" + totalDamage);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "DamageCalculator",
                EntryMethod = "Run",
                XpReward = 60,
                Validate = ctx =>
                {
                    if (ctx.ConsoleLines.Count == 0)
                        return ValidationOutcome.Fail("Sonucu Debug.Log ile yazdırmayı unutma.");

                    var usesVariables =
                        System.Text.RegularExpressions.Regex.Matches(ctx.SourceCode, "baseDamage").Count >= 2;
                    if (!usesVariables)
                        return ValidationOutcome.Fail(
                            "Hesabı hazır değişkenlerle yap (baseDamage, critMultiplier, enemyArmor) — " +
                            "sayıları elle yazarsan değerler değişince kodun bozulur.");

                    if (!ctx.ConsoleLines.Any(l => l.Contains("45")))
                        return ValidationOutcome.Fail(
                            "Sonuç 45 olmalıydı. İşlem sırasını kontrol et: önce çarpma, sonra çıkarma. " +
                            "(20 × 3) - 15 = ?");

                    return ValidationOutcome.Pass(
                        "45 hasar! Hesap doğru, işlem önceliğini de doğru kullandın. " +
                        "Artık oyunlardaki hasar formüllerinin sırrını biliyorsun.");
                }
            },

            // ================================================== SKOR TABLOSU (bileşik operatörler)
            new Mission
            {
                Id = "b0_m6_skor_tablosu",
                Title = "Skor Tablosu",
                Description =
                    H("KONU") +
                    "Bir değişkenin üstüne işlem yapmanın kısa yolları var:\n" +
                    CodeLine("score += 50;   // score = score + 50 ile aynı") + "\n" +
                    CodeLine("score *= 2;    // 2 ile çarpıp kendine yaz") + "\n" +
                    CodeLine("score++;       // 1 artır (score-- 1 azaltır)") +
                    "\nOyunlardaki skor, can, mermi sayacı... hepsi bu operatörlerle yaşar.\n\n" +
                    H("GÖREVİN") +
                    "Skor macerasını kodla: 50 puan ekle (+=), bonusla ikiye katla (*=), " +
                    "combo ile 1 puan daha al (++). Sonucu yazdır — doğruysa <b>101</b> çıkacak!\n\n" +
                    H("İPUCU") +
                    "<i>İşlemlerin sırası önemli: önce ekle, sonra katla, sonra artır.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class ScoreBoard\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int score = 0;\n" +
                    "        \n" +
                    "        // 1) Altın topladın: 50 puan ekle (+=)\n" +
                    "        \n" +
                    "        // 2) Bonus! Skoru ikiye katla (*=)\n" +
                    "        \n" +
                    "        // 3) Combo: 1 puan daha (++)\n" +
                    "        \n" +
                    "        Debug.Log(\"Skor: \" + score);\n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class ScoreBoard\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int score = 0;\n" +
                    "        \n" +
                    "        score += 50;\n" +
                    "        score *= 2;\n" +
                    "        score++;\n" +
                    "        \n" +
                    "        Debug.Log(\"Skor: \" + score);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "ScoreBoard",
                EntryMethod = "Run",
                XpReward = 60,
                Validate = ctx =>
                {
                    if (ctx.ConsoleLines.Count == 0)
                        return ValidationOutcome.Fail("Skoru Debug.Log ile yazdırmayı unutma.");

                    var src = ctx.SourceCode;
                    if (!src.Contains("+=") || !src.Contains("++"))
                        return ValidationOutcome.Fail(
                            "Kısa yol operatörlerini kullan: += ile ekle, ++ ile artır. " +
                            "Bu görevin amacı onları öğrenmek!");

                    if (!ctx.ConsoleLines.Any(l => l.Contains("101")))
                        return ValidationOutcome.Fail(
                            "Skor 101 olmalıydı. Sıra: 0'a 50 ekle → ikiye katla → 1 artır. " +
                            "(0+50)*2+1 = ?");

                    return ValidationOutcome.Pass(
                        "Skor: 101! Bileşik operatörler artık cebinde — oyunlardaki her sayaç böyle işler.");
                }
            },

            // ================================================== ENVANTER (bool)
            new Mission
            {
                Id = "b0_m7_envanter",
                Title = "Envanter Kontrolü",
                Description =
                    H("KONU") +
                    "Dördüncü temel tip: <b>bool</b> — yalnızca iki değer alır: " +
                    "<b>true</b> (doğru) ya da <b>false</b> (yanlış).\n" +
                    CodeLine("bool hasBow = true;") +
                    "\nAsıl güzellik: her karşılaştırmanın SONUCU da bir bool'dur ve " +
                    "değişkende saklanabilir:\n" +
                    CodeLine("bool canShoot = arrowCount > 0;") +
                    "\n\n" + H("GÖREVİN") +
                    "Okçunun savaşa hazır olup olmadığını kontrol et: ok sayısı 0'dan büyük mü, " +
                    "sonucunu bir bool değişkende tut ve konsola yazdır. Yay durumunu da yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>bool'u yazdırınca konsolda True ya da False görünür. " +
                    "arrowCount'u 0 yapıp sonucun değişmesini de izle!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class Inventory\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int arrowCount = 12;\n" +
                    "        bool hasBow = true;\n" +
                    "        \n" +
                    "        // Ok var mı? (arrowCount > 0) sonucunu bool'a ata ve yazdır\n" +
                    "        \n" +
                    "        // Yay durumunu da yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class Inventory\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int arrowCount = 12;\n" +
                    "        bool hasBow = true;\n" +
                    "        \n" +
                    "        bool hasArrows = arrowCount > 0;\n" +
                    "        Debug.Log(\"Ok var mı: \" + hasArrows);\n" +
                    "        Debug.Log(\"Yay var mı: \" + hasBow);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "Inventory",
                EntryMethod = "Run",
                XpReward = 60,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    var declaresBool = System.Text.RegularExpressions.Regex.Matches(src, @"bool\s+\w+\s*=").Count >= 2;
                    if (!declaresBool)
                        return ValidationOutcome.Fail(
                            "Karşılaştırmanın sonucunu yeni bir bool değişkende tut: " +
                            "bool hasArrows = arrowCount > 0;");

                    if (ctx.ConsoleLines.Count < 2)
                        return ValidationOutcome.Fail("İki durumu da yazdır: ok VE yay.");

                    if (!string.Join(" ", ctx.ConsoleLines).Contains("True"))
                        return ValidationOutcome.Fail(
                            "Konsolda True görmeliyim — 12 ok varken hasArrows true olmalı. " +
                            "Karşılaştırmayı kontrol et: arrowCount > 0");

                    return ValidationOutcome.Pass(
                        "Okçu hazır! bool'lar yarın öbür gün if'lerin, kapıların, tüm oyun " +
                        "mantığının yakıtı olacak — az önce temelini attın.");
                }
            },

            // ================================================== 4) KOŞULLAR
            new Mission
            {
                Id = "b0_m5_kapi_sifresi",
                Title = "Kapı Şifresi",
                Description =
                    H("KONU") +
                    "Programlar <b>karar verebilir</b>. Aracı: if / else.\n" +
                    CodeLine("if (kosul)") + "\n" +
                    CodeLine("{  /* koşul doğruysa çalışır */  }") + "\n" +
                    CodeLine("else") + "\n" +
                    CodeLine("{  /* değilse burası çalışır */  }") +
                    "\nKarşılaştırmalar: <b>==</b> eşit mi, <b>!=</b> farklı mı, " +
                    "<b>></b> büyük, <b><noparse><</noparse></b> küçük.\n" +
                    "<i>Dikkat: tek = atama yapar, == karşılaştırır — klasik acemi tuzağı!</i>\n\n" +
                    H("GÖREVİN") +
                    "Girilen kod doğruysa konsola <b>\"Kapı açıldı!\"</b>, yanlışsa " +
                    "<b>\"Yanlış şifre!\"</b> yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>Seni izliyorum: kodunu hem doğru hem yanlış şifreyle test edeceğim!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class DoorLock\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int enteredCode = 4721;\n" +
                    "        int correctCode = 4721;\n" +
                    "        \n" +
                    "        // if/else ile kapıyı kontrol et\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class DoorLock\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int enteredCode = 4721;\n" +
                    "        int correctCode = 4721;\n" +
                    "        \n" +
                    "        if (enteredCode == correctCode)\n" +
                    "        {\n" +
                    "            Debug.Log(\"Kapı açıldı!\");\n" +
                    "        }\n" +
                    "        else\n" +
                    "        {\n" +
                    "            Debug.Log(\"Yanlış şifre!\");\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "DoorLock",
                EntryMethod = "Run",
                XpReward = 75,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("if"))
                        return ValidationOutcome.Fail("if kullanman gerekiyor — açıklamadaki kalıba bak.");

                    var output = string.Join(" ", ctx.ConsoleLines).ToLowerInvariant();
                    if (!output.Contains("açıldı"))
                        return ValidationOutcome.Fail(
                            "Doğru şifreyle çalıştırdım ama \"Kapı açıldı!\" göremedim. " +
                            "if koşulunda enteredCode ile correctCode'u == ile karşılaştır.");

                    // Davranış testi: şifreyi bozup ikinci kez çalıştır — kapı AÇILMAMALI.
                    var wrongSource = src.Replace("enteredCode = 4721", "enteredCode = 9999");
                    if (wrongSource != src)
                    {
                        var wrongOutput = string.Join(" ", RunAndCapture(wrongSource, "DoorLock", "Run")).ToLowerInvariant();
                        if (wrongOutput.Contains("açıldı"))
                            return ValidationOutcome.Fail(
                                "Hile var! Şifreyi 9999 yapıp denedim, kapı yine açıldı. " +
                                "Kapı YALNIZCA doğru şifrede açılmalı — koşulunu gözden geçir.");
                        if (!wrongOutput.Contains("yanlış"))
                            return ValidationOutcome.Fail(
                                "Yanlış şifrede \"Yanlış şifre!\" mesajı görmeliyim — else bloğunu ekle.");
                    }

                    return ValidationOutcome.Pass(
                        "Mükemmel! İki senaryoyu da test ettim: doğru şifrede açtı, yanlışta reddetti. " +
                        "Kodun artık karar verebiliyor.");
                }
            },

            // ================================================== GİZLİ KAPI (&&, ||)
            new Mission
            {
                Id = "b0_m8_gizli_kapi",
                Title = "Gizli Kapı",
                Description =
                    H("KONU") +
                    "Koşulları birleştirebilirsin:\n" +
                    CodeLine("if (hasGoldKey && hasSilverKey)   // VE: ikisi de gerekli") + "\n" +
                    CodeLine("if (hasGoldKey || hasSilverKey)   // VEYA: biri yeterli") +
                    "\n<b>&&</b> yalnızca iki taraf da true ise true olur; " +
                    "<b>||</b> herhangi biri true ise true olur.\n\n" +
                    H("GÖREVİN") +
                    "Zindanda iki kapı var:\n" +
                    "1) <b>Hazine kapısı</b>: İKİ anahtar da gerekli (&&) — açılıyor mu, yazdır.\n" +
                    "2) <b>Çıkış kapısı</b>: herhangi bir anahtar yeterli (||) — açılıyor mu, yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>Sonuçları bool değişkenlere atayıp yazdırabilirsin. Altın anahtar var, " +
                    "gümüş yok — hangi kapı açılır, tahmin et, sonra kodla doğrula!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class SecretDoor\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        bool hasGoldKey = true;\n" +
                    "        bool hasSilverKey = false;\n" +
                    "        \n" +
                    "        // 1) Hazine kapısı: iki anahtar da gerekli (&&)\n" +
                    "        \n" +
                    "        // 2) Çıkış kapısı: biri yeterli (||)\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class SecretDoor\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        bool hasGoldKey = true;\n" +
                    "        bool hasSilverKey = false;\n" +
                    "        \n" +
                    "        bool treasureOpen = hasGoldKey && hasSilverKey;\n" +
                    "        Debug.Log(\"Hazine kapısı: \" + treasureOpen);\n" +
                    "        \n" +
                    "        bool exitOpen = hasGoldKey || hasSilverKey;\n" +
                    "        Debug.Log(\"Çıkış kapısı: \" + exitOpen);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "SecretDoor",
                EntryMethod = "Run",
                XpReward = 75,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("&&") || !src.Contains("||"))
                        return ValidationOutcome.Fail(
                            "İki operatörü de kullanmalısın: hazine kapısı için &&, çıkış için ||.");

                    if (ctx.ConsoleLines.Count < 2)
                        return ValidationOutcome.Fail("İki kapının durumunu da yazdır.");

                    var output = string.Join(" ", ctx.ConsoleLines);
                    if (!output.Contains("False") || !output.Contains("True"))
                        return ValidationOutcome.Fail(
                            "Altın var, gümüş yok: hazine kapısı False, çıkış kapısı True çıkmalı. " +
                            "Operatörleri doğru kapılara koydun mu?");

                    return ValidationOutcome.Pass(
                        "Hazine kapalı (iki anahtar yok), çıkış açık (altın yetti) — mantık kapıları " +
                        "tam çalışıyor! Oyun kuralları hep bu iki operatörle örülür.");
                }
            },

            // ================================================== HAVA DURUMU (else if)
            new Mission
            {
                Id = "b0_m10_hava_durumu",
                Title = "Hava Durumu Robotu",
                Description =
                    H("KONU") +
                    "İkiden fazla ihtimal varsa <b>else if</b> zinciri kurulur:\n" +
                    CodeLine("if (temperature >= 30)") + "\n" +
                    CodeLine("    Debug.Log(\"Çok sıcak!\");") + "\n" +
                    CodeLine("else if (temperature >= 15)") + "\n" +
                    CodeLine("    Debug.Log(\"Hava güzel\");") + "\n" +
                    CodeLine("else") + "\n" +
                    CodeLine("    Debug.Log(\"Soğuk!\");") +
                    "\nYukarıdan aşağı denenir, <b>ilk tutan çalışır</b>, gerisi atlanır. " +
                    "Bu yüzden sıralama önemlidir!\n\n" +
                    H("GÖREVİN") +
                    "Hava durumu robotu yap: sıcaklık 30 ve üstüyse <b>\"Çok sıcak!\"</b>, " +
                    "15 ve üstüyse <b>\"Hava güzel\"</b>, değilse <b>\"Soğuk!\"</b> desin.\n\n" +
                    H("İPUCU") +
                    "<i>Robotunu üç farklı sıcaklıkla test edeceğim — üç dal da doğru " +
                    "çalışmalı!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class WeatherBot\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int temperature = 35;\n" +
                    "        \n" +
                    "        // else if zinciriyle hava durumunu yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class WeatherBot\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int temperature = 35;\n" +
                    "        \n" +
                    "        if (temperature >= 30)\n" +
                    "        {\n" +
                    "            Debug.Log(\"Çok sıcak!\");\n" +
                    "        }\n" +
                    "        else if (temperature >= 15)\n" +
                    "        {\n" +
                    "            Debug.Log(\"Hava güzel\");\n" +
                    "        }\n" +
                    "        else\n" +
                    "        {\n" +
                    "            Debug.Log(\"Soğuk!\");\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "WeatherBot",
                EntryMethod = "Run",
                XpReward = 75,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("else if"))
                        return ValidationOutcome.Fail("else if zinciri kurman gerekiyor — açıklamadaki kalıba bak.");

                    if (!string.Join(" ", ctx.ConsoleLines).ToLowerInvariant().Contains("sıcak"))
                        return ValidationOutcome.Fail(
                            "35 derecede \"Çok sıcak!\" görmeliyim — ilk koşulu kontrol et (>= 30).");

                    // Davranış testleri: aynı kodu 20 ve 5 dereceyle de çalıştır.
                    var mild = string.Join(" ", RunAndCapture(
                        src.Replace("temperature = 35", "temperature = 20"), "WeatherBot", "Run")).ToLowerInvariant();
                    if (!mild.Contains("güzel"))
                        return ValidationOutcome.Fail(
                            "20 dereceyle test ettim: \"Hava güzel\" görmeliydim. " +
                            "Orta dal (else if >= 15) doğru mu?");

                    var cold = string.Join(" ", RunAndCapture(
                        src.Replace("temperature = 35", "temperature = 5"), "WeatherBot", "Run")).ToLowerInvariant();
                    if (!cold.Contains("soğuk"))
                        return ValidationOutcome.Fail(
                            "5 dereceyle test ettim: \"Soğuk!\" görmeliydim. else dalını ekledin mi?");

                    return ValidationOutcome.Pass(
                        "Robotu 35, 20 ve 5 dereceyle test ettim — üç dal da kusursuz! " +
                        "else if zincirleri oyunlarda seviye, hasar tipi, zorluk... her yerde.");
                }
            },

            // ================================================== GERİ SAYIM (for)
            new Mission
            {
                Id = "b1_m9_geri_sayim",
                Title = "Geri Sayım",
                Description =
                    H("KONU") +
                    "Aynı işi tekrar tekrar yapmanın aracı: <b>döngü</b>.\n" +
                    CodeLine("for (int i = 5; i > 0; i--)") + "\n" +
                    CodeLine("{  /* i = 5, 4, 3, 2, 1 olur */  }") +
                    "\nÜç parça: <b>başlangıç</b> (i=5) → <b>devam koşulu</b> (i>0) → " +
                    "<b>her tur sonu</b> (i-- azalt). Koşul bozulunca döngü biter.\n\n" +
                    H("GÖREVİN") +
                    "Roket fırlatma kontrolü sende! 5'ten 1'e geri say (her sayı ayrı satır), " +
                    "döngü bitince <b>\"Fırlatıldı!\"</b> yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>Sayıyı yazdırmak için döngünün içinde Debug.Log(i); yeter. " +
                    "\"Fırlatıldı!\" döngünün DIŞINA yazılır — neden?</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class Countdown\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // 5'ten 1'e geri say, sonra \"Fırlatıldı!\" de\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class Countdown\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        for (int i = 5; i > 0; i--)\n" +
                    "        {\n" +
                    "            Debug.Log(i);\n" +
                    "        }\n" +
                    "        \n" +
                    "        Debug.Log(\"Fırlatıldı!\");\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "Countdown",
                EntryMethod = "Run",
                XpReward = 75,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("for"))
                        return ValidationOutcome.Fail("for döngüsü kullanman gerekiyor — açıklamadaki kalıba bak.");

                    if (ctx.ConsoleLines.Count < 6)
                        return ValidationOutcome.Fail(
                            $"Konsolda {ctx.ConsoleLines.Count} satır var — 6 olmalı: " +
                            "5 sayı (her biri ayrı satır) + fırlatma mesajı.");

                    if (ctx.ConsoleLines[0].Trim() != "5" || ctx.ConsoleLines[4].Trim() != "1")
                        return ValidationOutcome.Fail(
                            "Sayım 5'ten başlayıp 1'de bitmeli (5, 4, 3, 2, 1). " +
                            "Başlangıç değerini ve azaltmayı (i--) kontrol et.");

                    if (!ctx.ConsoleLines.Last().ToLowerInvariant().Contains("fırlat"))
                        return ValidationOutcome.Fail(
                            "Son satırda \"Fırlatıldı!\" görmeliyim — döngüden SONRA yazdır.");

                    return ValidationOutcome.Pass(
                        "3... 2... 1... Fırlatıldı! İlk döngünü yazdın — birazdan bu güçle " +
                        "sahneye koca bir küp ordusu dizeceksin.");
                }
            },

            // ================================================== ROBOT MARŞI (for + if + %)
            new Mission
            {
                Id = "b1_m12_robot_marsi",
                Title = "Robot Marşı",
                Description =
                    H("KONU") +
                    "Döngü ile koşul birleşince işler eğlenceli hale gelir. Yeni bir operatör " +
                    "de tanışalım: <b>%</b> (mod) — bölme işleminin <b>kalanını</b> verir:\n" +
                    CodeLine("7 % 2   // sonuç 1 (7'de iki 3 kez var, 1 artar)") + "\n" +
                    CodeLine("8 % 2   // sonuç 0 → 8 çifttir!") +
                    "\nYani <b>i % 2 == 0</b> demek \"i çift mi?\" demek.\n\n" +
                    H("GÖREVİN") +
                    "Robot 8 adımlık marş yürüyüşü yapacak: 1'den 8'e say; adım " +
                    "<b>tekse \"Sol!\"</b>, <b>çiftse \"Sağ!\"</b> yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>for içine if/else koy. İlk satır \"Sol!\" olmalı (1 tektir). " +
                    "Adım numarasını da yazdırmak istersen: i + \": Sol!\"</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class MarchingRobot\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // 1'den 8'e: tek adımda Sol!, çift adımda Sağ!\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class MarchingRobot\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        for (int i = 1; i <= 8; i++)\n" +
                    "        {\n" +
                    "            if (i % 2 == 0)\n" +
                    "            {\n" +
                    "                Debug.Log(\"Sağ!\");\n" +
                    "            }\n" +
                    "            else\n" +
                    "            {\n" +
                    "                Debug.Log(\"Sol!\");\n" +
                    "            }\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "MarchingRobot",
                EntryMethod = "Run",
                XpReward = 75,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("for") || !src.Contains("if"))
                        return ValidationOutcome.Fail("for döngüsünün İÇİNE if koyman gerekiyor.");

                    if (!src.Contains("%"))
                        return ValidationOutcome.Fail(
                            "Tek/çift ayrımı için % operatörünü kullan: i % 2 == 0 çift demek.");

                    if (ctx.ConsoleLines.Count != 8)
                        return ValidationOutcome.Fail(
                            $"{ctx.ConsoleLines.Count} adım saydım — tam 8 olmalı (1'den 8'e).");

                    var first = ctx.ConsoleLines[0].ToLowerInvariant();
                    var second = ctx.ConsoleLines[1].ToLowerInvariant();
                    if (!first.Contains("sol") || !second.Contains("sağ"))
                        return ValidationOutcome.Fail(
                            "Sıralama: 1. adım \"Sol!\" (tek), 2. adım \"Sağ!\" (çift) olmalı. " +
                            "Koşulunu kontrol et.");

                    return ValidationOutcome.Pass(
                        "Sol! Sağ! Sol! Sağ! — robot ritmi tutturdu. Döngü + koşul + mod " +
                        "üçlüsü artık sende; bu üçlüyle envanter dizmekten yapay zekaya kadar " +
                        "her şey yapılır.");
                }
            },

            // ================================================== CAN SİMÜLASYONU (while)
            new Mission
            {
                Id = "b1_m13_can_simulasyonu",
                Title = "Can Simülasyonu",
                Description =
                    H("KONU") +
                    "for kaç tur döneceğini bilir. Ya bilmiyorsan? <b>while</b>, koşul " +
                    "doğru olduğu SÜRECE döner:\n" +
                    CodeLine("while (health > 0)") + "\n" +
                    CodeLine("{  /* can bitene kadar tekrarla */  }") +
                    "\nDikkat: içeride koşulu değiştiren bir şey olmalı, yoksa döngü " +
                    "sonsuza dek döner! (Merak etme — döngü koruması seni kurtarır, dene istersen.)\n\n" +
                    H("GÖREVİN") +
                    "Kahraman 100 canla başlıyor, her turda 15 hasar alıyor. while ile " +
                    "simüle et: her turda kalan canı yazdır, can bitince döngüden çık ve " +
                    "kaç vuruş sürdüğünü yazdır (bir sayaç tut!).\n\n" +
                    H("İPUCU") +
                    "<i>Sayacı döngüden ÖNCE tanımla (int hits = 0;), her turda hits++ yap. " +
                    "Doğru cevap: 7 vuruş.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class HealthSim\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int health = 100;\n" +
                    "        int damage = 15;\n" +
                    "        \n" +
                    "        // while ile canı eritip vuruşları say\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class HealthSim\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int health = 100;\n" +
                    "        int damage = 15;\n" +
                    "        int hits = 0;\n" +
                    "        \n" +
                    "        while (health > 0)\n" +
                    "        {\n" +
                    "            health -= damage;\n" +
                    "            hits++;\n" +
                    "            Debug.Log(\"Kalan can: \" + health);\n" +
                    "        }\n" +
                    "        \n" +
                    "        Debug.Log(hits + \" vuruşta yenildin!\");\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "HealthSim",
                EntryMethod = "Run",
                XpReward = 90,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("while"))
                        return ValidationOutcome.Fail("Bu görevin amacı while döngüsü — for değil!");

                    if (ctx.ConsoleLines.Count < 7)
                        return ValidationOutcome.Fail(
                            "Her vuruşta kalan canı yazdır — en az 7 tur görmeliyim " +
                            "(100 can / 15 hasar).");

                    if (!string.Join(" ", ctx.ConsoleLines).Contains("7"))
                        return ValidationOutcome.Fail(
                            "Vuruş sayısını göremedim — 7 vuruş sürmeli. Sayacı (hits++) " +
                            "her turda artırıp sonda yazdırdın mı?");

                    return ValidationOutcome.Pass(
                        "7 vuruşta yenildi! while + sayaç deseni oyunlarda her yerde: " +
                        "bekleme süreleri, can yenilenmesi, dalga dalga düşmanlar...");
                }
            },

            // ================================================== 5) KÜPÜ DÖNDÜR
            new Mission
            {
                Id = "b0_m2_kupu_dondur",
                Title = "Küpü Döndür",
                Description =
                    H("KONU") +
                    "Sahnedeki küpü görüyor musun? (Üstteki <b>Sahne</b> düğmesine bak.) " +
                    "Unity'de nesneye takılan script'e <b>MonoBehaviour</b> denir; içindeki " +
                    "<b>Update</b> metodu <b>her karede bir</b> çalışır.\n" +
                    "Nesneyi döndürmek için (değerler o karedeki derece):\n" +
                    CodeLine("transform.Rotate(x, y, z);") +
                    "\n\n" + H("Time.deltaTime NEDİR?") +
                    "Update'in saniyede kaç kez çalışacağı bilgisayara göre değişir (60 da olur, " +
                    "500 de). <b>Time.deltaTime</b> = son kareden bu yana geçen süre (saniyenin " +
                    "küçük bir parçası). Açıyı onunla çarparsan \"karede 90°\" değil " +
                    "<b>\"saniyede 90°\"</b> demiş olursun — hız her bilgisayarda aynı kalır:\n" +
                    CodeLine("transform.Rotate(0, 90 * Time.deltaTime, 0);") +
                    "\n\n" + H("GÖREVİN") +
                    "Update içine küpü döndüren kodu yaz, <b>Çalıştır</b>'a bas ve izle. " +
                    "Değerlerle oyna: eksen değiştir, hızlandır, yavaşlat!",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class CubeSpinner : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Küpü döndüren kodu buraya yaz\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class CubeSpinner : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Saniyede 90 derece: kare hızından bağımsız\n" +
                    "        transform.Rotate(0, 90 * Time.deltaTime, 0);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 2.5f,
                XpReward = 75,
                SetupScene = CreateMissionCube,
                BonusCheck = ctx => ctx.SourceCode.Contains("Time.deltaTime"),
                BonusHint = "dönüş açısını Time.deltaTime ile çarp (kare hızından bağımsız dönüş).",
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (ctx.TotalRotation < 10f)
                        return ValidationOutcome.Fail(
                            "Küp dönmedi. Update içinde transform.Rotate çağırdığından ve " +
                            "en az bir eksene 0'dan büyük bir değer verdiğinden emin ol.");

                    var feedback = $"Küp döndü (gözlem boyunca toplam {ctx.TotalRotation:F0}°)! " +
                                   "Kodun her karede çalışıp sahnedeki nesneyi yönetti.";

                    if (!ctx.SourceCode.Contains("Time.deltaTime"))
                        feedback += "\n<color=#DCDCAA>İpucu: açıyı Time.deltaTime ile çarparsan hız her " +
                                    "bilgisayarda aynı olur — açıklamadaki bölüme göz at.</color>";

                    return ValidationOutcome.Pass(feedback);
                }
            },

            // ================================================== KAYAN KÜP (Translate)
            new Mission
            {
                Id = "b2_m16_kayan_kup",
                Title = "Kayan Küp",
                Description =
                    H("KONU") +
                    "Döndürmeyi öğrendin; sıra <b>taşımada</b>. Transform'un bunun için de " +
                    "hazır bir metodu var:\n" +
                    CodeLine("transform.Translate(x, y, z);") +
                    "\nDeğerler o karede gidilecek mesafedir. Hazır yön vektörleriyle de " +
                    "yazılabilir:\n" +
                    CodeLine("transform.Translate(Vector3.forward * 2f * Time.deltaTime);") +
                    "\nBu, \"saniyede 2 birim ileri\" demek — deltaTime'ın görevi artık tanıdık!\n\n" +
                    H("GÖREVİN") +
                    "Update içinde küpü herhangi bir yönde <b>sürekli kaydır</b>. " +
                    "Hız senin seçimin — ama deltaTime'ı unutma.\n\n" +
                    H("İPUCU") +
                    "<i>Vector3.forward / right / up dene, hızı değiştir, yönleri topla bile " +
                    "(forward + right = çapraz!). Küp ekrandan çıkarsa Sıfırla hep orada.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class SlidingCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Küpü sürekli kaydır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class SlidingCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        transform.Translate(Vector3.right * 2f * Time.deltaTime);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 2.5f,
                XpReward = 75,
                SetupScene = CreateMissionCube,
                BonusCheck = ctx => ctx.SourceCode.Contains("Time.deltaTime"),
                BonusHint = "mesafeyi Time.deltaTime ile çarp (her bilgisayarda aynı hız).",
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (!ctx.SourceCode.Contains("Translate"))
                        return ValidationOutcome.Fail(
                            "Bu görevde taşıma aracı transform.Translate — açıklamadaki kalıba bak.");

                    if (ctx.TotalMovement < 1f)
                        return ValidationOutcome.Fail(
                            "Küp kıpırdamadı. Translate'e sıfırdan büyük bir yön/mesafe ver.");

                    var feedback = $"Küp {ctx.TotalMovement:F1} birim yol aldı! Rotate + Translate = " +
                                   "sahnedeki her hareketin iki temel taşı.";
                    if (!ctx.SourceCode.Contains("Time.deltaTime"))
                        feedback += "\n<color=#DCDCAA>İpucu: mesafeyi Time.deltaTime ile çarpmayı unutma — " +
                                    "hız her bilgisayarda aynı kalsın.</color>";
                    return ValidationOutcome.Pass(feedback);
                }
            },

            // ================================================== NEFES ALAN KÜP (localScale)
            new Mission
            {
                Id = "b2_m17_nefes_alan_kup",
                Title = "Nefes Alan Küp",
                Description =
                    H("KONU") +
                    "Transform üç şeyi yönetir: konum (position), dönüş (rotation) ve " +
                    "<b>boyut (localScale)</b>:\n" +
                    CodeLine("transform.localScale = new Vector3(2f, 2f, 2f);  // 2 kat büyük") +
                    "\nBoyutu her karede değiştirirsen büyüyüp küçülme animasyonu olur. " +
                    "Dalgalanan bir sayı üretmek için Mathf.Sin'i hatırla: Time.time " +
                    "ilerledikçe -1 ile +1 arasında salınır.\n\n" +
                    H("GÖREVİN") +
                    "Küpü <b>nefes alıyormuş gibi</b> büyütüp küçült! Sin'den gelen dalgayı " +
                    "temel boyuta ekleyip localScale'e ver.\n\n" +
                    H("İPUCU") +
                    "<i>float s = 1.5f + Mathf.Sin(Time.time * 3f) * 0.5f; → boyut 1.0 ile " +
                    "2.0 arasında dalgalanır. Üç eksene de aynı s'yi ver.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class BreathingCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Küpü nefes alıyormuş gibi büyütüp küçült\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class BreathingCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        float s = 1.5f + Mathf.Sin(Time.time * 3f) * 0.5f;\n" +
                    "        transform.localScale = new Vector3(s, s, s);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 3.5f,
                XpReward = 90,
                SetupScene = CreateMissionCube,
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (!ctx.SourceCode.Contains("localScale"))
                        return ValidationOutcome.Fail(
                            "Boyut değiştirmek için transform.localScale kullanman gerekiyor.");

                    if (ctx.TotalScaleChange < 0.5f)
                        return ValidationOutcome.Fail(
                            "Küpün boyutu değişmedi (ya da çok az değişti). localScale'e her " +
                            "karede Sin'li yeni değer ver — ipucundaki formüle bak.");

                    return ValidationOutcome.Pass(
                        "Küp nefes alıyor! Aynı Sin dalgası dün konum, bugün boyut — yarın ışık, " +
                        "ses, renk... Tek matematik, sonsuz efekt.");
                }
            },

            // ================================================== 6) DÖNGÜLER
            new Mission
            {
                Id = "b1_m6_kup_ordusu",
                Title = "Küp Ordusu",
                Description =
                    H("KONU") +
                    "Aynı işi 10 kez yazmak mı? Asla — <b>döngü</b> var:\n" +
                    CodeLine("for (int i = 0; i < 10; i++)") + "\n" +
                    CodeLine("{  /* 10 kez çalışır, i her turda 1 artar */  }") +
                    "\nKoddan nesne yaratmak ve yerleştirmek:\n" +
                    CodeLine("GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);") + "\n" +
                    CodeLine("cube.transform.position = new Vector3(x, y, z);") +
                    "\n\n" + H("GÖREVİN") +
                    "Start metodunda for döngüsüyle <b>10 küplük bir ordu</b> diz! " +
                    "Her küp farklı bir x konumunda olsun.\n\n" +
                    H("İPUCU") +
                    "<i>x için i'den yararlan — örn. i * 2 - 9 orduyu ekrana ortalar. " +
                    "Start, Update'in aksine yalnızca 1 kez çalışır: kurulum işleri onun işi.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class CubeArmy : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        // for döngüsüyle 10 küp oluştur ve yan yana diz\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class CubeArmy : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        for (int i = 0; i < 10; i++)\n" +
                    "        {\n" +
                    "            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "            cube.transform.position = new Vector3(i * 2 - 9, 0.5f, 0);\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 1.5f,
                XpReward = 100,
                SetupScene = () => new GameObject("ArmySpawner"),
                CleanupScene = DestroySpawnedCubes,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("for"))
                        return ValidationOutcome.Fail("for döngüsü kullanman gerekiyor — açıklamadaki kalıba bak.");

                    var cubes = FindSpawnedCubes();
                    if (cubes.Count < 10)
                        return ValidationOutcome.Fail(
                            $"Sahnede {cubes.Count} küp saydım — 10 olmalı. Döngü koşulunu kontrol et (i < 10).");

                    var distinctX = cubes.Select(c => Mathf.Round(c.position.x * 10f)).Distinct().Count();
                    if (distinctX < 8)
                        return ValidationOutcome.Fail(
                            "Küpler üst üste binmiş! Her küpe farklı x konumu ver — konumda i'yi kullan.");

                    return ValidationOutcome.Pass(
                        $"{cubes.Count} küplük ordu hazır! Tek döngüyle koca bir dizi yarattın — " +
                        "oyunlardaki düşman dalgaları, mermiler, envanter yuvaları hep böyle doğar.");
                }
            },

            // ================================================== KÜP DUVARI (iç içe döngü)
            new Mission
            {
                Id = "b2_m19_kup_duvari",
                Title = "Küp Duvarı",
                Description =
                    H("KONU") +
                    "Döngünün içine döngü koyabilirsin — buna <b>iç içe döngü</b> denir:\n" +
                    CodeLine("for (int x = 0; x < 6; x++)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    for (int y = 0; y < 4; y++)") + "\n" +
                    CodeLine("    {  /* her x için 4 kez çalışır: 6×4 = 24 kez */  }") + "\n" +
                    CodeLine("}") +
                    "\nDıştaki döngü sütunları, içteki katları gezer — satranç tahtası, " +
                    "tuğla duvar, envanter ızgarası... hepsinin sırrı bu.\n\n" +
                    H("GÖREVİN") +
                    "Start içinde iç içe döngüyle <b>6 sütun × 4 kat</b> küp duvarı ör! " +
                    "x konumu için dış sayacı, y konumu için iç sayacı kullan.\n\n" +
                    H("İPUCU") +
                    "<i>Konum örneği: new Vector3(x * 1.1f - 3f, y * 1.1f + 0.5f, 0) — " +
                    "aradaki 1.1f küpler arasında minik boşluk bırakır.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class CubeWall : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        // İç içe döngüyle 6x4 küp duvarı ör\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class CubeWall : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        for (int x = 0; x < 6; x++)\n" +
                    "        {\n" +
                    "            for (int y = 0; y < 4; y++)\n" +
                    "            {\n" +
                    "                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "                cube.transform.position = new Vector3(x * 1.1f - 3f, y * 1.1f + 0.5f, 0);\n" +
                    "            }\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 1.5f,
                XpReward = 110,
                SetupScene = () => new GameObject("WallSpawner"),
                CleanupScene = DestroySpawnedCubes,
                Validate = ctx =>
                {
                    var forCount = System.Text.RegularExpressions.Regex.Matches(ctx.SourceCode, @"\bfor\b").Count;
                    if (forCount < 2)
                        return ValidationOutcome.Fail(
                            "İki döngü görmeliyim — biri diğerinin İÇİNDE. Açıklamadaki kalıba bak.");

                    var cubes = FindSpawnedCubes();
                    if (cubes.Count < 24)
                        return ValidationOutcome.Fail(
                            $"Duvarda {cubes.Count} küp var — 6×4 = 24 olmalı. Döngü sınırlarını kontrol et.");

                    var distinctY = cubes.Select(c => Mathf.Round(c.position.y * 10f)).Distinct().Count();
                    if (distinctY < 4)
                        return ValidationOutcome.Fail(
                            "Duvar tek katlı görünüyor! y konumunu İÇ döngünün sayacına bağla.");

                    return ValidationOutcome.Pass(
                        $"{cubes.Count} küplük duvar dimdik ayakta! İç içe döngüyle 2 boyutlu " +
                        "yapılar kurabiliyorsun — ızgara tabanlı her şeyin (harita! envanter! " +
                        "bulmaca!) temeli.");
                }
            },

            // ================================================== 7) DÖNGÜ + RENK
            new Mission
            {
                Id = "b1_m7_gokkusagi",
                Title = "Gökkuşağı Kuleleri",
                Description =
                    H("KONU") +
                    "Nesnelerin bileşenlerine (component) koddan erişmenin yolu <b>GetComponent</b>:\n" +
                    CodeLine("Renderer r = cube.GetComponent<noparse><Renderer></noparse>();") + "\n" +
                    CodeLine("r.material.color = Color.HSVToRGB(0.5f, 1f, 1f);") +
                    "\n<b>Renderer</b> nesneyi çizen bileşendir. <b>HSVToRGB</b> 0-1 arası " +
                    "değerden renk üretir: 0 kırmızı → 0.33 yeşil → 0.66 mavi → 1 yine kırmızı.\n\n" +
                    H("GÖREVİN") +
                    "Döngüyle <b>en az 8 küp</b> diz ama bu kez her birine <b>farklı renk</b> ver — " +
                    "bir gökkuşağı yarat!\n\n" +
                    H("İPUCU") +
                    "<i>Renk tonunu i'ye bağla — örn. HSVToRGB(i / 10f, 1f, 1f). Küpleri üst üste " +
                    "dizip kule de yapabilirsin (y konumu), tarz senin.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class RainbowTowers : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        // Döngüyle küpleri diz ve her birini farklı renge boya\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class RainbowTowers : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        for (int i = 0; i < 10; i++)\n" +
                    "        {\n" +
                    "            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "            cube.transform.position = new Vector3(i * 2 - 9, 0.5f, 0);\n" +
                    "            \n" +
                    "            Renderer cubeRenderer = cube.GetComponent<Renderer>();\n" +
                    "            cubeRenderer.material.color = Color.HSVToRGB(i / 10f, 1f, 1f);\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 1.5f,
                XpReward = 100,
                SetupScene = () => new GameObject("RainbowSpawner"),
                CleanupScene = DestroySpawnedCubes,
                Validate = ctx =>
                {
                    var cubes = FindSpawnedCubes();
                    if (cubes.Count < 8)
                        return ValidationOutcome.Fail(
                            $"Sahnede {cubes.Count} küp saydım — en az 8 olmalı.");

                    var colors = new HashSet<string>();
                    foreach (var cube in cubes)
                    {
                        var renderer = cube.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            var c = renderer.sharedMaterial.color;
                            colors.Add($"{c.r:F2}_{c.g:F2}_{c.b:F2}");
                        }
                    }

                    if (colors.Count < 5)
                        return ValidationOutcome.Fail(
                            $"Küplerde yalnızca {colors.Count} farklı renk var — en az 5 olmalı. " +
                            "Renk tonunu döngü değişkenine (i) bağla ki her küp farklı olsun.");

                    return ValidationOutcome.Pass(
                        $"{cubes.Count} küp, {colors.Count} renk — sahne şenlendi! GetComponent ile " +
                        "bileşenlere erişmek, Unity'de yapacağın neredeyse her şeyin anahtarı.");
                }
            },

            // ================================================== YILDIZ SERPME (Random)
            new Mission
            {
                Id = "b2_m21_yildiz_serpme",
                Title = "Yıldız Serpme",
                Description =
                    H("KONU") +
                    "Oyunlara hayat veren şey <b>rastgelelik</b>: loot, düşman konumu, " +
                    "kritik vuruş şansı...\n" +
                    CodeLine("float x = Random.Range(-8f, 8f);   // -8 ile 8 arası rastgele") +
                    "\nHer çağrıda FARKLI bir sayı gelir. Küp yerine küre yaratmak da " +
                    "tek kelime farkı:\n" +
                    CodeLine("GameObject.CreatePrimitive(PrimitiveType.Sphere);") +
                    "\n\n" + H("GÖREVİN") +
                    "Gece gökyüzü kur: döngüyle <b>15 küre</b> yarat ve her birini " +
                    "<b>rastgele bir konuma</b> serpiştir (x, y ve z için ayrı Random.Range).\n\n" +
                    H("İPUCU") +
                    "<i>y için 1f-6f, x için -8f-8f, z için -3f-3f güzel bir gökyüzü verir. " +
                    "Küreleri küçültmek istersen: sphere.transform.localScale = Vector3.one * 0.4f;</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class StarField : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        // 15 küreyi rastgele konumlara serpiştir\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class StarField : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        for (int i = 0; i < 15; i++)\n" +
                    "        {\n" +
                    "            GameObject star = GameObject.CreatePrimitive(PrimitiveType.Sphere);\n" +
                    "            \n" +
                    "            float x = Random.Range(-8f, 8f);\n" +
                    "            float y = Random.Range(1f, 6f);\n" +
                    "            float z = Random.Range(-3f, 3f);\n" +
                    "            \n" +
                    "            star.transform.position = new Vector3(x, y, z);\n" +
                    "            star.transform.localScale = Vector3.one * 0.4f;\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 1.5f,
                XpReward = 100,
                SetupScene = () => new GameObject("StarSpawner"),
                CleanupScene = DestroySpawnedSpheres,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("Random.Range"))
                        return ValidationOutcome.Fail(
                            "Rastgelelik için Random.Range kullanman gerekiyor — açıklamaya bak.");

                    var stars = FindSpawnedByName("Sphere");
                    if (stars.Count < 15)
                        return ValidationOutcome.Fail(
                            $"Gökyüzünde {stars.Count} yıldız saydım — 15 olmalı.");

                    var distinct = stars.Select(s =>
                        $"{Mathf.Round(s.position.x)}_{Mathf.Round(s.position.y)}").Distinct().Count();
                    if (distinct < 10)
                        return ValidationOutcome.Fail(
                            "Yıldızlar üst üste yığılmış — her eksene AYRI Random.Range çağrısı ver.");

                    return ValidationOutcome.Pass(
                        $"{stars.Count} yıldızlık bir gökyüzü! Her Çalıştır'da farklı desen — " +
                        "işte rastgeleliğin büyüsü. Tekrar çalıştırıp bak!");
                }
            },

            // ================================================== 8) MATEMATİKLE HAREKET
            new Mission
            {
                Id = "b1_m8_suzulen_kup",
                Title = "Süzülen Küp",
                Description =
                    H("KONU") +
                    "Oyunlardaki yumuşak süzülme efektlerinin sırrı: <b>sinüs dalgası</b>. " +
                    "Mathf.Sin(t), t büyüdükçe -1 ile +1 arasında dalgalanır. t olarak sürekli " +
                    "artan <b>Time.time</b>'ı verirsen sonsuz bir salınım elde edersin.\n" +
                    "Konumu her karede yeniden yazabilirsin:\n" +
                    CodeLine("float wave = Mathf.Sin(Time.time * 2f);") + "\n" +
                    CodeLine("transform.position = new Vector3(0, 1.5f + wave, 0);") +
                    "\n\n" + H("GÖREVİN") +
                    "Update içinde küpü yukarı-aşağı <b>süzülür</b> hale getir — hayalet gibi, " +
                    "sihirli bir eşya gibi!\n\n" +
                    H("İPUCU") +
                    "<i>Time.time'ı çarptığın sayı hızı, Sin'in sonucunu çarptığın sayı " +
                    "yüksekliği belirler. İkisiyle de oyna!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class FloatingCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Küpü Mathf.Sin ile yukarı-aşağı süzdür\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class FloatingCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        float wave = Mathf.Sin(Time.time * 2f) * 1f;\n" +
                    "        transform.position = new Vector3(0, 1.5f + wave, 0);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 3.5f,
                XpReward = 90,
                SetupScene = CreateMissionCube,
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (ctx.TotalMovement < 0.8f)
                        return ValidationOutcome.Fail(
                            "Küp yerinden kıpırdamadı. transform.position'a Update içinde yeni değer " +
                            "vermen gerekiyor — açıklamadaki kalıba bak.");

                    if (!ctx.SourceCode.Contains("Sin"))
                        return ValidationOutcome.Fail(
                            "Küp hareket etti ama sinüs dalgası göremedim — bu görevin amacı " +
                            "Mathf.Sin ile yumuşak salınım. İpucundaki formülü dene.");

                    return ValidationOutcome.Pass(
                        $"Küp süzülüyor (toplam {ctx.TotalMovement:F1} birim yol)! Matematik + kod = animasyon. " +
                        "Bu tekniği para, güç-artırıcı, hatta bulut animasyonlarında göreceksin.");
                }
            },

            // ================================================== DİSKO KÜPÜ (kendi bileşenine erişim)
            new Mission
            {
                Id = "b2_m22_disko_kupu",
                Title = "Disko Küpü",
                Description =
                    H("KONU") +
                    "Gökkuşağı görevinde BAŞKA nesnelerin bileşenine erişmiştin " +
                    "(cube.GetComponent). Script'in <b>kendi nesnesine</b> erişmek daha da " +
                    "kolay — başına hiçbir şey koyma:\n" +
                    CodeLine("GetComponent<noparse><Renderer></noparse>().material.color = ...;") +
                    "\nSürekli dönen bir renk için Mathf.Repeat işini görür: değeri hep " +
                    "0-1 arasında döndürür:\n" +
                    CodeLine("float hue = Mathf.Repeat(Time.time * 0.5f, 1f);") +
                    "\n\n" + H("GÖREVİN") +
                    "Küpü diskoya çevir: Update içinde rengini <b>sürekli değiştir</b>! " +
                    "HSVToRGB + Repeat ikilisi tam bunun için.\n\n" +
                    H("İPUCU") +
                    "<i>0.5f çarpanı hızı belirler — çılgınlaştırmak serbest. " +
                    "Sahne görünümünde ışık şovunu izlemeyi unutma!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class DiscoCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Küpün rengini sürekli değiştir\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class DiscoCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        float hue = Mathf.Repeat(Time.time * 0.5f, 1f);\n" +
                    "        GetComponent<Renderer>().material.color = Color.HSVToRGB(hue, 1f, 1f);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 3f,
                XpReward = 90,
                SetupScene = CreateMissionCube,
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (!ctx.SourceCode.Contains("material.color"))
                        return ValidationOutcome.Fail(
                            "Renk değiştirmek için GetComponent<Renderer>().material.color kullan.");

                    var renderer = ctx.Target.GetComponent<Renderer>();
                    if (renderer == null || renderer.sharedMaterial == null)
                        return ValidationOutcome.Fail("Küpün Renderer'ına ulaşamadım — Sıfırla ve tekrar dene.");

                    var c = renderer.sharedMaterial.color;
                    if (Mathf.Abs(c.r - 1f) < 0.05f && Mathf.Abs(c.g - 1f) < 0.05f && Mathf.Abs(c.b - 1f) < 0.05f)
                        return ValidationOutcome.Fail(
                            "Küp hâlâ bembeyaz — rengi Update içinde her kare değiştir. " +
                            "İpucundaki hue formülünü dene.");

                    return ValidationOutcome.Pass(
                        "Parti başladı! Kendi nesnene GetComponent'siz önek ile erişmek, " +
                        "MonoBehaviour yazmanın günlük ekmeği — artık o da cebinde.");
                }
            },

            // ================================================== IŞINLANAN KÜP (GetKeyDown)
            new Mission
            {
                Id = "b2_m23_isinlanan_kup",
                Title = "Işınlanan Küp",
                Description =
                    H("KONU") +
                    "Klavye okumanın iki tadı var:\n" +
                    CodeLine("Input.GetKey(KeyCode.Space)      // BASILI TUTULDUĞU sürece true") + "\n" +
                    CodeLine("Input.GetKeyDown(KeyCode.Space)  // yalnız BASILDIĞI AN true") +
                    "\nSürekli işler (yürüme) GetKey ister; tek seferlik işler (zıplama, " +
                    "ateş, ışınlanma) GetKeyDown ister. KeyCode ise tuşların kataloğu: " +
                    "KeyCode.Space, KeyCode.R, KeyCode.LeftArrow...\n\n" +
                    H("GÖREVİN") +
                    "Küpe ışınlanma gücü ver: <b>Space'e her basışta</b> rastgele bir konuma " +
                    "zıplasın! (Random.Range'i dünkü görevden hatırlıyorsun.)\n\n" +
                    H("İPUCU") +
                    "<i>Çalıştırınca sahne açılacak — Space'e bas bas bas! GetKey ile " +
                    "GetKeyDown farkını görmek için ikisini de dene: GetKey'de küp basılı " +
                    "tutunca çıldırır.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class TeleportCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Space'e basılınca rastgele konuma ışınlan\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class TeleportCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "        {\n" +
                    "            float x = Random.Range(-6f, 6f);\n" +
                    "            float z = Random.Range(-2f, 2f);\n" +
                    "            transform.position = new Vector3(x, 1.5f, z);\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 8f,
                ObserveMessage = "Space'e bas — küp ışınlansın!",
                XpReward = 100,
                SetupScene = CreateMissionCube,
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (!ctx.SourceCode.Contains("GetKeyDown"))
                        return ValidationOutcome.Fail(
                            "Tek seferlik işler için GetKeyDown gerekiyor (GetKey değil) — " +
                            "farkı açıklamada anlattım.");

                    if (ctx.TotalMovement < 3f)
                        return ValidationOutcome.Fail(
                            "Küp pek ışınlanmadı — Çalıştır'dan sonra sahne açıkken Space'e " +
                            "birkaç kez basmayı unutma! (Kod doğruysa tekrar dene.)");

                    return ValidationOutcome.Pass(
                        $"Küp {ctx.TotalMovement:F0} birimlik ışınlanma yaptı! GetKeyDown = " +
                        "basış anı, GetKey = basılı tutma — bu ayrım zıplamadan menüye kadar " +
                        "her yerde karşına çıkacak.");
                }
            },

            // ================================================== KENDİ FONKSİYONUN (void + parametre)
            new Mission
            {
                Id = "b1_m12_kendi_fonksiyonun",
                Title = "Kendi Fonksiyonun",
                Description =
                    H("KONU") +
                    "Şimdiye kadar hep hazır metotları çağırdın — Debug.Log da bir metot! " +
                    "Sıra kendi metodunu yazmakta:\n" +
                    CodeLine("static void Greet(string name)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    Debug.Log(\"Merhaba \" + name + \"!\");") + "\n" +
                    CodeLine("}") +
                    "\nParantezdeki <b>string name</b> bir <b>parametre</b>: çağıran kim ne " +
                    "gönderirse, metot içinde o kullanılır:\n" +
                    CodeLine("Greet(\"Aria\");   // → Merhaba Aria!") +
                    "\n\n" + H("GÖREVİN") +
                    "Run metodunun ALTINA (ama class'ın içine!) Greet metodunu yaz; " +
                    "sonra Run içinden <b>üç farklı isimle</b> çağır.\n\n" +
                    H("İPUCU") +
                    "<i>Şimdilik metotlarının başına static yaz — nedenini class'lar " +
                    "dersinde öğreneceğiz. Aynı kodu üç kez yazmak yerine tek metodu üç kez " +
                    "çağırmak: işte fonksiyonların olayı bu.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class Greeter\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // Greet metodunu üç farklı isimle çağır\n" +
                    "        \n" +
                    "    }\n" +
                    "    \n" +
                    "    // Greet(string name) metodunu buraya yaz\n" +
                    "    \n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class Greeter\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        Greet(\"Aria\");\n" +
                    "        Greet(\"Baran\");\n" +
                    "        Greet(\"Zeynep\");\n" +
                    "    }\n" +
                    "    \n" +
                    "    static void Greet(string name)\n" +
                    "    {\n" +
                    "        Debug.Log(\"Merhaba \" + name + \"!\");\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "Greeter",
                EntryMethod = "Run",
                XpReward = 100,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!System.Text.RegularExpressions.Regex.IsMatch(src, @"static\s+void\s+Greet\s*\(\s*string"))
                        return ValidationOutcome.Fail(
                            "Greet adında, string parametre alan bir metot göremedim. Kalıp:\n" +
                            "static void Greet(string name) { ... }");

                    if (ctx.ConsoleLines.Count < 3)
                        return ValidationOutcome.Fail(
                            "Greet'i en az 3 farklı isimle çağır — her çağrı bir satır yazmalı.");

                    var distinct = ctx.ConsoleLines.Distinct().Count();
                    if (distinct < 3)
                        return ValidationOutcome.Fail(
                            "Üç çağrı da AYNI ismi yazmış — her çağrıya farklı bir isim gönder, " +
                            "parametrenin gücünü gör!");

                    return ValidationOutcome.Pass(
                        "İlk kendi metodun çalıştı — hem de parametreyle! Tek kod, üç farklı sonuç. " +
                        "Artık tekrar eden her işi bir fonksiyona paketleyebilirsin.");
                }
            },

            // ================================================== HASAR FONKSİYONU (return)
            new Mission
            {
                Id = "b1_m13_hasar_fonksiyonu",
                Title = "Hasar Fonksiyonu",
                Description =
                    H("KONU") +
                    "Metotlar yalnızca iş yapmaz, <b>sonuç da üretebilir</b>. " +
                    "void yerine tip yazarsın, <b>return</b> ile sonucu geri verirsin:\n" +
                    CodeLine("static int Add(int a, int b)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    return a + b;") + "\n" +
                    CodeLine("}") +
                    "\nÇağıran, dönen değeri bir değişkene alır:\n" +
                    CodeLine("int total = Add(3, 4);   // total = 7") +
                    "\n\n" + H("GÖREVİN") +
                    "Run hazır ve CalculateDamage diye bir metodu çağırıyor — ama o metot " +
                    "henüz yok! (Çalıştırırsan derleyicinin şikayetini gör.) " +
                    "<b>CalculateDamage(int baseDamage, int multiplier)</b> metodunu yaz: " +
                    "ikisinin çarpımını <b>return</b> etsin.\n\n" +
                    H("İPUCU") +
                    "<i>Metodun dönüş tipi int olmalı (void değil!) çünkü sayı döndürüyor. " +
                    "Vuruşlar 60 ve 70 çıkacak.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class DamageLib\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int hit1 = CalculateDamage(20, 3);\n" +
                    "        int hit2 = CalculateDamage(35, 2);\n" +
                    "        \n" +
                    "        Debug.Log(\"Vuruş 1: \" + hit1);\n" +
                    "        Debug.Log(\"Vuruş 2: \" + hit2);\n" +
                    "    }\n" +
                    "    \n" +
                    "    // CalculateDamage metodunu buraya yaz: çarpımı return etsin\n" +
                    "    \n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class DamageLib\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int hit1 = CalculateDamage(20, 3);\n" +
                    "        int hit2 = CalculateDamage(35, 2);\n" +
                    "        \n" +
                    "        Debug.Log(\"Vuruş 1: \" + hit1);\n" +
                    "        Debug.Log(\"Vuruş 2: \" + hit2);\n" +
                    "    }\n" +
                    "    \n" +
                    "    static int CalculateDamage(int baseDamage, int multiplier)\n" +
                    "    {\n" +
                    "        return baseDamage * multiplier;\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "DamageLib",
                EntryMethod = "Run",
                XpReward = 100,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("return"))
                        return ValidationOutcome.Fail(
                            "return göremedim — metot sonucu return ile geri verir.");

                    var output = string.Join(" ", ctx.ConsoleLines);
                    if (!output.Contains("60") || !output.Contains("70"))
                        return ValidationOutcome.Fail(
                            "Vuruş 1: 60 (20×3) ve Vuruş 2: 70 (35×2) çıkmalıydı. " +
                            "Metodun çarpımı doğru döndürüyor mu?");

                    return ValidationOutcome.Pass(
                        "60 ve 70 — fonksiyonun değer üretti, Run onu kullandı! return'ü " +
                        "öğrendin; artık hesap yapan her şeyi yeniden kullanılabilir " +
                        "fonksiyonlara dönüştürebilirsin.");
                }
            },

            // ================================================== SİLAH DÜKKANI (bool return)
            new Mission
            {
                Id = "b1_m16_silah_dukkani",
                Title = "Silah Dükkanı",
                Description =
                    H("KONU") +
                    "Fonksiyonlar sayı gibi <b>bool da döndürebilir</b> — \"evet/hayır\" " +
                    "sorularına cevap veren fonksiyonlar çok kullanışlıdır:\n" +
                    CodeLine("static bool IsAdult(int age)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    return age >= 18;   // karşılaştırmanın sonucu zaten bool!") + "\n" +
                    CodeLine("}") +
                    "\n\n" + H("GÖREVİN") +
                    "Dükkan kontrol sistemi yaz: <b>CanAfford(int price, int gold)</b> metodu, " +
                    "altın fiyata yetiyorsa true döndürsün. Run hazır — iki alışverişi " +
                    "senin fonksiyonunla kontrol ediyor.\n\n" +
                    H("İPUCU") +
                    "<i>Tek satır yeter: return gold >= price; — if bile gerekmez! " +
                    "Kılıç 100 altın (elimizde 150 var: alınır), kalkan 300 altın (alınamaz).</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class WeaponShop\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int gold = 150;\n" +
                    "        \n" +
                    "        Debug.Log(\"Kılıç alınabilir mi: \" + CanAfford(100, gold));\n" +
                    "        Debug.Log(\"Kalkan alınabilir mi: \" + CanAfford(300, gold));\n" +
                    "    }\n" +
                    "    \n" +
                    "    // CanAfford(int price, int gold) metodunu buraya yaz\n" +
                    "    \n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class WeaponShop\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int gold = 150;\n" +
                    "        \n" +
                    "        Debug.Log(\"Kılıç alınabilir mi: \" + CanAfford(100, gold));\n" +
                    "        Debug.Log(\"Kalkan alınabilir mi: \" + CanAfford(300, gold));\n" +
                    "    }\n" +
                    "    \n" +
                    "    static bool CanAfford(int price, int gold)\n" +
                    "    {\n" +
                    "        return gold >= price;\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "WeaponShop",
                EntryMethod = "Run",
                XpReward = 100,
                Validate = ctx =>
                {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(ctx.SourceCode, @"static\s+bool\s+CanAfford"))
                        return ValidationOutcome.Fail(
                            "CanAfford adında bool döndüren bir metot göremedim. Kalıp:\n" +
                            "static bool CanAfford(int price, int gold) { ... }");

                    var output = string.Join(" ", ctx.ConsoleLines);
                    if (!output.Contains("True") || !output.Contains("False"))
                        return ValidationOutcome.Fail(
                            "Kılıç True (150 ≥ 100), kalkan False (150 < 300) çıkmalı. " +
                            "Karşılaştırmanın yönünü kontrol et: gold >= price");

                    return ValidationOutcome.Pass(
                        "Dükkan açıldı! bool döndüren fonksiyonlar — IsDead(), CanJump(), " +
                        "HasKey() — oyun kodunun sorgu dilidir. Az önce ilkini yazdın.");
                }
            },

            // ================================================== ÇARPIM TABLOSU (kombinasyon)
            new Mission
            {
                Id = "b1_m17_carpim_tablosu",
                Title = "Çarpım Tablosu",
                Description =
                    H("KONU") +
                    "Tebrikler — buraya kadar geldiysen elinde şunlar var: değişkenler, " +
                    "döngüler, fonksiyonlar, parametreler. Şimdi <b>hepsini birleştirme</b> " +
                    "zamanı. Gerçek programcılık tam olarak budur: küçük parçaları " +
                    "birbirine geçirmek.\n\n" +
                    H("GÖREVİN") +
                    "<b>PrintTable(int n)</b> diye bir metot yaz: n sayısının çarpım tablosunu " +
                    "1'den 10'a kadar konsola bassın (\"3 x 1 = 3\" formatında). " +
                    "Run içinden istediğin sayıyla çağır.\n\n" +
                    H("İPUCU") +
                    "<i>Metodun içinde for döngüsü, döngünün içinde Debug.Log. " +
                    "Satır formatı: n + \" x \" + i + \" = \" + (n * i)</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class MathTable\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // PrintTable'ı bir sayıyla çağır\n" +
                    "        \n" +
                    "    }\n" +
                    "    \n" +
                    "    // PrintTable(int n) metodunu buraya yaz\n" +
                    "    \n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class MathTable\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        PrintTable(3);\n" +
                    "    }\n" +
                    "    \n" +
                    "    static void PrintTable(int n)\n" +
                    "    {\n" +
                    "        for (int i = 1; i <= 10; i++)\n" +
                    "        {\n" +
                    "            Debug.Log(n + \" x \" + i + \" = \" + (n * i));\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "MathTable",
                EntryMethod = "Run",
                XpReward = 120,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("PrintTable") || !src.Contains("for"))
                        return ValidationOutcome.Fail(
                            "PrintTable metodunun içinde for döngüsü olmalı — parçaları birleştir!");

                    if (ctx.ConsoleLines.Count < 10)
                        return ValidationOutcome.Fail(
                            $"Tablo {ctx.ConsoleLines.Count} satır — 10 olmalı (1'den 10'a).");

                    if (!ctx.ConsoleLines.Any(l => l.Contains("=")))
                        return ValidationOutcome.Fail(
                            "Satır formatı \"3 x 1 = 3\" gibi olmalı — çarpımın sonucunu da yazdır.");

                    return ValidationOutcome.Pass(
                        "Bölüm finali geçildi! Fonksiyon + parametre + döngü + matematik — " +
                        "dört silahını tek görevde kuşandın. Konsol dünyası artık sana küçük " +
                        "gelir: sahneye dön, orada işler yeni kızışıyor.");
                }
            },

            // ================================================== 9) INPUT — İLK KONTROL!
            new Mission
            {
                Id = "b1_m9_kupu_sen_yonet",
                Title = "Küpü Sen Yönet",
                Description =
                    H("KONU") +
                    "<b>Büyük an:</b> şimdiye kadar kod küpü yönetti — şimdi <b>SEN</b> " +
                    "yöneteceksin. Unity'de klavyeyi okumanın klasik yolu <b>eksenlerdir</b>:\n" +
                    CodeLine("float h = Input.GetAxis(\"Horizontal\");") + "\n" +
                    CodeLine("float v = Input.GetAxis(\"Vertical\");") +
                    "\n<b>Horizontal</b>: A/D (ve sol/sağ ok) → -1 ile +1 arası değer.\n" +
                    "<b>Vertical</b>: W/S (ve yukarı/aşağı ok) → -1 ile +1 arası değer.\n" +
                    "Tuşa basılı değilken 0'dır. Bu iki sayıdan bir yön vektörü kurabilirsin:\n" +
                    CodeLine("Vector3 move = new Vector3(h, 0, v);") +
                    "\n\n" + H("GÖREVİN") +
                    "h ve v'yi kullanarak küpü hareket ettir! Yön vektörünü kur, hızla çarp, " +
                    "konuma ekle. Çalıştırınca <b>sahne açılacak: WASD ile gez!</b>\n\n" +
                    H("İPUCU") +
                    "<i>transform.position += move * speed; — speed'in içindeki Time.deltaTime " +
                    "sayesinde hız her bilgisayarda aynı, artık nedenini biliyorsun.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class PlayerCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        float speed = 5f * Time.deltaTime;\n" +
                    "        \n" +
                    "        float h = Input.GetAxis(\"Horizontal\");\n" +
                    "        float v = Input.GetAxis(\"Vertical\");\n" +
                    "        \n" +
                    "        // h ve v ile yön vektörünü kur, küpü hareket ettir\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class PlayerCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        float speed = 5f * Time.deltaTime;\n" +
                    "        \n" +
                    "        float h = Input.GetAxis(\"Horizontal\");\n" +
                    "        float v = Input.GetAxis(\"Vertical\");\n" +
                    "        \n" +
                    "        Vector3 move = new Vector3(h, 0, v);\n" +
                    "        transform.position += move * speed;\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 8f,
                ObserveMessage = "WASD ya da yön tuşlarıyla küpü hareket ettir!",
                XpReward = 150,
                SetupScene = CreateMissionCube,
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    var src = ctx.SourceCode;
                    if (!src.Contains("Horizontal") || !src.Contains("Vertical"))
                        return ValidationOutcome.Fail(
                            "İki ekseni de kullan: Input.GetAxis(\"Horizontal\") ve Input.GetAxis(\"Vertical\").");

                    if (ctx.TotalMovement < 1f)
                        return ValidationOutcome.Fail(
                            "Küp hiç hareket etmedi — Çalıştır'dan sonra sahne açıkken WASD tuşlarına " +
                            "basmayı unutma! (Kod doğruysa tekrar dene ve bu sefer tuşlara bas.)");

                    return ValidationOutcome.Pass(
                        $"Küpü {ctx.TotalMovement:F1} birim gezdirdin — az önce hayatının ilk " +
                        "oyuncu kontrolcüsünü yazdın! Bundan sonrası: zıplama, fizik, kamera... Yolun açık!");
                }
            },
            // ================================================== YERÇEKİMİNE BIRAK (Rigidbody)
            new Mission
            {
                Id = "b3_m29_yercekimi",
                Title = "Yerçekimine Bırak",
                Description =
                    H("KONU") +
                    "<b>Fizik dünyasına hoş geldin.</b> Unity'nin içinde gerçek bir fizik " +
                    "motoru var: yerçekimi, çarpışma, sürtünme... Bir nesnenin fizikten " +
                    "etkilenmesi için tek şey gerekir: <b>Rigidbody</b> bileşeni.\n" +
                    "Koddan bileşen eklemek için:\n" +
                    CodeLine("gameObject.AddComponent<noparse><Rigidbody></noparse>();") +
                    "\n(<b>gameObject</b> = script'in takılı olduğu nesnenin kendisi.)\n\n" +
                    H("GÖREVİN") +
                    "Küp havada asılı duruyor — Start içinde ona Rigidbody ver ve " +
                    "yerçekimine bırak. Tek satır kod, koca bir fizik motoru!\n\n" +
                    H("İPUCU") +
                    "<i>Düşüşü izlemek için sahne görünümüne geç. Zemine çarpınca duracak — " +
                    "çarpışmayı da fizik motoru hesaplıyor, sen değil!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class GravityDrop : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        // Küpe Rigidbody ekle — gerisini yerçekimi halleder\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class GravityDrop : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        gameObject.AddComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 3f,
                XpReward = 100,
                SetupScene = () => CreatePhysicsArena(6f, false),
                CleanupScene = DestroyGround,
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (!ctx.SourceCode.Contains("AddComponent") || !ctx.SourceCode.Contains("Rigidbody"))
                        return ValidationOutcome.Fail(
                            "AddComponent<Rigidbody>() çağrısını göremedim — açıklamadaki kalıba bak.");

                    if (ctx.TotalMovement < 2f)
                        return ValidationOutcome.Fail(
                            "Küp düşmedi. AddComponent satırı Start'ın İÇİNDE mi?");

                    return ValidationOutcome.Pass(
                        $"Küp {ctx.TotalMovement:F1} birim düştü ve zeminde durdu! Ne düşüşü " +
                        "sen hesapladın ne çarpışmayı — Rigidbody verdin, fizik motoru " +
                        "gerisini yaptı. Bu güçle neler yapacağız neler...");
                }
            },

            // ================================================== ZIPLAYAN KÜP (AddForce)
            new Mission
            {
                Id = "b3_m30_ziplayan_kup",
                Title = "Zıplayan Küp",
                Description =
                    H("KONU") +
                    "Rigidbody'li nesneyi konumla oynayarak DEĞİL, <b>kuvvet</b> uygulayarak " +
                    "hareket ettirirsin — gerçek dünyadaki gibi:\n" +
                    CodeLine("GetComponent<noparse><Rigidbody></noparse>().AddForce(Vector3.up * 6f, ForceMode.Impulse);") +
                    "\n<b>ForceMode.Impulse</b> = ani itme (zıplama, patlama); " +
                    "yazmazsan sürekli itme olur (roket).\n\n" +
                    H("GÖREVİN") +
                    "Küpe zıplama gücü ver: <b>Space'e basınca</b> yukarı doğru ani kuvvet " +
                    "uygulansın. (GetKeyDown'ı Işınlanan Küp'ten hatırlıyorsun!) " +
                    "Küpte Rigidbody hazır — sen sadece kuvveti yaz.\n\n" +
                    H("İPUCU") +
                    "<i>Zıpla, düş, tekrar zıpla — yerçekimi ve kuvvet birlikte dans ediyor. " +
                    "6f az geldiyse artır, ama küpü uzaya da yollayabilirsin!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class JumpingCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Space'e basılınca yukarı kuvvet uygula\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class JumpingCube : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "        {\n" +
                    "            GetComponent<Rigidbody>().AddForce(Vector3.up * 6f, ForceMode.Impulse);\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                ObserveSeconds = 8f,
                ObserveMessage = "Space ile zıplat — yerçekimiyle dans!",
                XpReward = 120,
                SetupScene = () => CreatePhysicsArena(0.8f, true),
                CleanupScene = DestroyGround,
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Küp kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (!ctx.SourceCode.Contains("AddForce"))
                        return ValidationOutcome.Fail(
                            "Kuvvet uygulamak için AddForce gerekiyor — açıklamadaki kalıba bak.");

                    if (ctx.TotalMovement < 1.5f)
                        return ValidationOutcome.Fail(
                            "Küp zıplamadı — sahne açıkken Space'e basmayı unutma! " +
                            "(Kuvvet az geldiyse çarpanı artır.)");

                    return ValidationOutcome.Pass(
                        $"Küp {ctx.TotalMovement:F1} birimlik zıplama şovu yaptı! Kuvvet + " +
                        "yerçekimi + çarpışma = gerçek fizik. Sıradaki durak: bunları " +
                        "birleştirip tam bir platform karakteri yapmak.");
                }
            },
        };

        public static Mission GetById(string id) => All.FirstOrDefault(m => m.Id == id);

        /// <summary>Tamamlanmamış ilk görevi, hepsi bittiyse son görevi döndürür.</summary>
        public static Mission GetNext(ICollection<string> completedIds)
        {
            return All.FirstOrDefault(m => !completedIds.Contains(m.Id)) ?? All.Last();
        }

        // ------------------------------------------------------------ yardımcılar

        private static GameObject CreateMissionCube()
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "MissionCube";
            cube.transform.position = new Vector3(0f, 1.5f, 0f);
            cube.transform.localScale = Vector3.one * 1.5f;
            return cube;
        }

        /// <summary>CreatePrimitive ile yaratılan nesneler primitif adıyla doğar ("Cube", "Sphere").</summary>
        private static List<Transform> FindSpawnedByName(string name)
        {
            return Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                .Where(t => t.name == name)
                .ToList();
        }

        private static List<Transform> FindSpawnedCubes() => FindSpawnedByName("Cube");

        private static void DestroySpawnedCubes()
        {
            foreach (var cube in FindSpawnedCubes())
                Object.Destroy(cube.gameObject);
        }

        private static void DestroySpawnedSpheres()
        {
            foreach (var sphere in FindSpawnedByName("Sphere"))
                Object.Destroy(sphere.gameObject);
        }

        /// <summary>Fizik görevleri: zemin + verilen yükseklikte küp (istenirse Rigidbody'li).</summary>
        private static GameObject CreatePhysicsArena(float cubeHeight, bool withRigidbody)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "MissionGround";
            ground.transform.localScale = Vector3.one * 2f;

            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "MissionCube";
            cube.transform.position = new Vector3(0f, cubeHeight, 0f);
            cube.transform.localScale = Vector3.one * 1.5f;
            if (withRigidbody) cube.AddComponent<Rigidbody>();
            return cube;
        }

        private static void DestroyGround()
        {
            foreach (var ground in FindSpawnedByName("MissionGround"))
                Object.Destroy(ground.gameObject);
        }

        /// <summary>Davranış testleri için: kaynağı derleyip çalıştırır, konsol çıktısını döndürür.</summary>
        private static List<string> RunAndCapture(string source, string typeName, string methodName)
        {
            var lines = new List<string>();
            var compile = CompileService.Compile(source);
            if (!compile.Success) return lines;

            Application.LogCallback capture = (condition, stack, type) =>
            {
                if (type == LogType.Log) lines.Add(condition);
            };

            Application.logMessageReceived += capture;
            try
            {
                StudentCodeExecutor.InvokeStatic(compile.Assembly, typeName, methodName);
            }
            finally
            {
                Application.logMessageReceived -= capture;
            }

            return lines;
        }
    }
}
