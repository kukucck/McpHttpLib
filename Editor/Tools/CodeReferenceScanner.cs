#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using MCP.Editor.Tools;

namespace MCP.Editor.Tools
{
    public static class CodeReferenceScanner
    {
        [Serializable]
        private class TypeReferenceDto { public string type; public int count; }
        [Serializable]
        private class TypeReferencesWrapper { public string sourceType; public List<TypeReferenceDto> references; }

        public static string ListReferences(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return JsonUtility.ToJson(new { error = "Missing 'type'" });

            var t = ReflectionUtils.FindType(typeName);
            if (t == null)
                return JsonUtility.ToJson(new { error = $"Type not found: {typeName}" });

            var map = new Dictionary<string, int>();

            foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                AddRef(map, f.FieldType);
            }
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                try { AddRef(map, p.PropertyType); } catch { }
            }

            var list = map.Select(kv => new TypeReferenceDto { type = kv.Key, count = kv.Value })
                .OrderByDescending(x => x.count).ToList();
            var dto = new TypeReferencesWrapper { sourceType = t.FullName, references = list };
            return JsonUtility.ToJson(dto, true);
        }

        private static void AddRef(Dictionary<string, int> map, Type ft)
        {
            if (ft == null) return;
            var name = ft.FullName;
            if (string.IsNullOrEmpty(name)) name = ft.Name;
            if (!map.ContainsKey(name)) map[name] = 0;
            map[name]++;
        }
    }
}
#endif