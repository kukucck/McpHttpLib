using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AssemblyListInfo
{
    [SerializeField]public List<AssemblyInfo> Assemblies = new List<AssemblyInfo>();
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