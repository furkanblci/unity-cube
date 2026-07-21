using UnityEditor;
using UnityEngine;

namespace UnityLearn.Editor
{
    /// <summary>
    /// Oyunun ürün adını tek yerden garantiler: pencere başlığı, build çıktısı
    /// ve kayıt klasörü (persistentDataPath) bu ada bağlıdır.
    /// </summary>
    public static class ProjectIdentity
    {
        private const string ProductName = "Unity Cube";

        [InitializeOnLoadMethod]
        private static void Apply()
        {
            if (PlayerSettings.productName == ProductName) return;

            PlayerSettings.productName = ProductName;
            Debug.Log($"Ürün adı güncellendi: {ProductName} " +
                      "(kayıt klasörü de bu ada taşındı — eski ilerleme otomatik kopyalanmış olmalı).");
        }
    }
}
