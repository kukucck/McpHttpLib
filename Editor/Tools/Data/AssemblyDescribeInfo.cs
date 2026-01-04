using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class AssemblyDescribeInfo : BaseMcpResponseData
    {
        public string name;
        public int typeCount;
        public int monoBehaviourCount;
        public int scriptableObjectCount;
        public string[] sampleNamespaces;

        public override List<NextSuggestionInfo> GetNextSuggestion()
        {
            // 根据当前程序集，推荐一些后续操作
            List<NextSuggestionInfo> suggestions = new List<NextSuggestionInfo>();
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "code.list_classes_in_assembly",
                reason = "获取程序集内的所有类信息"
            });
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "project.describe",
                reason = "获取项目信息"
            });
            return suggestions;
        }
    }
}