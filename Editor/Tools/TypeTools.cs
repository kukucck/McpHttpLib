using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public static class TypeTools
    {
        public static string SearchTypes(string keyword, string assemblyName, string namespaceFilter, string baseTypeName, int page, int pageSize)
        {
            var allTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => CommonTools.SafeGetTypes(a));

            if (!CommonTools.IsNullOrWhite(assemblyName))
                allTypes = allTypes.Where(t => t.Assembly.GetName().Name == assemblyName);
            if (!CommonTools.IsNullOrWhite(namespaceFilter))
                allTypes = allTypes.Where(t => t.Namespace != null && t.Namespace.StartsWith(namespaceFilter));
            if (!CommonTools.IsNullOrWhite(baseTypeName))
            {
                var bt = CommonTools.FindType(baseTypeName);
                if (bt != null)
                    allTypes = allTypes.Where(t => bt.IsAssignableFrom(t) && t != bt);
            }

            if (!CommonTools.IsNullOrWhite(keyword))
            {
                var kw = keyword.Trim();
                allTypes = allTypes.Where(t =>
                    (!string.IsNullOrEmpty(t.FullName) && t.FullName.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(t.Name) && t.Name.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(t.Namespace) && t.Namespace.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                );
            }

            var list = allTypes.ToList();
            var total = list.Count;
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);
            var items = list
                .OrderBy(t => t.Namespace).ThenBy(t => t.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TypeSummary
                {
                    name = t.FullName,
                    ns = t.Namespace,
                    assembly = t.Assembly.GetName().Name,
                    isMonoBehaviour = typeof(MonoBehaviour).IsAssignableFrom(t),
                    isScriptableObject = typeof(ScriptableObject).IsAssignableFrom(t)
                })
                .ToList();

            var dto = new TypeListInfo
            {
                page = page,
                pageSize = pageSize,
                total = total,
                items = items
            };
            dto.nextSuggestions = dto.GetNextSuggestion();

            return JsonUtility.ToJson(dto, true);
        }
        
        public static string ListTypes(string assemblyName, string namespaceFilter, string baseTypeName, int page, int pageSize)
        {
            var allTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => SafeGetTypes(a))
                .Where(t => IsNullOrWhite(assemblyName) || t.Assembly.GetName().Name == assemblyName)
                .Where(t => IsNullOrWhite(namespaceFilter) || (t.Namespace != null && t.Namespace.StartsWith(namespaceFilter)))
                .ToList();

            if (!IsNullOrWhite(baseTypeName))
            {
                var bt = CommonTools.FindType(baseTypeName);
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
                    isMonoBehaviour = typeof(MonoBehaviour).IsAssignableFrom(t),
                    isScriptableObject = typeof(ScriptableObject).IsAssignableFrom(t)
                })
                .ToList();

            var dto = new TypeListInfo
            {
                page = page,
                pageSize = pageSize,
                total = total,
                items = items,
            };
            dto.nextSuggestions = dto.GetNextSuggestion();

            return JsonUtility.ToJson(dto, true);
        }
        
        public static string DescribeType(string typeName)
        {
            if (CommonTools.IsNullOrWhite(typeName))
                return JsonUtility.ToJson(new { error = "Missing 'type'" });

            var t = CommonTools.FindType(typeName);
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

            var dto = new TypeDescribeInfo()
            {
                name = t.FullName,
                assembly = t.Assembly.GetName().Name,
                inheritance = chain.ToArray(),
                isMonoBehaviour = typeof(MonoBehaviour).IsAssignableFrom(t),
                isScriptableObject = typeof(ScriptableObject).IsAssignableFrom(t),
                publicFields = fields
            };
            dto.nextSuggestions = dto.GetNextSuggestion();

            return JsonUtility.ToJson(dto, true);
        }
        
        // -----------------------
        // Utils
        private static IEnumerable<Type> SafeGetTypes(Assembly a)
        {
            try { return a.GetTypes(); } catch { return Array.Empty<Type>(); }
        }
        
        private static bool IsNullOrWhite(string s) => string.IsNullOrWhiteSpace(s);
    }
}