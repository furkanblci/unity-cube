using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace UnityLearn.Editor
{
    /// <summary>
    /// Tek tıkla Windows build'i: sahneyi build listesine ekler, Roslyn'in
    /// çalışması için Mono backend'i garantiler, test dostu pencere ayarlarını
    /// yapar ve Builds/ klasörüne çıktı alır.
    /// </summary>
    public static class BuildMenu
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
        private const string OutputPath = "Builds/UnityLearn-Windows/Unity Learn.exe";

        [MenuItem("Unity Learn/Windows Build Al")]
        public static void BuildWindows()
        {
            if (!File.Exists(ScenePath))
            {
                EditorUtility.DisplayDialog("Sahne yok",
                    "Önce menüden 'Unity Learn > Oyun Sahnesini Oluştur' çalıştır.", "Tamam");
                return;
            }

            // Roslyn (çalışma zamanı C# derleme) yalnızca Mono backend'de çalışır —
            // IL2CPP'ye asla geçilmemeli.
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);

            // Test dostu pencere: tam ekran yerine yeniden boyutlanabilir pencere.
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.resizableWindow = true;

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };

            var report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"BUILD TAMAM: {report.summary.outputPath} " +
                          $"({report.summary.totalSize / (1024 * 1024)} MB, " +
                          $"{report.summary.totalTime.TotalSeconds:F0} sn)");
                EditorUtility.RevealInFinder(report.summary.outputPath);
            }
            else
            {
                Debug.LogError($"BUILD BAŞARISIZ ({report.summary.result}) — Console'daki hatalara bak.");
            }
        }
    }
}
