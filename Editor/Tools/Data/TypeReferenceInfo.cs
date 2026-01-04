using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class TypeReferenceInfo : BaseMcpResponseData
    {
        public string sourceType;
        public List<TypeReferenceDto> references;

        public override List<NextSuggestionInfo> GetNextSuggestion()
        {
            List<NextSuggestionInfo> nextSuggestions = new List<NextSuggestionInfo>();
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "project.describe",
                reason = "返回项目概览"
            });
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "code.list_types",
                reason = "查看所有类型"
            });
            //查看某个类型
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "code.describe_type",
                reason = "查看某个类型"
            });
            return nextSuggestions;
        }
    }
    
    [Serializable]
    public class TypeReferenceDto
    {
        public string type;
        public int count;
    }
    
}