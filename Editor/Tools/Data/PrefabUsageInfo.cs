using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class PrefabUsageInfo : BaseMcpResponseData
    {
        public List<ScriptUsageDto> scripts;
    }
    
    [Serializable]
    public class ScriptUsageDto { public string type; public int count; public List<string> examples; }

}