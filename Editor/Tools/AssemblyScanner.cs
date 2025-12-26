using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[Serializable]
public class AsmdefData
{
    public string name;
    public string[] references;
    public string[] includePlatforms;
    public string[] excludePlatforms;
    public bool allowUnsafeCode;
    public bool overrideReferences;
    public string[] precompiledReferences;
    public bool autoReferenced;
    public string[] defineConstraints;
    public VersionDefine[] versionDefines;
    public bool noEngineReferences;
}

[Serializable]
public class VersionDefine
{
    public string name;
    public string expression;
    public string define;
}


[Serializable]
public class AssemblyInfo
{
    public string name;
    public string path;
    public string[] references;
    public bool autoReferenced;
    public bool allowUnsafeCode;
    public bool noEngineReferences;
}

[Serializable]
public class AssembliesWrapper
{
    public List<AssemblyInfo> assemblies;
}


public static class AssemblyScanner
{
    public static string ListAssemblies()
    {
        var asmdefGuids = AssetDatabase.FindAssets("t:AssemblyDefinitionAsset");

        var result = new List<AssemblyInfo>();

        foreach (var guid in asmdefGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            // 直接读 asmdef 文件内容
            string json = File.ReadAllText(path);

            AsmdefData asmdefData = JsonUtility.FromJson<AsmdefData>(json);

            result.Add(new AssemblyInfo
            {
                name = asmdefData.name,
                path = path,
                references = asmdefData.references ?? Array.Empty<string>(),
                autoReferenced = asmdefData.autoReferenced,
                allowUnsafeCode = asmdefData.allowUnsafeCode,
                noEngineReferences = asmdefData.noEngineReferences
            });
        }

        var wrapper = new AssembliesWrapper
        {
            assemblies = result
        };

        return JsonUtility.ToJson(wrapper, true);
    }
}