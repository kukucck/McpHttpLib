#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public static class PrefabScriptReferenceLister
    {
        [Serializable]
        private class ScriptUsageDto { public string type; public int count; public List<string> examples; }
        [Serializable]
        private class ScriptUsageWrapper { public List<ScriptUsageDto> scripts; }

        public static string ListScriptReferences()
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
            var list = map.Select(kv => new ScriptUsageDto { type = kv.Key, count = kv.Value.count, examples = kv.Value.examples })
                .OrderByDescending(x => x.count).ThenBy(x => x.type).ToList();
            var dto = new ScriptUsageWrapper { scripts = list };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif