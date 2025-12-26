#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public static class PrefabGroupLister
    {
        [Serializable]
        private class PrefabGroupDto { public string folder; public int count; }
        [Serializable]
        private class PrefabGroupsWrapper { public System.Collections.Generic.List<PrefabGroupDto> groups; }

        public static string ListGroups()
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var dir = Path.GetDirectoryName(p).Replace('\\', '/');
                if (string.IsNullOrEmpty(dir)) dir = "";
                if (!map.ContainsKey(dir)) map[dir] = 0;
                map[dir]++;
            }
            var groups = map.Select(kv => new PrefabGroupDto { folder = kv.Key, count = kv.Value })
                .OrderByDescending(x => x.count).ThenBy(x => x.folder).ToList();
            var dto = new PrefabGroupsWrapper { groups = groups };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif