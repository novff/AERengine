# Addon Development Guide

## Overview

AERengine features a powerful addon system that allows you to extend the game without modifying the core engine. Addons can:

- Add custom block types
- Respond to game events
- Modify world generation
- Add new gameplay mechanics
- Create custom UI elements
- Implement multiplayer features

## Creating Your First Addon

### Step 1: Create the Addon Class

Create a new C# file in the `Addons/` directory:

```csharp
using System;
using AERengine.Core;
using AERengine.Addons;
using AERengine.Voxel;

namespace AERengine.Addons.MyAddons;

public class MyFirstAddon : BaseAddon
{
    public override string Id => "my-first-addon";
    public override string Name => "My First Addon";
    public override string Version => "1.0.0";

    public override void OnLoad(Engine engine)
    {
        base.OnLoad(engine);
        Console.WriteLine($"[{Name}] Hello from my first addon!");
    }

    public override void OnUpdate(float deltaTime)
    {
        // Called every frame
    }

    public override void OnUnload()
    {
        base.OnUnload();
        Console.WriteLine($"[{Name}] Goodbye!");
    }
}
```

### Step 2: Build and Run

If the addon is in the main project:
```bash
dotnet build
dotnet run
```

If the addon is a separate DLL:
```bash
dotnet build -o ./Addons/MyAddon
dotnet run
```

## Event System

### Available Events

| Event Name | Description | Data Fields |
|------------|-------------|-------------|
| `WorldInitialized` | World finished loading | None |
| `VoxelDestroyed` | A voxel was destroyed | `position` (int, int, int) |
| `VoxelPlaced` | A voxel was placed | `position`, `blockType` |

### Subscribing to Events

```csharp
public override void OnLoad(Engine engine)
{
    base.OnLoad(engine);
    
    // Subscribe to events
    SubscribeToEvent("VoxelDestroyed", OnVoxelDestroyed);
    SubscribeToEvent("VoxelPlaced", OnVoxelPlaced);
}

private void OnVoxelDestroyed(GameEvent evt)
{
    if (evt.Data.ContainsKey("position"))
    {
        var pos = evt.Data["position"];
        Console.WriteLine($"Voxel destroyed at: {pos}");
    }
}
```

### Creating Custom Events

```csharp
// Trigger a custom event
var customEvent = new GameEvent("MyCustomEvent");
customEvent.Data["myData"] = "some value";
customEvent.Data["count"] = 42;
TriggerEvent(customEvent);

// Other addons can subscribe to it
SubscribeToEvent("MyCustomEvent", OnMyCustomEvent);
```

## Accessing Engine Systems

The `Engine` property gives you access to all engine systems:

```csharp
public override void OnLoad(Engine engine)
{
    base.OnLoad(engine);
    
    // Access the voxel world
    VoxelWorld world = Engine.World;
    
    // Access the renderer
    VulkanRenderer renderer = Engine.Renderer;
    
    // Access input
    InputManager input = Engine.Input;
    
    // Access event system
    EventManager events = Engine.Events;
}
```

## Modifying the World

### Placing Blocks

```csharp
public void PlaceCustomStructure()
{
    var chunkManager = Engine.World.GetChunkManager();
    
    // Build a 3x3x3 cube of stone
    for (int x = 0; x < 3; x++)
    {
        for (int y = 0; y < 3; y++)
        {
            for (int z = 0; z < 3; z++)
            {
                chunkManager.SetBlock(x, y, z, new Block(BlockType.Stone));
            }
        }
    }
}
```

### Reading Blocks

```csharp
public void CheckBlock(int x, int y, int z)
{
    var chunkManager = Engine.World.GetChunkManager();
    Block block = chunkManager.GetBlock(x, y, z);
    
    if (block.IsSolid())
    {
        Console.WriteLine($"Solid block at ({x}, {y}, {z}): {block.Type}");
    }
}
```

## Advanced Examples

### Example 1: Auto-Regenerating Blocks

```csharp
public class RegeneratingBlocksAddon : BaseAddon
{
    public override string Id => "regenerating-blocks";
    public override string Name => "Regenerating Blocks";
    public override string Version => "1.0.0";

    private List<(int x, int y, int z, BlockType type, float time)> _destroyedBlocks = new();

    public override void OnLoad(Engine engine)
    {
        base.OnLoad(engine);
        SubscribeToEvent("VoxelDestroyed", OnVoxelDestroyed);
    }

    private void OnVoxelDestroyed(GameEvent evt)
    {
        if (evt.Data.ContainsKey("position"))
        {
            var pos = ((int, int, int))evt.Data["position"];
            // Store destroyed block to regenerate in 5 seconds
            _destroyedBlocks.Add((pos.Item1, pos.Item2, pos.Item3, BlockType.Stone, 5.0f));
        }
    }

    public override void OnUpdate(float deltaTime)
    {
        for (int i = _destroyedBlocks.Count - 1; i >= 0; i--)
        {
            var block = _destroyedBlocks[i];
            block.time -= deltaTime;
            
            if (block.time <= 0)
            {
                // Regenerate the block
                Engine.World.GetChunkManager().SetBlock(
                    block.x, block.y, block.z, new Block(block.type));
                _destroyedBlocks.RemoveAt(i);
                Console.WriteLine($"Block regenerated at ({block.x}, {block.y}, {block.z})");
            }
            else
            {
                _destroyedBlocks[i] = block;
            }
        }
    }
}
```

### Example 2: Statistics Tracker

```csharp
public class StatsAddon : BaseAddon
{
    public override string Id => "stats-tracker";
    public override string Name => "Statistics Tracker";
    public override string Version => "1.0.0";

    private Dictionary<BlockType, int> _blocksDestroyed = new();
    private Dictionary<BlockType, int> _blocksPlaced = new();
    private float _playTime = 0;

    public override void OnLoad(Engine engine)
    {
        base.OnLoad(engine);
        SubscribeToEvent("VoxelDestroyed", OnVoxelDestroyed);
        SubscribeToEvent("VoxelPlaced", OnVoxelPlaced);
    }

    private void OnVoxelDestroyed(GameEvent evt)
    {
        // Track destroyed blocks by type
        // Implementation here
    }

    private void OnVoxelPlaced(GameEvent evt)
    {
        if (evt.Data.ContainsKey("blockType"))
        {
            var blockType = (BlockType)evt.Data["blockType"];
            if (!_blocksPlaced.ContainsKey(blockType))
                _blocksPlaced[blockType] = 0;
            _blocksPlaced[blockType]++;
        }
    }

    public override void OnUpdate(float deltaTime)
    {
        _playTime += deltaTime;
        
        // Print stats every 30 seconds
        if ((int)_playTime % 30 == 0)
        {
            PrintStats();
        }
    }

    private void PrintStats()
    {
        Console.WriteLine($"=== Game Statistics ===");
        Console.WriteLine($"Play Time: {_playTime:F1}s");
        Console.WriteLine($"Blocks Placed: {_blocksPlaced.Values.Sum()}");
        Console.WriteLine($"Blocks Destroyed: {_blocksDestroyed.Values.Sum()}");
    }
}
```

### Example 3: Custom World Generator

```csharp
public class CustomWorldGenAddon : BaseAddon
{
    public override string Id => "custom-world-gen";
    public override string Name => "Custom World Generator";
    public override string Version => "1.0.0";

    public override void OnLoad(Engine engine)
    {
        base.OnLoad(engine);
        SubscribeToEvent("WorldInitialized", OnWorldInitialized);
    }

    private void OnWorldInitialized(GameEvent evt)
    {
        GenerateCustomStructures();
    }

    private void GenerateCustomStructures()
    {
        var chunkManager = Engine.World.GetChunkManager();
        
        // Generate a pyramid
        int baseSize = 10;
        int height = 10;
        int startX = 0;
        int startZ = 0;
        
        for (int y = 0; y < height; y++)
        {
            int size = baseSize - y;
            for (int x = -size; x <= size; x++)
            {
                for (int z = -size; z <= size; z++)
                {
                    chunkManager.SetBlock(
                        startX + x, y, startZ + z, 
                        new Block(BlockType.Sand));
                }
            }
        }
        
        Console.WriteLine($"[{Name}] Generated pyramid structure!");
    }
}
```

## Best Practices

1. **Use meaningful IDs**: Make addon IDs unique and descriptive
2. **Handle errors gracefully**: Wrap risky code in try-catch blocks
3. **Clean up resources**: Unsubscribe from events in `OnUnload()`
4. **Document your addon**: Add comments and README files
5. **Test thoroughly**: Test with other addons enabled
6. **Version your addon**: Use semantic versioning (major.minor.patch)

## Debugging Addons

### Enable Console Output

```csharp
Console.WriteLine($"[{Name}] Debug: Variable value = {value}");
```

### Check Addon Loading

The engine prints loaded addons on startup:
```
Loading addons from: ./Addons
  Loaded addon: My Addon v1.0.0
Loaded 1 addon(s)
```

### Common Issues

**Addon not loading:**
- Check that class implements `IAddon`
- Ensure class is public and not abstract
- Verify DLL is in `./Addons` directory

**Events not firing:**
- Check event name spelling
- Ensure subscription happens in `OnLoad()`
- Verify event is actually triggered

**Null reference errors:**
- Check that `Engine` is not null
- Verify world is initialized before accessing

## Publishing Your Addon

1. Build your addon as a DLL
2. Create a README with installation instructions
3. List dependencies and compatibility
4. Share on GitHub or game forums

## Example Addon Template

```csharp
using System;
using AERengine.Core;
using AERengine.Addons;

namespace AERengine.Addons.YourName;

/// <summary>
/// Description of what your addon does
/// </summary>
public class YourAddon : BaseAddon
{
    public override string Id => "your-addon-id";
    public override string Name => "Your Addon Name";
    public override string Version => "1.0.0";

    public override void OnLoad(Engine engine)
    {
        base.OnLoad(engine);
        // Initialize your addon
        // Subscribe to events
    }

    public override void OnUpdate(float deltaTime)
    {
        // Per-frame logic
    }

    public override void OnUnload()
    {
        // Cleanup
        base.OnUnload();
    }
}
```

Happy addon development! 🎮
