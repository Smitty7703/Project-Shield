using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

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

[CreateAssetMenu(fileName = "SpawnerData", menuName = "Gameplay/Spawner/SpawnerData")]
public class SpawnerData : ScriptableObject
{
    public UnityEvent<float> radiusChangeEvent;
    public UnityEvent<float> intervalChangeEvent;
    public UnityEvent<List<ProjectileEntry>, int> populateEvent;
    public UnityEvent<bool> allowSpawnEvent;
    public UnityEvent<Vector2> offloadPosEvent;

    private float spawnRadius;
    [SerializeField] private float spawnInterval;
    [SerializeField] private int spawnCountMultiplier;
    public Vector2 offloadPos;

    [SerializeField] private List<ProjectileEntry> projectileEntries = new List<ProjectileEntry>();
    [SerializeField] private List<ActiveProjectilePool> pooledProjectiles = new List<ActiveProjectilePool>();

    private void OnEnable()
    {
        if (radiusChangeEvent == null)
            radiusChangeEvent = new UnityEvent<float>();
        if (intervalChangeEvent == null)
            intervalChangeEvent = new UnityEvent<float>();
        if (populateEvent == null)
            populateEvent = new UnityEvent<List<ProjectileEntry>, int>();
        if (offloadPosEvent == null)
            offloadPosEvent = new UnityEvent<Vector2>();
        offloadPosEvent.Invoke(offloadPos);
    }

    private void OnDisable()
    {
        pooledProjectiles.Clear();
    }

    public void AddProjectileEntry(ProjectileEntry entry)//scriptable which saves milestones when entries should be added will invoke this method
    {
        projectileEntries.Add(entry);
        PopulatePools();
    }

    public GameObject ChooseWeightedPrefab()
    {
        float totalWeight = 0f;
        foreach (var entry in projectileEntries) totalWeight += entry.weight;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var entry in projectileEntries)
        {
            cumulative += entry.weight;
            if (roll <= cumulative) return entry.prefab;
        }
        return projectileEntries[projectileEntries.Count - 1].prefab; //Should never happen but just in case
    }

    public void PopulatePools() => populateEvent.Invoke(projectileEntries, spawnCountMultiplier);

    public void SetSpawnRadius(float radius)
    {
        spawnRadius = radius;
        radiusChangeEvent.Invoke(spawnRadius);
    }

    public void SetSpawnInterval(float interval)
    {
        intervalChangeEvent.Invoke(spawnInterval);
    }

    public void AdjustSpawnInterval(float i) => SetSpawnInterval(i + spawnInterval);

    public void AdjustSpawnRadius(float r) => SetSpawnRadius(r + spawnRadius);
}
