#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MCP.Editor.Tools;

namespace MCP.Editor.Tools
{
    public static class CodeTypeLister
    {
        [Serializable]
        private class TypeSummary
        {
            public string name;
            public string ns;
            public string assembly;
            public bool isMonoBehaviour;
            public bool isScriptableObject;
        }

        [Serializable]
        private class TypeListDto
        {
            public int page;
            public int pageSize;
            public int total;
            public List<TypeSummary> items;
        }

        public static string List(string assemblyName, string namespaceFilter, string baseTypeName, int page, int pageSize)
        {
            var allTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => ReflectionUtils.SafeGetTypes(a))
                .Where(t => string.IsNullOrWhiteSpace(assemblyName) || t.Assembly.GetName().Name == assemblyName)
                .Where(t => string.IsNullOrWhiteSpace(namespaceFilter) || (t.Namespace != null && t.Namespace.StartsWith(namespaceFilter)))
                .ToList();

            if (!string.IsNullOrWhiteSpace(baseTypeName))
            {
                var bt = ReflectionUtils.FindType(baseTypeName);
                if (bt != null)
                    allTypes = allTypes.Where(t => bt.IsAssignableFrom(t) && t != bt).ToList();
            }

            var total = allTypes.Count;
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);
            var items = allTypes
                .OrderBy(t => t.Namespace).ThenBy(t => t.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TypeSummary
                {
                    name = t.FullName,
                    ns = t.Namespace,
                    assembly = t.Assembly.GetName().Name,
                    isMonoBehaviour = typeof(UnityEngine.MonoBehaviour).IsAssignableFrom(t),
                    isScriptableObject = typeof(UnityEngine.ScriptableObject).IsAssignableFrom(t)
                })
                .ToList();

            var dto = new TypeListDto
            {
                page = page,
                pageSize = pageSize,
                total = total,
                items = items
            };

            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif