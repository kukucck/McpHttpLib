using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class PackageListInfo : BaseMcpResponseData
    {
        public string packageListInfo;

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
    public class AssemblyInfo
    {
        public string name;
        public string path;
        public string[] references;
        public bool autoReferenced;
        public bool allowUnsafeCode;
        public bool noEngineReferences;
    }
}