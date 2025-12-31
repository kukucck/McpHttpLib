using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public static class CommonTools
{
    public static IEnumerable<Type> SafeGetTypes(Assembly a)
    {
        try { return a.GetTypes(); } catch { return Array.Empty<Type>(); }
    }

    public static Type FindType(string name)
    {
        // Try assembly-qualified first
        var t = Type.GetType(name, false);
        if (t != null) return t;
        // Fallback: search by FullName and Name
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type ft = null;
            try { ft = asm.GetType(name, false); } catch { }
            if (ft != null) return ft;
        }
        // Try linear scan
        return AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => SafeGetTypes(a))
            .FirstOrDefault(x => x.FullName == name || x.Name == name);
    }
    
    public static bool IsNullOrWhite(string s) => string.IsNullOrWhiteSpace(s);
}