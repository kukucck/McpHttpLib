using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class TypeListInfo : BaseMcpResponseData
    {
        public int page;
        public int pageSize;
        public int total;
        public List<TypeSummary> items;
        
        override public List<NextSuggestionInfo> GetNextSuggestion()
        {
            List<NextSuggestionInfo> nextSuggestions = new List<NextSuggestionInfo>();
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "code.list_classes_in_assembly",
                reason = "可以从此Assembly开始，通过引导查看到代码源文件"
            });
            //describeType
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "code.describe_type",
                reason = "查看某个类型的描述信息"
            });
            nextSuggestions.Add(new NextSuggestionInfo()
            {
                query = "project.describe",
                reason = "返回项目概览"
            });
            return nextSuggestions;
        }
    }
    
    [Serializable]
    public class TypeSummary
    {
        public string name;
        public string ns;
        public string assembly;
        public bool isMonoBehaviour;
        public bool isScriptableObject;
    }
}