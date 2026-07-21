using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityLearn.CodeRunner;
using UnityLearn.Localization;
using UnityLearn.Progression;

namespace UnityLearn.Missions
{
    /// <summary>
    /// Görev çalıştırma akışları. StaticMethod: derle → çağır → doğrula.
    /// SceneBehaviour: derle → MonoBehaviour'u hedefe tak → süre boyunca izle →
    /// doğrula (coroutine; GameBootstrap.StartCoroutine ile sürülür).
    /// </summary>
    public static class MissionRunner
    {
        public class RunReport
        {
            public bool Passed;
            public bool FirstCompletion;
            public int XpAwarded;
            /// <summary>Oyun içi konsola basılacak satırlar (zengin metin).</summary>
            public List<string> Lines = new List<string>();
            /// <summary>Editörde kırmızı işaretlenecek hatalı satır numaraları.</summary>
            public List<int> ErrorLines = new List<int>();
            /// <summary>Çalıştırma bağlamı (yıldız bonusu kontrolleri için).</summary>
            public MissionContext Context;
        }

        // ---------------------------------------------------------------- statik görevler

        public static RunReport Run(Mission mission, string sourceCode)
        {
            var report = new RunReport();
            var compile = CompileService.Compile(sourceCode);
            if (ReportCompileFailure(compile, report)) return report;

            var ctx = new MissionContext { Assembly = compile.Assembly, SourceCode = sourceCode };
            report.Context = ctx;

            Application.LogCallback capture = (condition, stackTrace, type) =>
            {
                if (type == LogType.Log) ctx.ConsoleLines.Add(condition);
            };

            Application.logMessageReceived += capture;
            try
            {
                ctx.Execution = StudentCodeExecutor.InvokeStatic(
                    compile.Assembly, mission.EntryType, mission.EntryMethod);
            }
            finally
            {
                Application.logMessageReceived -= capture;
            }

            EchoStudentOutput(ctx, report);

            if (!ctx.Execution.Success)
            {
                report.Lines.Add($"<color=#F44747>{Loc.Get("run.runtime_error")} {ctx.Execution.Error}</color>");
                return report;
            }

            FinishWithValidation(mission, ctx, report);
            return report;
        }

        // ---------------------------------------------------------------- sahne görevleri

        /// <summary>
        /// Oyuncu MonoBehaviour'unu hedef nesneye takar, ObserveSeconds boyunca
        /// kare kare örnekleyerek doğrular. Bileşen SÖKÜLMEZ: oyuncu durdurana
        /// kadar sahnede çalışmaya devam eder (onDone ile geri verilir).
        /// </summary>
        public static IEnumerator RunScene(Mission mission, string sourceCode, GameObject target,
            Action<RunReport, Component> onDone)
        {
            var report = new RunReport();

            if (target == null)
            {
                report.Lines.Add("<color=#F44747>Görev sahnesi kurulamadı — Sıfırla'ya basıp tekrar dene.</color>");
                onDone(report, null);
                yield break;
            }

            var compile = CompileService.Compile(sourceCode);
            if (ReportCompileFailure(compile, report))
            {
                onDone(report, null);
                yield break;
            }

            // Oyuncu birden çok class yazabilir (ör. yardımcı ObstacleMover);
            // hedefe takılacak ANA bileşen EntryType adıyla seçilir, yoksa ilki alınır.
            var allBehaviours = compile.Assembly.GetTypes()
                .Where(t => typeof(MonoBehaviour).IsAssignableFrom(t) && !t.IsAbstract)
                .ToList();
            var behaviourType = (!string.IsNullOrEmpty(mission.EntryType)
                                    ? allBehaviours.FirstOrDefault(t => t.Name == mission.EntryType)
                                    : null)
                                ?? allBehaviours.FirstOrDefault();
            if (behaviourType == null)
            {
                report.Lines.Add($"<color=#F44747>{Loc.Get("run.no_monobehaviour")}</color>");
                onDone(report, null);
                yield break;
            }

            var ctx = new MissionContext
            {
                Assembly = compile.Assembly,
                SourceCode = sourceCode,
                Target = target,
                InitialRotation = target.transform.rotation,
                InitialPosition = target.transform.position,
            };
            report.Context = ctx;

            var runtimeErrors = new List<string>();
            Application.LogCallback capture = (condition, stackTrace, type) =>
            {
                if (type == LogType.Log) ctx.ConsoleLines.Add(condition);
                else if (type == LogType.Exception || type == LogType.Error) runtimeErrors.Add(condition);
            };

            Application.logMessageReceived += capture;
            Guard.BeginRun(); // Awake/Start koruması; kare başına sıfırlamayı GameBootstrap yapar.
            var component = target.AddComponent(behaviourType);

            // Kare kare örnekleme: toplam dönüş/yer değiştirme birikir.
            // Dönüşte "mandal" tekniği şart: Quaternion.Angle ~0,3° altını 0'a
            // yuvarlar; yüksek FPS + Time.deltaTime'lı yavaş dönüşte kare başı
            // fark bu eşiğin altında kalır ve doğru kod "dönmedi" sanılırdı.
            // Referans, fark 1°'yi aşınca kayar — yavaşta hassas, hızlıda güncel.
            var elapsed = 0f;
            var referenceRotation = target.transform.rotation;
            var lastPosition = target.transform.position;
            var lastScale = target.transform.localScale;
            while (elapsed < mission.ObserveSeconds)
            {
                yield return null;
                if (target == null || runtimeErrors.Count > 0) break;

                elapsed += Time.deltaTime;

                var angle = Quaternion.Angle(referenceRotation, target.transform.rotation);
                if (angle > 1f)
                {
                    ctx.TotalRotation += angle;
                    referenceRotation = target.transform.rotation;
                }

                var position = target.transform.position;
                ctx.TotalMovement += Vector3.Distance(lastPosition, position);
                lastPosition = position;

                var scale = target.transform.localScale;
                ctx.TotalScaleChange += (scale - lastScale).magnitude;
                lastScale = scale;

                if (position.y > ctx.MaxY) ctx.MaxY = position.y;
            }

            // Eşiğin altında kalan son kırıntıyı da say (çok yavaş dönüşler).
            if (target != null)
                ctx.TotalRotation += Quaternion.Angle(referenceRotation, target.transform.rotation);

            Application.logMessageReceived -= capture;

            EchoStudentOutput(ctx, report);

            if (runtimeErrors.Count > 0)
            {
                if (component != null) UnityEngine.Object.Destroy(component);
                Guard.EndRun();
                var message = Simplify(runtimeErrors[0]);
                report.Lines.Add($"<color=#F44747>{Loc.Get("run.runtime_error")} {message}</color>");
                onDone(report, null);
                yield break;
            }

            FinishWithValidation(mission, ctx, report);
            onDone(report, component);
        }

