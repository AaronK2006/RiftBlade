using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyManager : MonoBehaviour
{
    [System.Serializable]
    public class SpawnableEnemyArea
    {
        public int numEnemies;
        public Vector2 minCoords;
        public Vector2 maxCoords;
        private bool _hasSpawnedEnemies;
        public bool HasSpawnedEnemies
        {
            get => _hasSpawnedEnemies;
            set => _hasSpawnedEnemies = value;
        }
    }
    
    [Header("Valid Spawn Areas")]
    [SerializeField] private List<SpawnableEnemyArea> spawnAreas;
    [Header("Enemy Object")]
    [SerializeField] private GameObject prefab;
    [Header("Player Object")]
    [SerializeField] private Transform player;
    
    void Awake()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!prefab) return;

        SpawnableEnemyArea currentArea = GetCurrentSpawnableArea();

        if (currentArea == null) return;
        Debug.Log("Not Null");

        SpawnEnemies(currentArea);

    }

    public void SpawnEnemies(SpawnableEnemyArea spawnArea)
    {
        if (spawnArea == null || spawnArea.HasSpawnedEnemies)
            return;

        for (int i = 0; i < spawnArea.numEnemies; i++)
        {
            float x = Random.Range(Mathf.Min(spawnArea.minCoords.x, spawnArea.maxCoords.x),Mathf.Max(spawnArea.minCoords.x, spawnArea.maxCoords.x));
            float y = Random.Range(Mathf.Min(spawnArea.minCoords.y, spawnArea.maxCoords.y), Mathf.Max(spawnArea.minCoords.y, spawnArea.maxCoords.y));
            Vector2 spawnPos = new Vector2(x, y);
            Instantiate(prefab, spawnPos, Quaternion.identity);
        }

        spawnArea.HasSpawnedEnemies = true;
    }

    private SpawnableEnemyArea GetCurrentSpawnableArea()
    {
        foreach (var spawnArea in spawnAreas)
        {
            float minX = Mathf.Min(spawnArea.minCoords.x, spawnArea.maxCoords.x);
            float maxX = Mathf.Max(spawnArea.minCoords.x, spawnArea.maxCoords.x);
            float minY = Mathf.Min(spawnArea.minCoords.y, spawnArea.maxCoords.y);
            float maxY = Mathf.Max(spawnArea.minCoords.y, spawnArea.maxCoords.y);

            Vector3 p = player.position;

            if (p.x >= minX && p.x <= maxX && p.y >= minY && p.y <= maxY)
                return spawnArea;
        }
        
        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        foreach (var spawnArea in spawnAreas)
        {
            Vector2 center = new Vector2(
                (spawnArea.minCoords.x + spawnArea.maxCoords.x) * 0.5f,
                (spawnArea.minCoords.y + spawnArea.maxCoords.y) * 0.5f
            );

            Vector2 size = new Vector2(
                Mathf.Abs(spawnArea.minCoords.x - spawnArea.maxCoords.x),
                Mathf.Abs(spawnArea.maxCoords.y - spawnArea.minCoords.y)
            );
            
            Gizmos.DrawWireCube(center, size);
        }
    }
}
