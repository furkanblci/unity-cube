using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityLearn.Missions.Support;

namespace UnityLearn.Missions
{
    /// <summary>
    /// Flappy Bird (2D) class'ı: 8 görevde sıfırdan çalışan bir Flappy prototipi.
    /// Küplerle inşa edilir (gerçek 3D fizik, Z ekseni kilitli) — SpriteRenderer'lı
    /// "gerçek 2D" araç seti ileride ayrı bir derste gelecek.
    /// </summary>
    public static class FlappyBirdCourse
    {
        private const string Str = "#CE9178";
        private const string Accent = "#4FC3F7";

        private static string H(string title) => $"<color={Accent}><b>» {title}</b></color>\n";
        private static string CodeLine(string code) => $"<mark=#0D1117CC> <color={Str}>{code}</color> </mark>";

        public static readonly List<Mission> Missions = new List<Mission>
        {
            // ================================================== F1 — KANAT ÇIRP
            new Mission
            {
                Id = "fb_m1_kanat_cirp",
                Title = "Kanat Çırp",
                Description =
                    H("KONU") +
                    "Flappy inşası başlıyor! Sarı küp-kuşumuz hazır ve yerçekimi onu " +
                    "çekiyor. İki yeni fikir:\n" +
                    "<b>1) Field (alan):</b> metotların DIŞINA yazılan değişken — Start'ta " +
                    "doldur, Update'te kullan:\n" +
                    CodeLine("Rigidbody rb;                       // field") + "\n" +
                    CodeLine("rb = GetComponent<noparse><Rigidbody></noparse>();   // Start'ta BİR KEZ") +
                    "\n<i>(Her karede GetComponent çağırmak israftır — bir kez alıp sakla!)</i>\n" +
                    "<b>2) linearVelocity:</b> hızı doğrudan yazmak — zıplamayı keskin yapar:\n" +
                    CodeLine("rb.linearVelocity = Vector3.up * 7f;") +
                    "\n\n" + H("GÖREVİN") +
                    "Start'ta Rigidbody'yi field'a al; Update'te Space'e basılınca kuşa " +
                    "yukarı hız ver. <b>Kanat çırp, kuşu havada tut!</b>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyBird : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        // rb field'ına Rigidbody'yi al\n" +
                    "        \n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Space'e basılınca yukarı hız ver\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyBird : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "        {\n" +
                    "            rb.linearVelocity = Vector3.up * 7f;\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                EntryType = "FlappyBird",
                ObserveSeconds = 7f,
                ObserveMessage = "Space ile kanat çırp — kuşu düşürme!",
                XpReward = 100,
                SetupScene = () => CreateBird(),
                PrepareRun = WakeBird,
                Validate = ctx =>
                {
                    if (ctx.Target == null)
                        return ValidationOutcome.Fail("Kuş kayboldu! Sıfırla'ya basıp tekrar dene.");

                    if (!ctx.SourceCode.Contains("linearVelocity"))
                        return ValidationOutcome.Fail(
                            "Zıplama için rb.linearVelocity kullan — açıklamadaki kalıba bak.");

                    // Kuş 2'de başlar; sadece düşmek MaxY'yi artırmaz — yükselmek kanıt ister.
                    if (ctx.MaxY < 2.6f)
                        return ValidationOutcome.Fail(
                            "Kuş hiç yükselmedi — sahne açıkken Space'e basmayı unutma! " +
                            "(Kod doğruysa tekrar dene ve çırp çırp çırp!)");

                    return ValidationOutcome.Pass(
                        "Kuş uçuyor! Field ile bileşeni önbelleğe aldın ve hızı doğrudan yazdın — " +
                        "iki profesyonel kalıp birden. Flappy'nin kalbi atmaya başladı.");
                }
            },

            // ================================================== F2 — GÖKYÜZÜ SINIRI
            new Mission
            {
                Id = "fb_m2_gokyuzu_siniri",
                Title = "Gökyüzü Sınırı",
                Description =
                    H("KONU") +
                    "Space'e spamlarsan kuş ekranın tepesinden kaçıyor! Değeri aralıkta " +
                    "tutmanın hazır aracı var:\n" +
                    CodeLine("float y = Mathf.Clamp(transform.position.y, -4f, 5f);") + "\n" +
                    CodeLine("transform.position = new Vector3(-4f, y, 0f);") +
                    "\nClamp = kelepçe: değer -4 ile 5 arasında kalır, taşarsa kırpılır.\n\n" +
                    H("GÖREVİN") +
                    "Kanat çırpma hazır (önceki görevden). Update'in sonuna kuşun y konumunu " +
                    "<b>-4 ile 5 arasına kelepçeleyen</b> kodu ekle. Space'e deli gibi bas — " +
                    "kuş tepeden kaçamamalı!",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyBird : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // (önceki görevden hazır)\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "        {\n" +
                    "            rb.linearVelocity = Vector3.up * 7f;\n" +
                    "        }\n" +
                    "        \n" +
                    "        // Kuşun y'sini -4 ile 5 arasına kelepçele\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyBird : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "        {\n" +
                    "            rb.linearVelocity = Vector3.up * 7f;\n" +
                    "        }\n" +
                    "        \n" +
                    "        float y = Mathf.Clamp(transform.position.y, -4f, 5f);\n" +
                    "        transform.position = new Vector3(-4f, y, 0f);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                EntryType = "FlappyBird",
                ObserveSeconds = 7f,
                ObserveMessage = "Space'e DELİ GİBİ bas — kuş tepeden kaçmamalı!",
                XpReward = 100,
                SetupScene = () => CreateBird(),
                PrepareRun = WakeBird,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("Clamp"))
                        return ValidationOutcome.Fail("Mathf.Clamp kullanman gerekiyor — kelepçeyi tak!");

                    if (ctx.MaxY < 2.6f)
                        return ValidationOutcome.Fail(
                            "Test için uçman lazım — sahne açıkken Space'e bas bas bas!");

                    if (ctx.MaxY > 5.6f)
                        return ValidationOutcome.Fail(
                            $"Kuş {ctx.MaxY:F1}'e kadar çıktı — 5'te durmalıydı. Clamp satırın " +
                            "Update'in SONUNDA mı ve sonucu position'a geri yazıyor musun?");

                    return ValidationOutcome.Pass(
                        $"Sınır çalışıyor (en yüksek nokta: {ctx.MaxY:F1}). Clamp'i can, hız, " +
                        "kamera açısı... sınır isteyen her yerde göreceksin.");
                }
            },

            // ================================================== F3 — BORU DİKMEK
            new Mission
            {
                Id = "fb_m3_boru_dikmek",
                Title = "Boru Dikmek",
                Description =
                    H("KONU") +
                    "Flappy'nin ruhu borular! Bir boru = uzatılmış küp:\n" +
                    CodeLine("GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cube);") + "\n" +
                    CodeLine("pipe.name = \"Pipe\";                          // isim ver!") + "\n" +
                    CodeLine("pipe.transform.localScale = new Vector3(1, 6, 1);  // kolon") +
                    "\nNesnelere <b>isim vermek</b> önemli: kodun onları sonra bulabilmesi " +
                    "isimle olur (doğrulama sistemim de \"Pipe\" isimlileri sayacak!).\n\n" +
                    H("GÖREVİN") +
                    "Start'ta bir <b>boru çifti</b> dik: x=4'te, biri ÜSTTE biri ALTTA, " +
                    "aralarında kuşun geçeceği boşluk kalsın. Her ikisinin adı \"Pipe\" olsun.\n\n" +
                    H("İPUCU") +
                    "<i>Alt boru y=-4, üst boru y=6 civarı iyi durur (scale y=6 iken " +
                    "aradaki boşluk ~4 birim olur).</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class PipeBuilder : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        // Alt ve üst boruyu dik (adları \"Pipe\" olsun)\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class PipeBuilder : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        GameObject bottomPipe = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        bottomPipe.name = \"Pipe\";\n" +
                    "        bottomPipe.transform.localScale = new Vector3(1, 6, 1);\n" +
                    "        bottomPipe.transform.position = new Vector3(4, -4, 0);\n" +
                    "        \n" +
                    "        GameObject topPipe = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        topPipe.name = \"Pipe\";\n" +
                    "        topPipe.transform.localScale = new Vector3(1, 6, 1);\n" +
                    "        topPipe.transform.position = new Vector3(4, 6, 0);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                EntryType = "PipeBuilder",
                ObserveSeconds = 1.5f,
                XpReward = 100,
                SetupScene = () => CreateBird(),
                CleanupScene = CleanupFlappyObjects,
                Validate = ctx =>
                {
                    var pipes = FindByName("Pipe");
                    if (pipes.Count < 2)
                        return ValidationOutcome.Fail(
                            $"\"Pipe\" adında {pipes.Count} nesne buldum — 2 olmalı (alt + üst). " +
                            "pipe.name = \"Pipe\"; satırını unutma!");

                    if (!pipes.Any(p => p.localScale.y >= 3f))
                        return ValidationOutcome.Fail(
                            "Borular kısacık — localScale ile y'yi uzat (örn. 6).");

                    var ys = pipes.Select(p => Mathf.Round(p.position.y)).Distinct().Count();
                    if (ys < 2)
                        return ValidationOutcome.Fail(
                            "İki boru da aynı yerde! Biri altta (negatif y), biri üstte olmalı — " +
                            "arada kuşun geçeceği boşluk kalsın.");

                    return ValidationOutcome.Pass(
                        "Boru çifti dimdik! Nesnelere isim vermeyi de öğrendin — birazdan " +
                        "bu isimler skor kapılarında hayat kurtaracak.");
                }
            },

            // ================================================== F4 — YÜRÜYEN BORULAR
            new Mission
            {
                Id = "fb_m4_yuruyen_borular",
                Title = "Yürüyen Borular",
                Description =
                    H("KONU") +
                    "<b>Büyük yetenek açılıyor: birden çok class!</b> Aynı dosyada ikinci bir " +
                    "MonoBehaviour tanımlayıp yarattığın nesneye takabilirsin:\n" +
                    CodeLine("pipe.AddComponent<noparse><PipeMover></noparse>();   // kendi bileşenin!") +
                    "\nBöylece her boru KENDİ hareketinden sorumlu olur — Unity'nin bileşen " +
                    "mimarisi tam olarak bu. Ekrandan çıkanı da temizlemek şart:\n" +
                    CodeLine("if (transform.position.x < -10f) Destroy(gameObject);") +
                    "\n\n" + H("GÖREVİN") +
                    "PipeMover class'ını doldur: borular sola yürüsün (saniyede ~3 birim), " +
                    "x &lt; -10 olunca kendini yok etsin. Boru dikme kodu hazır — sadece " +
                    "hareketi yaz!",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class PipeBuilder : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        // (önceki görevden hazır)\n" +
                    "        CreatePipe(-4f);\n" +
                    "        CreatePipe(6f);\n" +
                    "    }\n" +
                    "    \n" +
                    "    void CreatePipe(float y)\n" +
                    "    {\n" +
                    "        GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        pipe.name = \"Pipe\";\n" +
                    "        pipe.transform.localScale = new Vector3(1, 6, 1);\n" +
                    "        pipe.transform.position = new Vector3(8, y, 0);\n" +
                    "        pipe.AddComponent<PipeMover>();\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class PipeMover : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Sola yürü; x < -10 olunca kendini yok et\n" +
                    "        \n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class PipeBuilder : MonoBehaviour\n" +
                    "{\n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        CreatePipe(-4f);\n" +
                    "        CreatePipe(6f);\n" +
                    "    }\n" +
                    "    \n" +
                    "    void CreatePipe(float y)\n" +
                    "    {\n" +
                    "        GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        pipe.name = \"Pipe\";\n" +
                    "        pipe.transform.localScale = new Vector3(1, 6, 1);\n" +
                    "        pipe.transform.position = new Vector3(8, y, 0);\n" +
                    "        pipe.AddComponent<PipeMover>();\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class PipeMover : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        transform.Translate(Vector3.left * 3f * Time.deltaTime);\n" +
                    "        \n" +
                    "        if (transform.position.x < -10f)\n" +
                    "        {\n" +
                    "            Destroy(gameObject);\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                EntryType = "PipeBuilder",
                ObserveSeconds = 5f,
                ObserveMessage = "Borular yürüyor — Space ile aralarından uç!",
                XpReward = 120,
                SetupScene = CreateFlappingBird,
                PrepareRun = WakeBird,
                CleanupScene = CleanupFlappyObjects,
                Validate = ctx =>
                {
                    var pipes = FindByName("Pipe");
                    if (pipes.Count < 2)
                        return ValidationOutcome.Fail("Borular sahnede yok — PipeBuilder bozulmuş olabilir, Sıfırla.");

                    if (!pipes.Any(p => p.position.x < 7f))
                        return ValidationOutcome.Fail(
                            "Borular yerinden kıpırdamadı — PipeMover.Update içinde Translate ile " +
                            "sola yürüt (Time.deltaTime'ı unutma).");

                    if (!ctx.SourceCode.Contains("Destroy"))
                        return ValidationOutcome.Fail(
                            "Ekrandan çıkan boruyu Destroy(gameObject) ile temizle — yoksa " +
                            "sahne çöplüğe döner!");

                    return ValidationOutcome.Pass(
                        "Borular yürüyor! İki class yazdın ve birini diğerinin yarattığı nesneye " +
                        "taktın — Unity'nin bileşen mimarisini artık KULLANIYORSUN.");
                }
            },

            // ================================================== F5 — BORU FABRİKASI
            new Mission
            {
                Id = "fb_m5_boru_fabrikasi",
                Title = "Boru Fabrikası",
                Description =
                    H("KONU") +
                    "Tek boru çifti oyun yapmaz — <b>sürekli üretim</b> lazım. Oyunlardaki " +
                    "klasik zamanlayıcı deseni:\n" +
                    CodeLine("timer += Time.deltaTime;      // her kare biriktir") + "\n" +
                    CodeLine("if (timer >= 1.5f)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    timer = 0f;               // sıfırla") + "\n" +
                    CodeLine("    SpawnPipePair();          // üret!") + "\n" +
                    CodeLine("}") +
                    "\ntimer bir field olmalı — Update'ler arasında değerini korusun.\n\n" +
                    H("GÖREVİN") +
                    "Update'e zamanlayıcıyı kur: her 1,5 saniyede bir SpawnPipePair çağrılsın. " +
                    "Boru üretimi ve hareket hazır — fabrikayı sen çalıştır!",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class PipeFactory : MonoBehaviour\n" +
                    "{\n" +
                    "    float timer;\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // Zamanlayıcı: her 1.5 saniyede SpawnPipePair() çağır\n" +
                    "        \n" +
                    "    }\n" +
                    "    \n" +
                    "    void SpawnPipePair()\n" +
                    "    {\n" +
                    "        // (hazır) Alt + üst boru üret\n" +
                    "        CreatePipe(-4f);\n" +
                    "        CreatePipe(6f);\n" +
                    "    }\n" +
                    "    \n" +
                    "    void CreatePipe(float y)\n" +
                    "    {\n" +
                    "        GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        pipe.name = \"Pipe\";\n" +
                    "        pipe.transform.localScale = new Vector3(1, 6, 1);\n" +
                    "        pipe.transform.position = new Vector3(8, y, 0);\n" +
                    "        pipe.AddComponent<PipeMover>();\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class PipeMover : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        transform.Translate(Vector3.left * 3f * Time.deltaTime);\n" +
                    "        if (transform.position.x < -10f) Destroy(gameObject);\n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class PipeFactory : MonoBehaviour\n" +
                    "{\n" +
                    "    float timer;\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        timer += Time.deltaTime;\n" +
                    "        \n" +
                    "        if (timer >= 1.5f)\n" +
                    "        {\n" +
                    "            timer = 0f;\n" +
                    "            SpawnPipePair();\n" +
                    "        }\n" +
                    "    }\n" +
                    "    \n" +
                    "    void SpawnPipePair()\n" +
                    "    {\n" +
                    "        CreatePipe(-4f);\n" +
                    "        CreatePipe(6f);\n" +
                    "    }\n" +
                    "    \n" +
                    "    void CreatePipe(float y)\n" +
                    "    {\n" +
                    "        GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        pipe.name = \"Pipe\";\n" +
                    "        pipe.transform.localScale = new Vector3(1, 6, 1);\n" +
                    "        pipe.transform.position = new Vector3(8, y, 0);\n" +
                    "        pipe.AddComponent<PipeMover>();\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class PipeMover : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        transform.Translate(Vector3.left * 3f * Time.deltaTime);\n" +
                    "        if (transform.position.x < -10f) Destroy(gameObject);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                EntryType = "PipeFactory",
                ObserveSeconds = 6f,
                ObserveMessage = "Fabrika çalışıyor — Space ile borular arasında uç!",
                XpReward = 120,
                SetupScene = CreateFlappingBird,
                PrepareRun = WakeBird,
                CleanupScene = CleanupFlappyObjects,
                Validate = ctx =>
                {
                    var pipes = FindByName("Pipe");
                    if (pipes.Count < 4)
                        return ValidationOutcome.Fail(
                            $"5 saniyede yalnızca {pipes.Count} boru üretildi — en az 4 olmalı " +
                            "(2 dalga). Zamanlayıcıyı kontrol et: timer += Time.deltaTime.");

                    if (!ctx.SourceCode.Contains("timer"))
                        return ValidationOutcome.Fail("timer field'ını kullan — desen açıklamada.");

                    return ValidationOutcome.Pass(
                        "Fabrika tıkır tıkır! Zamanlayıcı deseni oyun programcılığının en çok " +
                        "kullanılan üç kalıbından biri — mermi, düşman dalgası, güç yenilenmesi... " +
                        "hepsi bu desenle üretilir.");
                }
            },

            // ================================================== F6 — ÇARPINCA BİTER
            new Mission
            {
                Id = "fb_m6_carpinca_biter",
                Title = "Çarpınca Biter",
                Description =
                    H("KONU") +
                    "Oyunlarda çarpışmayı fizik motoru algılar ve SANA haber verir — " +
                    "özel isimli bir metot yazarsan Unity onu otomatik çağırır:\n" +
                    CodeLine("void OnCollisionEnter(Collision collision)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    Debug.Log(\"Çarptın: \" + collision.gameObject.name);") + "\n" +
                    CodeLine("}") +
                    "\ncollision.gameObject = çarptığın nesne. Bu metodun adı ve imzası " +
                    "AYNEN böyle olmalı — Unity ismiyle tanır.\n\n" +
                    H("GÖREVİN") +
                    "Kuşa çarpışma tepkisi ekle: bir şeye çarpınca konsola <b>\"Çarptın!\"</b> " +
                    "yazsın ve kuş <b>kırmızıya</b> boyansın. Sağdan bir boru geliyor — " +
                    "kaçmaya çalışma, bilerek çarp!",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyBird : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "            rb.linearVelocity = Vector3.up * 7f;\n" +
                    "    }\n" +
                    "    \n" +
                    "    // Çarpışma metodunu buraya yaz\n" +
                    "    \n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyBird : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "            rb.linearVelocity = Vector3.up * 7f;\n" +
                    "    }\n" +
                    "    \n" +
                    "    void OnCollisionEnter(Collision collision)\n" +
                    "    {\n" +
                    "        Debug.Log(\"Çarptın!\");\n" +
                    "        GetComponent<Renderer>().material.color = Color.red;\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                EntryType = "FlappyBird",
                ObserveSeconds = 6f,
                ObserveMessage = "Boru geliyor — bilerek çarp, tepkiyi gör!",
                XpReward = 120,
                SetupScene = () => CreateBirdWithIncomingPipe(),
                PrepareRun = WakeBird,
                CleanupScene = CleanupFlappyObjects,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("OnCollisionEnter"))
                        return ValidationOutcome.Fail(
                            "OnCollisionEnter metodunu göremedim — adı ve imzası aynen " +
                            "açıklamadaki gibi olmalı (Unity ismiyle tanır).");

                    if (!ctx.ConsoleLines.Any(l => l.ToLowerInvariant().Contains("çarpt")))
                        return ValidationOutcome.Fail(
                            "Çarpışma mesajı görmedim — boruya değdin mi? (Kaçmana gerek yok, " +
                            "bilerek çarp!) Metodun içinde Debug.Log olduğundan emin ol.");

                    return ValidationOutcome.Pass(
                        "Çarpışma algılandı! Fizik motoru olayı yakaladı, senin metodun tepki verdi. " +
                        "Ölüm, hasar, iksir toplama — hepsinin temeli bu mekanizma.");
                }
            },