        // ---------------------------------------------------------------- ortak parçalar

        /// <summary>Derleme/güvenlik hatalarını rapora yazar; hata varsa true döner.</summary>
        private static bool ReportCompileFailure(CompileResult compile, RunReport report)
        {
            if (compile.SecurityViolations.Count > 0)
            {
                report.Lines.Add($"<color=#F44747>{Loc.Get("run.security_blocked")}</color>");
                foreach (var v in compile.SecurityViolations)
                {
                    report.Lines.Add($"<color=#F44747>{v.Message}</color>");
                    report.ErrorLines.Add(v.Line);
                }
                return true;
            }

            if (!compile.Success)
            {
                report.Lines.Add($"<color=#F44747>{Loc.Get("run.compile_failed")}</color>");
                foreach (var e in compile.Errors)
                {
                    report.Lines.Add($"<color=#F44747>Satır {e.Line}: {e.Message} ({e.Id})</color>");
                    report.ErrorLines.Add(e.Line);
                }
                return true;
            }

            return false;
        }

        private static void EchoStudentOutput(MissionContext ctx, RunReport report)
        {
            // Konsol taşmasın: ilk 10 satır yeter (Update her karede loglayabilir).
            foreach (var line in ctx.ConsoleLines.Take(10))
                report.Lines.Add($"> {line}");
            if (ctx.ConsoleLines.Count > 10)
                report.Lines.Add($"<color=#808080>... ve {ctx.ConsoleLines.Count - 10} satır daha</color>");
        }

        private static void FinishWithValidation(Mission mission, MissionContext ctx, RunReport report)
        {
            var outcome = mission.Validate != null
                ? mission.Validate(ctx)
                : ValidationOutcome.Pass("");

            if (!outcome.Passed)
            {
                report.Lines.Add($"<color=#DCDCAA>{Loc.Get("run.try_again")}</color>");
                if (!string.IsNullOrEmpty(outcome.Feedback))
                    report.Lines.Add($"<color=#DCDCAA>{outcome.Feedback}</color>");
                return;
            }

            report.Passed = true;
            report.FirstCompletion = ProgressService.CompleteMission(mission.Id, mission.XpReward);
            report.XpAwarded = report.FirstCompletion ? mission.XpReward : 0;

            report.Lines.Add($"<color=#4CAF50><b>{Loc.Get("run.mission_complete")}</b></color>");
            if (!string.IsNullOrEmpty(outcome.Feedback))
                report.Lines.Add($"<color=#4CAF50>{outcome.Feedback}</color>");
            report.Lines.Add(report.FirstCompletion
                ? $"<color=#4CAF50>+{report.XpAwarded} XP</color>"
                : $"<color=#4CAF50>{Loc.Get("run.mission_already")}</color>");
        }

        /// <summary>Unity'nin exception logundaki sınıf adı önekini temizler.</summary>
        private static string Simplify(string exceptionLog)
        {
            // "UnityLearn.CodeRunner.GuardException: mesaj" → "mesaj"
            var idx = exceptionLog.IndexOf("Exception: ", StringComparison.Ordinal);
            return idx >= 0 ? exceptionLog.Substring(idx + "Exception: ".Length) : exceptionLog;
        }
    }
}
