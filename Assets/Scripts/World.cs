using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    [SerializeField] private int chunkUpdateInterval = 5; // in frames
    private int chunksMovedCount = 0;
    private Vector3Int lastPlayerChunkCoord;
    private bool justLoaded = true;
    private Queue<Vector3> chunksToLoad = new Queue<Vector3>();
    //Number of chunks to load per frame
    private int chunksLoadingPerFrame = 4;
    //Load interval in frames
    private int loadInterval = 4;
    private int frameCounter = 0;
    
    private Queue<Vector3> chunksToUnload = new Queue<Vector3>();
    //Number of chunks to load per frame
    private int chunksUnloadingPerFrame = 4;
    //Load interval in frames
    private int unloadInterval = 5;
    private int frameUnloadCounter = 0;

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
        lastPlayerChunkCoord = Vector3Int.zero;
        chunks = new Dictionary<Vector3, Chunk>();
        ChunkPoolManager.Instance.PopulateInitialPool();
    }

    void Update()
    {
        playerPosition = playerController.GetPlayerPosition();
        UpdateChunks(playerPosition);
        ProcessChunkLoadingQueue();
        ProcessChunkUnloadingQueue();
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
        //Check if player has moved to a new chunk
        if (!playerChunkCoord.Equals(lastPlayerChunkCoord))
        {
            if (chunksMovedCount >= chunkUpdateInterval || justLoaded)
            {
                //Load chunks around the player within a certain radius and unload distant chunks
                LoadChunksAroundPlayer(playerChunkCoord);
                UnloadDistantChunks(playerChunkCoord);
                justLoaded = false;
                chunksMovedCount = 0;
            }
            lastPlayerChunkCoord = playerChunkCoord;
            chunksMovedCount++;
        }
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
                    chunksToLoad.Enqueue(chunkPosition);
                }
            }
        }
    }
    void UnloadDistantChunks(Vector3Int centerChunkCoords)
    {
        List<Vector3> chunksToRemove = new List<Vector3>();

        foreach (var chunk in chunks)
        {
            Vector3Int chunkCoord = new Vector3Int(
                Mathf.FloorToInt(chunk.Key.x / chunkSize),
                Mathf.FloorToInt(chunk.Key.y / chunkSize),
                Mathf.FloorToInt(chunk.Key.z / chunkSize)
            );
            if (Vector3Int.Distance(chunkCoord, centerChunkCoords) > loadRadius)
            {
                chunksToUnload.Enqueue(chunk.Key);
            }
        }
    }
    void ProcessChunkLoadingQueue()
    {
        frameCounter++;
        if (frameCounter % loadInterval == 0)
        {
            for (int i = 0; i < chunksLoadingPerFrame && chunksToLoad.Count > 0; i++)
            {
                Vector3 chunkPosition = chunksToLoad.Dequeue();
                if (!chunks.ContainsKey(chunkPosition))
                {
                    Chunk chunk = ChunkPoolManager.Instance.GetChunkFromPool();
                    chunk.transform.position = chunkPosition;
                    chunk.gameObject.SetActive(true);
                    chunk.InitializeChunk(chunkSize);
                    chunks.Add(chunkPosition, chunk);
                }
            }
        }
    }
    void ProcessChunkUnloadingQueue()
    {
        if(chunksToUnload.Count > 0)
        {
            frameUnloadCounter++;
            if (frameUnloadCounter % unloadInterval == 0)
            {
                int chunksToProcess = Math.Min(chunksUnloadingPerFrame, chunksToUnload.Count);
                for (int i = 0; i < chunksToProcess; i++)
                {
                    Vector3 chunkPosition = chunksToUnload.Dequeue();
                    Chunk chunkToUnload = GetChunkAt(chunkPosition);
                    if (chunkToUnload != null)
                    {
                        ChunkPoolManager.Instance.ReturnChunkToPool(chunkToUnload);
                        chunks.Remove(chunkPosition);
                    }
                }
            }
        }
    }
}