# AERengine Documentation Index

Welcome to AERengine - A modular Minecraft-like voxel game engine!

## 📚 Documentation Guide

### For New Users

Start here to get up and running quickly:

1. **[QUICKSTART.md](QUICKSTART.md)** ⭐ START HERE
   - 5-minute quick start guide
   - Basic controls and gameplay
   - First steps with the engine

2. **[SETUP.md](SETUP.md)**
   - Detailed installation instructions
   - Prerequisites and dependencies
   - Troubleshooting common issues

3. **[README.md](README.md)**
   - Project overview
   - Feature list
   - Basic usage examples

### For Developers

Learn about the architecture and how to extend the engine:

4. **[ARCHITECTURE.md](ARCHITECTURE.md)**
   - System architecture overview
   - Module breakdown
   - Data flow diagrams
   - Design patterns used

5. **[ADDON_DEVELOPMENT.md](ADDON_DEVELOPMENT.md)** ⭐ FOR MODDERS
   - Complete addon development guide
   - Event system documentation
   - Advanced examples
   - Best practices

6. **[FEATURES.md](FEATURES.md)**
   - Detailed feature descriptions
   - Visual guides
   - Performance information
   - Extension points

### For Project Managers

Understand the project scope and implementation:

7. **[PROJECT_SUMMARY.md](PROJECT_SUMMARY.md)** ⭐ COMPREHENSIVE OVERVIEW
   - Complete project summary
   - What was built
   - Technical specifications
   - Testing checklist

## 🗂️ Project Structure

```
AERengine/
│
├── 📖 Documentation Files
│   ├── INDEX.md                    ← You are here
│   ├── QUICKSTART.md               ← Start here for new users
│   ├── README.md                   ← Project overview
│   ├── SETUP.md                    ← Installation guide
│   ├── ADDON_DEVELOPMENT.md        ← Addon creation guide
│   ├── ARCHITECTURE.md             ← Technical architecture
│   ├── FEATURES.md                 ← Feature descriptions
│   └── PROJECT_SUMMARY.md          ← Complete summary
│
├── 🎮 Core Engine
│   ├── Main.cs                     ← Entry point
│   └── Core/
│       ├── Engine.cs               ← Main engine class
│       ├── IAddon.cs               ← Addon interface
│       └── GameEvent.cs            ← Event system
│
├── 🧱 Voxel System
│   └── Voxel/
│       ├── Block.cs                ← Block types and data
│       ├── Chunk.cs                ← Chunk with meshing
│       ├── ChunkManager.cs         ← World management
│       └── VoxelWorld.cs           ← World interface
│
├── 🎨 Rendering System
│   └── Rendering/
│       ├── VulkanRenderer.cs       ← OpenGL renderer
│       └── Camera.cs               ← FPS camera
│
├── 🎮 Input System
│   └── Input/
│       └── InputManager.cs         ← Input handling
│
├── 🔌 Addon System
│   └── Addons/
│       ├── AddonManager.cs         ← Addon loader
│       ├── BaseAddon.cs            ← Addon base class
│       └── SampleAddons/
│           └── CustomBlockAddon.cs ← Example addon
│
├── 🔧 Build Files
│   ├── AERengine.csproj            ← Project configuration
│   ├── AERengine.sln               ← Solution file
│   └── build.sh                    ← Build script
│
└── 📦 Legacy Code
    └── Render/                     ← Original rendering code
        ├── Gwindow.cs
        └── Window.cs
```

## 🚀 Quick Navigation

### I want to...

**...run the game**
→ See [QUICKSTART.md](QUICKSTART.md) - Section "Running the Game"

**...understand the controls**
→ See [FEATURES.md](FEATURES.md) - Section "Controls Reference"

**...create an addon**
→ See [ADDON_DEVELOPMENT.md](ADDON_DEVELOPMENT.md) - Section "Creating Your First Addon"

**...modify block types**
→ See [FEATURES.md](FEATURES.md) - Section "Block Types"
→ See [ADDON_DEVELOPMENT.md](ADDON_DEVELOPMENT.md) - Section "Extensibility"

**...understand the architecture**
→ See [ARCHITECTURE.md](ARCHITECTURE.md) - Complete technical overview

**...fix build issues**
→ See [SETUP.md](SETUP.md) - Section "Troubleshooting"

**...see what was implemented**
→ See [PROJECT_SUMMARY.md](PROJECT_SUMMARY.md) - Section "What Was Built"

**...understand performance**
→ See [FEATURES.md](FEATURES.md) - Section "Performance Features"
→ See [ARCHITECTURE.md](ARCHITECTURE.md) - Section "Performance Considerations"

## 📋 File Reference

### Source Code Files (15 files)

**Core Engine (3 files)**
- `Main.cs` - Application entry point
- `Core/Engine.cs` - Main engine loop and coordination
- `Core/GameEvent.cs` - Event system implementation
- `Core/IAddon.cs` - Addon interface definition

**Voxel System (4 files)**
- `Voxel/Block.cs` - Block types and properties
- `Voxel/Chunk.cs` - Chunk data and mesh generation
- `Voxel/ChunkManager.cs` - Multi-chunk management
- `Voxel/VoxelWorld.cs` - World interface and raycasting

