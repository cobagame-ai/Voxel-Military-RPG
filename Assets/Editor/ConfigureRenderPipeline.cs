using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace VoxelMilitaryRPG.EditorTools
{
    public static class ConfigureRenderPipeline
    {
        public static void Apply()
        {
            const string assetPath = "Assets/Settings/VoxelMilitaryRPG_URP.asset";
            System.IO.Directory.CreateDirectory("Assets/Settings");
            AssetDatabase.Refresh();
            AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.DeleteAsset("Assets/Settings/VoxelMilitaryRPG_Renderer.asset");
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            renderer.name = "VoxelMilitaryRPG_Renderer";
            ResourceReloader.ReloadAllNullIn(renderer, "Packages/com.unity.render-pipelines.universal");
            AssetDatabase.CreateAsset(renderer, "Assets/Settings/VoxelMilitaryRPG_Renderer.asset");
            var pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.name = "VoxelMilitaryRPG_URP";
            AssetDatabase.CreateAsset(pipeline, assetPath);
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
            Debug.Log("VMR_RENDER_PIPELINE_CONFIGURED: " + pipeline.name + ", renderer=" + pipeline.scriptableRenderer.GetType().Name);
        }
    }
}
