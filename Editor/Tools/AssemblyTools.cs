using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MCP.Editor;
using UnityEditor;
using UnityEngine;

public static class AssemblyTools
{
    public static string ListAssemblies()
    {
        var asmdefGuids = AssetDatabase.FindAssets("t:AssemblyDefinitionAsset");
        
        var result = new AssemblyListInfo();

        foreach (var guid in asmdefGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            // 直接读 asmdef 文件内容
            string json = File.ReadAllText(path);

            AsmdefData asmdefData = JsonUtility.FromJson<AsmdefData>(json);

            result.Assemblies.Add(new AssemblyInfo
            {
                name = asmdefData.name,
                path = path,
                references = asmdefData.references ?? Array.Empty<string>(),
                autoReferenced = asmdefData.autoReferenced,
                allowUnsafeCode = asmdefData.allowUnsafeCode,
                noEngineReferences = asmdefData.noEngineReferences
            });
        }


        return JsonUtility.ToJson(result, true);
    }
    
    public static string DescribeAssembly(string assemblyName)
    {
        if (CommonTools.IsNullOrWhite(assemblyName))
            return JsonUtility.ToJson(new { error = "Missing 'name'" });

        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => CommonTools.SafeGetTypes(a))
            .Where(t => t.Assembly.GetName().Name == assemblyName)
            .ToList();

        var dto = new AssemblyDescribeInfo
        {
            name = assemblyName,
            typeCount = types.Count,
            monoBehaviourCount = types.Count(t => typeof(MonoBehaviour).IsAssignableFrom(t)),
            scriptableObjectCount = types.Count(t => typeof(ScriptableObject).IsAssignableFrom(t)),
            sampleNamespaces = types.Select(t => t.Namespace).Where(n => !string.IsNullOrEmpty(n)).Distinct().Take(10).ToArray()
        };

        return JsonUtility.ToJson(dto, true);
    }
}