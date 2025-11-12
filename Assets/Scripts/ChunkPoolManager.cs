using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkPoolManager : MonoBehaviour
{
    public static ChunkPoolManager Instance { get; private set; }

    private Queue<Chunk> chunkPool = new Queue<Chunk>();
    public int initialPoolSize = 10;
    void Awake()
    {
        Instance = this;
    }

    public void PopulateInitialPool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            Chunk newChunk = InstantiateNewChunk();
            chunkPool.Enqueue(newChunk);
        }
    }

    public Chunk GetChunkFromPool()
    {
        Chunk chunk;
        if (chunkPool.Count > 0)
        {
            chunk = chunkPool.Dequeue();
        }
        else
        {
            chunk = InstantiateNewChunk();
        }
        return chunk;
    }
    public void ReturnChunkToPool(Chunk chunk)
    {
        chunk.ResetChunk();
        chunk.gameObject.SetActive(false);
        chunkPool.Enqueue(chunk);
    }

    private Chunk InstantiateNewChunk()
    {
        GameObject chunkObj = new GameObject("Chunk");
        Chunk newChunk = chunkObj.AddComponent<Chunk>();
        return newChunk;
    }
}
