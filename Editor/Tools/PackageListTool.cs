#if UNITY_EDITOR
using System.IO;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public static class PackageListTool
    {
        public static string List()
        {
            var manifestPath = System.IO.Path.Combine(Application.dataPath, "../Packages/manifest.json");
            if (!File.Exists(manifestPath))
                return "{}";
            
            string info = File.ReadAllText(manifestPath);
            var dto = new PackageListInfo
            {
                packageListInfo = info
            };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif