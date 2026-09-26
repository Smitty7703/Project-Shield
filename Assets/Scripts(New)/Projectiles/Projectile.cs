using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] ProjectileData projData;
    [SerializeField] SpawnerData spawnData;
    [SerializeField] Stat score;

    private Vector3 direction;
    private bool initialized;

    //Called by spawner after SetActive
    public void Initialize(Vector2 corePos)
    {
        direction = (corePos - (Vector2)transform.position).normalized;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized) return;
        transform.position += direction * projData.speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Core"))
        {
            //Placeholder: deal damage, play impact effect, etc.
            ResetProjectile();
        }
        if (other.CompareTag("Shield"))
        {
            //Placeholder: play impact effect.
            score.AdjustValue(projData.killScore);
            ResetProjectile();
        }
    }

    private void ResetProjectile()
    {
        transform.position = spawnData.offloadPos;
        initialized = false;
        gameObject.SetActive(false);
    }
}
