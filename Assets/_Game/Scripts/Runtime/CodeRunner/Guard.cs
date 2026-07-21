using System;
using System.Diagnostics;

namespace UnityLearn.CodeRunner
{
    /// <summary>
    /// Oyuncu koduna derleme sırasında enjekte edilen döngü koruması.
    /// Her döngü adımında Step() çağrılır; iterasyon veya süre bütçesi
    /// aşılırsa GuardException fırlatarak sonsuz döngüleri keser.
    /// </summary>
    public static class Guard
    {
        private const long MaxSteps = 5_000_000;
        private const long MaxMilliseconds = 2000;

        private static long _steps;
        private static readonly Stopwatch Watch = new Stopwatch();

        /// <summary>Oyuncu kodu çalıştırılmadan hemen önce çağrılır.</summary>
        public static void BeginRun()
        {
            _steps = 0;
            Watch.Restart();
        }

        /// <summary>Oyuncu kodu tamamlandığında çağrılır.</summary>
        public static void EndRun()
        {
            Watch.Stop();
        }

        public static void Step()
        {
            _steps++;
            if (_steps > MaxSteps)
                throw new GuardException(
                    "Kod çok uzun süre döngüde kaldı. Sonsuz döngü olabilir — döngünün bitiş koşulunu kontrol et.");

            // Stopwatch sorgusu pahalı olduğu için seyrek kontrol edilir.
            if ((_steps & 0xFFF) == 0 && Watch.ElapsedMilliseconds > MaxMilliseconds)
                throw new GuardException(
                    "Kod zaman sınırını aştı (2 saniye). Döngülerini gözden geçir.");
        }
    }

    /// <summary>Döngü koruması devreye girdiğinde fırlatılır.</summary>
    public class GuardException : Exception
    {
        public GuardException(string message) : base(message) { }
    }
}
