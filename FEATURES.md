# AERengine Features Guide

## Visual Overview

### What You'll See

```
┌─────────────────────────────────────────────────────────┐
│  AERengine - Voxel Game                          [X]    │
├─────────────────────────────────────────────────────────┤
│                                                         │
│                    ☁️  Sky (Light Blue)                 │
│                                                         │
│                                                         │
│              🟩🟩🟩🟩🟩🟩🟩                              │
│            🟫🟫🟫🟫🟫🟫🟫🟫                            │
│          ⬜⬜⬜⬜⬜⬜⬜⬜⬜                          │
│        ⬜⬜⬜⬜⬜⬜⬜⬜⬜⬜                        │
│                                                         │
│                  Voxel Terrain                          │
│                                                         │
└─────────────────────────────────────────────────────────┘

Legend:
🟩 = Grass blocks (green)
🟫 = Dirt blocks (brown)
⬜ = Stone blocks (gray)
☁️ = Sky background
```

## Block Types

### Available Blocks

| Block Type | Color | Description | Solid | Transparent |
|------------|-------|-------------|-------|-------------|
| Air | - | Empty space | No | Yes |
| Grass | 🟩 Green | Top layer of terrain | Yes | No |
| Dirt | 🟫 Brown | Underground layer | Yes | No |
| Stone | ⬜ Gray | Deep underground | Yes | No |
| Sand | 🟨 Yellow | Beach/desert material | Yes | No |
| Wood | 🟫 Dark Brown | Tree trunks | Yes | No |
| Leaves | 🟩 Dark Green | Tree foliage | Yes | Semi |
| Water | 🟦 Blue | Liquid blocks | No | Yes |

### Block Colors (RGB)

```csharp
Grass:  (0.2, 0.8, 0.2)  // Bright green
Dirt:   (0.6, 0.4, 0.2)  // Brown
Stone:  (0.5, 0.5, 0.5)  // Gray
Sand:   (0.9, 0.9, 0.6)  // Light yellow
Wood:   (0.4, 0.25, 0.1) // Dark brown
Leaves: (0.1, 0.6, 0.1)  // Forest green
Water:  (0.2, 0.4, 0.8)  // Blue
```

## Controls Reference

### Movement Controls

```
        [W]
         ↑
    [A] ← → [D]
         ↓
        [S]

[W] - Move Forward
[S] - Move Backward
[A] - Strafe Left
[D] - Strafe Right

[Space] - Move Up (fly up)
[Shift] - Move Down (fly down)

[Mouse Move] - Look Around
  - Move mouse left/right: Turn camera
  - Move mouse up/down: Look up/down
```

### Interaction Controls

```
[Left Mouse Button]  - Destroy Block
[Right Mouse Button] - Place Block
[ESC]                - Exit Game
```

### Camera Behavior

- **Pitch Range**: -89° to +89° (prevents camera flip)
- **Yaw Range**: Unlimited (360° rotation)
- **Movement Speed**: 5 units/second
- **Mouse Sensitivity**: 0.1 (adjustable in Camera.cs)

## Gameplay Features

### 1. Block Destruction

**How it works:**
1. Look at a block
2. Left-click
3. Block is removed (becomes air)
4. Chunk mesh regenerates
5. Event fires to all addons

**Visual Feedback:**
- Block disappears immediately
- Console shows: "Destroyed voxel at (x, y, z)"
- Addon may show statistics

**Technical Details:**
- Uses raycasting from camera
- Maximum range: 10 blocks
- Updates chunk mesh automatically

### 2. Block Placement

**How it works:**
1. Look at empty space near a block
2. Right-click
3. Stone block is placed
4. Chunk mesh regenerates
5. Event fires to all addons

**Visual Feedback:**
- New block appears immediately
- Console shows: "Placed Stone at (x, y, z)"
- Addon may show statistics

**Technical Details:**
- Places block in air space before solid block
- Default type: Stone (can be changed)
- Maximum range: 10 blocks

### 3. World Exploration

**World Size:**
- 3×3 chunks = 48×48 blocks horizontally
- 16 blocks tall (1 chunk height)
- Total: 36,864 blocks

**Terrain Generation:**
- Procedural using sine/cosine waves
- Base height: 8 blocks
- Variation: ±2 blocks
- Layers: Stone → Dirt → Grass

**Navigation:**
- Free-fly camera (no gravity)
- No collision detection (can fly through blocks)
- Unlimited vertical movement

## Addon System Features

### Sample Addon Functionality

The included `CustomBlockAddon` provides:

1. **Event Monitoring**
   - Listens for block destruction
   - Listens for block placement
   - Listens for world initialization

2. **Statistics Tracking**
   - Counts blocks destroyed
   - Counts blocks placed
   - Shows totals in console

3. **User Guidance**
   - Prints control instructions
   - Shows game status
   - Provides feedback

### Console Output Example

```
===========================================
  AERengine - Minecraft Voxel Game Clone  
===========================================

Initializing AERengine Voxel Game...
Initializing renderer...
Renderer initialized!
Initializing voxel world...
Engine initialized successfully!
Loading addons from: ./Addons
  Loaded addon: Custom Blocks Addon v1.0.0
Loaded 1 addon(s)
[Custom Blocks Addon] Custom block types registered!
[Custom Blocks Addon] Listening for voxel events...
[Custom Blocks Addon] World has been initialized!
[Custom Blocks Addon] You can now destroy and place blocks!
[Custom Blocks Addon] Controls:
  - WASD: Move
  - Space/Shift: Up/Down
  - Mouse: Look around
  - Left Click: Destroy block
  - Right Click: Place block
  - ESC: Exit

# During gameplay:
[Custom Blocks Addon] Block destroyed at (5, 8, 3)! Total destroyed: 1
[Custom Blocks Addon] Stone block placed at (5, 9, 3)! Total placed: 1
[Custom Blocks Addon] Block destroyed at (6, 8, 3)! Total destroyed: 2

# On exit:
Shutting down engine...
Unloading addons...
[Custom Blocks Addon] Final stats:
  - Blocks destroyed: 5
  - Blocks placed: 3
  Unloaded addon: Custom Blocks Addon

Thanks for playing!
```

## Performance Features

### Optimization Techniques

1. **Greedy Meshing**
   - Combines adjacent faces
   - Reduces vertex count
   - Improves rendering performance

2. **Face Culling**
   - Only renders visible faces
   - Skips faces between solid blocks
   - Reduces draw calls by ~80%

3. **Dirty Flagging**
   - Only regenerates changed chunks
   - Avoids unnecessary mesh updates
   - Improves update performance

4. **Chunk-Based Rendering**
   - Divides world into manageable pieces
   - Enables future frustum culling
   - Supports infinite worlds (future)

### Performance Metrics

**Expected Performance:**
- **FPS**: 60+ on modern hardware
- **Chunk Generation**: <10ms per chunk
- **Mesh Generation**: <5ms per chunk
- **Memory Usage**: ~300 KB for 9 chunks

**Bottlenecks:**
- Mesh generation (CPU-bound)
- Draw calls (GPU-bound)
- Event dispatch (minimal)

## Event System Features

### Event Flow Diagram

```
User Action
    ↓
Engine Detects
    ↓
World Updates
    ↓
Event Triggered
    ↓
┌───────────────┐
│ Event Manager │
└───────┬───────┘
        ↓
    ┌───┴───┬───────┬────────┐
    ↓       ↓       ↓        ↓
 Addon1  Addon2  Addon3  AddonN
    ↓       ↓       ↓        ↓
 Handler Handler Handler Handler
```

### Available Events

**WorldInitialized**
- Fired once at startup
- After world generation completes
- Before game loop starts
- Data: None

**VoxelDestroyed**
- Fired when block is destroyed
- After block is removed
- Before mesh regeneration
- Data: `position` (int, int, int)

**VoxelPlaced**
- Fired when block is placed
- After block is added
- Before mesh regeneration
- Data: `position` (int, int, int), `blockType` (BlockType)

### Custom Events

Addons can create custom events:

```csharp
// Create event
var evt = new GameEvent("CustomEvent");
evt.Data["key"] = value;
TriggerEvent(evt);

// Subscribe to event
SubscribeToEvent("CustomEvent", OnCustomEvent);
```

## Rendering Features

### Graphics Pipeline

```
1. Vertex Shader
   - Transform vertices (Model → View → Projection)
   - Pass color to fragment shader

2. Rasterization
   - Convert triangles to fragments
   - Interpolate colors

3. Fragment Shader
   - Output final color
   - No lighting (flat shading)

4. Depth Testing
   - Ensure correct draw order
   - Prevent z-fighting

5. Backface Culling
   - Skip invisible faces
   - Improve performance
```

### Shader Details

**Vertex Shader:**
- Input: Position (vec3), Color (vec3)
- Output: Transformed position, Color
- Uniforms: Model, View, Projection matrices

**Fragment Shader:**
- Input: Color (vec3)
- Output: Final color (vec4)
- No textures (solid colors only)

### Visual Style

- **Flat shading**: No lighting calculations
- **Solid colors**: Each block type has one color
- **No textures**: Pure color-based rendering
- **Sky color**: Light blue (0.53, 0.81, 0.92)
- **No fog**: Unlimited visibility

## Extensibility Features

### What You Can Modify

1. **Block Types**
   - Add new block types in `Block.cs`
   - Define colors in `BlockData.GetBlockColor()`
   - Set properties (solid, transparent)

2. **World Generation**
   - Modify terrain algorithm in `ChunkManager.cs`
   - Change height calculations
   - Add biomes, structures, caves

3. **Rendering**
   - Replace OpenGL with Vulkan
   - Add textures
   - Implement lighting
   - Add post-processing

4. **Gameplay**
   - Add gravity
   - Add collision detection
   - Add inventory system
   - Add crafting

5. **Addons**
   - Create custom addons
   - Add new events
   - Modify game behavior
   - Add UI elements

### Extension Points

```csharp
// Add new block type
public enum BlockType : byte
{
    // ... existing
    MyNewBlock = 10
}

// Add block color
BlockType.MyNewBlock => new Vector3(r, g, b),

// Add custom event
var evt = new GameEvent("MyEvent");
TriggerEvent(evt);

// Create addon
public class MyAddon : BaseAddon { ... }
```

## Summary

AERengine provides:
- ✅ **8 block types** with distinct colors
- ✅ **Full 3D movement** with mouse look
- ✅ **Block destruction** with raycasting
- ✅ **Block placement** with validation
- ✅ **Procedural terrain** generation
- ✅ **Event system** for extensibility
- ✅ **Addon system** for modding
- ✅ **Efficient rendering** with optimizations
- ✅ **Clean architecture** for learning
- ✅ **Complete documentation** for developers

Ready to explore and extend! 🎮