**Rendering (2 files)**
- `Rendering/VulkanRenderer.cs` - OpenGL rendering system
- `Rendering/Camera.cs` - First-person camera

**Input (1 file)**
- `Input/InputManager.cs` - Keyboard and mouse handling

**Addons (3 files)**
- `Addons/AddonManager.cs` - Addon loading and lifecycle
- `Addons/BaseAddon.cs` - Base class for addons
- `Addons/SampleAddons/CustomBlockAddon.cs` - Example addon

**Legacy (2 files)**
- `Render/Gwindow.cs` - Original window implementation
- `Render/Window.cs` - Original window wrapper

### Documentation Files (8 files)

- `INDEX.md` - This file (documentation index)
- `QUICKSTART.md` - Quick start guide (5 minutes)
- `README.md` - Main project documentation
- `SETUP.md` - Installation and setup guide
- `ADDON_DEVELOPMENT.md` - Addon development guide
- `ARCHITECTURE.md` - Technical architecture
- `FEATURES.md` - Feature descriptions
- `PROJECT_SUMMARY.md` - Complete project summary

### Configuration Files (3 files)

- `AERengine.csproj` - C# project configuration
- `AERengine.sln` - Visual Studio solution
- `build.sh` - Build automation script

## 🎯 Learning Path

### Beginner Path

1. Read [QUICKSTART.md](QUICKSTART.md)
2. Run the game
3. Explore the controls
4. Read [FEATURES.md](FEATURES.md)
5. Try the sample addon

### Developer Path

1. Read [QUICKSTART.md](QUICKSTART.md)
2. Read [ARCHITECTURE.md](ARCHITECTURE.md)
3. Study the source code
4. Read [ADDON_DEVELOPMENT.md](ADDON_DEVELOPMENT.md)
5. Create your first addon

### Advanced Path

1. Read all documentation
2. Study the architecture
3. Modify core systems
4. Implement new features
5. Contribute back

## 🔍 Code Examples

### Quick Code Reference

**Running the Engine:**
```csharp
Engine engine = new Engine();
engine.Initialize(1280, 720, "AERengine");
engine.Run();
```

**Creating an Addon:**
```csharp
public class MyAddon : BaseAddon
{
    public override string Id => "my-addon";
    public override string Name => "My Addon";
    public override string Version => "1.0.0";
    
    public override void OnLoad(Engine engine)
    {
        base.OnLoad(engine);
        SubscribeToEvent("VoxelDestroyed", OnVoxelDestroyed);
    }
}
```

**Placing a Block:**
```csharp
var chunkManager = engine.World.GetChunkManager();
chunkManager.SetBlock(x, y, z, new Block(BlockType.Stone));
```

## 📊 Statistics

- **Total Files**: 26 files
- **Source Code**: 15 C# files
- **Documentation**: 8 Markdown files
- **Configuration**: 3 files
- **Lines of Code**: ~2,500+ lines
- **Documentation**: ~3,000+ lines

## 🎓 Key Concepts

### Core Concepts

1. **Voxels** - 3D pixels that make up the world
2. **Chunks** - 16×16×16 groups of voxels
3. **Meshing** - Converting voxels to renderable geometry
4. **Raycasting** - Finding which block the player is looking at
5. **Events** - Communication between systems
6. **Addons** - Plugins that extend functionality

### Technical Concepts

1. **Greedy Meshing** - Optimization technique
2. **Face Culling** - Only render visible faces
3. **Dirty Flagging** - Only update changed chunks
4. **Component Architecture** - Modular system design
5. **Event-Driven Design** - Decoupled communication
6. **Reflection** - Dynamic addon loading

## 🛠️ Tools and Technologies

- **Language**: C# 10
- **Framework**: .NET 6.0
- **Graphics**: OpenGL 4.6 (OpenTK)
- **Future**: Vulkan (Silk.NET)
- **Math**: System.Numerics
- **Build**: dotnet CLI

## 📞 Getting Help

### Documentation

1. Check the relevant documentation file
2. Search for keywords in INDEX.md
3. Review code examples

### Common Issues

- **Build errors**: See [SETUP.md](SETUP.md)
- **Runtime errors**: See [SETUP.md](SETUP.md) - Troubleshooting
- **Addon issues**: See [ADDON_DEVELOPMENT.md](ADDON_DEVELOPMENT.md)
- **Performance**: See [FEATURES.md](FEATURES.md) - Performance

## 🎉 Next Steps

1. **Run the game**: Follow [QUICKSTART.md](QUICKSTART.md)
2. **Explore**: Try all the controls and features
3. **Learn**: Read the documentation
4. **Create**: Build your first addon
5. **Extend**: Add new features
6. **Share**: Contribute your addons

## 📝 Version Information

- **Project**: AERengine
- **Version**: 1.0.0
- **Status**: Complete and Functional
- **Last Updated**: 2025
- **License**: Open for learning and modification

---

**Happy coding! 🎮**

For the best experience, start with [QUICKSTART.md](QUICKSTART.md) and then explore the other documentation as needed.
