using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace UnityLearn.CodeRunner
{
    /// <summary>
    /// Oyuncunun yazdığı C# kodunu Roslyn ile derleyen servis.
    /// Akış: parse → güvenlik taraması → hata kontrolü (orijinal satır numaralarıyla)
    /// → döngü koruması enjeksiyonu → emit → Assembly.Load.
    /// </summary>
    public static class CompileService
    {
        private static List<MetadataReference> _references;
        private static readonly object ReferenceLock = new object();
        private static int _assemblyCounter;

        // Oyuncu kodunun görebileceği assembly'ler. Güvenliğin ikinci hattı:
        // burada olmayan hiçbir API, kod içinden çağrılamaz.
        private static readonly HashSet<string> AllowedAssemblies = new HashSet<string>
        {
            "mscorlib", "netstandard", "System", "System.Core", "System.Runtime",
            "UnityEngine.CoreModule", "UnityEngine.PhysicsModule", "UnityEngine.Physics2DModule",
            "UnityEngine.AnimationModule", "UnityEngine.AudioModule", "UnityEngine.ParticleSystemModule",
            "UnityEngine.InputLegacyModule", "UnityEngine.UIModule", "UnityEngine.TextRenderingModule",
            "Unity.InputSystem",
            "UnityLearn.Runtime", // Guard çağrıları ve öğrenciye açık oyun API'si için
        };

        private static readonly CSharpParseOptions ParseOptions =
            new CSharpParseOptions(LanguageVersion.CSharp9);

        /// <summary>
        /// Kodu ÇALIŞTIRMADAN analiz eder: güvenlik ihlalleri + derleme tanıları.
        /// Unity API'sine dokunmaz; arka plan iş parçacığından çağrılabilir
        /// (editörde yazarken canlı hata denetimi için).
        /// </summary>
        public static List<CodeDiagnostic> Analyze(string sourceCode)
        {
            var list = new List<CodeDiagnostic>();
            var tree = CSharpSyntaxTree.ParseText(sourceCode, ParseOptions);

            foreach (var violation in SecurityScanner.Scan(tree))
            {
                list.Add(new CodeDiagnostic
                {
                    Line = violation.Line,
                    Column = 1,
                    Id = "GUVENLIK",
                    Message = violation.Message,
                    IsError = true,
                });
            }

            var compilation = CreateCompilation(tree);
            foreach (var diag in compilation.GetDiagnostics())
            {
                if (diag.Severity != DiagnosticSeverity.Error &&
                    diag.Severity != DiagnosticSeverity.Warning) continue;
                list.Add(ToDiagnostic(diag));
            }

            return list;
        }

        /// <summary>Referans önbelleğini ve Roslyn'in ilk-derleme maliyetini önceden ısıtır.</summary>
        public static void WarmUp()
        {
            Analyze("public class __Isinma { void M() { } }");
        }

        public static CompileResult Compile(string sourceCode)
        {
            var result = new CompileResult();

            var tree = CSharpSyntaxTree.ParseText(sourceCode, ParseOptions);

            // 1) Güvenlik taraması — tehlikeli API varsa derlemeye hiç girmiyoruz.
            var violations = SecurityScanner.Scan(tree);
            if (violations.Count > 0)
            {
                result.SecurityViolations = violations;
                return result;
            }

            // 2) Orijinal ağaç üzerinde tanı derlemesi: satır numaraları oyuncunun
            //    yazdığı kodla birebir eşleşsin diye hatalar bu aşamada toplanır.
            var diagnosticCompilation = CreateCompilation(tree);
            foreach (var diag in diagnosticCompilation.GetDiagnostics())
            {
                if (diag.Severity == DiagnosticSeverity.Hidden) continue;
                result.Diagnostics.Add(ToDiagnostic(diag));
            }

            if (result.Diagnostics.Any(d => d.IsError))
                return result;

            // 3) Döngü koruması enjekte edilmiş ağaçla asıl emit.
            var guardedRoot = new LoopGuardRewriter().Visit(tree.GetRoot());
            var guardedTree = CSharpSyntaxTree.Create(
                (Microsoft.CodeAnalysis.CSharp.Syntax.CompilationUnitSyntax)guardedRoot,
                ParseOptions);

            var emitCompilation = CreateCompilation(guardedTree);
            using (var ms = new MemoryStream())
            {
                var emitResult = emitCompilation.Emit(ms);
                if (!emitResult.Success)
                {
                    // Normalde buraya düşülmez (hatalar 2. adımda yakalanır);
                    // düşülürse enjeksiyon kaynaklı bir sorun var demektir.
                    foreach (var diag in emitResult.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error))
                        result.Diagnostics.Add(ToDiagnostic(diag));
                    return result;
                }

                result.Assembly = Assembly.Load(ms.ToArray());
                result.Success = true;
                return result;
            }
        }

        private static CSharpCompilation CreateCompilation(SyntaxTree tree)
        {
            return CSharpCompilation.Create(
                "StudentCode_" + System.Threading.Interlocked.Increment(ref _assemblyCounter),
                new[] { tree },
                GetReferences(),
                new CSharpCompilationOptions(
                    OutputKind.DynamicallyLinkedLibrary,
                    optimizationLevel: OptimizationLevel.Debug,
                    allowUnsafe: false,
                    deterministic: true));
        }

        private static List<MetadataReference> GetReferences()
        {
            // Canlı analiz arka plan iş parçacığından geldiği için kilitli kuruluyor.
            lock (ReferenceLock)
            {
                if (_references != null) return _references;

                var references = new List<MetadataReference>();
                foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (assembly.IsDynamic || string.IsNullOrEmpty(assembly.Location)) continue;
                    if (!AllowedAssemblies.Contains(assembly.GetName().Name)) continue;
                    references.Add(MetadataReference.CreateFromFile(assembly.Location));
                }
                _references = references;
                return _references;
            }
        }

        private static CodeDiagnostic ToDiagnostic(Diagnostic diag)
        {
            var pos = diag.Location.GetLineSpan().StartLinePosition;
            return new CodeDiagnostic
            {
                Line = pos.Line + 1,
                Column = pos.Character + 1,
                Id = diag.Id,
                Message = diag.GetMessage(),
                IsError = diag.Severity == DiagnosticSeverity.Error,
            };
        }
    }

    public class CompileResult
    {
        public bool Success;
        public Assembly Assembly;
        public List<CodeDiagnostic> Diagnostics = new List<CodeDiagnostic>();
        public List<SecurityViolation> SecurityViolations = new List<SecurityViolation>();

        public IEnumerable<CodeDiagnostic> Errors => Diagnostics.Where(d => d.IsError);
        public IEnumerable<CodeDiagnostic> Warnings => Diagnostics.Where(d => !d.IsError);
    }

    public struct CodeDiagnostic
    {
        public int Line;
        public int Column;
        public string Id;
        public string Message;
        public bool IsError;
    }
}
