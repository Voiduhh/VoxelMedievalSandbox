using System;
using System.Collections.Generic;
using UnityEngine;

public class World : MonoBehaviour
{
    [Header("World Settings")]
    public int worldSize = 5;
    public int chunkSize = 16;
    public int noiseSeed = 1234;
    public float maxHeight = 0.2f;
    public float noiseScale = 0.015f;
    public float[,] noiseArray;
    private Dictionary<Vector3, Chunk> chunks;
    public static World Instance { get; private set; }
    public Material voxelMaterial;
    PlayerController playerController;
    Vector3 playerPosition;
    [Header("Chunk Management Settings")]
    [SerializeField][Range(1, 200)] private int loadRadius = 10;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            //Persist across scenes
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        noiseArray = GlobalNoise.GetNoise();
    }
    void Start()
    {
        GlobalNoise.SetSeed();
        playerController = FindAnyObjectByType<PlayerController>();
        chunks = new Dictionary<Vector3, Chunk>();
    }

    void Update()
    {
        playerPosition = playerController.GetPlayerPosition();
        UpdateChunks(playerPosition);
    }

    private void GenerateWorld()
    {
        for (int x = 0; x < worldSize; x++)
        {
            for (int y = 0; y < worldSize; y++)
            {
                for (int z = 0; z < worldSize; z++)
                {
                    Vector3 chunkPosition = new Vector3(x * chunkSize, y * chunkSize, z * chunkSize);
                    GameObject newChunkObject = new GameObject($"Chunk_{x}_{y}_{z}");
                    newChunkObject.transform.position = chunkPosition;
                    newChunkObject.transform.parent = this.transform;

                    Chunk newChunk = newChunkObject.AddComponent<Chunk>();
                    newChunk.InitializeChunk(chunkSize);
                    chunks.Add(chunkPosition, newChunk);
                }
            }
        }
    }
    public Chunk GetChunkAt(Vector3 position)
    {
        Vector3 chunkPosition = new Vector3(
            Mathf.Floor(position.x / chunkSize) * chunkSize,
            Mathf.Floor(position.y / chunkSize) * chunkSize,
            Mathf.Floor(position.z / chunkSize) * chunkSize
        );

        if (chunks.TryGetValue(chunkPosition, out Chunk chunk))
        {
            return chunk;
        }
        return null;
    }
    void UpdateChunks(Vector3 playerPosition)
    {
        //Determine chunk coordinates based on player position
        Vector3Int playerChunkCoord = new Vector3Int(
            Mathf.FloorToInt(playerPosition.x / chunkSize),
            Mathf.FloorToInt(playerPosition.y / chunkSize),
            Mathf.FloorToInt(playerPosition.z / chunkSize)
        );

        //Load chunks around the player within a certain radius and unload distant chunks
        LoadChunksAroundPlayer(playerChunkCoord);
        UnloadDistantChunks(playerChunkCoord);
    }
    void LoadChunksAroundPlayer(Vector3Int centerChunkCoords)
    {
        for (int x = -loadRadius; x <= loadRadius; x++)
        {
            for (int z = -loadRadius; z <= loadRadius; z++)
            {
                Vector3Int chunkCoord = new Vector3Int(centerChunkCoords.x + x, 0, centerChunkCoords.z + z);
                Vector3 chunkPosition = new Vector3(
                    chunkCoord.x * chunkSize,
                    0,
                    chunkCoord.z * chunkSize
                );
                if (!chunks.ContainsKey(chunkPosition))
                {
                    GameObject newChunkObject = new GameObject($"Chunk_{chunkCoord.x}_{chunkCoord.y}_{chunkCoord.z}");
                    newChunkObject.transform.position = chunkPosition;
                    newChunkObject.transform.parent = this.transform;

                    Chunk newChunk = newChunkObject.AddComponent<Chunk>();
                    newChunk.InitializeChunk(chunkSize);
                    chunks.Add(chunkPosition, newChunk);
                }
            }
        }
    }
    void UnloadDistantChunks(Vector3Int centerChunkCoords)
    {
        List<Vector3> chunksToRemove = new List<Vector3>();

        foreach (var chunk in chunks)
        {
            Vector3 chunkPosition = chunk.Key;
            Vector3Int chunkCoord = new Vector3Int(
                Mathf.FloorToInt(chunkPosition.x / chunkSize),
                Mathf.FloorToInt(chunkPosition.y / chunkSize),
                Mathf.FloorToInt(chunkPosition.z / chunkSize)
            );

            if (Vector3Int.Distance(chunkCoord, centerChunkCoords) > loadRadius)
            {
                chunksToRemove.Add(chunkPosition);
            }
        }

        foreach (var chunkPos in chunksToRemove)
        {
            Destroy(chunks[chunkPos].gameObject);
            chunks.Remove(chunkPos);
        }
    }
}