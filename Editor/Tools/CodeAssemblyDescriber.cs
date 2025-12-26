#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
using MCP.Editor.Tools;

namespace MCP.Editor.Tools
{
    public static class CodeAssemblyDescriber
    {
        [Serializable]
        private class AssemblyDescribeDto
        {
            public string name;
            public int typeCount;
            public int monoBehaviourCount;
            public int scriptableObjectCount;
            public string[] sampleNamespaces;
        }

        public static string Describe(string assemblyName)
        {
            if (string.IsNullOrWhiteSpace(assemblyName))
                return JsonUtility.ToJson(new { error = "Missing 'name'" });

            var types = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => ReflectionUtils.SafeGetTypes(a))
                .Where(t => t.Assembly.GetName().Name == assemblyName)
                .ToList();

            var dto = new AssemblyDescribeDto
            {
                name = assemblyName,
                typeCount = types.Count,
                monoBehaviourCount = types.Count(t => typeof(UnityEngine.MonoBehaviour).IsAssignableFrom(t)),
                scriptableObjectCount = types.Count(t => typeof(UnityEngine.ScriptableObject).IsAssignableFrom(t)),
                sampleNamespaces = types.Select(t => t.Namespace).Where(n => !string.IsNullOrEmpty(n)).Distinct().Take(10).ToArray()
            };

            return JsonUtility.ToJson(dto, true);
        }
    }
}
#endif