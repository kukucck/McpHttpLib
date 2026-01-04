#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using MCP.Editor.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MCP.Editor
{
    /*
    ☐ 1. project.describe

说明：返回 Unity 项目的整体概览信息（版本、渲染管线、平台、资产数量统计）。
实现要点：Application.unityVersion、RenderPipeline 判断、AssetDatabase 统计数量，仅返回聚合数据。

☐ 2. project.list_packages

说明：列出当前项目使用的所有 Unity Package 及来源信息。
实现要点：UnityEditor.PackageManager.Client.List()，区分 unity / git / local。

B. 程序集 / 代码结构级
☐ 3. code.list_assemblies

说明：列出项目中所有 asmdef 及其依赖关系。
实现要点：扫描 .asmdef，解析 references，区分 Runtime / Editor。

☐ 4. code.describe_assembly

说明：返回指定 asmdef 的职责摘要与代码构成特征。
实现要点：统计类型数量、MonoBehaviour / ScriptableObject 占比，基于命名规则生成职责标签。

☐ 5. code.list_types

说明：分页列出某个 asmdef 下的类型定义。
实现要点：TypeCache.GetTypesDerivedFrom + asmdef 过滤，支持 namespace / baseType 过滤。

☐ 6. code.describe_type

说明：返回单个类型的结构性摘要信息。
实现要点：继承链、是否 Unity 生命周期类、公共字段（类型 + 名称），不返回方法体。

☐ 7. code.list_references

说明：查询类型之间的静态引用关系。
实现要点：基于 MonoScript + 反射，区分字段 / 参数 / 泛型引用。

C. Prefab 结构级
☐ 8. prefab.list_groups

说明：按路径聚合 Prefab 的分布与数量。
实现要点：AssetDatabase.FindAssets("t:Prefab")，按目录统计。

☐ 9. prefab.list

说明：分页列出 Prefab 基础信息。
实现要点：支持 path / 是否 Variant 过滤，仅返回路径和名称。

☐ 10. prefab.describe

说明：返回单个 Prefab 的结构性摘要。
实现要点：GameObject 层级（限深）、组件类型列表，不展开 Serialized 数据。

☐ 11. prefab.list_components

说明：统计项目中各组件类型的使用情况。
实现要点：扫描所有 Prefab，统计组件类型 → 次数映射。

D. Prefab ↔ Script 引用关系
☐ 12. prefab.list_script_references

说明：统计脚本类型被 Prefab 实际使用的情况。
实现要点：Prefab 中组件脚本类型统计，输出使用次数与示例。

E. ScriptableObject / 数据资产
☐ 13. data.list_scriptable_objects

说明：列出项目中所有 ScriptableObject 类型及数量。
实现要点：TypeCache.GetTypesDerivedFrom<ScriptableObject> + AssetDatabase 统计。

☐ 14. data.describe_scriptable_object

说明：返回 ScriptableObject 的配置结构摘要与引用情况。
实现要点：公共字段摘要、是否被 Prefab / Script 引用。
    
    */

    public static class UnityProjectScanner
    {
        public static string Handle(string path, HttpListenerRequest request)
        {
            //这里列出14个所有的endpoint处理方法
            switch (path)
            {
                case "project.describe":
                    return ProjectInfoTool.Describe();
                case "project.list_packages":
                    return PackageListTool.GetAllPackages();
                case "code.list_assemblies":
                    return AssemblyTools.ListAssemblies(
                        GetIntQuery(request, "page", 1),
                        GetIntQuery(request, "pageSize", 50)
                    );
                case "code.search_types":
                    return TypeTools.SearchTypes(
                        GetQuery(request, "keyword"),
                        GetQuery(request, "assembly"),
                        GetQuery(request, "namespace"),
                        GetQuery(request, "baseType"),
                        GetIntQuery(request, "page", 1),
                        GetIntQuery(request, "pageSize", 50)
                    );
                case "code.describe_assembly":
                    return AssemblyTools.DescribeAssembly(GetQuery(request, "name"));
                case "code.list_types":
                    return TypeTools.ListTypes(
                        GetQuery(request,"assembly"),
                        GetQuery(request, "namespace"),
                        GetQuery(request, "baseType"),
                        GetIntQuery(request, "page", 1),
                        GetIntQuery(request, "pageSize", 50)
                    );
                case "code.describe_type":
                    string typeQuery = GetQuery(request, "type");
                    return TypeTools.DescribeType(typeQuery);
                case "code.list_references":
                    return CodeTools.ListTypeReferences(GetQuery(request, "type"));
                case "code.list_classes_in_assembly":
                    return CodeTools.GetClassPathsInAssembly(GetQuery(request, "assembly"));
                case "code.show_class_content":
                    return CodeTools.GetClassFile(GetQuery(request, "path"));
                case "prefab.list_groups":
                    return PrefabTools.PrefabListGroups();
                case "prefab.list":
                    return PrefabTools.PrefabList(
                        GetQuery(request, "path"),
                        GetQuery(request, "variant"),
                        GetIntQuery(request, "page", 1),
                        GetIntQuery(request, "pageSize", 50)
                    );
                case "prefab.describe":
                    return PrefabTools.PrefabDescribe(GetQuery(request, "path"), GetIntQuery(request, "maxDepth", 2));
                case "prefab.list_components":
                    return PrefabTools.PrefabListComponents();
                case "prefab.list_script_references":
                    return PrefabTools.PrefabListScriptReferences();
                case "data.list_scriptable_objects":
                    return SOTools.DataListScriptableObjects();
                case "data.describe_scriptable_object":
                    return SOTools.DataDescribeScriptableObject(GetQuery(request, "type"));
                default:
                    return JsonUtility.ToJson(new
                    {
                        error = "Unknown MCP endpoint",
                        path = path
                    });
            }
        }


        // -----------------------
        // Helpers
        private static string GetQuery(HttpListenerRequest req, string key)
        {
            try { return req.QueryString[key]; } catch { return null; }
        }

        private static int GetIntQuery(HttpListenerRequest req, string key, int def)
        {
            var v = GetQuery(req, key);
            if (string.IsNullOrEmpty(v)) return def;
            if (int.TryParse(v, out var i)) return i;
            return def;
        }


    }
}
#endif
