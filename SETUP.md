# Setup Guide for AERengine Voxel Game

## Prerequisites

### 1. Install .NET 6.0 SDK

**Windows:**
- Download from: https://dotnet.microsoft.com/download/dotnet/6.0
- Run the installer
- Verify installation: `dotnet --version`

**Linux (Ubuntu/Debian):**
```bash
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt-get update
sudo apt-get install -y dotnet-sdk-6.0
```

**macOS:**
```bash
brew install --cask dotnet-sdk
```

### 2. Install OpenGL Dependencies (Linux only)

```bash
sudo apt-get install -y libgl1-mesa-dev libglu1-mesa-dev
```

## Building the Project

### Option 1: Using the build script (Linux/macOS)

```bash
chmod +x build.sh
./build.sh
```

### Option 2: Manual build

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build --configuration Release
```

## Running the Game

### Development Mode
```bash
dotnet run
```

### Release Mode
```bash
dotnet run --configuration Release
```

### Direct Execution
```bash
./bin/Release/net6.0/AERengine
```

## Troubleshooting

### "dotnet: command not found"
- Make sure .NET SDK is installed
- Add dotnet to your PATH
- Restart your terminal

### OpenGL Errors on Linux
- Install mesa drivers: `sudo apt-get install mesa-utils`
- Update graphics drivers

### Missing Dependencies
- Run: `dotnet restore`
- Check internet connection

### Build Errors
- Clean the project: `dotnet clean`
- Remove bin/ and obj/ directories
- Rebuild: `dotnet build`

## Development

### Project Structure
```
AERengine/
├── Core/              # Engine core systems
├── Voxel/             # Voxel world implementation
├── Rendering/         # Graphics rendering
├── Input/             # Input handling
├── Addons/            # Plugin system
│   └── SampleAddons/  # Example addons
├── Render/            # Legacy code
├── Main.cs            # Entry point
└── AERengine.csproj   # Project configuration
```

### Creating Addons

1. Create a new C# class implementing `IAddon` or extending `BaseAddon`
2. Compile as a separate DLL or include in the main project
3. Place DLL in `./Addons` directory (if external)
4. Run the game - addon will auto-load

### Debugging

Run with debug configuration:
```bash
dotnet run --configuration Debug
```

Enable verbose logging by modifying the Engine class.

## Performance Tips

- **Release builds** are significantly faster than Debug builds
- Use `dotnet run -c Release` for better performance
- Adjust chunk render distance in `ChunkManager.cs`
- Optimize mesh generation in `Chunk.cs`

## Next Steps

1. Build the project
2. Run the game
3. Explore the voxel world
4. Try creating custom addons
5. Modify block types and world generation

Enjoy building with AERengine!
