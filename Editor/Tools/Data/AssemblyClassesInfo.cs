using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class AssemblyClassesInfo : BaseMcpResponseData
    {
        public string assemblyName;
        public List<ClassPathInfo> classPaths = new List<ClassPathInfo>();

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
                query = "code.show_class_content",
                reason = "获取某个类的内容，纯文本"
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
    public class ClassPathInfo
    {
        public string className;
        public string fullClassName;
        public string namespaceName;
        public string filePath;
        public string assemblyName;
        public bool isMonoBehaviour;
        public bool isScriptableObject;
    }
}