using System;
using System.Numerics;
using AERengine.Core;
using AERengine.Rendering;

namespace AERengine.Voxel;

/// <summary>
/// Represents the voxel world with destruction and placement mechanics
/// </summary>
public class VoxelWorld
{
    private ChunkManager _chunkManager;
    private EventManager _eventManager;

    public VoxelWorld(EventManager eventManager)
    {
        _eventManager = eventManager;
        _chunkManager = new ChunkManager();
    }

    public void Initialize()
    {
        Console.WriteLine("Initializing voxel world...");
        _chunkManager.Initialize();
        
        // Trigger world initialized event
        var evt = new GameEvent("WorldInitialized");
        _eventManager.Trigger(evt);
    }

    public void Update(float deltaTime, Camera camera)
    {
        // Update chunks that need mesh regeneration
        foreach (var chunk in _chunkManager.GetAllChunks())
        {
            if (chunk.IsDirty())
            {
                chunk.GenerateMesh();
            }
        }
    }

    public void DestroyVoxel(Ray ray)
    {
        var hit = RaycastVoxel(ray, 10.0f);
        if (hit.HasValue)
        {
            _chunkManager.SetBlock(hit.Value.X, hit.Value.Y, hit.Value.Z, new Block(BlockType.Air));
            
            // Trigger voxel destroyed event
            var evt = new GameEvent("VoxelDestroyed");
            evt.Data["position"] = hit.Value;
            _eventManager.Trigger(evt);
            
            Console.WriteLine($"Destroyed voxel at {hit.Value}");
        }
    }

    public void PlaceVoxel(Ray ray, BlockType blockType)
    {
        var hit = RaycastVoxel(ray, 10.0f, true);
        if (hit.HasValue)
        {
            _chunkManager.SetBlock(hit.Value.X, hit.Value.Y, hit.Value.Z, new Block(blockType));
            
            // Trigger voxel placed event
            var evt = new GameEvent("VoxelPlaced");
            evt.Data["position"] = hit.Value;
            evt.Data["blockType"] = blockType;
            _eventManager.Trigger(evt);
            
            Console.WriteLine($"Placed {blockType} at {hit.Value}");
        }
    }

    private (int X, int Y, int Z)? RaycastVoxel(Ray ray, float maxDistance, bool returnPrevious = false)
    {
        Vector3 pos = ray.Origin;
        Vector3 dir = Vector3.Normalize(ray.Direction);
        float step = 0.1f;
        Vector3 prevPos = pos;

        for (float distance = 0; distance < maxDistance; distance += step)
        {
            pos += dir * step;
            
            int x = (int)Math.Floor(pos.X);
            int y = (int)Math.Floor(pos.Y);
            int z = (int)Math.Floor(pos.Z);

            Block block = _chunkManager.GetBlock(x, y, z);
            
            if (block.IsSolid())
            {
                if (returnPrevious)
                {
                    // Return the air block position before hitting solid
                    int px = (int)Math.Floor(prevPos.X);
                    int py = (int)Math.Floor(prevPos.Y);
                    int pz = (int)Math.Floor(prevPos.Z);
                    return (px, py, pz);
                }
                return (x, y, z);
            }
            
            prevPos = pos;
        }

        return null;
    }

    public ChunkManager GetChunkManager() => _chunkManager;
}

public struct Ray
{
    public Vector3 Origin;
    public Vector3 Direction;

    public Ray(Vector3 origin, Vector3 direction)
    {
        Origin = origin;
        Direction = direction;
    }
}
