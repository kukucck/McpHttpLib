#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public static class PrefabLister
    {
        [Serializable]
        private class PrefabInfoDto { public string name; public string path; public bool isVariant; }
        [Serializable]
        private class PrefabListDto { public int page; public int pageSize; public int total; public List<PrefabInfoDto> items; }

        public static string List(string pathFilter, string variantFilter, int page, int pageSize)
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var items = new List<PrefabInfoDto>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (!string.IsNullOrWhiteSpace(pathFilter) && !p.Replace('\\', '/').Contains(pathFilter)) continue;
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                bool isVar = PrefabUtility.GetPrefabAssetType(go) == PrefabAssetType.Variant;
                if (!string.IsNullOrWhiteSpace(variantFilter))
                {
                    var wantVar = variantFilter.Equals("true", StringComparison.OrdinalIgnoreCase);
                    if (wantVar != isVar) continue;
                }
                items.Add(new PrefabInfoDto { name = go != null ? go.name : System.IO.Path.GetFileNameWithoutExtension(p), path = p, isVariant = isVar });
            }
            var total = items.Count;
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);
            var pageItems = items.OrderBy(i => i.path).Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var dto = new PrefabListDto { page = page, pageSize = pageSize, total = total, items = pageItems };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif