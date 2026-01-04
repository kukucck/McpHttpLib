using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public class SOTools
    {
        public static string DataListScriptableObjects()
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
            var dto = new SOTypesInfo { types = list };
            return JsonUtility.ToJson(dto, true);
        }
        
        public static string DataDescribeScriptableObject(string typeName)
        {
            if (CommonTools.IsNullOrWhite(typeName))
                return JsonUtility.ToJson(new { error = "Missing 'type'" });

            var t = CommonTools.FindType(typeName);
            if (t == null || !typeof(ScriptableObject).IsAssignableFrom(t))
                return JsonUtility.ToJson(new { error = $"ScriptableObject type not found: {typeName}" });

            var fields = t.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Select(f => new ScriptableFieldDto { name = f.Name, type = f.FieldType.FullName })
                .ToList();

            // Count assets
            var guids = AssetDatabase.FindAssets("t:ScriptableObject");
            int count = 0;
            var examples = new List<string>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var obj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(p);
                if (obj == null) continue;
                if (obj.GetType() == t)
                {
                    count++;
                    if (examples.Count < 5) examples.Add(p);
                }
            }
            
            

            var dto = new ScriptableDescribeDto
            {
                type = t.FullName,
                assetCount = count,
                sampleAssets = examples,
                publicFields = fields
            };
            // dto.nextSuggestions = dto.GetNextSuggestion();

            return JsonUtility.ToJson(dto, true);
        }
    }
}