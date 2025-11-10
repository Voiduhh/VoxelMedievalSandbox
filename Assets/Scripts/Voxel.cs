using UnityEngine;

public struct Voxel
{
    public Vector3 Position;
    public bool IsActive;

    public VoxelType Type;

    public enum VoxelType
    {
        Dirt,
        Grass,
        Stone,
        Water,
        Sand,
        Air
    }

    public Voxel(Vector3 position, VoxelType type, bool isActive = true)
    {
        this.Position = position;
        this.Type = type;
        this.IsActive = isActive;
    }
}
