using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public class PrefabTools
    {
        public static string PrefabListGroups()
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
            var dto = new PrefabGroupInfo() { groups = groups };
            return JsonUtility.ToJson(dto, true);
        }
        
        public static string PrefabList(string pathFilter, string variantFilter, int page, int pageSize)
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var items = new List<PrefabInfoDto>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (!CommonTools.IsNullOrWhite(pathFilter) && !p.Replace('\\', '/').Contains(pathFilter)) continue;
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                bool isVar = PrefabUtility.GetPrefabAssetType(go) == PrefabAssetType.Variant;
                if (!CommonTools.IsNullOrWhite(variantFilter))
                {
                    var wantVar = variantFilter.Equals("true", StringComparison.OrdinalIgnoreCase);
                    if (wantVar != isVar) continue;
                }
                items.Add(new PrefabInfoDto { name = go != null ? go.name : Path.GetFileNameWithoutExtension(p), path = p, isVariant = isVar });
            }

            var total = items.Count;
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);
            var pageItems = items.OrderBy(i => i.path).Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var dto = new PrefabListInfo() { page = page, pageSize = pageSize, total = total, items = pageItems };
            return JsonUtility.ToJson(dto, true);
        }
        
        public static string PrefabDescribe(string path, int maxDepth)
        {
            if (CommonTools.IsNullOrWhite(path))
                return JsonUtility.ToJson(new { error = "Missing 'path'" });

            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null)
                return JsonUtility.ToJson(new { error = $"Prefab not found: {path}" });

            var dto = new PrefabDescribeInfo() { path = path, root = BuildNode(go, 0, Math.Max(1, maxDepth)) };
            return JsonUtility.ToJson(dto, true);
        }
        
        public static string PrefabListComponents()
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var map = new Dictionary<string, int>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go == null) continue;
                foreach (var c in go.GetComponentsInChildren<Component>(true))
                {
                    if (c == null) continue;
                    var tn = c.GetType().FullName;
                    if (!map.ContainsKey(tn)) map[tn] = 0;
                    map[tn]++;
                }
            }
            var list = map.Select(kv => new ComponentCountDto { type = kv.Key, count = kv.Value })
                .OrderByDescending(x => x.count).ThenBy(x => x.type).ToList();
            var dto = new ComponentListInfo() { components = list };
            return JsonUtility.ToJson(dto, true);
        }
        
        private static PrefabNodeDto BuildNode(GameObject go, int depth, int maxDepth)
        {
            var node = new PrefabNodeDto
            {
                name = go.name,
                components = go.GetComponents<Component>().Where(c => c != null)
                    .Select(c => new NodeComponentDto { type = c.GetType().FullName })
                    .ToList(),
                children = new List<PrefabNodeDto>()
            };

            if (depth < maxDepth)
            {
                foreach (Transform child in go.transform)
                {
                    node.children.Add(BuildNode(child.gameObject, depth + 1, maxDepth));
                }
            }

            return node;
        }
        
        public static string PrefabListScriptReferences()
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var map = new Dictionary<string, (int count, List<string> examples)>();

            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go == null) continue;
                foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (mb == null) continue;
                    var tn = mb.GetType().FullName;
                    if (!map.ContainsKey(tn)) map[tn] = (0, new List<string>());
                    var val = map[tn];
                    val.count++;
                    if (val.examples.Count < 5) val.examples.Add(p);
                    map[tn] = val;
                }
            }

            var list = map.Select(kv => new ScriptUsageDto() { type = kv.Key, count = kv.Value.count, examples = kv.Value.examples })
                .OrderByDescending(x => x.count).ThenBy(x => x.type).ToList();
            var dto = new PrefabUsageInfo { scripts = list };
            return JsonUtility.ToJson(dto, true);
        }
    }
}