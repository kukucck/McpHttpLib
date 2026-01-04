using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class PrefabListInfo : BaseMcpResponseData
    {
        public int page;
        public int pageSize;
        public int total;
        public List<PrefabInfoDto> items;
    }
    
    [Serializable]
    public class PrefabInfoDto
    {
        public string name;
        public string path;
        public bool isVariant;
    }
    
}