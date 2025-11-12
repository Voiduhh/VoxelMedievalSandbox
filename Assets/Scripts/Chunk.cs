using SimplexNoise;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    private Voxel[,,] voxels;
    private int chunkSize = 16;

    private List<Vector3> vertices = new List<Vector3>();
    private List<int> triangles = new List<int>();

    private List<Vector2> uvs = new List<Vector2>();

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    private MeshCollider meshCollider;

    private void GenerateMesh()
    {
        // Clear lists before generating mesh
        vertices.Clear();
        triangles.Clear();
        uvs.Clear();

        // Check if voxels are initialized
        if (voxels == null)
        {
            Debug.LogWarning("Attempted to generate mesh before voxels were initialized!");
            return;
        }

        //Make sure voxels are initialized
        IterateVoxels();

        if (vertices.Count > 0)
        {
            Mesh mesh = meshFilter.mesh;
            if (mesh == null)
            {
                mesh = new Mesh();
            }
            else
            {
                mesh.Clear();
            }

            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangles.ToArray();
            mesh.uv = uvs.ToArray();

            //Important for lighting
            mesh.RecalculateNormals();

            meshFilter.mesh = mesh;
            meshCollider.sharedMesh = mesh;

            //Apply a basic material
            meshRenderer.material = World.Instance.voxelMaterial;
        }
        else
        {
            // If there are no vertices, clear the mesh
            if (meshFilter.mesh != null)
            {
                meshFilter.mesh.Clear();
            }
        }
    }

    private void InitializeVoxels(NativeArray<Voxel> voxelData)
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    int index = x * chunkSize * chunkSize + y * chunkSize + z;
                    Voxel voxel = voxelData[index];

                    Vector3 worldPos = transform.position + new Vector3(x, y, z);

                    voxels[x, y, z] = new Voxel(worldPos, voxel.Type, voxel.IsActive);
                }
            }
        }
    }

    private void GenerateVoxelData(Vector3 chunkWorldPosition)
    {
        //This method can be expanded to use jobs for better performance
        int totalVoxels = chunkSize * chunkSize * chunkSize;
        NativeArray<Voxel> voxelArray = new NativeArray<Voxel>(totalVoxels, Allocator.TempJob);

        VoxelTypeDeterminationJob voxelJob = new VoxelTypeDeterminationJob
        {
            voxels = voxelArray,
            chunkSize = this.chunkSize,
            maxHeight = World.Instance.maxHeight,
            noiseScale = World.Instance.noiseScale,
            chunkPosition = chunkWorldPosition
        };

        JobHandle jobHandle = voxelJob.Schedule();
        jobHandle.Complete();

        //Use voxel data to initialize voxels
        InitializeVoxels(voxelArray);
        voxelArray.Dispose();
    }

    public void IterateVoxels()
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    ProcessVoxel(x, y, z);
                }
            }
        }
    }

    private void AddFaceToMesh(int x, int y, int z, int faceIndex)
    {
        // Add a single voxel face with correct winding order
        if (faceIndex == 0) // Top face (y+1)
        {
            vertices.Add(new Vector3(x, y + 1, z + 1));
            vertices.Add(new Vector3(x + 1, y + 1, z + 1));
            vertices.Add(new Vector3(x + 1, y + 1, z));
            vertices.Add(new Vector3(x, y + 1, z));
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(0, 1));
        }
        else if (faceIndex == 1) // Bottom face (y)
        {
            vertices.Add(new Vector3(x, y, z));
            vertices.Add(new Vector3(x + 1, y, z));
            vertices.Add(new Vector3(x + 1, y, z + 1));
            vertices.Add(new Vector3(x, y, z + 1));
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(0, 1));
        }
        else if (faceIndex == 2) // Left face (x)
        {
            vertices.Add(new Vector3(x, y, z + 1));
            vertices.Add(new Vector3(x, y + 1, z + 1));
            vertices.Add(new Vector3(x, y + 1, z));
            vertices.Add(new Vector3(x, y, z));
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(0, 1));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(1, 0));
        }
        else if (faceIndex == 3) // Right face (x+1)
        {
            vertices.Add(new Vector3(x + 1, y, z));
            vertices.Add(new Vector3(x + 1, y + 1, z));
            vertices.Add(new Vector3(x + 1, y + 1, z + 1));
            vertices.Add(new Vector3(x + 1, y, z + 1));
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(0, 1));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(1, 0));
        }
        else if (faceIndex == 4) // Front face (z+1)
        {
            vertices.Add(new Vector3(x + 1, y, z + 1));
            vertices.Add(new Vector3(x + 1, y + 1, z + 1));
            vertices.Add(new Vector3(x, y + 1, z + 1));
            vertices.Add(new Vector3(x, y, z + 1));
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(0, 1));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(1, 0));
        }
        else if (faceIndex == 5) // Back face (z)
        {
            vertices.Add(new Vector3(x, y, z));
            vertices.Add(new Vector3(x, y + 1, z));
            vertices.Add(new Vector3(x + 1, y + 1, z));
            vertices.Add(new Vector3(x + 1, y, z));
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(0, 1));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(1, 0));
        }

        AddTriangleIndices();
    }

    private void AddTriangleIndices()
    {
        int vertCount = vertices.Count;
        // First triangle
        triangles.Add(vertCount - 4);
        triangles.Add(vertCount - 3);
        triangles.Add(vertCount - 2);
        // Second triangle
        triangles.Add(vertCount - 4);
        triangles.Add(vertCount - 2);
        triangles.Add(vertCount - 1);
    }

    public void InitializeChunk(int size)
    {
        this.chunkSize = size;
        voxels = new Voxel[size, size, size];
        GenerateVoxelData(transform.position);

        // Ensure mesh components exist
        if (meshFilter == null)
        {
            meshFilter = gameObject.GetComponent<MeshFilter>();
            if (meshFilter == null)
                meshFilter = gameObject.AddComponent<MeshFilter>();
        }
        if (meshRenderer == null)
        {
            meshRenderer = gameObject.GetComponent<MeshRenderer>();
            if (meshRenderer == null)
                meshRenderer = gameObject.AddComponent<MeshRenderer>();
        }
        if (meshCollider == null)
        {
            meshCollider = gameObject.GetComponent<MeshCollider>();
            if (meshCollider == null)
                meshCollider = gameObject.AddComponent<MeshCollider>();
        }

        GenerateMesh();
    }

    private void ProcessVoxel(int x, int y, int z)
    {
        if (voxels == null || x < 0 || x >= voxels.GetLength(0) ||
           y < 0 || y >= voxels.GetLength(1) ||
           z < 0 || z >= voxels.GetLength(2))
        {
            return;
        }
        Voxel voxel = voxels[x, y, z];
        if (voxel.IsActive)
        {
            // Add voxel processing logic here (e.g., mesh generation)
            bool[] facesVisible = new bool[6];
            // Check each face for visibility
            facesVisible[0] = IsFaceVisible(x, y + 1, z); // Top
            facesVisible[1] = IsFaceVisible(x, y - 1, z); // Bottom
            facesVisible[2] = IsFaceVisible(x - 1, y, z); // Left
            facesVisible[3] = IsFaceVisible(x + 1, y, z); // Right
            facesVisible[4] = IsFaceVisible(x, y, z + 1); // Front
            facesVisible[5] = IsFaceVisible(x, y, z - 1); // Back

            for (int i = 0; i < facesVisible.Length; i++)
            {
                if (facesVisible[i])
                {
                    AddFaceToMesh(x, y, z, i);
                }
            }
        }
    }

    private bool IsFaceVisible(int x, int y, int z)
    {
        Vector3 globalPos = transform.position + new Vector3(x, y, z);

        return IsVoxelHiddenInChunk(x, y, z) && IsVoxelHiddenInWorld(globalPos);
    }

    private bool IsVoxelHiddenInChunk(int x, int y, int z)
    {
        if (x < 0 || x >= chunkSize ||
            y < 0 || y >= chunkSize ||
            z < 0 || z >= chunkSize)
        {
            return true; // Out of bounds means face is visible
        }
        return !voxels[x, y, z].IsActive;
    }

    private bool IsVoxelHiddenInWorld(Vector3 globalPos)
    {
        Chunk neighborChunk = World.Instance.GetChunkAt(globalPos);

        if (neighborChunk == null)
        {
            return true; // No chunk means face is visible
        }

        Vector3 localPos = neighborChunk.transform.InverseTransformPoint(globalPos);

        return !neighborChunk.IsVoxelActiveAt(localPos);
    }
    public bool IsVoxelActiveAt(Vector3 localPos)
    {
        int x = Mathf.FloorToInt(localPos.x);
        int y = Mathf.FloorToInt(localPos.y);
        int z = Mathf.FloorToInt(localPos.z);

        if (x < 0 || x >= chunkSize ||
            y < 0 || y >= chunkSize ||
            z < 0 || z >= chunkSize)
        {
            return false; // Out of bounds
        }
        return voxels[x, y, z].IsActive;
    }

    public void ResetChunk()
    {
        // Clear existing data
        voxels = new Voxel[chunkSize, chunkSize, chunkSize];

        //Clear mesh data
        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            meshFilter.sharedMesh.Clear();
            vertices.Clear();
            triangles.Clear();
            uvs.Clear();
        }

    }
}
