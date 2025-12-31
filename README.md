# MCP HTTP Server for Unity

A Unity Editor package that provides an HTTP server for exposing Unity project information via a RESTful API. This enables external tools and AI assistants to query Unity project structure, assemblies, types, prefabs, and more.

## Features

- **HTTP Server**: Runs on port 3456 (configurable)
- **Main Thread Safety**: All Unity API calls are automatically dispatched to the main thread
- **Comprehensive API**: 14+ endpoints for querying project information
- **Easy Integration**: Simple menu-based start/stop controls

## Installation

1. Copy this package to your Unity project's `Packages` folder
2. Unity will automatically detect and import the package

## Usage

### Starting the Server

1. Open Unity Editor
2. Go to menu: **MCP HTTP > Start Server**
3. The server will start on port 3456
4. Check the Console for confirmation: `[MCP] Unity MCP HTTP Server started on port 3456`

### Stopping the Server

1. Go to menu: **MCP HTTP > Stop Server**
2. The server will automatically stop when:
   - Unity Editor is closed
   - Scripts are recompiled
   - Domain reload occurs

## API Endpoints

All endpoints return JSON responses. Query parameters are passed via URL query string.

### Project Level

#### 1. `project.describe`
Returns Unity project overview information.

**Example:**
```
GET http://localhost:3456/project.describe
```

**Response:**
```json
{
  "unityVersion": "2022.3.20f1",
  "productName": "MyGame",
  "companyName": "MyCompany",
  "platform": "StandaloneWindows64",
  "colorSpace": "Linear",
  "renderPipeline": "UniversalRenderPipeline"
}
```

#### 2. `project.list_packages`
Lists all Unity packages in the project.

**Example:**
```
GET http://localhost:3456/project.list_packages
```

**Response:** Returns the content of `Packages/manifest.json`

### Assembly / Code Level

#### 3. `code.list_assemblies`
Lists all assembly definitions (.asmdef) in the project.

**Example:**
```
GET http://localhost:3456/code.list_assemblies
```

**Response:**
```json
{
  "assemblies": [
    {
      "name": "Assembly-CSharp",
      "path": "Assets/Scripts/Assembly-CSharp.asmdef",
      "references": ["Unity.TextMeshPro"],
      "autoReferenced": true,
      "allowUnsafeCode": false,
      "noEngineReferences": false
    }
  ]
}
```

#### 4. `code.describe_assembly`
Returns detailed information about a specific assembly.

**Parameters:**
- `name` (required): Assembly name

**Example:**
```
GET http://localhost:3456/code.describe_assembly?name=Assembly-CSharp
```

**Response:**
```json
{
  "name": "Assembly-CSharp",
  "typeCount": 150,
  "monoBehaviourCount": 45,
  "scriptableObjectCount": 12,
  "sampleNamespaces": ["MyGame.Core", "MyGame.UI", "MyGame.Gameplay"]
}
```

#### 5. `code.list_types`
Lists types in assemblies with pagination and filtering.

**Parameters:**
- `assembly` (optional): Filter by assembly name
- `namespace` (optional): Filter by namespace prefix
- `baseType` (optional): Filter by base type
- `page` (optional, default: 1): Page number
- `pageSize` (optional, default: 50): Items per page

**Example:**
```
GET http://localhost:3456/code.list_types?assembly=Assembly-CSharp&baseType=MonoBehaviour&page=1&pageSize=20
```

**Response:**
```json
{
  "page": 1,
  "pageSize": 20,
  "total": 45,
  "items": [
    {
      "name": "MyGame.PlayerController",
      "ns": "MyGame",
      "assembly": "Assembly-CSharp",
      "isMonoBehaviour": true,
      "isScriptableObject": false
    }
  ]
}
```

#### 6. `code.search_types`
Search for types by keyword with optional filters.

**Parameters:**
- `keyword` (required): Search keyword
- `assembly` (optional): Filter by assembly name
- `namespace` (optional): Filter by namespace prefix
- `baseType` (optional): Filter by base type
- `page` (optional, default: 1): Page number
- `pageSize` (optional, default: 50): Items per page

**Example:**
```
GET http://localhost:3456/code.search_types?keyword=Player&assembly=Assembly-CSharp
```

#### 7. `code.describe_type`
Returns detailed structure of a specific type.

**Parameters:**
- `type` (required): Full type name

**Example:**
```
GET http://localhost:3456/code.describe_type?type=MyGame.PlayerController
```



**Response:**
```json
{
  "name": "MyGame.PlayerController",
  "assembly": "Assembly-CSharp",
  "inheritance": ["MyGame.PlayerController", "UnityEngine.MonoBehaviour", "UnityEngine.Behaviour", "UnityEngine.Component", "UnityEngine.Object", "System.Object"],
  "isMonoBehaviour": true,
  "isScriptableObject": false,
  "publicFields": [
    {"name": "speed", "type": "System.Single"},
    {"name": "jumpForce", "type": "System.Single"}
  ]
}
```

#### 8. `code.list_references`
Lists type references (fields/properties) for a given type.

**Parameters:**
- `type` (required): Full type name

**Example:**
```
GET http://localhost:3456/code.list_references?type=MyGame.PlayerController
```

**Response:**
```json
{
  "sourceType": "MyGame.PlayerController",
  "references": [
    {"type": "UnityEngine.Rigidbody", "count": 1},
    {"type": "UnityEngine.Transform", "count": 2}
  ]
}
```

### Prefab Level

#### 9. `prefab.list_groups`
Lists prefabs grouped by folder with counts.

**Example:**
```
GET http://localhost:3456/prefab.list_groups
```

**Response:**
```json
{
  "groups": [
    {"folder": "Assets/Prefabs/Characters", "count": 25},
    {"folder": "Assets/Prefabs/UI", "count": 18}
  ]
}
```

#### 10. `prefab.list`
Lists prefabs with pagination and filtering.

**Parameters:**
- `path` (optional): Filter by path substring
- `variant` (optional): Filter by variant status ("true"/"false")
- `page` (optional, default: 1): Page number
- `pageSize` (optional, default: 50): Items per page

**Example:**
```
GET http://localhost:3456/prefab.list?path=Characters&page=1&pageSize=10
```

**Response:**
```json
{
  "page": 1,
  "pageSize": 10,
  "total": 25,
  "items": [
    {
      "name": "Player",
      "path": "Assets/Prefabs/Characters/Player.prefab",
      "isVariant": false
    }
  ]
}
```

#### 11. `prefab.describe`
Returns hierarchical structure of a prefab.

**Parameters:**
- `path` (required): Prefab asset path
- `maxDepth` (optional, default: 2): Maximum hierarchy depth

**Example:**
```
GET http://localhost:3456/prefab.describe?path=Assets/Prefabs/Player.prefab&maxDepth=2
```

**Response:**
```json
{
  "path": "Assets/Prefabs/Player.prefab",
  "root": {
    "name": "Player",
    "components": [
      {"type": "UnityEngine.Transform"},
      {"type": "MyGame.PlayerController"}
    ],
    "children": [
      {
        "name": "Model",
        "components": [{"type": "UnityEngine.MeshRenderer"}],
        "children": []
      }
    ]
  }
}
```

#### 12. `prefab.list_components`
Lists all component types used across all prefabs with usage counts.

**Example:**
```
GET http://localhost:3456/prefab.list_components
```

**Response:**
```json
{
  "components": [
    {"type": "UnityEngine.Transform", "count": 1250},
    {"type": "UnityEngine.MeshRenderer", "count": 450},
    {"type": "MyGame.PlayerController", "count": 1}
  ]
}
```

#### 13. `prefab.list_script_references`
Lists MonoBehaviour scripts used in prefabs with usage counts and examples.

**Example:**
```
GET http://localhost:3456/prefab.list_script_references
```

**Response:**
```json
{
  "scripts": [
    {
      "type": "MyGame.PlayerController",
      "count": 1,
      "examples": ["Assets/Prefabs/Player.prefab"]
    }
  ]
}
```

### ScriptableObject / Data Assets

#### 14. `data.list_scriptable_objects`
Lists all ScriptableObject types with instance counts.

**Example:**
```
GET http://localhost:3456/data.list_scriptable_objects
```

**Response:**
```json
{
  "types": [
    {"type": "MyGame.GameConfig", "count": 5},
    {"type": "MyGame.ItemData", "count": 120}
  ]
}
```

#### 15. `data.describe_scriptable_object`
Returns structure and usage information for a ScriptableObject type.

**Parameters:**
- `type` (required): Full type name

**Example:**
```
GET http://localhost:3456/data.describe_scriptable_object?type=MyGame.GameConfig
```

**Response:**
```json
{
  "type": "MyGame.GameConfig",
  "assetCount": 5,
  "sampleAssets": [
    "Assets/Data/MainConfig.asset",
    "Assets/Data/TestConfig.asset"
  ],
  "publicFields": [
    {"name": "maxPlayers", "type": "System.Int32"},
    {"name": "gameName", "type": "System.String"}
  ]
}
```

### Assistant / Navigation

#### 16. `assistant.suggest_next`
Provides intelligent suggestions for next API calls based on current context.

**Parameters:**
- `from` (required): Current endpoint name
- Additional context parameters from the current query

**Example:**
```
GET http://localhost:3456/assistant.suggest_next?from=code.list_assemblies
```

**Response:**
```json
{
  "from": "code.list_assemblies",
  "suggestions": [
    {
      "path": "code.describe_assembly",
      "query": "name=Assembly-CSharp",
      "reason": "常见默认脚本程序集"
    }
  ],
  "stopHints": [
    "当你已得到：核心类型的结构摘要、关键依赖以及至少一个实际使用证据（Prefab 或 ScriptableObject 实例）时可停止并总结。"
  ]
}
```


## Architecture

### Components

1. **UnityMcpHttpBridge.cs**
   - Main HTTP server implementation using `HttpListener`
   - Runs on a background thread
   - Provides menu items for start/stop control
   - Handles assembly reload and editor quit events

2. **UnityMainThreadDispatcher.cs**
   - Thread-safe dispatcher for Unity API calls
   - Uses `ConcurrentQueue` and `ManualResetEvent` for synchronization
   - Ensures all Unity API calls execute on the main thread

3. **UnityProjectScanner.cs**
   - Central request router
   - Maps endpoint paths to handler methods
   - Provides query parameter parsing utilities

4. **Tools/** (Individual endpoint implementations)
   - `ProjectInfoTool.cs` - Project information
   - `PackageListTool.cs` - Package listing
   - `AssemblyScanner.cs` - Assembly enumeration
   - `CodeAssemblyDescriber.cs` - Assembly details
   - `CodeTypeLister.cs` - Type listing with pagination
   - `CodeTypeDescriber.cs` - Type structure details
   - `CodeReferenceScanner.cs` - Type reference analysis
   - `PrefabGroupLister.cs` - Prefab folder grouping
   - `PrefabLister.cs` - Prefab listing
   - `PrefabDescriber.cs` - Prefab hierarchy
   - `PrefabComponentLister.cs` - Component usage statistics
   - `PrefabScriptReferenceLister.cs` - Script usage in prefabs
   - `ScriptableObjectTypeLister.cs` - ScriptableObject types
   - `ScriptableObjectDescriber.cs` - ScriptableObject details
   - `ReflectionUtils.cs` - Shared reflection utilities

### Thread Safety

All HTTP requests are handled on a background thread, but Unity API calls must execute on the main thread. The architecture ensures this through:

1. HTTP request arrives on background thread
2. Request is queued to `UnityMainThreadDispatcher`
3. Dispatcher processes queue during `EditorApplication.update`
4. Response is returned to background thread
5. Background thread sends HTTP response

### Error Handling

- All endpoints return JSON responses
- Errors are returned as JSON with `error` and `stack` fields
- Missing parameters return descriptive error messages
- Type not found errors include the searched type name

## Configuration

### Changing the Port

Edit `UnityMcpHttpBridge.cs` and modify the `_port` field:

```csharp
private static int _port = 3456; // Change to your desired port
```

### Adding Custom Endpoints

1. Create a new tool class in `Editor/Tools/`
2. Implement a static method that returns JSON string
3. Add a case to the switch statement in `UnityProjectScanner.Handle()`

Example:

```csharp
// In Editor/Tools/MyCustomTool.cs
namespace MCP.Editor.Tools
{
    public static class MyCustomTool
    {
        public static string GetData()
        {
            var data = new { message = "Hello from custom endpoint" };
            return JsonUtility.ToJson(data);
        }
    }
}

// In UnityProjectScanner.cs, add to Handle() method:
case "custom.get_data":
    return MyCustomTool.GetData();
```

## Use Cases

### AI Assistant Integration

This server enables AI assistants to:
- Understand Unity project structure
- Navigate code hierarchies
- Find type definitions and relationships
- Analyze prefab compositions
- Discover ScriptableObject configurations

### External Tools

- Code analysis tools
- Documentation generators
- Project visualization tools
- Automated testing frameworks
- Build pipeline integrations

### Example Workflow

1. Start with `project.describe` to get project overview
2. Use `code.list_assemblies` to find relevant assemblies
3. Use `code.list_types` to browse types in an assembly
4. Use `code.describe_type` to get detailed type information
5. Use `prefab.list_script_references` to see where types are used
6. Use `assistant.suggest_next` for intelligent navigation suggestions

## Limitations

- **Editor Only**: Server only runs in Unity Editor, not in builds
- **Single Instance**: Only one server instance per Unity Editor
- **No Authentication**: Server has no authentication mechanism
- **Local Only**: Default configuration binds to all interfaces (`*`)
- **JSON Only**: All responses are in JSON format
- **Read Only**: No endpoints modify project state

## Security Considerations

⚠️ **Warning**: This server exposes project information without authentication. Recommendations:

1. Only run on trusted networks
2. Use firewall rules to restrict access
3. Stop the server when not in use
4. Consider adding authentication for production use
5. Do not expose to public networks

## Troubleshooting

### Server Won't Start

- Check if port 3456 is already in use
- Check Unity Console for error messages
- Verify no firewall is blocking the port

### Requests Timeout

- Ensure Unity Editor is not paused
- Check if the request is computationally expensive (e.g., scanning all prefabs)
- Increase timeout on client side

### Empty or Incorrect Responses

- Verify the endpoint path is correct
- Check query parameter names and values
- Review Unity Console for exceptions
- Ensure assets are properly imported

## License

This package is provided as-is for use in Unity projects.

## Contributing

To contribute:
1. Follow the existing code structure
2. Add comprehensive error handling
3. Document new endpoints in this README
4. Test with various Unity project configurations

## Version History

- **0.0.1** - Initial release
  - 16 endpoints covering project, code, prefab, and data queries
  - Main thread safety
  - Menu-based controls
  - Intelligent navigation suggestions
