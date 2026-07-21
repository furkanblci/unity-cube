using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityLearn.CodeRunner;

namespace UnityLearn.Editor
{
    /// <summary>
    /// CodeRunner çekirdeğinin uçtan uca doğrulaması.
    /// Menü: Unity Learn > Roslyn Smoke Test
    /// </summary>
    public static class RoslynSmokeTest
    {
        [MenuItem("Unity Learn/Roslyn Smoke Test")]
        public static void Run()
        {
            int passed = 0, failed = 0;

            void Check(string name, bool condition, string detail = "")
            {
                if (condition) { passed++; Debug.Log($"<color=#4CAF50>[OK] {name}</color> {detail}"); }
                else { failed++; Debug.LogError($"[HATA] {name} {detail}"); }
            }

            // ---- Test 1: Geçerli kod derlenir ve çalışır (döngü koruması kodu bozmamalı)
            var r1 = CompileService.Compile(@"
public static class Hesap
{
    public static int TopluCarp(int a, int b)
    {
        int toplam = 0;
        for (int i = 0; i < b; i++)
        {
            toplam += a;
        }
        return toplam;
    }
}");
            Check("Derleme başarılı", r1.Success,
                r1.Success ? "" : string.Join(" | ", r1.Errors.Select(e => e.Message).Concat(r1.SecurityViolations.Select(v => v.Message))));

            if (r1.Success)
            {
                var exec = StudentCodeExecutor.InvokeStatic(r1.Assembly, "Hesap", "TopluCarp", 3, 4);
                Check("Çalıştırma sonucu doğru (3×4=12)", exec.Success && (int)exec.ReturnValue == 12,
                    exec.Success ? $"sonuç={exec.ReturnValue}" : exec.Error);
            }

            // ---- Test 2: Derleme hatası doğru satırla raporlanır
            var r2 = CompileService.Compile("public class Bozuk\n{\n    int x = \"metin\";\n}");
            var firstError = r2.Errors.FirstOrDefault();
            Check("Hata yakalama + satır numarası", !r2.Success && firstError.Line == 3,
                $"satır={firstError.Line}, mesaj={firstError.Message}");

            // ---- Test 3: Güvenlik taraması System.IO'yu engeller
            var r3 = CompileService.Compile("using System.IO;\npublic class Casus { void Oku() { } }");
            Check("Güvenlik: System.IO engellendi", !r3.Success && r3.SecurityViolations.Count > 0,
                r3.SecurityViolations.FirstOrDefault().Message);

            // ---- Test 4: Sonsuz döngü Guard tarafından kesilir
            var r4 = CompileService.Compile(@"
public static class Donguci
{
    public static void SonsuzDongu()
    {
        while (true) { }
    }
}");
            if (r4.Success)
            {
                var exec4 = StudentCodeExecutor.InvokeStatic(r4.Assembly, "Donguci", "SonsuzDongu");
                Check("Sonsuz döngü koruması", !exec4.Success && exec4.Error.Contains("döngü"), exec4.Error);
            }
            else Check("Sonsuz döngü koruması (derleme)", false, "kod derlenemedi");

            // ---- Test 5: UnityEngine API'si oyuncu kodundan kullanılabilir
            var r5 = CompileService.Compile(@"
using UnityEngine;

public static class VektorTest
{
    public static float Uzunluk()
    {
        Vector3 v = new Vector3(3f, 4f, 0f);
        return v.magnitude;
    }
}");
            if (r5.Success)
            {
                var exec5 = StudentCodeExecutor.InvokeStatic(r5.Assembly, "VektorTest", "Uzunluk");
                Check("UnityEngine erişimi (Vector3.magnitude=5)", exec5.Success && Mathf.Approximately((float)exec5.ReturnValue, 5f),
                    exec5.Success ? $"sonuç={exec5.ReturnValue}" : exec5.Error);
            }
            else Check("UnityEngine erişimi (derleme)", false,
                string.Join(" | ", r5.Errors.Select(e => e.Message).Concat(r5.SecurityViolations.Select(v => v.Message))));

            // ---- Özet
            if (failed == 0)
                Debug.Log($"<b><color=#4CAF50>SMOKE TEST TAMAM: {passed}/{passed} geçti. CodeRunner çekirdeği hazır!</color></b>");
            else
                Debug.LogError($"SMOKE TEST: {passed} geçti, {failed} BAŞARISIZ.");
        }
    }
}
