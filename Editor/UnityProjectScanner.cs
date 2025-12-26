#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MCP.Editor
{
    [Serializable]
    public class ProjectInfoDto
    {
        public string unityVersion;
        public string productName;
        public string companyName;
        public string platform;
        public string colorSpace;
        public string renderPipeline;
    }
    
    public static class UnityProjectScanner
    {
        public static string Handle(string path, HttpListenerRequest request)
        {
            switch (path)
            {
                case "list_assets":
                    return ListAssets();

                case "project_info":
                    return ProjectInfo();

                case "list_packages":
                    return ListPackages();

                default:
                    return JsonUtility.ToJson(new
                    {
                        error = "Unknown MCP endpoint",
                        path = path
                    });
            }
        }

        private static string ListAssets()
        {
            var guids = AssetDatabase.FindAssets("");
            var list = new List<AssetInfo>();

            foreach (var guid in guids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var type = AssetDatabase.GetMainAssetTypeAtPath(assetPath);

                list.Add(new AssetInfo
                {
                    guid = guid,
                    path = assetPath,
                    type = type != null ? type.Name : "Unknown"
                });
            }

            return JsonUtility.ToJson(new AssetList { assets = list }, true);
        }

        private static string ProjectInfo()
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

        private static string ListPackages()
        {
            var manifestPath = Path.Combine(Application.dataPath, "../Packages/manifest.json");
            if (!File.Exists(manifestPath))
                return "{}";

            return File.ReadAllText(manifestPath);
        }

        [System.Serializable]
        private class AssetInfo
        {
            public string guid;
            public string path;
            public string type;
        }

        [System.Serializable]
        private class AssetList
        {
            public List<AssetInfo> assets;
        }
    }
}
#endif
