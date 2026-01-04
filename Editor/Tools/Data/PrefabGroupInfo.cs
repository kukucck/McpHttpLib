using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    public class PrefabGroupInfo : BaseMcpResponseData
    {
        public List<PrefabGroupDto> groups;
    }
    
    [Serializable]
    public class PrefabGroupDto
    {
        public string folder;
        public int count;
    }
}