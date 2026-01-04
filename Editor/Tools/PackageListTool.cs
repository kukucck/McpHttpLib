#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace MCP.Editor.Tools
{
    public static class PackageListTool
    {
        public static string GetAllPackages()
        {
            PackageListInfo info = new PackageListInfo();
            info.packageDatas = new List<PackageData>();


            PackageInfo[] packages = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();

            foreach (var pkg in packages)
            {
                var data = new PackageData
                {
                    Name = pkg.name,
                    DisplayName = pkg.displayName,
                    Version = pkg.version,
                    Source = pkg.source.ToString(),
                    ResolvedPath = pkg.resolvedPath,
                    IsDirectDependency = pkg.isDirectDependency,
                    Dependencies = new List<PackageDependencyData>()
                };

                if (pkg.dependencies != null)
                {
                    foreach (var dep in pkg.dependencies)
                    {
                        data.Dependencies.Add(new PackageDependencyData
                        {
                            Name = dep.name,
                            Version = dep.version
                        });
                    }
                }

                info.packageDatas.Add(data);
            }
            
            string json = JsonUtility.ToJson(info, true);

            return json;
        }
    }
}
#endif