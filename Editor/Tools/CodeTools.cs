using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public class CodeTools
    {
        public static string ListTypeReferences(string typeName)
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
            var dto = new TypeReferenceInfo { sourceType = t.FullName, references = list };
            dto.nextSuggestions = dto.GetNextSuggestion();
            return JsonUtility.ToJson(dto, true);
        }
        
        public static List<Type> GetAllClassesInAssembly(string assemblyName)
        {
            List<Type> result = new List<Type>();
        
            try
            {
                // 方法1：通过程序集名称加载
                Assembly assembly = Assembly.Load(assemblyName);
            
                if (assembly != null)
                {
                    Type[] allTypes = assembly.GetTypes();
                
                    foreach (Type type in allTypes)
                    {
                        // 筛选出类（排除接口、枚举、委托等）
                        if (type.IsClass && !type.IsAbstract)
                        {
                            result.Add(type);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"加载程序集时出错: {e.Message}");
            }
        
            return result;
        }

        // [MenuItem("Test/查看类路径")]
        // public static List<ClassPathInfo> GetClassPathsInAssemblyOctree()
        // {
        //     return GetClassPathsInAssembly("EasyOctree.Runtime");
        // }
        /// <summary>
        /// 获取指定程序集中所有类的文件路径
        /// </summary>
        public static string GetClassPathsInAssembly(string assemblyName)
        {
            AssemblyClassesInfo classesInfo = new AssemblyClassesInfo();
            classesInfo.assemblyName = assemblyName;
        
            // 1. 获取所有C#脚本的GUID
            string[] guids = AssetDatabase.FindAssets("t:Script");
        
            Debug.Log($"找到 {guids.Length} 个脚本文件");
        
            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            
                // 2. 加载脚本为MonoScript
                MonoScript monoScript = AssetDatabase.LoadAssetAtPath<MonoScript>(assetPath);
            
                if (monoScript == null) continue;
            
                // 3. 获取脚本对应的Type
                Type scriptType = monoScript.GetClass();
            
                if (scriptType == null) continue;
            
                // 4. 检查是否属于目标程序集
                if (scriptType.Assembly.GetName().Name != assemblyName) continue;
            
                // 5. 创建类信息
                ClassPathInfo info = new ClassPathInfo
                {
                    className = scriptType.Name,
                    fullClassName = scriptType.FullName,
                    namespaceName = scriptType.Namespace ?? string.Empty,
                    filePath = assetPath,
                    assemblyName = scriptType.Assembly.GetName().Name,
                    isMonoBehaviour = typeof(MonoBehaviour).IsAssignableFrom(scriptType),
                    isScriptableObject = typeof(ScriptableObject).IsAssignableFrom(scriptType)
                };
                
                classesInfo.classPaths.Add(info);
            }

            classesInfo.nextSuggestions = classesInfo.GetNextSuggestion();

            return JsonUtility.ToJson(classesInfo);
        }

        public static string GetClassFile(string classPath)
        {
            ClassInfo info =new ClassInfo(){path = classPath, content = File.ReadAllText(classPath)};
            info.nextSuggestions = info.GetNextSuggestion();

            return JsonUtility.ToJson(info, true);
        }
        
        private static void AddRef(Dictionary<string, int> map, Type ft)
        {
            if (ft == null) return;
            var name = ft.FullName;
            if (string.IsNullOrEmpty(name)) name = ft.Name;
            if (!map.ContainsKey(name)) map[name] = 0;
            map[name]++;
        }
    }
    
}