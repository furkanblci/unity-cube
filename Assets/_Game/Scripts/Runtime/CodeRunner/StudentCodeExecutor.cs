using System;
using System.Linq;
using System.Reflection;

namespace UnityLearn.CodeRunner
{
    /// <summary>
    /// Derlenmiş oyuncu kodunu güvenli biçimde çalıştırır: Guard bütçesini
    /// başlatır, istisnaları yakalayıp oyuncuya anlaşılır mesaja çevirir.
    /// </summary>
    public static class StudentCodeExecutor
    {
        /// <summary>Assembly içinde adı verilen statik metodu bulup çalıştırır.</summary>
        public static ExecutionResult InvokeStatic(Assembly assembly, string typeName, string methodName, params object[] args)
        {
            var type = assembly.GetTypes().FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);
            if (type == null)
                return ExecutionResult.Fail($"'{typeName}' adında bir sınıf bulunamadı. Sınıf adını kontrol et.");

            var method = type.GetMethod(methodName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (method == null)
                return ExecutionResult.Fail($"'{typeName}' içinde '{methodName}' adında statik bir metot bulunamadı.");

            return Run(() => method.Invoke(null, args));
        }

        /// <summary>Verilen çağrıyı Guard bütçesi altında çalıştırır.</summary>
        public static ExecutionResult Run(Func<object> action)
        {
            Guard.BeginRun();
            try
            {
                var value = action();
                return ExecutionResult.Ok(value);
            }
            catch (TargetInvocationException tie) when (tie.InnerException != null)
            {
                return FromException(tie.InnerException);
            }
            catch (Exception ex)
            {
                return FromException(ex);
            }
            finally
            {
                Guard.EndRun();
            }
        }

        private static ExecutionResult FromException(Exception ex)
        {
            if (ex is GuardException)
                return ExecutionResult.Fail(ex.Message);

            // Çalışma zamanı hatasını oyuncu diline çevir; teknik detay da eklenir.
            return ExecutionResult.Fail($"Kod çalışırken hata oluştu: {ex.GetType().Name} — {ex.Message}");
        }
    }

    public struct ExecutionResult
    {
        public bool Success;
        public object ReturnValue;
        public string Error;

        public static ExecutionResult Ok(object value) =>
            new ExecutionResult { Success = true, ReturnValue = value };

        public static ExecutionResult Fail(string error) =>
            new ExecutionResult { Success = false, Error = error };
    }
}
