#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using global::VoxelMilitaryRPG.Gameplay;

namespace VoxelMilitaryRPG.EditorTools
{
    public static class ProjectSceneSetup
    {
        [MenuItem("Voxel RPG/Generate Starter Scenes")]
        public static void GenerateStarterScenes()
        {
            CreateScene("Boot");
            CreateScene("Hangar");
            CreateScene("BaseOverview");
            CreateScene("Gameplay");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Boot.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Hangar.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/BaseOverview.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Gameplay.unity", true)
            };
            AssetDatabase.SaveAssets();
            EditorApplication.Exit(0);
        }

        private static void CreateScene(string sceneName)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = sceneName;
            if (sceneName == "Gameplay")
            {
                var root = new GameObject("GameplayBootstrap");
                root.AddComponent<GameplayBootstrap>();
            }
            if (sceneName == "BaseOverview")
            {
                var camera = Camera.main;
                if (camera != null) camera.gameObject.AddComponent<global::VoxelMilitaryRPG.Base.IsometricBaseCamera>();
                var baseRoot = new GameObject("BuildingRoot");
                baseRoot.AddComponent<global::VoxelMilitaryRPG.Base.BasePlacementController>();
                var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = "BaseGround";
                ground.transform.localScale = new Vector3(10f, 1f, 10f);
            }
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, $"Assets/Scenes/{sceneName}.unity");
        }
    }
}
#endif