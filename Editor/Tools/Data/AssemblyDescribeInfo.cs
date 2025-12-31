using System;

namespace MCP.Editor
{
    [Serializable]
    public class AssemblyDescribeInfo : BaseMcpResponseData
    {
        public string name;
        public int typeCount;
        public int monoBehaviourCount;
        public int scriptableObjectCount;
        public string[] sampleNamespaces;
    }
}