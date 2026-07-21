using System.Collections.Generic;
using System.Linq;

namespace UnityLearn.Missions
{
    /// <summary>
    /// Temel Kodlama 2: koleksiyonlar ve kendi tiplerin — diziler, List, foreach,
    /// switch, enum, string işleme, class/nesne. Tamamı konsol görevleri;
    /// Temel Kodlama 1'in şablon ve tonundan türetildi.
    /// </summary>
    public static class TemelKodlama2Course
    {
        private const string Str = "#CE9178";
        private const string Accent = "#4FC3F7";

        private static string H(string title) => $"<color={Accent}><b>» {title}</b></color>\n";
        private static string CodeLine(string code) => $"<mark=#0D1117CC> <color={Str}>{code}</color> </mark>";

        public static readonly List<Mission> Missions = new List<Mission>
        {
            // ================================================== 1) DİZİ
            new Mission
            {
                Id = "tk2_m1_envanter_rafi",
                Title = "Envanter Rafı",
                Description =
                    H("KONU") +
                    "Tek değişken tek değer tutar — <b>dizi</b> ise raf gibi yan yana bir sürü:\n" +
                    CodeLine("string[] items = { \"Kılıç\", \"Kalkan\", \"İksir\" };") + "\n" +
                    CodeLine("Debug.Log(items[0]);        // Kılıç — sayaç 0'dan başlar!") + "\n" +
                    CodeLine("Debug.Log(items.Length);    // 3 — kaç eleman var") +
                    "\nKöşeli parantezdeki sayıya <b>index</b> denir. İlk eleman [0], " +
                    "son eleman [Length - 1].\n\n" +
                    H("GÖREVİN") +
                    "En az 4 elemanlı bir eşya dizisi kur; İLK ve SON elemanı index'le " +
                    "yazdır, ardından eleman sayısını yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>Son elemanı elle [3] yazma — items.Length - 1 kullan ki dizi " +
                    "büyüyünce kod bozulmasın.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class InventoryShelf\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // 1) En az 4 elemanlı string dizisi kur\n" +
                    "        \n" +
                    "        // 2) İlk ve son elemanı, sonra eleman sayısını yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class InventoryShelf\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        string[] items = { \"Kılıç\", \"Kalkan\", \"İksir\", \"Harita\" };\n" +
                    "        \n" +
                    "        Debug.Log(\"İlk: \" + items[0]);\n" +
                    "        Debug.Log(\"Son: \" + items[items.Length - 1]);\n" +
                    "        Debug.Log(\"Toplam: \" + items.Length);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "InventoryShelf",
                EntryMethod = "Run",
                XpReward = 90,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("string[]"))
                        return ValidationOutcome.Fail("string[] ile bir dizi tanımla — açıklamadaki kalıba bak.");
                    if (!src.Contains("Length"))
                        return ValidationOutcome.Fail("Eleman sayısı için .Length kullan.");
                    if (ctx.ConsoleLines.Count < 3)
                        return ValidationOutcome.Fail("Üç satır görmeliyim: ilk eleman, son eleman, toplam sayı.");
                    if (!ctx.ConsoleLines.Any(l => l.Contains("4")))
                        return ValidationOutcome.Fail("Dizin en az 4 elemanlı olmalı — Length çıktısında göremedim.");

                    return ValidationOutcome.Pass(
                        "Raf kuruldu! Index'in 0'dan başladığını da öğrendin — bu, yeni " +
                        "başlayanların en çok takıldığı tuzaktı ve sen artık geçtin.");
                }
            },

