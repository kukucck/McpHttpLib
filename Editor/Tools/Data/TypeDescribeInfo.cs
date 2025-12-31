using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class TypeDescribeInfo : BaseMcpResponseData
    {
        public string name;
        public string assembly;
        public string[] inheritance;
        public bool isMonoBehaviour;
        public bool isScriptableObject;
        public List<FieldInfoDto> publicFields;
        
        override public List<NextSuggestionInfo> GetNextSuggestion()
        {
            List<NextSuggestionInfo> nextSuggestions = new List<NextSuggestionInfo>();
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "project.describe",
                reason = "返回项目概览"
            });
            //type list
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "code.list_types",
                reason = "查看所有类型"
            });
            return nextSuggestions;
        }
    }
    
    [Serializable]
    public class FieldInfoDto
    {
        public string name;
        public string type;
    }
}