using System;
using System.Numerics;
using System.Collections.Generic;

namespace AERengine.Voxel;

/// <summary>
/// A chunk of voxels (16x16x16)
/// </summary>
public class Chunk
{
    public const int CHUNK_SIZE = 16;
    public const int CHUNK_HEIGHT = 16;
    
    public Vector3 Position { get; private set; }
    private Block[,,] _blocks;
    private bool _isDirty;
    private List<float> _vertices;
    private List<uint> _indices;

    public Chunk(Vector3 position)
    {
        Position = position;
        _blocks = new Block[CHUNK_SIZE, CHUNK_HEIGHT, CHUNK_SIZE];
        _isDirty = true;
        _vertices = new List<float>();
        _indices = new List<uint>();
        
        // Initialize with air
        for (int x = 0; x < CHUNK_SIZE; x++)
        {
            for (int y = 0; y < CHUNK_HEIGHT; y++)
            {
                for (int z = 0; z < CHUNK_SIZE; z++)
                {
                    _blocks[x, y, z] = new Block(BlockType.Air);
                }
            }
        }
    }

    public Block GetBlock(int x, int y, int z)
    {
        if (x < 0 || x >= CHUNK_SIZE || y < 0 || y >= CHUNK_HEIGHT || z < 0 || z >= CHUNK_SIZE)
            return new Block(BlockType.Air);
        return _blocks[x, y, z];
    }

    public void SetBlock(int x, int y, int z, Block block)
    {
        if (x < 0 || x >= CHUNK_SIZE || y < 0 || y >= CHUNK_HEIGHT || z < 0 || z >= CHUNK_SIZE)
            return;
        _blocks[x, y, z] = block;
        _isDirty = true;
    }

    public bool IsDirty() => _isDirty;

    public void GenerateMesh()
    {
        _vertices.Clear();
        _indices.Clear();
        uint vertexCount = 0;

        for (int x = 0; x < CHUNK_SIZE; x++)
        {
            for (int y = 0; y < CHUNK_HEIGHT; y++)
            {
                for (int z = 0; z < CHUNK_SIZE; z++)
                {
                    Block block = _blocks[x, y, z];
                    if (block.IsAir()) continue;

                    Vector3 blockPos = new Vector3(x, y, z);
                    Vector3 color = BlockData.GetBlockColor(block.Type);

                    // Check each face and add if visible
                    if (ShouldRenderFace(x, y + 1, z)) // Top
                        AddFace(blockPos, 0, color, ref vertexCount);
                    if (ShouldRenderFace(x, y - 1, z)) // Bottom
                        AddFace(blockPos, 1, color, ref vertexCount);
                    if (ShouldRenderFace(x, y, z + 1)) // Front
                        AddFace(blockPos, 2, color, ref vertexCount);
                    if (ShouldRenderFace(x, y, z - 1)) // Back
                        AddFace(blockPos, 3, color, ref vertexCount);
                    if (ShouldRenderFace(x + 1, y, z)) // Right
                        AddFace(blockPos, 4, color, ref vertexCount);
                    if (ShouldRenderFace(x - 1, y, z)) // Left
                        AddFace(blockPos, 5, color, ref vertexCount);
                }
            }
        }

        _isDirty = false;
    }

    private bool ShouldRenderFace(int x, int y, int z)
    {
        Block neighbor = GetBlock(x, y, z);
        return neighbor.IsAir() || BlockData.IsTransparent(neighbor.Type);
    }

    private void AddFace(Vector3 pos, int face, Vector3 color, ref uint vertexCount)
    {
        Vector3[] faceVertices = GetFaceVertices(pos, face);
        
        foreach (var vertex in faceVertices)
        {
            _vertices.Add(vertex.X + Position.X * CHUNK_SIZE);
            _vertices.Add(vertex.Y);
            _vertices.Add(vertex.Z + Position.Z * CHUNK_SIZE);
            _vertices.Add(color.X);
            _vertices.Add(color.Y);
            _vertices.Add(color.Z);
        }

        // Two triangles per face
        _indices.Add(vertexCount + 0);
        _indices.Add(vertexCount + 1);
        _indices.Add(vertexCount + 2);
        _indices.Add(vertexCount + 2);
        _indices.Add(vertexCount + 3);
        _indices.Add(vertexCount + 0);

        vertexCount += 4;
    }

    private Vector3[] GetFaceVertices(Vector3 pos, int face)
    {
        return face switch
        {
            0 => new[] { // Top
                pos + new Vector3(0, 1, 0), pos + new Vector3(1, 1, 0),
                pos + new Vector3(1, 1, 1), pos + new Vector3(0, 1, 1)
            },
            1 => new[] { // Bottom
                pos + new Vector3(0, 0, 1), pos + new Vector3(1, 0, 1),
                pos + new Vector3(1, 0, 0), pos + new Vector3(0, 0, 0)
            },
            2 => new[] { // Front
                pos + new Vector3(0, 0, 1), pos + new Vector3(1, 0, 1),
                pos + new Vector3(1, 1, 1), pos + new Vector3(0, 1, 1)
            },
            3 => new[] { // Back
                pos + new Vector3(1, 0, 0), pos + new Vector3(0, 0, 0),
                pos + new Vector3(0, 1, 0), pos + new Vector3(1, 1, 0)
            },
            4 => new[] { // Right
                pos + new Vector3(1, 0, 1), pos + new Vector3(1, 0, 0),
                pos + new Vector3(1, 1, 0), pos + new Vector3(1, 1, 1)
            },
            5 => new[] { // Left
                pos + new Vector3(0, 0, 0), pos + new Vector3(0, 0, 1),
                pos + new Vector3(0, 1, 1), pos + new Vector3(0, 1, 0)
            },
            _ => new Vector3[4]
        };
    }

    public float[] GetVertices() => _vertices.ToArray();
    public uint[] GetIndices() => _indices.ToArray();
}
