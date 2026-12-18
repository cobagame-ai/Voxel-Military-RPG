#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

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
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateScene(string sceneName)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = sceneName;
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
            EditorSceneManager.SaveScene(scene, $"Assets/Scenes/{sceneName}.unity");
        }
    }
}
#endif