using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class SpawnManager : MonoBehaviour
{
    //Handle instantiation logic, variable update logic.

    [Header("Dependencies")]
    private Vector2 corePos;

    [Header("SpawnerInfo")]
    [SerializeField] private SpawnerData spawnerData;
    [SerializeField] private CoreData coreData;
    [SerializeField] private Vector2 offloadPos;
    [SerializeField] private float minSpawnInterval;
    private bool allowSpawn = false;
    private float spawnRadius = 15f; //Received from data
    private float spawnInterval = 2f; //received from data
    private float spawnTimer;//tool used only in this script

    [SerializeField] private List<ActiveProjectilePool> pooledProjectiles = new List<ActiveProjectilePool>();

    private void OnEnable()
    {
        spawnerData.intervalChangeEvent.AddListener(SetSpawnInterval);
        spawnerData.radiusChangeEvent.AddListener(SetSpawnRadius);
        spawnerData.populateEvent.AddListener(PopulatePools);
        coreData.positionChangeEvent.AddListener(SetCorePos);
        spawnerData.allowSpawnEvent.AddListener(SetAllowSpawn);
        spawnerData.offloadPosEvent.AddListener(SetOffloadPos);
    }
    

    private void Update()
    {
        if (allowSpawn)
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0)
            {
                SpawnProjectile();
                spawnTimer = spawnInterval;
            }
        }
    }

    private void Start()
    {
        spawnerData.PopulatePools();
        SetAllowSpawn(true);
    }

    private void PopulatePools(List<ProjectileEntry> projectileEntries, int spawnCountMultiplier)
    {
        foreach (var entry in projectileEntries)
        {
            Debug.Log("new entry found in PopulatePools");
            int spawnCount = (int)entry.weight * spawnCountMultiplier;

            foreach (var pool in pooledProjectiles) //determine if pool with specified prefab already exists
            {
                if (entry.prefab == pool.prefab)
                {
                    if (pool.objects.Count < spawnCount) //if pool does exist, check for appropriate count
                    {
                        int difference = spawnCount - pool.objects.Count;
                        InstantiateProjectiles(pool, pool.prefab, difference);
                    }
                    return;
                }
            }
            Debug.Log("making new pool");
            //Make new pool if pool with specified prefab does not exist
            pooledProjectiles.Add(new ActiveProjectilePool(entry.prefab));

            InstantiateProjectiles(pooledProjectiles[pooledProjectiles.Count - 1], entry.prefab, spawnCount);
        }
    }

    private void InstantiateProjectiles(ActiveProjectilePool pool, GameObject prefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab);
            pool.objects.Add(obj);
            obj.SetActive(false);
        }
    }

    private void SpawnProjectile()
    {
        GameObject projectile = GetPooledProjectile();
        if (projectile == null) return;

        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 spawnPos = corePos + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * spawnRadius;

        Vector2 direction = (corePos - spawnPos).normalized;
        float rotationZ = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        projectile.transform.position = spawnPos;
        projectile.transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);
        projectile.SetActive(true);

        //Insert logic to initialize prefab
        Projectile proj = projectile.GetComponent<Projectile>();
        if (proj != null )
        {
            proj.Initialize(corePos);
        }
    }
    
    private GameObject GetPooledProjectile()
    {
        GameObject prefab = spawnerData.ChooseWeightedPrefab();
        foreach (var pool in pooledProjectiles)
        {
            if (pool.prefab == prefab)
            {
                foreach (var obj in pool.objects)
                {
                    if (!obj.activeInHierarchy)
                    {
                        return obj;
                    }
                }
            }
        }
        Debug.LogWarning($"No available pooled objects for {prefab.name}. Spawn Failed.");
        return null;
    }

    public void SetSpawnInterval(float interval) => spawnInterval = Mathf.Max(minSpawnInterval, interval);
    public void SetSpawnRadius(float radius) => spawnRadius = radius;
    public void SetCorePos(Vector2 pos) => corePos = pos;
    public void SetAllowSpawn(bool allowSpawn) => this.allowSpawn = allowSpawn;
    public void SetOffloadPos(Vector2 pos) => offloadPos = pos;
}
