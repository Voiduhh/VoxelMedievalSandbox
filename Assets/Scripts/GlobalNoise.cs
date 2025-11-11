using SimplexNoise;
using UnityEngine;

public static class GlobalNoise
{
    public static float[,] GetNoise()
    {
        Noise.Seed = World.Instance.noiseSeed;
        //number of points to generate in each dimension
        int width = World.Instance.worldSize * World.Instance.chunkSize;
        int height = World.Instance.worldSize * World.Instance.chunkSize;
        //scale of the noise, higher values = more zoomed out
        float scale = World.Instance.noiseScale;
        float[,] noise = Noise.Calc2D(width, height, scale);

        return noise;
    }

    public static float GetGlobalNoiseValue(float globalX, float globalZ, float[,] globalNoiseMap)
    {
        //Convery global coordinates to noise map indices
        int noiseMapX = (int)globalX % globalNoiseMap.GetLength(0);
        int noiseMapZ = (int)globalZ % globalNoiseMap.GetLength(1);

        //Ensure that the coordinates are within bounds
        if (noiseMapX < 0 || noiseMapX >= globalNoiseMap.GetLength(0) ||
            noiseMapZ < 0 || noiseMapZ >= globalNoiseMap.GetLength(1))
        {
            Debug.LogWarning("Global coordinates are out of bounds of the noise map.");
            return 0f;
        }
        else return globalNoiseMap[noiseMapX, noiseMapZ];
    }

    public static float GetNoisePoint(int x, int z)
    {
        float scale = World.Instance.noiseScale;
        float noise = Noise.CalcPixel2D(x, z, scale);
        return noise;
    }
    
    public static void SetSeed()
    {
        Noise.Seed = World.Instance.noiseSeed;
    }
}
