#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MCP.Editor.Tools
{
    public static class PrefabDescriber
    {
        [Serializable]
        private class NodeComponentDto { public string type; }
        [Serializable]
        private class PrefabNodeDto { public string name; public List<NodeComponentDto> components; public List<PrefabNodeDto> children; }
        [Serializable]
        private class PrefabDescribeDto { public string path; public PrefabNodeDto root; }

        public static string Describe(string path, int maxDepth)
        {
            if (string.IsNullOrWhiteSpace(path))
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
                components = new List<NodeComponentDto>(),
                children = new List<PrefabNodeDto>()
            };
            foreach (var c in go.GetComponents<Component>())
            {
                if (c == null) continue;
                node.components.Add(new NodeComponentDto { type = c.GetType().FullName });
            }
            if (depth < maxDepth)
            {
                foreach (Transform child in go.transform)
                {
                    node.children.Add(BuildNode(child.gameObject, depth + 1, maxDepth));
                }
            }
            return node;
        }
    }
}
#endif