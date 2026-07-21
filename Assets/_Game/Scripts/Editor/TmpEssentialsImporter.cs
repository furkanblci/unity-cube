using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace UnityLearn.Editor
{
    /// <summary>
    /// TMP Essential Resources (TMP Settings + varsayılan font) projede yoksa
    /// uGUI paketinden sessizce import eder. TMP bileşenleri bu kaynaklar
    /// olmadan NullReferenceException fırlatıyor.
    /// </summary>
    public static class TmpEssentialsImporter
    {
        private const string PackageRelativePath =
            "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";

        [InitializeOnLoadMethod]
        private static void AutoImport()
        {
            EditorApplication.delayCall += () => EnsureImported(false);
        }

        [MenuItem("Unity Learn/TMP Essentials Kontrolü")]
        public static void ManualCheck() => EnsureImported(true);

        private static void EnsureImported(bool verbose)
        {
            if (TMP_Settings.instance != null)
            {
                if (verbose) Debug.Log("TMP Essentials zaten kurulu.");
                return;
            }

            var fullPath = Path.GetFullPath(PackageRelativePath);
            if (!File.Exists(fullPath))
            {
                Debug.LogError($"TMP Essentials paketi bulunamadı: {fullPath}");
                return;
            }

            AssetDatabase.ImportPackage(fullPath, false);
            Debug.Log("TMP Essential Resources import edildi (TMP Settings + varsayılan font).");
        }
    }
}
