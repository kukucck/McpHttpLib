using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class SODescribeInfo : BaseMcpResponseData
    {
        public string type;
        public int assetCount;
        public List<string> sampleAssets;
        public List<ScriptableFieldDto> publicFields;
    }
    
    [Serializable]
    public class ScriptableFieldDto { public string name; public string type; }
    
    [Serializable]
    public class ScriptableDescribeDto
    {
        public string type;
        public int assetCount;
        public List<string> sampleAssets;
        public List<ScriptableFieldDto> publicFields;
    }

}