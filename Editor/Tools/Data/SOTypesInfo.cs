using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class SOTypesInfo : BaseMcpResponseData
    {
        public List<ScriptableTypeCountDto> types;
    }
    
    [Serializable]
    public class ScriptableTypeCountDto { public string type; public int count; }

    
    
}