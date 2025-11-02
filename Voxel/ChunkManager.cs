using System;
using System.Collections.Generic;
using System.Numerics;

namespace AERengine.Voxel;

/// <summary>
/// Manages all chunks in the world
/// </summary>
public class ChunkManager
{
    private Dictionary<Vector2, Chunk> _chunks;
    private Random _random;

    public ChunkManager()
    {
        _chunks = new Dictionary<Vector2, Chunk>();
        _random = new Random(12345);
    }

    public void Initialize()
    {
        // Generate initial chunks (3x3 grid)
        for (int x = -1; x <= 1; x++)
        {
            for (int z = -1; z <= 1; z++)
            {
                GenerateChunk(new Vector2(x, z));
            }
        }
    }

    private void GenerateChunk(Vector2 chunkPos)
    {
        Chunk chunk = new Chunk(new Vector3(chunkPos.X, 0, chunkPos.Y));
        
        // Simple terrain generation
        for (int x = 0; x < Chunk.CHUNK_SIZE; x++)
        {
            for (int z = 0; z < Chunk.CHUNK_SIZE; z++)
            {
                int worldX = (int)(chunkPos.X * Chunk.CHUNK_SIZE + x);
                int worldZ = (int)(chunkPos.Y * Chunk.CHUNK_SIZE + z);
                
                // Simple height map using sine waves
                float height = 8 + 
                    (float)(Math.Sin(worldX * 0.1) * 2) + 
                    (float)(Math.Cos(worldZ * 0.1) * 2);
                
                int terrainHeight = (int)height;

                for (int y = 0; y < Chunk.CHUNK_HEIGHT; y++)
                {
                    if (y < terrainHeight - 3)
                    {
                        chunk.SetBlock(x, y, z, new Block(BlockType.Stone));
                    }
                    else if (y < terrainHeight - 1)
                    {
                        chunk.SetBlock(x, y, z, new Block(BlockType.Dirt));
                    }
                    else if (y < terrainHeight)
                    {
                        chunk.SetBlock(x, y, z, new Block(BlockType.Grass));
                    }
                }
            }
        }

        _chunks[chunkPos] = chunk;
    }

    public Chunk? GetChunk(Vector2 chunkPos)
    {
        return _chunks.ContainsKey(chunkPos) ? _chunks[chunkPos] : null;
    }

    public Block GetBlock(int x, int y, int z)
    {
        int chunkX = (int)Math.Floor(x / (float)Chunk.CHUNK_SIZE);
        int chunkZ = (int)Math.Floor(z / (float)Chunk.CHUNK_SIZE);
        
        Vector2 chunkPos = new Vector2(chunkX, chunkZ);
        Chunk? chunk = GetChunk(chunkPos);
        
        if (chunk == null)
            return new Block(BlockType.Air);

        int localX = x - chunkX * Chunk.CHUNK_SIZE;
        int localZ = z - chunkZ * Chunk.CHUNK_SIZE;
        
        return chunk.GetBlock(localX, y, localZ);
    }

    public void SetBlock(int x, int y, int z, Block block)
    {
        int chunkX = (int)Math.Floor(x / (float)Chunk.CHUNK_SIZE);
        int chunkZ = (int)Math.Floor(z / (float)Chunk.CHUNK_SIZE);
        
        Vector2 chunkPos = new Vector2(chunkX, chunkZ);
        Chunk? chunk = GetChunk(chunkPos);
        
        if (chunk == null)
            return;

        int localX = x - chunkX * Chunk.CHUNK_SIZE;
        int localZ = z - chunkZ * Chunk.CHUNK_SIZE;
        
        chunk.SetBlock(localX, y, localZ, block);
    }

    public IEnumerable<Chunk> GetAllChunks()
    {
        return _chunks.Values;
    }
}
