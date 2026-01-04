using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public class CodeTools
    {
        public static string ListTypeReferences(string typeName)
        {
            if (CommonTools.IsNullOrWhite(typeName))
                return JsonUtility.ToJson(new { error = "Missing 'type'" });

            var t = CommonTools.FindType(typeName);
            if (t == null)
                return JsonUtility.ToJson(new { error = $"Type not found: {typeName}" });

            var map = new Dictionary<string, int>();

            foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                var ft = f.FieldType;
                AddRef(map, ft);
            }

            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                try { AddRef(map, p.PropertyType); } catch { }
            }

            var list = map.Select(kv => new TypeReferenceDto { type = kv.Key, count = kv.Value }).OrderByDescending(x => x.count).ToList();
            var dto = new TypeReferenceInfo { sourceType = t.FullName, references = list };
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