            // ================================================== 2) FOREACH
            new Mission
            {
                Id = "tk2_m2_raf_sayimi",
                Title = "Raf Sayımı",
                Description =
                    H("KONU") +
                    "Dizinin HEPSİNİ gezmek için for kurabilirsin ama daha tatlısı var — " +
                    "<b>foreach</b>:\n" +
                    CodeLine("foreach (string item in items)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    Debug.Log(item);   // her turda sıradaki eleman") + "\n" +
                    CodeLine("}") +
                    "\nOkunuşu: \"items içindeki her item için\". Index yok, sayaç yok, " +
                    "taşma riski yok — sadece elemanlar.\n\n" +
                    H("GÖREVİN") +
                    "Dükkan envanterini foreach ile say: her eşyayı " +
                    "<b>\"Rafta: X\"</b> biçiminde yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>Ne zaman for, ne zaman foreach? Index lazımsa (kaçıncı?) for; " +
                    "sadece elemanlar lazımsa foreach.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class ShelfCounter\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        string[] items = { \"Elma\", \"Ekmek\", \"Su\", \"Meşale\", \"Halat\" };\n" +
                    "        \n" +
                    "        // foreach ile hepsini \"Rafta: X\" olarak yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class ShelfCounter\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        string[] items = { \"Elma\", \"Ekmek\", \"Su\", \"Meşale\", \"Halat\" };\n" +
                    "        \n" +
                    "        foreach (string item in items)\n" +
                    "        {\n" +
                    "            Debug.Log(\"Rafta: \" + item);\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "ShelfCounter",
                EntryMethod = "Run",
                XpReward = 90,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("foreach"))
                        return ValidationOutcome.Fail("Bu görevin amacı foreach — for değil!");
                    if (ctx.ConsoleLines.Count != 5)
                        return ValidationOutcome.Fail(
                            $"{ctx.ConsoleLines.Count} satır gördüm — 5 eşyanın 5'i de yazılmalı.");
                    if (!ctx.ConsoleLines.All(l => l.Contains("Rafta")))
                        return ValidationOutcome.Fail("Her satır \"Rafta: X\" biçiminde olmalı.");

