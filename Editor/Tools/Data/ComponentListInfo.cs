using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    // -----------------------
    // 12. prefab.list_script_references

    [Serializable]
    public class ComponentListInfo : BaseMcpResponseData
    {
        public List<ComponentCountDto> components;
    }

    [Serializable]
    public class ComponentCountDto
    {
        public string type;
        public int count;
    }
}