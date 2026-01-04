using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class PackageListInfo : BaseMcpResponseData
    {
        public List<PackageData> packageDatas = new List<PackageData>();

        public override List<NextSuggestionInfo> GetNextSuggestion()
        {
            List<NextSuggestionInfo> nextSuggestions = new List<NextSuggestionInfo>();
            
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "project.describe",
                reason = "返回项目概览"
            });
            return nextSuggestions;
        }
    }
    
    [Serializable]
    public class PackageData
    {
        public string Name;
        public string DisplayName;
        public string Version;
        public string Source;
        public string ResolvedPath;
        public bool IsDirectDependency;
        public List<PackageDependencyData> Dependencies;
    }
    
    [Serializable]
    public class PackageDependencyData
    {
        public string Name;
        public string Version;
    }
    // [Serializable]
    // public class AssemblyInfo
    // {
    //     public string name;
    //     public string path;
    //     public string[] references;
    //     public bool autoReferenced;
    //     public bool allowUnsafeCode;
    //     public bool noEngineReferences;
    // }
}