            // ================================================== F7 — SKOR KAPISI
            new Mission
            {
                Id = "fb_m7_skor_kapisi",
                Title = "Skor Kapısı",
                Description =
                    H("KONU") +
                    "Peki skoru nasıl sayacağız? Boruların arasına <b>görünmez kapılar</b> " +
                    "koyacağız. Sırrı: <b>trigger</b> — çarpışmaz, sadece \"içinden geçti\" " +
                    "sinyali verir:\n" +
                    CodeLine("void OnTriggerEnter(Collider other)") + "\n" +
                    CodeLine("{") + "\n" +
                    CodeLine("    if (other.gameObject.name == \"Gate\") { score++; }") + "\n" +
                    CodeLine("}") +
                    "\nCollision iter, Trigger geçirir — ikisi arasındaki fark bu.\n\n" +
                    H("GÖREVİN") +
                    "Kuşa OnTriggerEnter yaz: \"Gate\" isimli kapıdan geçince skor field'ı " +
                    "1 artsın ve konsola <b>\"Skor: X\"</b> yazılsın. Kapılar sağdan geliyor — " +
                    "içlerinden uç! <i>(Skor yazdığın anda ekranın üstünde dev puan olarak da belirir.)</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyBird : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    int score;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "            rb.linearVelocity = Vector3.up * 7f;\n" +
                    "    }\n" +
                    "    \n" +
                    "    // Kapıdan geçince skoru artır (OnTriggerEnter)\n" +
                    "    \n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyBird : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    int score;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "            rb.linearVelocity = Vector3.up * 7f;\n" +
                    "    }\n" +
                    "    \n" +
                    "    void OnTriggerEnter(Collider other)\n" +
                    "    {\n" +
                    "        if (other.gameObject.name == \"Gate\")\n" +
                    "        {\n" +
                    "            score++;\n" +
                    "            Debug.Log(\"Skor: \" + score);\n" +
                    "        }\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                EntryType = "FlappyBird",
                ObserveSeconds = 8f,
                ObserveMessage = "Yeşil kapıların içinden uç — skor topla!",
                XpReward = 130,
                SetupScene = () => CreateBirdWithGates(),
                PrepareRun = WakeBird,
                CleanupScene = CleanupFlappyObjects,
                Validate = ctx =>
                {
                    if (!ctx.SourceCode.Contains("OnTriggerEnter"))
                        return ValidationOutcome.Fail(
                            "OnTriggerEnter metodunu göremedim — trigger sinyalini o yakalar.");

                    if (!ctx.ConsoleLines.Any(l => l.Contains("Skor")))
                        return ValidationOutcome.Fail(
                            "Hiç skor görmedim — kapının İÇİNDEN geçtin mi? Space ile yüksekliği " +
                            "ayarla ve yeşil kapıya doğru uç.");

                    return ValidationOutcome.Pass(
                        "Skor sayacı canlı! Collision ve Trigger farkını artık biliyorsun — " +
                        "son görevde her şeyi birleştirip OYUNU bitiriyoruz.");
                }
            },

