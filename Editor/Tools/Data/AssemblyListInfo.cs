using System;
using System.Collections.Generic;
using MCP.Editor;
using UnityEngine;

[Serializable]
public class AssemblyListInfo : BaseMcpResponseData
{
    public int page;
    public int pageSize;
    public int total;
    [SerializeField]public List<AssemblyInfo> Assemblies = new List<AssemblyInfo>();
    public override List<NextSuggestionInfo> GetNextSuggestion()
    {
        List<NextSuggestionInfo> nextSuggestions = new List<NextSuggestionInfo>();
        nextSuggestions.Add(new NextSuggestionInfo()
        {
            query = "code.describe_assembly",
            reason = "获取Assembly信息详情"
        });
        nextSuggestions.Add(new NextSuggestionInfo()
        {
            query = "code.list_classes_in_assembly",
            reason = "获取程序集内的所有类信息"
        });
        //项目信息
        nextSuggestions.Add(new NextSuggestionInfo()
        {
            query = "project.describe",
            reason = "获取项目信息"
        });
        return nextSuggestions;
    }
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