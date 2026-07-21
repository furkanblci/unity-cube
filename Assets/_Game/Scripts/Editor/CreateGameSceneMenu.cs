using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityLearn.UI;

namespace UnityLearn.Editor
{
    public static class CreateGameSceneMenu
    {
        private const string ScenePath = "Assets/_Game/Scenes/Game.unity";

        [MenuItem("Unity Learn/Oyun Sahnesini Oluştur")]
        public static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<GameBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"Oyun sahnesi oluşturuldu: {ScenePath} — Play'e basınca oyun arayüzü kurulacak.");
        }
    }
}
