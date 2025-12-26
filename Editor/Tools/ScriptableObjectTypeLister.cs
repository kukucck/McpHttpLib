#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public static class ScriptableObjectTypeLister
    {
        [Serializable]
        private class ScriptableTypeCountDto { public string type; public int count; }
        [Serializable]
        private class ScriptableTypesWrapper { public List<ScriptableTypeCountDto> types; }

        public static string List()
        {
            var guids = AssetDatabase.FindAssets("t:ScriptableObject");
            var map = new Dictionary<string, int>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var obj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(p);
                if (obj == null) continue;
                var tn = obj.GetType().FullName;
                if (!map.ContainsKey(tn)) map[tn] = 0;
                map[tn]++;
            }
            var list = map.Select(kv => new ScriptableTypeCountDto { type = kv.Key, count = kv.Value })
                .OrderByDescending(x => x.count).ThenBy(x => x.type).ToList();
            var dto = new ScriptableTypesWrapper { types = list };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif