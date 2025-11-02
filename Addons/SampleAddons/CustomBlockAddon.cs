using System;
using AERengine.Core;
using AERengine.Voxel;

namespace AERengine.Addons.SampleAddons;

/// <summary>
/// Sample addon that demonstrates the addon system
/// Adds custom block types and responds to voxel events
/// </summary>
public class CustomBlockAddon : BaseAddon
{
    public override string Id => "custom-blocks";
    public override string Name => "Custom Blocks Addon";
    public override string Version => "1.0.0";

    private int _blocksDestroyed = 0;
    private int _blocksPlaced = 0;

    public override void OnLoad(Engine engine)
    {
        base.OnLoad(engine);

        // Subscribe to voxel events
        SubscribeToEvent("VoxelDestroyed", OnVoxelDestroyed);
        SubscribeToEvent("VoxelPlaced", OnVoxelPlaced);
        SubscribeToEvent("WorldInitialized", OnWorldInitialized);

        Console.WriteLine($"[{Name}] Custom block types registered!");
        Console.WriteLine($"[{Name}] Listening for voxel events...");
    }

    private void OnWorldInitialized(GameEvent evt)
    {
        Console.WriteLine($"[{Name}] World has been initialized!");
        Console.WriteLine($"[{Name}] You can now destroy and place blocks!");
        Console.WriteLine($"[{Name}] Controls:");
        Console.WriteLine($"  - WASD: Move");
        Console.WriteLine($"  - Space/Shift: Up/Down");
        Console.WriteLine($"  - Mouse: Look around");
        Console.WriteLine($"  - Left Click: Destroy block");
        Console.WriteLine($"  - Right Click: Place block");
        Console.WriteLine($"  - ESC: Exit");
    }

    private void OnVoxelDestroyed(GameEvent evt)
    {
        _blocksDestroyed++;
        
        if (evt.Data.ContainsKey("position"))
        {
            var pos = evt.Data["position"];
            Console.WriteLine($"[{Name}] Block destroyed at {pos}! Total destroyed: {_blocksDestroyed}");
        }

        // Trigger custom event
        var customEvent = new GameEvent("CustomBlockEvent");
        customEvent.Data["action"] = "destroyed";
        customEvent.Data["count"] = _blocksDestroyed;
        TriggerEvent(customEvent);
    }

    private void OnVoxelPlaced(GameEvent evt)
    {
        _blocksPlaced++;
        
        if (evt.Data.ContainsKey("position") && evt.Data.ContainsKey("blockType"))
        {
            var pos = evt.Data["position"];
            var blockType = evt.Data["blockType"];
            Console.WriteLine($"[{Name}] {blockType} block placed at {pos}! Total placed: {_blocksPlaced}");
        }

        // Trigger custom event
        var customEvent = new GameEvent("CustomBlockEvent");
        customEvent.Data["action"] = "placed";
        customEvent.Data["count"] = _blocksPlaced;
        TriggerEvent(customEvent);
    }

    public override void OnUpdate(float deltaTime)
    {
        // Could add periodic logic here
        // For example, checking for achievements, spawning particles, etc.
    }

    public override void OnUnload()
    {
        Console.WriteLine($"[{Name}] Final stats:");
        Console.WriteLine($"  - Blocks destroyed: {_blocksDestroyed}");
        Console.WriteLine($"  - Blocks placed: {_blocksPlaced}");
        base.OnUnload();
    }
}
