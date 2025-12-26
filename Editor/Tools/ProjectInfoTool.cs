#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MCP.Editor.Tools
{
    public static class ProjectInfoTool
    {
        [System.Serializable]
        private class ProjectInfoDto
        {
            public string unityVersion;
            public string productName;
            public string companyName;
            public string platform;
            public string colorSpace;
            public string renderPipeline;
        }

        public static string Describe()
        {
            var dto = new ProjectInfoDto
            {
                unityVersion = Application.unityVersion,
                productName = PlayerSettings.productName,
                companyName = PlayerSettings.companyName,
                platform = EditorUserBuildSettings.activeBuildTarget.ToString(),
                colorSpace = PlayerSettings.colorSpace.ToString(),
                renderPipeline = GraphicsSettings.currentRenderPipeline != null
                    ? GraphicsSettings.currentRenderPipeline.GetType().Name
                    : "Built-in"
            };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif