# AERengine Architecture Documentation

## Overview

AERengine is a modular voxel game engine inspired by Minecraft, built with C# and designed with extensibility in mind. The architecture follows a component-based design with clear separation of concerns.

## Core Architecture

```
┌─────────────────────────────────────────────────────────┐
│                        Engine                            │
│  - Main game loop                                        │
│  - System coordination                                   │
│  - Lifecycle management                                  │
└────────────┬────────────────────────────────────────────┘
             │
    ┌────────┴────────┐
    │                 │
┌───▼────┐      ┌────▼─────┐      ┌──────────┐
│ World  │      │ Renderer │      │  Input   │
│ System │      │  System  │      │  System  │
└───┬────┘      └────┬─────┘      └────┬─────┘
    │                │                  │
    │                │                  │
┌───▼────────────────▼──────────────────▼─────┐
│            Event System                      │
│  - Event bus for inter-system communication  │
└──────────────────┬───────────────────────────┘
                   │
            ┌──────▼──────┐
            │   Addons    │
            │   System    │
            └─────────────┘
```

## Module Breakdown

### 1. Core Module (`/Core`)

**Purpose**: Central engine management and addon infrastructure

**Components**:
- `Engine.cs`: Main engine class, game loop, system initialization
- `IAddon.cs`: Interface for all addons
- `GameEvent.cs`: Event system for decoupled communication
- `EventManager.cs`: Event subscription and dispatch

**Responsibilities**:
- Initialize all subsystems
- Run the main game loop
- Coordinate updates across systems
- Manage addon lifecycle

### 2. Voxel Module (`/Voxel`)

**Purpose**: Voxel world representation and management

**Components**:
- `Block.cs`: Block types and properties
- `Chunk.cs`: 16x16x16 voxel container with mesh generation
- `ChunkManager.cs`: Manages multiple chunks, world access
- `VoxelWorld.cs`: High-level world interface, raycasting

**Key Algorithms**:

**Chunk Meshing**:
```
For each block in chunk:
  If block is not air:
    For each face (top, bottom, front, back, left, right):
      If neighboring block is transparent:
        Add face vertices to mesh
        Add face indices to mesh
```

**Raycasting**:
```
Start at camera position
Step along ray direction
For each step:
  Check if current voxel is solid
  If solid: return voxel position
  If max distance reached: return null
```

### 3. Rendering Module (`/Rendering`)

**Purpose**: Graphics rendering and camera management

**Components**:
- `VulkanRenderer.cs`: OpenGL renderer (Vulkan planned)
- `Camera.cs`: First-person camera with FPS controls

**Rendering Pipeline**:
```
1. BeginFrame()
   - Clear buffers
   - Activate shader program

2. RenderWorld()
   - Calculate view/projection matrices
   - For each chunk:
     - Generate mesh if dirty
     - Upload vertices/indices to GPU
     - Draw mesh

3. EndFrame()
   - Swap buffers
   - Process window events
```

### 4. Input Module (`/Input`)

**Purpose**: Keyboard and mouse input handling

**Components**:
- `InputManager.cs`: Input state tracking and queries

**Input Flow**:
```
Window Events → InputManager → Engine → Camera/World
```

### 5. Addons Module (`/Addons`)

**Purpose**: Plugin system for extending functionality

**Components**:
- `AddonManager.cs`: Loads and manages addons
- `BaseAddon.cs`: Base class for addon development
- `SampleAddons/CustomBlockAddon.cs`: Example addon

**Addon Lifecycle**:
```
1. Discovery: Scan ./Addons directory for DLLs
2. Loading: Instantiate classes implementing IAddon
3. Initialization: Call OnLoad() for each addon
4. Update: Call OnUpdate() every frame
5. Shutdown: Call OnUnload() on exit
```

## Data Flow

### Frame Update Cycle

```
Engine.Update(deltaTime)
  │
  ├─> Input.Update()
  │     └─> Process keyboard/mouse events
  │
  ├─> Camera.Update(deltaTime, input)
  │     └─> Update position and rotation
  │
  ├─> World.Update(deltaTime, camera)
  │     └─> Regenerate dirty chunk meshes
  │
  ├─> AddonManager.UpdateAddons(deltaTime)
  │     └─> Call OnUpdate() for each addon
  │
  └─> Handle voxel destruction/placement
        └─> Trigger events
```

### Event Flow

```
User Action (e.g., destroy block)
  │
  ├─> Engine detects input
  │
  ├─> World.DestroyVoxel(ray)
  │     └─> ChunkManager.SetBlock(x, y, z, Air)
  │           └─> Chunk.SetBlock() marks chunk dirty
  │
  └─> EventManager.Trigger("VoxelDestroyed")
        └─> All subscribed addons receive event
              └─> Addon.OnVoxelDestroyed(event)
```

## Memory Management

### Chunk Storage

Each chunk stores:
- Block data: `Block[16,16,16]` = 4,096 blocks × 2 bytes = 8 KB
- Mesh data: Dynamic based on visible faces
- Average mesh: ~1,000 vertices × 24 bytes = 24 KB

For a 3×3 chunk grid:
- 9 chunks × 32 KB ≈ 288 KB total

### Optimization Strategies

1. **Greedy Meshing**: Combine adjacent faces to reduce vertex count
2. **Dirty Flagging**: Only regenerate meshes when chunks change
3. **Frustum Culling**: Only render visible chunks (planned)
4. **LOD System**: Lower detail for distant chunks (planned)

## Extension Points

### Adding New Block Types

```csharp
// 1. Add to BlockType enum in Block.cs
public enum BlockType : byte
{
    // ... existing types
    MyNewBlock = 10
}

// 2. Add color in BlockData.GetBlockColor()
BlockType.MyNewBlock => new Vector3(r, g, b),

// 3. Optionally add special properties
public static bool IsFlammable(BlockType type)
{
    return type == BlockType.Wood || type == BlockType.MyNewBlock;
}
```

### Adding New Events

```csharp
// In your system or addon:
var evt = new GameEvent("MyCustomEvent");
evt.Data["key"] = value;
engine.Events.Trigger(evt);

// Other addons can subscribe:
engine.Events.Subscribe("MyCustomEvent", OnMyCustomEvent);
```

### Creating Custom Renderers

```csharp
// Implement a new renderer:
public class MyCustomRenderer
{
    public void Initialize() { }
    public void BeginFrame() { }
    public void RenderWorld(VoxelWorld world) { }
    public void EndFrame() { }
    public void Cleanup() { }
}

// Replace in Engine.cs:
Renderer = new MyCustomRenderer();
```

## Performance Considerations

### Bottlenecks

1. **Mesh Generation**: O(n³) per chunk, mitigated by dirty flagging
2. **Rendering**: O(chunks × faces), mitigated by culling
3. **Raycasting**: O(distance), acceptable for short ranges

### Profiling Points

- Chunk mesh generation time
- Frame render time
- Event dispatch overhead
- Addon update time

## Future Architecture Plans

### Vulkan Integration

```
Current: OpenGL immediate mode
  ↓
Planned: Vulkan with:
  - Command buffers
  - Descriptor sets
  - Pipeline caching
  - Multi-threaded rendering
```

### Networking

```
Planned Architecture:
  Client ←→ Network Layer ←→ Server
    │                          │
    └─ Local World      Server World ─┘
```

### Save/Load System

```
Planned:
  World → Serializer → Compressed File
    ↓
  Chunk data + Metadata + Addon state
```

## Design Patterns Used

1. **Component Pattern**: Separate systems (World, Renderer, Input)
2. **Observer Pattern**: Event system for decoupled communication
3. **Strategy Pattern**: Addon system for extensible behavior
4. **Singleton Pattern**: Engine instance (implicit)
5. **Factory Pattern**: Chunk generation

## Testing Strategy

### Unit Tests (Planned)

- Block type conversions
- Chunk coordinate calculations
- Raycast accuracy
- Event dispatch

### Integration Tests (Planned)

- Addon loading
- World generation
- Mesh generation
- Input handling

### Manual Testing

- Visual inspection of rendering
- Performance monitoring
- Addon compatibility
- User interaction

## Conclusion

AERengine's architecture prioritizes:
- **Modularity**: Clear separation of concerns
- **Extensibility**: Powerful addon system
- **Performance**: Efficient voxel rendering
- **Maintainability**: Clean, documented code

This foundation supports both learning and future expansion into a full-featured voxel game engine.