            // ================================================== F8 — FINAL
            new Mission
            {
                Id = "fb_m8_final",
                Title = "FINAL: Flappy Cube",
                Description =
                    H("BÜYÜK FİNAL") +
                    "Her parçayı ayrı ayrı yaptın: kanat, sınır, boru, fabrika, çarpışma, " +
                    "skor. Şimdi <b>hepsi tek oyunda</b> — iskelet hazır, 4 kritik boşluğu " +
                    "SEN dolduracaksın (TODO'ları ara!).\n\n" +
                    H("GÖREVİN") +
                    "1) Kanat çırpma  2) Fabrika zamanlayıcısı  3) Çarpışmada \"Oyun bitti!\" " +
                    "4) Kapıda skor  5) Oyun bittiyse <b>R tuşuyla yeniden başlat</b> " +
                    "(skoru sıfırla, kuşu başa taşı, rengini geri ver). " +
                    "Sonra Çalıştır ve <b>KENDİ OYUNUNU OYNA!</b>\n\n" +
                    H("BONUS YILDIZ") +
                    "<i>Tek turda 3+ skor yaparsan bonus yıldız senin. Kanat çırp, borulardan " +
                    "geç, rekoru zorla!</i>",
                StarterCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyGame : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    int score;\n" +
                    "    float timer;\n" +
                    "    bool gameOver;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        // TODO 5: gameOver iken R'ye basılırsa Restart() çağır\n" +
                    "        \n" +
                    "        if (gameOver) return;\n" +
                    "        \n" +
                    "        // TODO 1: Space'e basılınca kanat çırp\n" +
                    "        \n" +
                    "        // TODO 2: zamanlayıcı — her 1.5 saniyede SpawnPipePair()\n" +
                    "        \n" +
                    "    }\n" +
                    "    \n" +
                    "    void Restart()\n" +
                    "    {\n" +
                    "        // (hazır) Yeniden başlangıç durumu\n" +
                    "        gameOver = false;\n" +
                    "        score = 0;\n" +
                    "        transform.position = new Vector3(-4, 2, 0);\n" +
                    "        rb.linearVelocity = Vector3.zero;\n" +
                    "        GetComponent<Renderer>().material.color = new Color(0.95f, 0.82f, 0.3f);\n" +
                    "        Debug.Log(\"Skor: 0\");\n" +
                    "    }\n" +
                    "    \n" +
                    "    void OnCollisionEnter(Collision collision)\n" +
                    "    {\n" +
                    "        // TODO 3: gameOver = true yap, \"Oyun bitti! Skor: ...\" yazdır,\n" +
                    "        //         kuşu kırmızıya boya\n" +
                    "        \n" +
                    "    }\n" +
                    "    \n" +
                    "    void OnTriggerEnter(Collider other)\n" +
                    "    {\n" +
                    "        // TODO 4: \"Gate\" ise skoru artır ve \"Skor: X\" yazdır\n" +
                    "        \n" +
                    "    }\n" +
                    "    \n" +
                    "    // ---- Hazır fabrika parçaları ----\n" +
                    "    void SpawnPipePair()\n" +
                    "    {\n" +
                    "        float gapCenter = Random.Range(-1f, 3f);\n" +
                    "        CreatePipe(gapCenter - 5f);\n" +
                    "        CreatePipe(gapCenter + 5f);\n" +
                    "        CreateGate(gapCenter);\n" +
                    "    }\n" +
                    "    \n" +
                    "    void CreatePipe(float y)\n" +
                    "    {\n" +
                    "        GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        pipe.name = \"Pipe\";\n" +
                    "        pipe.transform.localScale = new Vector3(1, 6, 1);\n" +
                    "        pipe.transform.position = new Vector3(8, y, 0);\n" +
                    "        pipe.AddComponent<PipeMover>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void CreateGate(float y)\n" +
                    "    {\n" +
                    "        GameObject gate = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        gate.name = \"Gate\";\n" +
                    "        gate.transform.localScale = new Vector3(0.5f, 4, 1);\n" +
                    "        gate.transform.position = new Vector3(8, y, 0);\n" +
                    "        gate.GetComponent<Collider>().isTrigger = true;\n" +
                    "        gate.GetComponent<Renderer>().material.color = new Color(0.3f, 0.9f, 0.5f);\n" +
                    "        gate.AddComponent<PipeMover>();\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class PipeMover : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        transform.Translate(Vector3.left * 3f * Time.deltaTime);\n" +
                    "        if (transform.position.x < -10f) Destroy(gameObject);\n" +
                    "    }\n" +
                    "}\n",
                SolutionCode =
                    "using UnityEngine;\n\n" +
                    "public class FlappyGame : MonoBehaviour\n" +
                    "{\n" +
                    "    Rigidbody rb;\n" +
                    "    int score;\n" +
                    "    float timer;\n" +
                    "    bool gameOver;\n" +
                    "    \n" +
                    "    void Start()\n" +
                    "    {\n" +
                    "        rb = GetComponent<Rigidbody>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        if (gameOver && Input.GetKeyDown(KeyCode.R))\n" +
                    "            Restart();\n" +
                    "        \n" +
                    "        if (gameOver) return;\n" +
                    "        \n" +
                    "        if (Input.GetKeyDown(KeyCode.Space))\n" +
                    "            rb.linearVelocity = Vector3.up * 7f;\n" +
                    "        \n" +
                    "        timer += Time.deltaTime;\n" +
                    "        if (timer >= 1.5f)\n" +
                    "        {\n" +
                    "            timer = 0f;\n" +
                    "            SpawnPipePair();\n" +
                    "        }\n" +
                    "    }\n" +
                    "    \n" +
                    "    void Restart()\n" +
                    "    {\n" +
                    "        gameOver = false;\n" +
                    "        score = 0;\n" +
                    "        transform.position = new Vector3(-4, 2, 0);\n" +
                    "        rb.linearVelocity = Vector3.zero;\n" +
                    "        GetComponent<Renderer>().material.color = new Color(0.95f, 0.82f, 0.3f);\n" +
                    "        Debug.Log(\"Skor: 0\");\n" +
                    "    }\n" +
                    "    \n" +
                    "    void OnCollisionEnter(Collision collision)\n" +
                    "    {\n" +
                    "        gameOver = true;\n" +
                    "        Debug.Log(\"Oyun bitti! Skor: \" + score);\n" +
                    "        GetComponent<Renderer>().material.color = Color.red;\n" +
                    "    }\n" +
                    "    \n" +
                    "    void OnTriggerEnter(Collider other)\n" +
                    "    {\n" +
                    "        if (other.gameObject.name == \"Gate\")\n" +
                    "        {\n" +
                    "            score++;\n" +
                    "            Debug.Log(\"Skor: \" + score);\n" +
                    "        }\n" +
                    "    }\n" +
                    "    \n" +
                    "    void SpawnPipePair()\n" +
                    "    {\n" +
                    "        float gapCenter = Random.Range(-1f, 3f);\n" +
                    "        CreatePipe(gapCenter - 5f);\n" +
                    "        CreatePipe(gapCenter + 5f);\n" +
                    "        CreateGate(gapCenter);\n" +
                    "    }\n" +
                    "    \n" +
                    "    void CreatePipe(float y)\n" +
                    "    {\n" +
                    "        GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        pipe.name = \"Pipe\";\n" +
                    "        pipe.transform.localScale = new Vector3(1, 6, 1);\n" +
                    "        pipe.transform.position = new Vector3(8, y, 0);\n" +
                    "        pipe.AddComponent<PipeMover>();\n" +
                    "    }\n" +
                    "    \n" +
                    "    void CreateGate(float y)\n" +
                    "    {\n" +
                    "        GameObject gate = GameObject.CreatePrimitive(PrimitiveType.Cube);\n" +
                    "        gate.name = \"Gate\";\n" +
                    "        gate.transform.localScale = new Vector3(0.5f, 4, 1);\n" +
                    "        gate.transform.position = new Vector3(8, y, 0);\n" +
                    "        gate.GetComponent<Collider>().isTrigger = true;\n" +
                    "        gate.GetComponent<Renderer>().material.color = new Color(0.3f, 0.9f, 0.5f);\n" +
                    "        gate.AddComponent<PipeMover>();\n" +
                    "    }\n" +
                    "}\n\n" +
                    "public class PipeMover : MonoBehaviour\n" +
                    "{\n" +
                    "    void Update()\n" +
                    "    {\n" +
                    "        transform.Translate(Vector3.left * 3f * Time.deltaTime);\n" +
                    "        if (transform.position.x < -10f) Destroy(gameObject);\n" +
                    "    }\n" +
                    "}\n",
                Kind = MissionKind.SceneBehaviour,
                EntryType = "FlappyGame",
                ObserveSeconds = 18f,
                ObserveMessage = "KENDİ OYUNUN — Space ile uç, borulardan geç, skor yap!",
                XpReward = 250,
                SetupScene = () => CreateBird(),
                PrepareRun = WakeBird,
                CleanupScene = CleanupFlappyObjects,
                BonusCheck = ctx => ctx.ConsoleLines.Any(l => l.Contains("Skor: 3") || l.Contains("Skor: 4") ||
                                                              l.Contains("Skor: 5") || l.Contains("Skor: 6")),
                BonusHint = "tek turda 3+ skor yap (kapıların içinden geçmeye devam et).",
                Validate = ctx =>
                {
                    var src = ctx.SourceCode;
                    var missing = new List<string>();
                    if (!src.Contains("linearVelocity")) missing.Add("kanat çırpma (TODO 1)");
                    if (!src.Contains("timer")) missing.Add("zamanlayıcı (TODO 2)");
                    if (!src.Contains("gameOver = true")) missing.Add("oyun sonu (TODO 3)");
                    if (!src.Contains("score++")) missing.Add("skor (TODO 4)");
                    if (!src.Contains("KeyCode.R")) missing.Add("R ile yeniden başlatma (TODO 5)");

                    if (missing.Count > 0)
                        return ValidationOutcome.Fail("Eksik parçalar: " + string.Join(", ", missing));

                    if (!ctx.ConsoleLines.Any(l => l.Contains("Skor")))
                        return ValidationOutcome.Fail(
                            "Oyun kuruldu ama hiç skor yapamadın — bir kapıdan geçmeyi başar! " +
                            "(Space ile yüksekliği ayarla, yeşil kapılara nişan al.)");

                    return ValidationOutcome.Pass(
                        "OYUNUNU YAPTIN! Kanat, fabrika, çarpışma, skor — hepsi senin kodun. " +
                        "Bu artık bir görev değil, gerçek bir Flappy prototipi. İlk oyununu " +
                        "bitiren birine söylenecek tek şey var: hoş geldin, oyun geliştirici!");
                }
            },
        };

        // ------------------------------------------------------------ kurulum yardımcıları

        private static GameObject CreateBird()
        {
            var bird = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bird.name = "Bird";
            bird.transform.position = new Vector3(-4f, 2f, 0f);
            bird.transform.localScale = Vector3.one * 0.8f;
            bird.GetComponent<Renderer>().material.color = new Color(0.95f, 0.82f, 0.3f);

            var rb = bird.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezePositionX |
                             RigidbodyConstraints.FreezePositionZ |
                             RigidbodyConstraints.FreezeRotation;

            // Oyuncu kod yazarken kuş UYKUDA bekler (yerçekimi onu götürmesin);
            // Çalıştır'a basılınca PrepareRun uyandırır.
            rb.isKinematic = true;
            return bird;
        }

        /// <summary>Boru görevleri için: kuş + hazır kanat (Space) — ders borularda, keyif tam.</summary>
        private static GameObject CreateFlappingBird()
        {
            var bird = CreateBird();
            bird.AddComponent<BirdFlapper>();
            return bird;
        }

        /// <summary>Çalıştır anında kuşun fiziğini uyandırır.</summary>
        private static void WakeBird(GameObject bird)
        {
            if (bird == null) return;
            var rb = bird.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;
        }

        /// <summary>Çarpışma görevi: sağdan kuşun hizasına gelen boru.</summary>
        private static GameObject CreateBirdWithIncomingPipe()
        {
            var bird = CreateBird();

            var pipe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pipe.name = "Pipe";
            pipe.transform.localScale = new Vector3(1f, 10f, 1f);
            pipe.transform.position = new Vector3(5f, 2f, 0f);
            pipe.AddComponent<PillarDrift>().Speed = 3f;
            return bird;
        }

        /// <summary>Skor görevi: sağdan gelen yeşil trigger kapıları.</summary>
        private static GameObject CreateBirdWithGates()
        {
            var bird = CreateBird();

            for (var i = 0; i < 3; i++)
            {
                var gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                gate.name = "Gate";
                gate.transform.localScale = new Vector3(0.5f, 5f, 1f);
                gate.transform.position = new Vector3(6f + i * 7f, 1.5f, 0f);
                gate.GetComponent<Collider>().isTrigger = true;
                gate.GetComponent<Renderer>().material.color = new Color(0.3f, 0.9f, 0.5f);
                gate.AddComponent<PillarDrift>().Speed = 3f;
            }
            return bird;
        }

        private static List<Transform> FindByName(string name)
        {
            return Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                .Where(t => t.name == name)
                .ToList();
        }

        private static void CleanupFlappyObjects()
        {
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                if (t != null && (t.name == "Pipe" || t.name == "Gate"))
                    Object.Destroy(t.gameObject);
        }
    }
}
