using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class SpawnManager : MonoBehaviour
{
    //Handle instantiation logic, variable update logic.

    [Header("Dependencies")]
    private Vector2 corePos;
    [SerializeField] private InstantiateEvent instantiateEvent;
    [SerializeField] private SpawnerData spawnerData;
    [SerializeField] private CoreData coreData;


    private float spawnTimer;//tool used only in this script
    [SerializeField] private List<ActiveProjectilePool> pooledProjectiles = new List<ActiveProjectilePool>();

    private void OnEnable()
    {
        spawnerData.populateEvent.AddListener(PopulatePools);
    }
    

    private void Update()
    {
        if (spawnerData.allowSpawn)
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0)
            {
                SpawnProjectile();
                spawnTimer = spawnerData.spawnInterval;
            }
        }
    }

    private void Start()
    {

    }

    public void ClearPools()
    {
        pooledProjectiles.Clear();
    }

    private void PopulatePools(SpawnWave wave, int spawnCountMultiplier)
    {
        foreach (var entry in wave.projectiles)
        {
            int spawnCount = (int)entry.weight * spawnCountMultiplier;
            pooledProjectiles.Add(new ActiveProjectilePool(entry.prefab));
            InstantiateProjectiles(pooledProjectiles[pooledProjectiles.Count - 1], entry.prefab, spawnCount);
        }
    }

    private void InstantiateProjectiles(ActiveProjectilePool pool, GameObject prefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab, spawnerData.offloadPos, Quaternion.identity);
            pool.objects.Add(obj);
            obj.SetActive(false);
        }
    }

    private void SpawnProjectile()
    {
        Debug.Log("Spawning Projectile");
        GameObject projectile = GetPooledProjectile();
        if (projectile == null) return;

        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 spawnPos = corePos + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * spawnerData.spawnRadius;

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
}
