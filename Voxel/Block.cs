using System.Numerics;

namespace AERengine.Voxel;

/// <summary>
/// Types of blocks in the game
/// </summary>
public enum BlockType : byte
{
    Air = 0,
    Grass = 1,
    Dirt = 2,
    Stone = 3,
    Sand = 4,
    Wood = 5,
    Leaves = 6,
    Water = 7,
    Custom = 255 // For addon-defined blocks
}

/// <summary>
/// Represents a single voxel/block
/// </summary>
public struct Block
{
    public BlockType Type;
    public byte CustomId; // For custom addon blocks

    public Block(BlockType type, byte customId = 0)
    {
        Type = type;
        CustomId = customId;
    }

    public bool IsAir() => Type == BlockType.Air;
    public bool IsSolid() => Type != BlockType.Air && Type != BlockType.Water;
}

/// <summary>
/// Block properties and rendering data
/// </summary>
public static class BlockData
{
    public static Vector3 GetBlockColor(BlockType type)
    {
        return type switch
        {
            BlockType.Grass => new Vector3(0.2f, 0.8f, 0.2f),
            BlockType.Dirt => new Vector3(0.6f, 0.4f, 0.2f),
            BlockType.Stone => new Vector3(0.5f, 0.5f, 0.5f),
            BlockType.Sand => new Vector3(0.9f, 0.9f, 0.6f),
            BlockType.Wood => new Vector3(0.4f, 0.25f, 0.1f),
            BlockType.Leaves => new Vector3(0.1f, 0.6f, 0.1f),
            BlockType.Water => new Vector3(0.2f, 0.4f, 0.8f),
            _ => new Vector3(1.0f, 0.0f, 1.0f) // Magenta for unknown
        };
    }

    public static bool IsTransparent(BlockType type)
    {
        return type == BlockType.Air || type == BlockType.Water || type == BlockType.Leaves;
    }
}
