#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MCP.Editor.Tools
{
    public static class ProjectInfoTool
    {
        public static string Describe()
        {
            var dto = new ProjectInfo
            {
                unityVersion = Application.unityVersion,
                productName = PlayerSettings.productName,
                companyName = PlayerSettings.companyName,
                platform = EditorUserBuildSettings.activeBuildTarget.ToString(),
                colorSpace = PlayerSettings.colorSpace.ToString(),
                renderPipeline = GraphicsSettings.currentRenderPipeline != null
                    ? GraphicsSettings.currentRenderPipeline.GetType().Name
                    : "Built-in",
            };
            dto.nextSuggestions = dto.GetNextSuggestion();
            return JsonUtility.ToJson(dto, true);
        }
        
    }
}
#endif