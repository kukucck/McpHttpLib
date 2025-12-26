#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using MCP.Editor.Tools;

namespace MCP.Editor.Tools
{
    public static class ScriptableObjectDescriber
    {
        [Serializable]
        private class ScriptableFieldDto { public string name; public string type; }
        [Serializable]
        private class ScriptableDescribeDto { public string type; public int assetCount; public List<string> sampleAssets; public List<ScriptableFieldDto> publicFields; }

        public static string Describe(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return JsonUtility.ToJson(new { error = "Missing 'type'" });

            var t = ReflectionUtils.FindType(typeName);
            if (t == null || !typeof(ScriptableObject).IsAssignableFrom(t))
                return JsonUtility.ToJson(new { error = $"ScriptableObject type not found: {typeName}" });

            var fields = t.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Select(f => new ScriptableFieldDto { name = f.Name, type = f.FieldType.FullName })
                .ToList();

            var guids = AssetDatabase.FindAssets("t:ScriptableObject");
            int count = 0; var examples = new List<string>();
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

            var dto = new ScriptableDescribeDto { type = t.FullName, assetCount = count, sampleAssets = examples, publicFields = fields };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif