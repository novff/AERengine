# Quick Start Guide

Get up and running with AERengine in 5 minutes!

## Prerequisites

- .NET 6.0 SDK ([Download](https://dotnet.microsoft.com/download/dotnet/6.0))
- OpenGL 4.6 compatible graphics card

## Installation

### 1. Clone or Download the Project

```bash
git clone <repository-url>
cd AERengine
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Build the Project

```bash
dotnet build
```

### 4. Run the Game

```bash
dotnet run
```

## First Steps

### Controls

| Key | Action |
|-----|--------|
| W/A/S/D | Move forward/left/backward/right |
| Space | Move up |
| Left Shift | Move down |
| Mouse | Look around |
| Left Click | Destroy block |
| Right Click | Place block |
| ESC | Exit game |

### What You'll See

1. **Console Output**: Engine initialization messages
2. **Game Window**: 3D voxel world with terrain
3. **Sample Addon**: Messages from the CustomBlockAddon

### Try These Actions

1. **Move around**: Use WASD and mouse to explore
2. **Destroy a block**: Left-click on any block
3. **Place a block**: Right-click in empty space
4. **Watch the console**: See addon messages for each action

## Project Structure

```
AERengine/
├── Core/              # Engine core
├── Voxel/             # World and blocks
├── Rendering/         # Graphics
├── Input/             # Controls
├── Addons/            # Plugin system
│   └── SampleAddons/  # Example addon
├── Main.cs            # Entry point
└── README.md          # Documentation
```

## Next Steps

### 1. Explore the Code

Start with these files:
- `Main.cs` - Entry point
- `Core/Engine.cs` - Main engine loop
- `Addons/SampleAddons/CustomBlockAddon.cs` - Example addon

### 2. Create Your First Addon

See `ADDON_DEVELOPMENT.md` for a complete guide.

Quick example:
```csharp
public class MyAddon : BaseAddon
{
    public override string Id => "my-addon";
    public override string Name => "My Addon";
    public override string Version => "1.0.0";

    public override void OnLoad(Engine engine)
    {
        base.OnLoad(engine);
        Console.WriteLine("Hello from my addon!");
    }
}
```

### 3. Modify the World

Edit `Voxel/ChunkManager.cs` to change terrain generation:
```csharp
// Change this line to adjust terrain height
float height = 8 + 
    (float)(Math.Sin(worldX * 0.1) * 2) + 
    (float)(Math.Cos(worldZ * 0.1) * 2);
```

### 4. Add New Block Types

Edit `Voxel/Block.cs`:
```csharp
public enum BlockType : byte
{
    // ... existing types
    MyNewBlock = 10
}

// Add color in BlockData.GetBlockColor()
BlockType.MyNewBlock => new Vector3(1.0f, 0.5f, 0.0f), // Orange
```

## Troubleshooting

### Game won't start

**Error**: "dotnet: command not found"
- **Solution**: Install .NET 6.0 SDK

**Error**: OpenGL errors
- **Solution**: Update graphics drivers

### Performance issues

- Run in Release mode: `dotnet run -c Release`
- Reduce chunk count in `ChunkManager.Initialize()`

### Addon not loading

- Check that class implements `IAddon`
- Ensure class is public
- Verify it's in the correct namespace

## Resources

- **Full Documentation**: See `README.md`
- **Addon Development**: See `ADDON_DEVELOPMENT.md`
- **Architecture**: See `ARCHITECTURE.md`
- **Setup Guide**: See `SETUP.md`

## Community

- Report bugs: Create an issue
- Share addons: Submit a pull request
- Ask questions: Open a discussion

## Example Session

```bash
$ dotnet run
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

# Game window opens, you can now play!

[Custom Blocks Addon] Block destroyed at (5, 8, 3)! Total destroyed: 1
[Custom Blocks Addon] Stone block placed at (5, 9, 3)! Total placed: 1

# Press ESC to exit

Shutting down engine...
Unloading addons...
  Unloaded addon: Custom Blocks Addon
[Custom Blocks Addon] Final stats:
  - Blocks destroyed: 5
  - Blocks placed: 3

Thanks for playing!
```

## Have Fun!

You're now ready to explore, modify, and extend AERengine. Happy coding! 🎮
