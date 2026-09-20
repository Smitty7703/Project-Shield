using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ProjectileSpawner : MonoBehaviour
{
    [System.Serializable]
    public class ProjectileEntry
    {
        public GameObject prefab;
        [Tooltip("Relative likelihood this prefab is picked. Higher = more common.")]
        public float weight = 1.0f;
    }

    [Header("References")]
    [SerializeField] private Transform core;

    [Header("Spawn Ring")]
    [SerializeField] private float spawnRadius = 15f; //keep this larger than cameras view area

    [Header("Spawn Timing")]
    [SerializeField] private float spawnInterval = 2f;
    private float spawnTimer;

    [Header("ProjectilePool")]
    [SerializeField] private List<ProjectileEntry> projectilePool = new List<ProjectileEntry>();

    private void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnProjectile();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnProjectile()
    {
        if (projectilePool.Count == 0 || core == null) return;

        GameObject prefab = ChooseWeightedPrefab();
        if (prefab == null) return;

        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector3 spawnPos = core.position + new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), 0f) * spawnRadius;

        Vector3 direction = (core.position - spawnPos).normalized;
        // -90 offset assumes the sprite's "front" points up. Adjust as needed;
        float rotationZ = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        GameObject instance = Instantiate(prefab, spawnPos, Quaternion.Euler(0f, 0f, rotationZ));

        Projectile projectileScript = instance.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.Initialize(core);
        }
    }

    private GameObject ChooseWeightedPrefab()
    {
        float totalWeight = 0f;
        foreach (var entry in projectilePool) totalWeight += entry.weight;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var entry in projectilePool)
        {
            cumulative += entry.weight;
            if (roll <= cumulative) return entry.prefab;
        }

        return projectilePool[projectilePool.Count - 1].prefab; //Fallback, shouldn't normally hit this
    }

    // --- Public hooks for future difficulty/score systems ---
    public void SetSpawnInterval(float newInterval) => spawnInterval = Mathf.Max(0.05f, newInterval);
    public void SetSpawnRadius(float newRadius) => spawnRadius = newRadius;
    public void AddProjectileType(GameObject prefab, float weight) => projectilePool.Add(new ProjectileEntry { prefab = prefab, weight = weight });

    private void OnDrawGizmosSelected()
    {
        if (core == null) return;
        Gizmos.color = Color.yellow;
        int segments = 64;
        Vector3 prevPoint = core.position + new Vector3(0, spawnRadius, 0);
        for (int i = 1; i <= segments; i++)
        {
            float angle = (i / (float)segments) * 360f * Mathf.Deg2Rad;
            Vector3 nextPoint = core.position + new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), 0) * spawnRadius;
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }
    }
}