                    return ValidationOutcome.Pass(
                        "5/5 sayıldı! foreach, koleksiyon gezmenin en temiz yolu — " +
                        "bundan sonra en çok yazacağın döngü bu olabilir.");
                }
            },

            // ================================================== 3) SAYI DİZİSİ + TOPLAM
            new Mission
            {
                Id = "tk2_m3_hasar_raporu",
                Title = "Hasar Raporu",
                Description =
                    H("KONU") +
                    "Diziler sayı da tutar ve klasik desen şudur — <b>biriktirici</b>:\n" +
                    CodeLine("int total = 0;") + "\n" +
                    CodeLine("foreach (int d in damages)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    total += d;     // her elemanı üstüne ekle") + "\n" +
                    CodeLine("}") +
                    "\n\n" + H("GÖREVİN") +
                    "Savaş bitti, rapor zamanı: verilen vuruş dizisinin <b>toplamını</b> ve " +
                    "<b>ortalamasını</b> hesaplayıp yazdır (toplam 100, ortalama 20 çıkacak).\n\n" +
                    H("İPUCU") +
                    "<i>Ortalama = toplam / eleman sayısı → damages.Length işine yarar.</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class DamageReport\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int[] damages = { 12, 35, 8, 27, 18 };\n" +
                    "        \n" +
                    "        // Toplamı ve ortalamayı hesapla, yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class DamageReport\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        int[] damages = { 12, 35, 8, 27, 18 };\n" +
                    "        \n" +
                    "        int total = 0;\n" +
                    "        foreach (int d in damages)\n" +
                    "        {\n" +
                    "            total += d;\n" +
                    "        }\n" +
                    "        \n" +
                    "        Debug.Log(\"Toplam hasar: \" + total);\n" +
                    "        Debug.Log(\"Ortalama: \" + total / damages.Length);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "DamageReport",
                EntryMethod = "Run",
                XpReward = 100,
                Validate = ctx =>
                {
                    var output = string.Join(" ", ctx.ConsoleLines);
                    if (!output.Contains("100"))
                        return ValidationOutcome.Fail(
                            "Toplam 100 çıkmalıydı — biriktirici deseni kur: total += d;");
                    if (!output.Contains("20"))
                        return ValidationOutcome.Fail(
                            "Ortalama 20 çıkmalıydı — toplamı damages.Length'e böl.");

                    return ValidationOutcome.Pass(
                        "Rapor teslim: toplam 100, ortalama 20! Biriktirici deseni skor " +
                        "tablolarından ekonomi sistemlerine her yerde karşına çıkacak.");
                }
            },

            // ================================================== 4) LIST
            new Mission
            {
                Id = "tk2_m4_sirt_cantasi",
                Title = "Sırt Çantası",
                Description =
                    H("KONU") +
                    "Dizinin boyu sabittir — oyun envanteri ise büyür, küçülür. " +
                    "Çözüm: <b>List</b>.\n" +
                    CodeLine("using System.Collections.Generic;   // dosyanın tepesine!") + "\n" +
                    CodeLine("List<string> bag = new List<string>();") + "\n" +
                    CodeLine("bag.Add(\"İksir\");      // ekle") + "\n" +
                    CodeLine("bag.Remove(\"İksir\");   // çıkar") + "\n" +
                    CodeLine("bag.Count               // kaç eleman (Length değil!)") +
                    "\n\n" + H("GÖREVİN") +
                    "Maceraya çık: çantana <b>3 eşya ekle</b>, birini <b>kullan (Remove)</b>, " +
                    "sonra kalanları foreach ile ve çantadaki eşya sayısını yazdır.\n\n" +
                    H("İPUCU") +
                    "<i>Starter'daki using satırına dikkat — List onsuz tanınmaz. " +
                    "Dizide Length, List'te Count: karıştırmak klasiktir!</i>",
                StarterCode =
                    "using UnityEngine;\n" +
                    "using System.Collections.Generic;\n\n" +
                    "public class Backpack\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        List<string> bag = new List<string>();\n" +
                    "        \n" +
                    "        // 3 eşya ekle, birini Remove ile kullan,\n" +
                    "        // kalanları ve sayıyı yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n" +
                    "using System.Collections.Generic;\n\n" +
                    "public class Backpack\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        List<string> bag = new List<string>();\n" +
                    "        \n" +
                    "        bag.Add(\"İksir\");\n" +
                    "        bag.Add(\"Harita\");\n" +
                    "        bag.Add(\"Anahtar\");\n" +
                    "        \n" +
                    "        bag.Remove(\"İksir\");\n" +
                    "        \n" +
                    "        foreach (string item in bag)\n" +
                    "        {\n" +
                    "            Debug.Log(\"Çantada: \" + item);\n" +
                    "        }\n" +
                    "        Debug.Log(\"Eşya sayısı: \" + bag.Count);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "Backpack",
                EntryMethod = "Run",
                XpReward = 100,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains(".Add(") || !src.Contains(".Remove("))
                        return ValidationOutcome.Fail("Hem Add hem Remove kullanmalısın — çanta yaşasın!");
                    if (!src.Contains(".Count"))
                        return ValidationOutcome.Fail("Eleman sayısı için .Count kullan (List'te Length yok).");
                    if (!ctx.ConsoleLines.Any(l => l.Contains("2")))
                        return ValidationOutcome.Fail(
                            "3 ekleyip 1 çıkarınca 2 kalmalı — Count çıktısında 2 göremedim.");

                    return ValidationOutcome.Pass(
                        "Çanta çalışıyor: 3 girdi, 1 çıktı, 2 kaldı! List, oyun " +
                        "programcılığının en çok kullanılan veri yapısıdır — envanter, " +
                        "düşman listesi, mermiler... hepsi List.");
                }
            },

            // ================================================== 5) SWITCH
            new Mission
            {
                Id = "tk2_m5_sinif_secimi",
                Title = "Sınıf Seçimi",
                Description =
                    H("KONU") +
                    "Uzun else if zincirlerinin şık alternatifi — <b>switch</b>:\n" +
                    CodeLine("switch (characterClass)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    case \"Warrior\":") + "\n" +
                    CodeLine("        Debug.Log(\"Kılıç kuşandın!\");") + "\n" +
                    CodeLine("        break;                    // her case break ile biter") + "\n" +
                    CodeLine("    default:") + "\n" +
                    CodeLine("        Debug.Log(\"Bilinmeyen sınıf\");") + "\n" +
                    CodeLine("        break;") + "\n" +
                    CodeLine("}") +
                    "\n\n" + H("GÖREVİN") +
                    "Karakter yaratma ekranı yaz: <b>Warrior</b> → kılıç, <b>Mage</b> → asa, " +
                    "<b>Archer</b> → yay mesajı; tanınmayan sınıfa <b>default</b> ile cevap ver. " +
                    "<i>Üç sınıfı da gizlice test edeceğim!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class ClassSelector\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        string characterClass = \"Warrior\";\n" +
                    "        \n" +
                    "        // switch ile sınıfa göre ekipman mesajı yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class ClassSelector\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        string characterClass = \"Warrior\";\n" +
                    "        \n" +
                    "        switch (characterClass)\n" +
                    "        {\n" +
                    "            case \"Warrior\":\n" +
                    "                Debug.Log(\"Kılıç kuşandın!\");\n" +
                    "                break;\n" +
                    "            case \"Mage\":\n" +
                    "                Debug.Log(\"Asa kuşandın!\");\n" +
                    "                break;\n" +
                    "            case \"Archer\":\n" +
                    "                Debug.Log(\"Yay kuşandın!\");\n" +
                    "                break;\n" +
                    "            default:\n" +
                    "                Debug.Log(\"Bilinmeyen sınıf!\");\n" +
                    "                break;\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "ClassSelector",
                EntryMethod = "Run",
                XpReward = 100,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("switch") || !src.Contains("case"))
                        return ValidationOutcome.Fail("switch/case kalıbını kullan — amaç bu!");
                    if (!src.Contains("default"))
                        return ValidationOutcome.Fail("Tanınmayan sınıflar için default dalı ekle.");

                    if (ctx.ConsoleLines.Count == 0)
                        return ValidationOutcome.Fail("Warrior için bir mesaj görmeliyim.");

                    // Davranış testi: Mage ve bilinmeyen sınıf.
                    var mage = string.Join(" ", RunAndCapture(
                        src.Replace("\"Warrior\"", "\"Mage\""), "ClassSelector", "Run"));
                    if (string.IsNullOrWhiteSpace(mage) || mage == string.Join(" ", ctx.ConsoleLines))
                        return ValidationOutcome.Fail(
                            "Mage ile test ettim — Warrior'dan FARKLI bir mesaj görmeliyim. " +
                            "case \"Mage\" dalını ekledin mi?");

                    var unknown = string.Join(" ", RunAndCapture(
                        src.Replace("\"Warrior\"", "\"Bard\""), "ClassSelector", "Run"));
                    if (string.IsNullOrWhiteSpace(unknown))
                        return ValidationOutcome.Fail(
                            "Bard (tanınmayan sınıf) ile test ettim — default dalı sessiz kaldı.");

                    return ValidationOutcome.Pass(
                        "Üç sınıf + default, hepsi doğru cevap verdi! switch, durum " +
                        "makinelerinin (menü/oyun/pause) vazgeçilmezi olacak.");
                }
            },

            // ================================================== 6) ENUM
            new Mission
            {
                Id = "tk2_m6_oyun_durumu",
                Title = "Oyun Durumu",
                Description =
                    H("KONU") +
                    "\"Oyun şu an menüde mi, oyunda mı, bitti mi?\" — string ile tutarsan " +
                    "yazım hatası seni yer. Doğrusu <b>enum</b>: sınırlı seçenek listesi.\n" +
                    CodeLine("enum GameState { Menu, Playing, GameOver }") + "\n" +
                    CodeLine("GameState state = GameState.Playing;") +
                    "\nDerleyici artık korur: GameState.Playng yazsan ANINDA hata! " +
                    "switch ile de mükemmel anlaşır.\n\n" +
                    H("GÖREVİN") +
                    "GameState enum'u hazır. state'e göre switch kur: Menu → " +
                    "<b>\"Menüdesin\"</b>, Playing → <b>\"Oyun sürüyor!\"</b>, GameOver → " +
                    "<b>\"Oyun bitti\"</b> yazdır. <i>(case GameState.Menu: diye yazılır.)</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class GameStateMachine\n" +
                    "{\n" +
                    "    enum GameState { Menu, Playing, GameOver }\n" +
                    "    \n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        GameState state = GameState.Playing;\n" +
                    "        \n" +
                    "        // switch ile duruma göre mesaj yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class GameStateMachine\n" +
                    "{\n" +
                    "    enum GameState { Menu, Playing, GameOver }\n" +
                    "    \n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        GameState state = GameState.Playing;\n" +
                    "        \n" +
                    "        switch (state)\n" +
                    "        {\n" +
                    "            case GameState.Menu:\n" +
                    "                Debug.Log(\"Menüdesin\");\n" +
                    "                break;\n" +
                    "            case GameState.Playing:\n" +
                    "                Debug.Log(\"Oyun sürüyor!\");\n" +
                    "                break;\n" +
                    "            case GameState.GameOver:\n" +
                    "                Debug.Log(\"Oyun bitti\");\n" +
                    "                break;\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "GameStateMachine",
                EntryMethod = "Run",
                XpReward = 100,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("switch") || !src.Contains("GameState."))
                        return ValidationOutcome.Fail(
                            "state üzerinde switch kur; case'lerde GameState.Menu gibi enum değerleri kullan.");

                    if (!string.Join(" ", ctx.ConsoleLines).Contains("sürüyor"))
                        return ValidationOutcome.Fail(
                            "state = Playing iken \"Oyun sürüyor!\" görmeliyim.");

                    var over = string.Join(" ", RunAndCapture(
                        src.Replace("GameState.Playing;", "GameState.GameOver;"), "GameStateMachine", "Run"));
                    if (!over.Contains("bitti"))
                        return ValidationOutcome.Fail(
                            "GameOver ile test ettim — \"Oyun bitti\" görmeliydim.");

                    return ValidationOutcome.Pass(
                        "Durum makinesi çalışıyor! enum + switch ikilisi, Flappy finalindeki " +
                        "gameOver bool'unun profesyonel versiyonu — üç durumdan fazlası " +
                        "olunca hep buna döneceksin.");
                }
            },

            // ================================================== 7) STRING İŞLEME
            new Mission
            {
                Id = "tk2_m7_kullanici_adi",
                Title = "Kullanıcı Adı Kontrolü",
                Description =
                    H("KONU") +
                    "String'ler de nesnedir — üzerlerinde hazır aletler taşır:\n" +
                    CodeLine("name.Length           // kaç karakter") + "\n" +
                    CodeLine("name.Contains(\" \")    // içinde boşluk var mı? (bool)") + "\n" +
                    CodeLine("name.ToUpper()        // BÜYÜK HALİ") +
                    "\n\n" + H("GÖREVİN") +
                    "Kayıt ekranı kuralları: kullanıcı adı <b>en az 3 karakter</b> olmalı VE " +
                    "<b>boşluk içermemeli</b>. Geçerliyse adın büyük halini " +
                    "<b>\"HOŞ GELDİN X\"</b> diye yazdır; geçersizse <b>\"Geçersiz isim!\"</b> de. " +
                    "<i>Kodunu üç farklı isimle sınayacağım!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class UsernameChecker\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        string username = \"aria\";\n" +
                    "        \n" +
                    "        // Kuralları kontrol et: en az 3 karakter VE boşluksuz\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class UsernameChecker\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        string username = \"aria\";\n" +
                    "        \n" +
                    "        if (username.Length >= 3 && !username.Contains(\" \"))\n" +
                    "        {\n" +
                    "            Debug.Log(\"HOŞ GELDİN \" + username.ToUpper());\n" +
                    "        }\n" +
                    "        else\n" +
                    "        {\n" +
                    "            Debug.Log(\"Geçersiz isim!\");\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "UsernameChecker",
                EntryMethod = "Run",
                XpReward = 110,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("Length") || !src.Contains("Contains"))
                        return ValidationOutcome.Fail("İki kural iki alet ister: Length ve Contains.");

                    if (!string.Join(" ", ctx.ConsoleLines).Contains("ARIA"))
                        return ValidationOutcome.Fail(
                            "\"aria\" geçerli bir isim — büyük harfle (ToUpper) selamlanmalıydı.");

                    var shortName = string.Join(" ", RunAndCapture(
                        src.Replace("\"aria\"", "\"ab\""), "UsernameChecker", "Run"));
                    if (!shortName.Contains("Geçersiz"))
                        return ValidationOutcome.Fail(
                            "\"ab\" (2 harf) ile test ettim — reddedilmeliydi (Length >= 3).");

                    var spaced = string.Join(" ", RunAndCapture(
                        src.Replace("\"aria\"", "\"ari a\""), "UsernameChecker", "Run"));
                    if (!spaced.Contains("Geçersiz"))
                        return ValidationOutcome.Fail(
                            "\"ari a\" (boşluklu) ile test ettim — reddedilmeliydi (Contains).");

                    return ValidationOutcome.Pass(
                        "Üç senaryo da doğru: geçerli isim kabul, kısa isim ret, boşluklu ret! " +
                        "String aletleri + mantık operatörleri = gerçek form doğrulama.");
                }
            },

            // ================================================== 8) KENDİ CLASS'IN
            new Mission
            {
                Id = "tk2_m8_canavar_fabrikasi",
                Title = "Canavar Fabrikası",
                Description =
                    H("KONU") +
                    "<b>Büyük an: kendi TİPİNİ yaratıyorsun.</b> int sayı tutar, string metin — " +
                    "peki \"canavar\"ı ne tutar? Senin yazacağın class:\n" +
                    CodeLine("public class Monster") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    public string Name;") + "\n" +
                    CodeLine("    public int Health;") + "\n" +
                    CodeLine("}") +
                    "\nSonra istediğin kadar üretirsin:\n" +
                    CodeLine("Monster goblin = new Monster();") + "\n" +
                    CodeLine("goblin.Name = \"Goblin\";") + "\n" +
                    CodeLine("goblin.Health = 30;") +
                    "\n\n" + H("GÖREVİN") +
                    "Monster class'ını yaz (Name + Health alanlı), <b>iki farklı canavar</b> " +
                    "üret ve ikisini de <b>\"İsim (Can: X)\"</b> biçiminde tanıt.",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class MonsterFactory\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        // İki canavar üret ve tanıt\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n\n" +
                    "// Monster class'ını buraya yaz\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class MonsterFactory\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        Monster goblin = new Monster();\n" +
                    "        goblin.Name = \"Goblin\";\n" +
                    "        goblin.Health = 30;\n" +
                    "        \n" +
                    "        Monster dragon = new Monster();\n" +
                    "        dragon.Name = \"Ejderha\";\n" +
                    "        dragon.Health = 200;\n" +
                    "        \n" +
                    "        Debug.Log(goblin.Name + \" (Can: \" + goblin.Health + \")\");\n" +
                    "        Debug.Log(dragon.Name + \" (Can: \" + dragon.Health + \")\");\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class Monster\n" +
                    "{\n" +
                    "    public string Name;\n" +
                    "    public int Health;\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "MonsterFactory",
                EntryMethod = "Run",
                XpReward = 120,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!System.Text.RegularExpressions.Regex.IsMatch(src, @"class\s+Monster"))
                        return ValidationOutcome.Fail("Monster adında bir class göremedim — kalıp açıklamada.");
                    if (System.Text.RegularExpressions.Regex.Matches(src, @"new\s+Monster").Count < 2)
                        return ValidationOutcome.Fail("new Monster() ile İKİ farklı canavar üret.");
                    if (ctx.ConsoleLines.Count < 2)
                        return ValidationOutcome.Fail("İki canavarı da tanıt — iki satır görmeliyim.");
                    if (ctx.ConsoleLines.Distinct().Count() < 2)
                        return ValidationOutcome.Fail(
                            "İki canavar birbirinin aynısı! Farklı isim/can ver — nesnelerin " +
                            "bağımsızlığını gör.");

                    return ValidationOutcome.Pass(
                        "Kendi tipini yarattın ve ondan iki bağımsız nesne ürettin! " +
                        "Bu, programcılığın en büyük eşiklerinden biri — MonoBehaviour'ların " +
                        "da aslında birer class olduğunu artık biliyorsun.");
                }
            },

            // ================================================== 9) CLASS + METOT
            new Mission
            {
                Id = "tk2_m9_canavar_savasi",
                Title = "Canavar Savaşı",
                Description =
                    H("KONU") +
                    "Class'lar sadece veri değil, <b>davranış</b> da taşır — içine metot yaz:\n" +
                    CodeLine("public class Monster") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    public int Health;") + "\n" +
                    CodeLine("    public void TakeDamage(int amount)") + "\n" +
                    CodeLine("    {") + "\n" +
                    CodeLine("        Health -= amount;    // KENDİ canından düşer") + "\n" +
                    CodeLine("    }") + "\n" +
                    CodeLine("}") +
                    "\nÇağırırken: <b>goblin.TakeDamage(10);</b> — hangi nesneye seslenirsen " +
                    "ONUN canı düşer. (Bunlara static yazmadık: nesneye aitler!)\n\n" +
                    H("GÖREVİN") +
                    "Monster'a TakeDamage metodunu ekle; 50 canlı bir canavara while " +
                    "döngüsüyle 12'lik vuruşlar indir — her vuruşta kalan canı yazdır, " +
                    "can bitince <b>\"Canavar yenildi!\"</b> ilan et.",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class MonsterBattle\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        Monster boss = new Monster();\n" +
                    "        boss.Health = 50;\n" +
                    "        \n" +
                    "        // while ile 12'lik vuruşlar; her vuruşta kalan canı yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class Monster\n" +
                    "{\n" +
                    "    public int Health;\n" +
                    "    \n" +
                    "    // TakeDamage(int amount) metodunu buraya yaz\n" +
                    "    \n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class MonsterBattle\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        Monster boss = new Monster();\n" +
                    "        boss.Health = 50;\n" +
                    "        \n" +
                    "        while (boss.Health > 0)\n" +
                    "        {\n" +
                    "            boss.TakeDamage(12);\n" +
                    "            Debug.Log(\"Kalan can: \" + boss.Health);\n" +
                    "        }\n" +
                    "        \n" +
                    "        Debug.Log(\"Canavar yenildi!\");\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class Monster\n" +
                    "{\n" +
                    "    public int Health;\n" +
                    "    \n" +
                    "    public void TakeDamage(int amount)\n" +
                    "    {\n" +
                    "        Health -= amount;\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "MonsterBattle",
                EntryMethod = "Run",
                XpReward = 130,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    if (!src.Contains("TakeDamage"))
                        return ValidationOutcome.Fail("Monster class'ına TakeDamage metodunu ekle.");
                    if (!src.Contains("while"))
                        return ValidationOutcome.Fail("Vuruşları while döngüsüyle indir — canı bitene kadar.");
                    if (!ctx.ConsoleLines.Any(l => l.ToLowerInvariant().Contains("yenildi")))
                        return ValidationOutcome.Fail(
                            "Savaş bitmedi — can sıfırlanınca \"Canavar yenildi!\" ilan et.");
                    if (ctx.ConsoleLines.Count < 5)
                        return ValidationOutcome.Fail(
                            "Her vuruşta kalan canı yazdır — 50 can / 12 hasar = en az 5 vuruş.");

                    return ValidationOutcome.Pass(
                        "Boss düştü! Veri + davranış tek pakette: nesne yönelimli " +
                        "programlamanın kalbine dokundun. Unity'deki her bileşen tam olarak " +
                        "böyle çalışır.");
                }
            },

            // ================================================== 10) FINAL
            new Mission
            {
                Id = "tk2_m10_final_envanter",
                Title = "FINAL: Envanter Sistemi",
                Description =
                    H("BÜYÜK FİNAL") +
                    "Bu class'ta öğrendiğin HER ŞEY tek görevde: kendi tipin (Item), " +
                    "List, foreach, biriktirici ve karar mantığı. Gerçek oyunlardaki " +
                    "envanter sistemlerinin minyatürünü yazıyorsun.\n\n" +
                    H("GÖREVİN") +
                    "1) Item class'ı: Name (string) + Value (int)\n" +
                    "2) List&lt;Item&gt; kur, <b>en az 3 eşya</b> ekle (new Item ile üret!)\n" +
                    "3) foreach ile hepsini <b>\"İsim - X altın\"</b> diye listele\n" +
                    "4) Toplam değeri hesapla ve yazdır\n" +
                    "5) En değerli eşyayı bul: <b>\"En değerli: X\"</b>\n\n" +
                    H("İPUCU") +
                    "<i>En değerliyi bulmak için: bir 'best' değişkeni tut, foreach içinde " +
                    "item.Value > best.Value ise güncelle.</i>",
                StarterCode =
                    "using UnityEngine;\n" +
                    "using System.Collections.Generic;\n\n" +
                    "public class InventorySystem\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        List<Item> inventory = new List<Item>();\n" +
                    "        \n" +
                    "        // Eşyaları üret ve ekle; listele; toplamı ve en değerliyi bul\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n\n" +
                    "// Item class'ını buraya yaz (Name + Value)\n",
                SolutionCode =
                    "using UnityEngine;\n" +
                    "using System.Collections.Generic;\n\n" +
                    "public class InventorySystem\n" +
                    "{\n" +
                    "    public static void Run()\n" +
                    "    {\n" +
                    "        List<Item> inventory = new List<Item>();\n" +
                    "        \n" +
                    "        inventory.Add(CreateItem(\"Kılıç\", 150));\n" +
                    "        inventory.Add(CreateItem(\"İksir\", 40));\n" +
                    "        inventory.Add(CreateItem(\"Taç\", 500));\n" +
                    "        \n" +
                    "        int total = 0;\n" +
                    "        Item best = inventory[0];\n" +
                    "        \n" +
                    "        foreach (Item item in inventory)\n" +
                    "        {\n" +
                    "            Debug.Log(item.Name + \" - \" + item.Value + \" altın\");\n" +
                    "            total += item.Value;\n" +
                    "            \n" +
                    "            if (item.Value > best.Value)\n" +
                    "                best = item;\n" +
                    "        }\n" +
                    "        \n" +
                    "        Debug.Log(\"Toplam değer: \" + total);\n" +
                    "        Debug.Log(\"En değerli: \" + best.Name);\n" +
                    "    }\n" +
                    "    \n" +
                    "    static Item CreateItem(string name, int value)\n" +
                    "    {\n" +
                    "        Item item = new Item();\n" +
                    "        item.Name = name;\n" +
                    "        item.Value = value;\n" +
                    "        return item;\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class Item\n" +
                    "{\n" +
                    "    public string Name;\n" +
                    "    public int Value;\n" +
                    "}\n",
                Kind = MissionKind.StaticMethod,
                EntryType = "InventorySystem",
                EntryMethod = "Run",
                XpReward = 200,
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    var missing = new List<string>();
                    if (!System.Text.RegularExpressions.Regex.IsMatch(src, @"class\s+Item")) missing.Add("Item class'ı");
                    if (!src.Contains("foreach")) missing.Add("foreach");
                    if (!src.Contains(".Add(")) missing.Add("List.Add");
                    if (missing.Count > 0)
                        return ValidationOutcome.Fail("Eksikler: " + string.Join(", ", missing));

                    var output = string.Join(" ", ctx.ConsoleLines);
                    if (!output.Contains("Toplam") && !output.Contains("toplam"))
                        return ValidationOutcome.Fail("Toplam değeri hesaplayıp yazdır.");
                    if (!output.Contains("En değerli"))
                        return ValidationOutcome.Fail(
                            "\"En değerli: X\" satırını göremedim — foreach içinde karşılaştırarak bul.");
                    if (ctx.ConsoleLines.Count < 5)
                        return ValidationOutcome.Fail(
                            "En az 5 satır bekliyorum: 3 eşya + toplam + en değerli.");

                    return ValidationOutcome.Pass(
                        "ENVANTER SİSTEMİ TAMAM! Kendi tipin, koleksiyon, döngü, biriktirici, " +
                        "karşılaştırma — hepsi tek sistemde ve hepsi senin. Temel Kodlama 2 " +
                        "bitti: artık veri YAPILARI kurabilen bir geliştiricisin. Sırada " +
                        "prototip class'ları seni bekliyor!");
                }
            },
        };

        /// <summary>Davranış testleri için: kaynağı derleyip çalıştırır, çıktıyı döndürür.</summary>
        private static List<string> RunAndCapture(string source, string typeName, string methodName)
        {
            var lines = new List<string>();
            var compile = CodeRunner.CompileService.Compile(source);
            if (!compile.Success) return lines;

            UnityEngine.Application.LogCallback capture = (condition, stack, type) =>
            {
                if (type == UnityEngine.LogType.Log) lines.Add(condition);
            };

            UnityEngine.Application.logMessageReceived += capture;
            try
            {
                CodeRunner.StudentCodeExecutor.InvokeStatic(compile.Assembly, typeName, methodName);
            }
            finally
            {
                UnityEngine.Application.logMessageReceived -= capture;
            }

            return lines;
        }
    }
}
