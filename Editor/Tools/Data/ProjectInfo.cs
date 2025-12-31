using System.Collections.Generic;

namespace MCP.Editor
{
    [System.Serializable]
    public class ProjectInfo : BaseMcpResponseData
    {
        public string unityVersion;
        public string productName;
        public string companyName;
        public string platform;
        public string colorSpace;
        public string renderPipeline;

        public override List<NextSuggestionInfo> GetNextSuggestion()
        {
            List<NextSuggestionInfo> suggestions = new List<NextSuggestionInfo>();
            suggestions.Add(new NextSuggestionInfo()
            {
                query = "code.list_assemblies",
                reason = "查看项目中的所有程序集"
            });
            suggestions.Add(new NextSuggestionInfo()
            {
                query = "project.list_packages",
                reason = "查看项目中使用的所有包"
            });
            suggestions.Add(new NextSuggestionInfo()
            {
                query = "prefab.list_groups",
                reason = "查看项目中的Prefab资源分布"
            });
            suggestions.Add(new NextSuggestionInfo()
            {
                query = "data.list_scriptable_objects",
                reason = "查看项目中的ScriptableObject数据资产"
            });
            return suggestions;
        }
    }
}