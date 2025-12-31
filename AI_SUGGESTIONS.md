# AI 智能建议功能说明

## 概述

所有14个Tool endpoint都已添加智能的"下一步建议"功能，通过 `assistant.suggest_next` endpoint 提供。AI可以根据当前查询的上下文，智能推荐下一步应该调用的API，帮助AI助手更好地探索Unity项目。

## 使用方法

在调用任何endpoint后，可以调用 `assistant.suggest_next` 来获取下一步建议：

```
GET http://localhost:3456/assistant.suggest_next?from=<endpoint_name>&<current_query_params>
```

## 所有Endpoint的AI建议

### 1. project.describe
**下一步建议：**
- `code.list_assemblies` - 进入代码层，先列出项目程序集
- `project.list_packages` - 查看Package来源，辅助定位目标包
- `prefab.list_groups` - 查看 Prefab 资源分布，了解项目结构
- `data.list_scriptable_objects` - 查看 ScriptableObject 数据资产类型

### 2. project.list_packages
**下一步建议：**
- `code.list_assemblies` - 结合包名，进一步定位相关程序集
- `project.describe` - 返回项目概览，查看整体信息

### 3. code.list_assemblies
**下一步建议（智能选择）：**
- `code.describe_assembly?name=<RuntimeAssembly>` - 优先描述 Runtime 程序集
- `code.describe_assembly?name=Assembly-CSharp` - 常见默认脚本程序集
- 自动检测特定关键词（如Octree）的程序集并优先推荐

### 4. code.describe_assembly
**下一步建议：**
- `code.list_types?assembly=<name>&page=1&pageSize=50` - 列出该程序集类型
- `code.list_types?assembly=<name>&baseType=MonoBehaviour` - 优先找运行期入口 MonoBehaviour

### 5. code.list_types
**下一步建议（智能选择）：**
- `code.describe_type?type=<FullTypeName>` - 深入单个类型结构（自动选择前5个类型）
- `code.search_types?keyword=<keyword>&assembly=<name>` - 按关键词搜索潜在类型

### 6. code.search_types
**下一步建议（智能选择）：**
- `code.list_types` - 根据搜索结果收敛回分页列表
- `code.describe_type?type=<SearchResult>` - 查看搜索到的类型详细结构（自动选择前3个）

### 7. code.describe_type
**下一步建议（智能判断）：**
- `code.list_references?type=<type>` - 查看字段/属性类型依赖
- **如果是MonoBehaviour：**
  - `prefab.list_script_references` - 统计该脚本在 Prefab 中的实际使用
  - `prefab.list_components` - 查看该组件在所有 Prefab 中的使用统计
- **如果是ScriptableObject：**
  - `data.list_scriptable_objects` - 查看同类型数据资产分布
  - `data.describe_scriptable_object?type=<type>` - 查看该 ScriptableObject 的实例和字段详情
- **如果有自定义基类：**
  - `code.describe_type?type=<BaseType>` - 查看基类的结构

**停止提示：** 已获得类型的完整结构（字段、方法、继承关系）后，可以总结该类型的职责和用途。

### 8. code.list_references
**下一步建议：**
- `code.describe_type?type=<type>` - 回到源类型，结合依赖完成总结
- **如果是MonoBehaviour：**
  - `prefab.list_script_references` - 查看该脚本在 Prefab 中的实际使用情况

**停止提示：** 已分析完类型的依赖关系后，可以评估其耦合度和设计质量。

### 9. prefab.list_groups
**下一步建议：**
- `prefab.list?page=1&pageSize=50` - 进入列表抽样
- `prefab.list_components` - 查看所有 Prefab 的组件使用统计

### 10. prefab.list
**下一步建议（根据过滤条件）：**
- **如果指定了路径：**
  - `prefab.describe?path=<path>&maxDepth=2` - 抽样查看 Prefab 结构与组件脚本（自动选择前3个）
  - `prefab.list_components` - 查看该目录下 Prefab 的组件使用统计
  - `prefab.list_script_references` - 查看该目录下 Prefab 的脚本引用情况
- **如果未指定路径：**
  - `prefab.list_groups` - 先按目录聚合，找到密集区域
  - `prefab.list_components` - 查看所有 Prefab 的组件使用统计

### 11. prefab.describe
**下一步建议（智能分析）：**
- `prefab.list_script_references` - 从全局角度看脚本使用频次
- `prefab.list_components` - 查看该 Prefab 使用的组件类型统计
- `code.describe_type?type=<ScriptType>` - 查看该Prefab中使用的脚本详细结构（自动选择前3个脚本）

**停止提示：** 已了解 Prefab 的层级结构和主要组件后，可以总结其功能和设计模式。

### 12. prefab.list_components
**下一步建议：**
- `prefab.list_script_references` - 聚焦到 MonoBehaviour 脚本组件的使用情况
- `code.list_types?baseType=MonoBehaviour&page=1&pageSize=50` - 查看所有 MonoBehaviour 类型

### 13. prefab.list_script_references
**下一步建议：**
- `code.describe_type?type=<ScriptType>` - 选择具体脚本类型后再描述
- `prefab.describe?path=<path>&maxDepth=2` - 查看使用该脚本的具体 Prefab 结构

**停止提示：** 已统计完脚本在 Prefab 中的使用情况后，可以识别核心组件和使用模式。

### 14. data.list_scriptable_objects
**下一步建议（智能选择）：**
- `data.describe_scriptable_object?type=<SOType>` - 查看实例和字段详情（自动选择前3个类型）
- `code.list_types?baseType=ScriptableObject&page=1&pageSize=50` - 查看所有 ScriptableObject 类型列表

### 15. data.describe_scriptable_object
**下一步建议：**
- `code.describe_type?type=<type>` - 回到类型结构，补全字段信息
- `code.list_references?type=<type>` - 查看该 ScriptableObject 的字段依赖关系
- `data.list_scriptable_objects` - 返回查看所有 ScriptableObject 类型列表

**停止提示：** 已获得 ScriptableObject 的字段结构和实例列表后，可以总结其配置用途。

## 智能特性

### 1. 上下文感知
建议会根据当前查询的参数（assembly, type, path等）动态生成，提供最相关的下一步操作。

### 2. 自动类型检测
- 自动识别 MonoBehaviour 类型，推荐 Prefab 相关查询
- 自动识别 ScriptableObject 类型，推荐数据资产查询
- 自动识别继承关系，推荐基类查询

### 3. 智能采样
- 从程序集列表中智能选择 Runtime 程序集
- 从类型列表中选择前N个进行推荐
- 从 Prefab 中提取脚本组件进行推荐

### 4. 停止提示
每个endpoint都提供智能的停止提示，告诉AI何时可以停止探索并开始总结。

## 示例工作流

```
1. project.describe
   ↓ (建议)
2. code.list_assemblies
   ↓ (智能选择 Assembly-CSharp)
3. code.describe_assembly?name=Assembly-CSharp
   ↓ (建议)
4. code.list_types?assembly=Assembly-CSharp&baseType=MonoBehaviour
   ↓ (智能选择 PlayerController)
5. code.describe_type?type=MyGame.PlayerController
   ↓ (检测到是MonoBehaviour，建议)
6. prefab.list_script_references
   ↓ (发现在Player.prefab中使用)
7. prefab.describe?path=Assets/Prefabs/Player.prefab
   ↓ (停止提示：已了解完整结构)
8. 总结 PlayerController 的功能和使用情况
```

## 技术实现

所有建议逻辑都在 `UnityProjectScanner.cs` 的 `AssistantSuggestNext()` 方法中实现，使用反射和Unity API动态分析项目结构，提供智能建议。

