using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.Collections.Tests.CoreCLR.TestJobs;

[System.Serializable]
public class ProjectileEntry
{
    public GameObject prefab;
    [Tooltip("Relative likelihood this prefab is picked. Higher = more common.")]
    public float weight;
}

[System.Serializable]
public class ActiveProjectilePool
{
    public GameObject prefab;
    public List<GameObject> objects = new List<GameObject>();
    public int spawnCount;
    public ActiveProjectilePool(GameObject prefab) => this.prefab = prefab;
}

[System.Serializable]
public class SpawnWave
{
    public List<ProjectileEntry> projectiles;
}

[CreateAssetMenu(fileName = "SpawnerData", menuName = "Gameplay/Spawner/SpawnerData")]
public class SpawnerData : ScriptableObject
{
    [Header("Dependencies")]
    [SerializeField] private MilestoneData milestoneData;
    [SerializeField] private GameActionsSO gameActions;

    [Header("Events")]
    public UnityEvent<SpawnWave, int> populateEvent;

    [Header("Stats")]
    public float spawnRadius;
    public float spawnInterval;
    [SerializeField] private float initialSpawnInterval;
    public float minSpawnInterval;
    public int spawnCountMultiplier;
    public Vector2 offloadPos;
    public bool allowSpawn;

    [Header("Projectiles")]
    [SerializeField] private SpawnWave waveData;
    [SerializeField] private List<ActiveProjectilePool> pooledProjectiles = new List<ActiveProjectilePool>();

    private void OnEnable()
    {
        milestoneData.OnDifficultyMilestone.AddListener(UpdateSpawnData);
        gameActions.OnStartGame.AddListener(StartGame);
        spawnInterval = initialSpawnInterval;
    }

    private void OnDisable()
    {
        pooledProjectiles.Clear();
        milestoneData.OnDifficultyMilestone.RemoveListener(UpdateSpawnData);
    }

    private void StartGame()
    {
        PopulatePools();
        SetAllowSpawn(true);
    }


    public void UpdateSpawnData(SpawnWave entry)//scriptable which saves milestones when entries should be added will invoke this method
    {
        waveData = entry;
        PopulatePools();
        Debug.Log($"Updating SpawnData with new waveData: {waveData}.");
    }

    public GameObject ChooseWeightedPrefab()
    {
        float totalWeight = 0f;
        foreach (var entry in waveData.projectiles) totalWeight += entry.weight;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var entry in waveData.projectiles)
        {
            cumulative += entry.weight;
            if (roll <= cumulative) return entry.prefab;
        }
        return waveData.projectiles[waveData.projectiles.Count - 1].prefab; //Should never happen but just in case
    }

    public void PopulatePools() => populateEvent.Invoke(waveData, spawnCountMultiplier);

    public void SetSpawnRadius(float radius)
    {
        spawnRadius = radius;
    }

    public void SetSpawnInterval(float interval)
    {
        spawnInterval = Mathf.Max(minSpawnInterval, interval);
    }

    public void AdjustSpawnInterval(float i) => SetSpawnInterval(i + spawnInterval);

    public void AdjustSpawnRadius(float r) => SetSpawnRadius(r + spawnRadius);
    public void SetAllowSpawn(bool allow) => allowSpawn = allow;
}
