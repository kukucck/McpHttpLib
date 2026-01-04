using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class PrefabDescribeInfo : BaseMcpResponseData
    {
        public string path;
        public PrefabNodeDto root;
    }
    
    [Serializable]
    public class PrefabNodeDto
    {
        public string name;
        public List<NodeComponentDto> components;
        public List<PrefabNodeDto> children;
    }
    
    [Serializable]
    public class NodeComponentDto { public string type; }
    
    

}