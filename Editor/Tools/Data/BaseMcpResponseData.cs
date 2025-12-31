using System;
using System.Collections.Generic;

namespace MCP.Editor
{
    [Serializable]
    public class BaseMcpResponseData
    {
        public List<NextSuggestionInfo> nextSuggestions;
        public virtual List<NextSuggestionInfo> GetNextSuggestion()
        {
            return null;
        }
    }
}