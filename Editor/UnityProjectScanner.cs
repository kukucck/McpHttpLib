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
                    return PackageListTool.List();
                case "code.list_assemblies":
                    return AssemblyTools.ListAssemblies();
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
                        GetQuery(request, "assembly"),
                        GetQuery(request, "namespace"),
                        GetQuery(request, "baseType"),
                        GetIntQuery(request, "page", 1),
                        GetIntQuery(request, "pageSize", 50)
                    );
                case "code.describe_type":
                    string typeQuery = GetQuery(request, "type");
                    return TypeTools.DescribeType(typeQuery);
                case "code.list_references":
                    return ListTypeReferences(GetQuery(request, "type"));
                case "prefab.list_groups":
                    return PrefabListGroups();
                case "prefab.list":
                    return PrefabList(
                        GetQuery(request, "path"),
                        GetQuery(request, "variant"),
                        GetIntQuery(request, "page", 1),
                        GetIntQuery(request, "pageSize", 50)
                    );
                case "prefab.describe":
                    return PrefabDescribe(GetQuery(request, "path"), GetIntQuery(request, "maxDepth", 2));
                case "prefab.list_components":
                    return PrefabListComponents();
                case "prefab.list_script_references":
                    return PrefabListScriptReferences();
                case "data.list_scriptable_objects":
                    return DataListScriptableObjects();
                case "data.describe_scriptable_object":
                    return DataDescribeScriptableObject(GetQuery(request, "type"));
                case "assistant.suggest_next":
                    return AssistantSuggestNext(
                        GetQuery(request, "from"),
                        request
                    );

                default:
                    return JsonUtility.ToJson(new
                    {
                        error = "Unknown MCP endpoint",
                        path = path
                    });
            }
        }

        private static string ListPackages()
        {
            var manifestPath = Path.Combine(Application.dataPath, "../Packages/manifest.json");
            if (!File.Exists(manifestPath))
                return "{}";

            return File.ReadAllText(manifestPath);
        }

        [System.Serializable]
        private class AssetInfo
        {
            public string guid;
            public string path;
            public string type;
        }

        [System.Serializable]
        private class AssetList
        {
            public List<AssetInfo> assets;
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

        // -----------------------
        // 5. code.list_types


        // -----------------------
        // 5.1 code.search_types (by keyword + optional filters)

        // -----------------------
        // 6. code.describe_type
        [Serializable]
        private class FieldInfoDto
        {
            public string name;
            public string type;
        }

        [Serializable]
        private class TypeDescribeDto
        {
            public string name;
            public string assembly;
            public string[] inheritance;
            public bool isMonoBehaviour;
            public bool isScriptableObject;
            public List<FieldInfoDto> publicFields;
        }


        // -----------------------
        // 7. code.list_references (basic: field/property type references)
        [Serializable]
        private class TypeReferenceDto
        {
            public string type;
            public int count;
        }

        [Serializable]
        private class TypeReferencesWrapper
        {
            public string sourceType;
            public List<TypeReferenceDto> references;
        }

        private static string ListTypeReferences(string typeName)
        {
            if (CommonTools.IsNullOrWhite(typeName))
                return JsonUtility.ToJson(new { error = "Missing 'type'" });

            var t = CommonTools.FindType(typeName);
            if (t == null)
                return JsonUtility.ToJson(new { error = $"Type not found: {typeName}" });

            var map = new Dictionary<string, int>();

            foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                var ft = f.FieldType;
                AddRef(map, ft);
            }

            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                try { AddRef(map, p.PropertyType); } catch { }
            }

            var list = map.Select(kv => new TypeReferenceDto { type = kv.Key, count = kv.Value }).OrderByDescending(x => x.count).ToList();
            var dto = new TypeReferencesWrapper { sourceType = t.FullName, references = list };
            return JsonUtility.ToJson(dto, true);
        }

        private static void AddRef(Dictionary<string, int> map, Type ft)
        {
            if (ft == null) return;
            var name = ft.FullName;
            if (string.IsNullOrEmpty(name)) name = ft.Name;
            if (!map.ContainsKey(name)) map[name] = 0;
            map[name]++;
        }

        // -----------------------
        // 8. prefab.list_groups
        [Serializable]
        private class PrefabGroupDto
        {
            public string folder;
            public int count;
        }

        [Serializable]
        private class PrefabGroupsWrapper
        {
            public List<PrefabGroupDto> groups;
        }

        private static string PrefabListGroups()
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var dir = Path.GetDirectoryName(p).Replace('\\', '/');
                if (string.IsNullOrEmpty(dir)) dir = "";
                if (!map.ContainsKey(dir)) map[dir] = 0;
                map[dir]++;
            }
            var groups = map.Select(kv => new PrefabGroupDto { folder = kv.Key, count = kv.Value })
                .OrderByDescending(x => x.count).ThenBy(x => x.folder).ToList();
            var dto = new PrefabGroupsWrapper { groups = groups };
            return JsonUtility.ToJson(dto, true);
        }

        // -----------------------
        // 9. prefab.list
        [Serializable]
        private class PrefabInfoDto
        {
            public string name;
            public string path;
            public bool isVariant;
        }

        [Serializable]
        private class PrefabListDto
        {
            public int page;
            public int pageSize;
            public int total;
            public List<PrefabInfoDto> items;
        }

        private static string PrefabList(string pathFilter, string variantFilter, int page, int pageSize)
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var items = new List<PrefabInfoDto>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (!CommonTools.IsNullOrWhite(pathFilter) && !p.Replace('\\', '/').Contains(pathFilter)) continue;
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                bool isVar = PrefabUtility.GetPrefabAssetType(go) == PrefabAssetType.Variant;
                if (!CommonTools.IsNullOrWhite(variantFilter))
                {
                    var wantVar = variantFilter.Equals("true", StringComparison.OrdinalIgnoreCase);
                    if (wantVar != isVar) continue;
                }
                items.Add(new PrefabInfoDto { name = go != null ? go.name : Path.GetFileNameWithoutExtension(p), path = p, isVariant = isVar });
            }

            var total = items.Count;
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);
            var pageItems = items.OrderBy(i => i.path).Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var dto = new PrefabListDto { page = page, pageSize = pageSize, total = total, items = pageItems };
            return JsonUtility.ToJson(dto, true);
        }

        // -----------------------
        // 10. prefab.describe
        [Serializable]
        private class NodeComponentDto { public string type; }

        [Serializable]
        private class PrefabNodeDto
        {
            public string name;
            public List<NodeComponentDto> components;
            public List<PrefabNodeDto> children;
        }

        [Serializable]
        private class PrefabDescribeDto
        {
            public string path;
            public PrefabNodeDto root;
        }

        private static string PrefabDescribe(string path, int maxDepth)
        {
            if (CommonTools.IsNullOrWhite(path))
                return JsonUtility.ToJson(new { error = "Missing 'path'" });

            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null)
                return JsonUtility.ToJson(new { error = $"Prefab not found: {path}" });

            var dto = new PrefabDescribeDto { path = path, root = BuildNode(go, 0, Math.Max(1, maxDepth)) };
            return JsonUtility.ToJson(dto, true);
        }

        private static PrefabNodeDto BuildNode(GameObject go, int depth, int maxDepth)
        {
            var node = new PrefabNodeDto
            {
                name = go.name,
                components = go.GetComponents<Component>().Where(c => c != null)
                    .Select(c => new NodeComponentDto { type = c.GetType().FullName })
                    .ToList(),
                children = new List<PrefabNodeDto>()
            };

            if (depth < maxDepth)
            {
                foreach (Transform child in go.transform)
                {
                    node.children.Add(BuildNode(child.gameObject, depth + 1, maxDepth));
                }
            }

            return node;
        }

        // -----------------------
        // 11. prefab.list_components
        [Serializable]
        private class ComponentCountDto { public string type; public int count; }

        [Serializable]
        private class ComponentCountWrapper { public List<ComponentCountDto> components; }

        private static string PrefabListComponents()
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var map = new Dictionary<string, int>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go == null) continue;
                foreach (var c in go.GetComponentsInChildren<Component>(true))
                {
                    if (c == null) continue;
                    var tn = c.GetType().FullName;
                    if (!map.ContainsKey(tn)) map[tn] = 0;
                    map[tn]++;
                }
            }
            var list = map.Select(kv => new ComponentCountDto { type = kv.Key, count = kv.Value })
                .OrderByDescending(x => x.count).ThenBy(x => x.type).ToList();
            var dto = new ComponentCountWrapper { components = list };
            return JsonUtility.ToJson(dto, true);
        }

        // -----------------------
        // 12. prefab.list_script_references
        [Serializable]
        private class ScriptUsageDto { public string type; public int count; public List<string> examples; }

        [Serializable]
        private class ScriptUsageWrapper { public List<ScriptUsageDto> scripts; }

        private static string PrefabListScriptReferences()
        {
            var guids = AssetDatabase.FindAssets("t:Prefab");
            var map = new Dictionary<string, (int count, List<string> examples)>();

            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go == null) continue;
                foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (mb == null) continue;
                    var tn = mb.GetType().FullName;
                    if (!map.ContainsKey(tn)) map[tn] = (0, new List<string>());
                    var val = map[tn];
                    val.count++;
                    if (val.examples.Count < 5) val.examples.Add(p);
                    map[tn] = val;
                }
            }

            var list = map.Select(kv => new ScriptUsageDto { type = kv.Key, count = kv.Value.count, examples = kv.Value.examples })
                .OrderByDescending(x => x.count).ThenBy(x => x.type).ToList();
            var dto = new ScriptUsageWrapper { scripts = list };
            return JsonUtility.ToJson(dto, true);
        }

        // -----------------------
        // 13. data.list_scriptable_objects
        [Serializable]
        private class ScriptableTypeCountDto { public string type; public int count; }

        [Serializable]
        private class ScriptableTypesWrapper { public List<ScriptableTypeCountDto> types; }

        private static string DataListScriptableObjects()
        {
            var guids = AssetDatabase.FindAssets("t:ScriptableObject");
            var map = new Dictionary<string, int>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var obj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(p);
                if (obj == null) continue;
                var tn = obj.GetType().FullName;
                if (!map.ContainsKey(tn)) map[tn] = 0;
                map[tn]++;
            }
            var list = map.Select(kv => new ScriptableTypeCountDto { type = kv.Key, count = kv.Value })
                .OrderByDescending(x => x.count).ThenBy(x => x.type).ToList();
            var dto = new ScriptableTypesWrapper { types = list };
            return JsonUtility.ToJson(dto, true);
        }

        // -----------------------
        // 14. data.describe_scriptable_object
        [Serializable]
        private class ScriptableFieldDto { public string name; public string type; }

        [Serializable]
        private class ScriptableDescribeDto
        {
            public string type;
            public int assetCount;
            public List<string> sampleAssets;
            public List<ScriptableFieldDto> publicFields;
        }

        private static string DataDescribeScriptableObject(string typeName)
        {
            if (CommonTools.IsNullOrWhite(typeName))
                return JsonUtility.ToJson(new { error = "Missing 'type'" });

            var t = CommonTools.FindType(typeName);
            if (t == null || !typeof(ScriptableObject).IsAssignableFrom(t))
                return JsonUtility.ToJson(new { error = $"ScriptableObject type not found: {typeName}" });

            var fields = t.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Select(f => new ScriptableFieldDto { name = f.Name, type = f.FieldType.FullName })
                .ToList();

            // Count assets
            var guids = AssetDatabase.FindAssets("t:ScriptableObject");
            int count = 0;
            var examples = new List<string>();
            foreach (var g in guids)
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var obj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(p);
                if (obj == null) continue;
                if (obj.GetType() == t)
                {
                    count++;
                    if (examples.Count < 5) examples.Add(p);
                }
            }

            var dto = new ScriptableDescribeDto
            {
                type = t.FullName,
                assetCount = count,
                sampleAssets = examples,
                publicFields = fields
            };

            return JsonUtility.ToJson(dto, true);
        }

        // -----------------------
        // assistant.suggest_next
        [Serializable]
        private class NextQuery { public string path; public string query; public string reason; }
        [Serializable]
        private class SuggestResponse { public string from; public List<NextQuery> suggestions; public List<string> stopHints; }

        private static string AssistantSuggestNext(string from, HttpListenerRequest req)
        {
            var suggestions = new List<NextQuery>();
            var stopHints = new List<string>();
            from = string.IsNullOrWhiteSpace(from) ? string.Empty : from;

            string assembly = GetQuery(req, "assembly");
            string ns = GetQuery(req, "namespace");
            string baseType = GetQuery(req, "baseType");
            string type = GetQuery(req, "type");
            string assetPath = GetQuery(req, "path");
            string keyword = GetQuery(req, "keyword");
            int page = GetIntQuery(req, "page", 1);
            int pageSize = GetIntQuery(req, "pageSize", 50);

            void Add(string p, string q, string r)
            {
                suggestions.Add(new NextQuery { path = p, query = q, reason = r });
            }

            // Generic stop hints - will be customized per endpoint
            stopHints.Add("当你已得到：核心类型的结构摘要、关键依赖以及至少一个实际使用证据（Prefab 或 ScriptableObject 实例）时可停止并总结。");

            // Add context-specific stop hints based on endpoint
            switch (from)
            {
                case "code.describe_type":
                    stopHints.Add("已获得类型的完整结构（字段、方法、继承关系）后，可以总结该类型的职责和用途。");
                    break;
                case "prefab.describe":
                    stopHints.Add("已了解 Prefab 的层级结构和主要组件后，可以总结其功能和设计模式。");
                    break;
                case "data.describe_scriptable_object":
                    stopHints.Add("已获得 ScriptableObject 的字段结构和实例列表后，可以总结其配置用途。");
                    break;
                case "code.list_references":
                    stopHints.Add("已分析完类型的依赖关系后，可以评估其耦合度和设计质量。");
                    break;
                case "prefab.list_script_references":
                    stopHints.Add("已统计完脚本在 Prefab 中的使用情况后，可以识别核心组件和使用模式。");
                    break;
            }

            switch (from)
            {
                case "project.describe":
                    Add("code.list_assemblies", string.Empty, "进入代码层，先列出项目程序集");
                    Add("project.list_packages", string.Empty, "查看Package来源，辅助定位目标包");
                    Add("prefab.list_groups", string.Empty, "查看 Prefab 资源分布，了解项目结构");
                    Add("data.list_scriptable_objects", string.Empty, "查看 ScriptableObject 数据资产类型");
                    break;

                case "project.list_packages":
                    Add("code.list_assemblies", string.Empty, "结合包名，进一步定位相关程序集");
                    Add("project.describe", string.Empty, "返回项目概览，查看整体信息");
                    break;

                case "code.list_assemblies":
                {
                    // 选取几个可能的候选程序集（优先 *.Runtime, 然后 Assembly-CSharp，再任意）
                    var names = AppDomain.CurrentDomain.GetAssemblies()
                        .Select(a => a.GetName().Name)
                        .Distinct()
                        .ToList();
                    foreach (var an in names.Where(n => n.EndsWith(".Runtime", StringComparison.Ordinal)).Take(2))
                        Add("code.describe_assembly", $"name={Uri.EscapeDataString(an)}", "优先描述 Runtime 程序集");
                    if (names.Contains("Assembly-CSharp"))
                        Add("code.describe_assembly", "name=Assembly-CSharp", "常见默认脚本程序集");
                    // 如果包含 EasyOctree 相关程序集，优先建议
                    foreach (var an in names.Where(n => n.IndexOf("Octree", StringComparison.OrdinalIgnoreCase) >= 0).Take(2))
                        Add("code.describe_assembly", $"name={Uri.EscapeDataString(an)}", "疑似八叉树相关程序集");
                    break;
                }

                case "code.describe_assembly":
                    if (!CommonTools.IsNullOrWhite(GetQuery(req, "name")))
                    {
                        var an = GetQuery(req, "name");
                        Add("code.list_types", $"assembly={Uri.EscapeDataString(an)}&page=1&pageSize=50", "列出该程序集类型");
                        Add("code.list_types", $"assembly={Uri.EscapeDataString(an)}&baseType=MonoBehaviour&page=1&pageSize=50", "优先找运行期入口 MonoBehaviour");
                    }
                    else
                    {
                        Add("code.list_assemblies", string.Empty, "缺少 name 参数，返回上一步补齐");
                    }
                    break;

                case "code.list_types":
                {
                    // 基于已给过滤器再推荐进一步动作
                    if (!CommonTools.IsNullOrWhite(assembly))
                    {
                        // 选取该程序集下 Top-N 类型建议描述
                        var types = AppDomain.CurrentDomain.GetAssemblies()
                            .Where(a => a.GetName().Name == assembly)
                            .SelectMany(CommonTools.SafeGetTypes)
                            .Where(t => CommonTools.IsNullOrWhite(ns) || (t.Namespace != null && t.Namespace.StartsWith(ns)))
                            .Where(t => CommonTools.IsNullOrWhite(baseType) || (CommonTools.FindType(baseType) != null && CommonTools.FindType(baseType).IsAssignableFrom(t) && CommonTools.FindType(baseType) != t))
                            .OrderBy(t => t.Namespace).ThenBy(t => t.Name)
                            .Take(5)
                            .ToList();
                        foreach (var t in types)
                        {
                            Add("code.describe_type", $"type={Uri.EscapeDataString(t.FullName)}", "深入单个类型结构");
                        }
                    }
                    // 补充：若范围不清，提供搜索入口
                    Add("code.search_types", $"keyword=Octree&assembly={Uri.EscapeDataString(assembly ?? string.Empty)}", "按关键词搜索潜在八叉树类型");
                    break;
                }

                case "code.search_types":
                    if (!CommonTools.IsNullOrWhite(keyword))
                    {
                        Add("code.list_types", $"assembly={Uri.EscapeDataString(assembly ?? string.Empty)}&namespace={Uri.EscapeDataString(ns ?? string.Empty)}&baseType={Uri.EscapeDataString(baseType ?? string.Empty)}&page={page}&pageSize={pageSize}", "根据搜索结果收敛回分页列表");
                        // 建议描述搜索到的类型
                        var searchResults = AppDomain.CurrentDomain.GetAssemblies()
                            .Where(a => CommonTools.IsNullOrWhite(assembly) || a.GetName().Name == assembly)
                            .SelectMany(CommonTools.SafeGetTypes)
                            .Where(t => t.FullName != null && t.FullName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                            .Take(3);
                        foreach (var t in searchResults)
                        {
                            Add("code.describe_type", $"type={Uri.EscapeDataString(t.FullName)}", $"查看搜索到的类型 {t.Name} 的详细结构");
                        }
                    }
                    break;

                case "code.describe_type":
                    if (!CommonTools.IsNullOrWhite(type))
                    {
                        Add("code.list_references", $"type={Uri.EscapeDataString(type)}", "查看字段/属性类型依赖");
                        var tt = CommonTools.FindType(type);
                        if (tt != null && typeof(MonoBehaviour).IsAssignableFrom(tt))
                        {
                            Add("prefab.list_script_references", string.Empty, "统计该脚本在 Prefab 中的实际使用");
                            Add("prefab.list_components", string.Empty, "查看该组件在所有 Prefab 中的使用统计");
                        }
                        if (tt != null && typeof(ScriptableObject).IsAssignableFrom(tt))
                        {
                            Add("data.list_scriptable_objects", string.Empty, "查看同类型数据资产分布");
                            Add("data.describe_scriptable_object", $"type={Uri.EscapeDataString(type)}", "查看该 ScriptableObject 的实例和字段详情");
                        }
                        // 如果有基类，建议查看基类结构
                        if (tt != null && tt.BaseType != null && tt.BaseType != typeof(object) && tt.BaseType != typeof(MonoBehaviour) && tt.BaseType != typeof(ScriptableObject))
                        {
                            Add("code.describe_type", $"type={Uri.EscapeDataString(tt.BaseType.FullName)}", $"查看基类 {tt.BaseType.Name} 的结构");
                        }
                    }
                    break;

                case "code.list_references":
                    if (!CommonTools.IsNullOrWhite(type))
                    {
                        Add("code.describe_type", $"type={Uri.EscapeDataString(type)}", "回到源类型，结合依赖完成总结");
                        var tt = CommonTools.FindType(type);
                        if (tt != null && typeof(MonoBehaviour).IsAssignableFrom(tt))
                            Add("prefab.list_script_references", string.Empty, "查看该脚本在 Prefab 中的实际使用情况");
                    }
                    break;

                case "prefab.list":
                    if (!CommonTools.IsNullOrWhite(assetPath))
                    {
                        // 如果是特定目录，挑若干 Prefab 进行结构描述
                        var guids = AssetDatabase.FindAssets("t:Prefab");
                        int added = 0;
                        foreach (var g in guids)
                        {
                            var p = AssetDatabase.GUIDToAssetPath(g);
                            if (p.Replace('\\', '/').Contains(assetPath))
                            {
                                Add("prefab.describe", $"path={Uri.EscapeDataString(p)}&maxDepth=2", "抽样查看 Prefab 结构与组件脚本");
                                if (++added >= 3) break;
                            }
                        }
                        Add("prefab.list_components", string.Empty, "查看该目录下 Prefab 的组件使用统计");
                        Add("prefab.list_script_references", string.Empty, "查看该目录下 Prefab 的脚本引用情况");
                    }
                    else
                    {
                        Add("prefab.list_groups", string.Empty, "先按目录聚合，找到密集区域");
                        Add("prefab.list_components", string.Empty, "查看所有 Prefab 的组件使用统计");
                    }
                    break;

                case "prefab.describe":
                    if (!CommonTools.IsNullOrWhite(assetPath))
                    {
                        Add("prefab.list_script_references", string.Empty, "从全局角度看脚本使用频次");
                        Add("prefab.list_components", string.Empty, "查看该 Prefab 使用的组件类型统计");
                        // 建议查看该 Prefab 中使用的脚本类型
                        var go = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                        if (go != null)
                        {
                            var scripts = go.GetComponentsInChildren<MonoBehaviour>(true)
                                .Where(mb => mb != null)
                                .Select(mb => mb.GetType().FullName)
                                .Distinct()
                                .Take(3);
                            foreach (var scriptType in scripts)
                            {
                                Add("code.describe_type", $"type={Uri.EscapeDataString(scriptType)}", $"查看脚本 {scriptType.Split('.').Last()} 的详细结构");
                            }
                        }
                    }
                    break;

                case "prefab.list_groups":
                    Add("prefab.list", "page=1&pageSize=50", "进入列表抽样");
                    Add("prefab.list_components", string.Empty, "查看所有 Prefab 的组件使用统计");
                    break;

                case "prefab.list_components":
                    // 从组件统计中找到自定义脚本组件，建议深入描述
                    Add("prefab.list_script_references", string.Empty, "聚焦到 MonoBehaviour 脚本组件的使用情况");
                    Add("code.list_types", "baseType=MonoBehaviour&page=1&pageSize=50", "查看所有 MonoBehaviour 类型");
                    break;

                case "prefab.list_script_references":
                    // 从脚本引用列表中选择高频脚本进行类型描述
                    Add("code.describe_type", "type=Assembly-CSharp", "选择具体脚本类型后再描述（示例占位）");
                    Add("prefab.describe", "path=Assets/Prefabs/Example.prefab&maxDepth=2", "查看使用该脚本的具体 Prefab 结构");
                    break;

                case "data.list_scriptable_objects":
                    // 从实际的 ScriptableObject 类型中选择高频类型进行描述
                    var soTypes = AppDomain.CurrentDomain.GetAssemblies()
                        .SelectMany(CommonTools.SafeGetTypes)
                        .Where(t => typeof(ScriptableObject).IsAssignableFrom(t) && !t.IsAbstract && t != typeof(ScriptableObject))
                        .Take(3);
                    foreach (var soType in soTypes)
                    {
                        Add("data.describe_scriptable_object", $"type={Uri.EscapeDataString(soType.FullName)}", $"查看 {soType.Name} 的实例和字段详情");
                    }
                    Add("code.list_types", "baseType=ScriptableObject&page=1&pageSize=50", "查看所有 ScriptableObject 类型列表");
                    break;

                case "data.describe_scriptable_object":
                    if (!CommonTools.IsNullOrWhite(type))
                    {
                        Add("code.describe_type", $"type={Uri.EscapeDataString(type)}", "回到类型结构，补全字段信息");
                        Add("code.list_references", $"type={Uri.EscapeDataString(type)}", "查看该 ScriptableObject 的字段依赖关系");
                        Add("data.list_scriptable_objects", string.Empty, "返回查看所有 ScriptableObject 类型列表");
                    }
                    break;

                default:
                    Add("project.describe", string.Empty, "未知起点，回到项目概览");
                    break;
            }

            var resp = new SuggestResponse { from = from, suggestions = suggestions, stopHints = stopHints };
            return JsonUtility.ToJson(resp, true);
        }

        // -----------------------
        // Utils
    }
}
#endif
