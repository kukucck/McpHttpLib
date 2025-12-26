#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using MCP.Editor.Tools;

namespace MCP.Editor.Tools
{
    public static class CodeTypeDescriber
    {
        [Serializable]
        private class FieldInfoDto { public string name; public string type; }

        [Serializable]
        private class TypeDescribeDto
        {
            public string name;
            public string assembly;
            public string[] inheritance;
            public bool isMonoBehaviour;
            public bool isScriptableObject;
            public List<FieldInfoDto> publicFields;
        }

        public static string Describe(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return JsonUtility.ToJson(new { error = "Missing 'type'" });

            var t = ReflectionUtils.FindType(typeName);
            if (t == null)
                return JsonUtility.ToJson(new { error = $"Type not found: {typeName}" });

            var chain = new List<string>();
            var cur = t;
            while (cur != null)
            {
                chain.Add(cur.FullName);
                cur = cur.BaseType;
            }

            var fields = t.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Select(f => new FieldInfoDto { name = f.Name, type = f.FieldType.FullName })
                .ToList();

            var dto = new TypeDescribeDto
            {
                name = t.FullName,
                assembly = t.Assembly.GetName().Name,
                inheritance = chain.ToArray(),
                isMonoBehaviour = typeof(UnityEngine.MonoBehaviour).IsAssignableFrom(t),
                isScriptableObject = typeof(UnityEngine.ScriptableObject).IsAssignableFrom(t),
                publicFields = fields
            };
            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif