#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public static class PrefabComponentLister
    {
        [Serializable]
        private class ComponentCountDto { public string type; public int count; }
        [Serializable]
        private class ComponentCountWrapper { public List<ComponentCountDto> components; }

        public static string ListComponents()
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
            var dto = new ComponentCountWrapper { components = list };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif