using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class ClassInfo : BaseMcpResponseData
    {
        public string path;
        public string content;
        public override List<NextSuggestionInfo> GetNextSuggestion()
        {
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "project.describe",
                reason = "获取项目信息"
            });
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "code.list_classes_in_assembly",
                reason = "获取程序集内的所有类信息"
            });
            return base.GetNextSuggestion();
        }
    }
    
    
}