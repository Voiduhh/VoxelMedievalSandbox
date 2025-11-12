using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using SimplexNoise;

public struct VoxelTypeDeterminationJob : IJob
{
    public NativeArray<Voxel> voxels;
    public int chunkSize;
    public float maxHeight;
    public float noiseScale;
    public Vector3 chunkPosition;

    public void Execute()
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    int index = x * chunkSize * chunkSize + y * chunkSize + z;
                    Vector3 worldPos = chunkPosition + new Vector3(x, y, z);

                    //Calculate noise value
                    float noiseValue = Noise.CalcPixel2D((int)worldPos.x, (int)worldPos.z, noiseScale);
                    float normalizedNoiseValue = (noiseValue + 1) / 2; // Normalize to [0, 1]
                    float calculatedHeight = normalizedNoiseValue * maxHeight;

                    //Determine voxel type based on height
                    Voxel.VoxelType type = (y <= calculatedHeight) ? Voxel.VoxelType.Grass : Voxel.VoxelType.Air;

                    //Calculate voxel position
                    Vector3 voxelPosition = new Vector3(x, y, z);

                    //Send voxel data back
                    voxels[index] = new Voxel(voxelPosition, type, type != Voxel.VoxelType.Air);
                }
            }
        }
    }
}
