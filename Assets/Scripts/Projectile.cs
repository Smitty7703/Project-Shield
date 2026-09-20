using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int killScore;

    private Vector3 direction;
    private bool initialized;

    //Called by spawner after instantiation
    public void Initialize(Transform core)
    {
        direction = (core.position - transform.position).normalized;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized) return;
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Core"))
        {
            //Placeholder: deal damage, play impact effect, etc.
            Destroy(gameObject);
        }
        if (other.CompareTag("Shield"))
        {
            //Placeholder: play impact effect.
            Destroy(gameObject);
            ScoreManager.Instance.AdjustScore(killScore);
        }
    }
}
