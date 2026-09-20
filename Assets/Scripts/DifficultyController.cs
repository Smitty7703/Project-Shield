using UnityEngine;

public class DifficultyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ProjectileSpawner projectileSpawner;

    [Header("Spawn Interval Curve")]
    [Tooltip("Spawn interval at score 0.")]
    [SerializeField] private float baseSpawnInterval = 2f;
    [Tooltip("The interval can never drop below this, no matter how high score gets.")]
    [SerializeField] private float minSpawnInterval = .3f;
    [Tooltip("Lower values ramp difficulty up faster. Roughly: score needed to close -63% of the gap to minSpawnInterval.")]
    [SerializeField] private float difficultyScalingRate = 500f;

    private void OnEnable()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += HandleScoreChanged;
            Debug.Log("DifficultyController subscribed successfully");
            HandleScoreChanged(ScoreManager.Instance.Score); // apply correct difficulty immediately, e.g. after a save load
        }
        else
        {
            Debug.Log("DifficultyController did not subscribe successfully");
        }
    }

    private void OnDisable()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= HandleScoreChanged;
    }

    private void HandleScoreChanged(int score)
    {
        float interval = GetSpawnIntervalForScore(score);
        projectileSpawner.SetSpawnInterval(interval);
        Debug.Log($"Setting new spawn interval to {interval} seconds.");
    }

    private float GetSpawnIntervalForScore(int score)
    {
        float decay = Mathf.Exp(-score / difficultyScalingRate);
        return minSpawnInterval + (baseSpawnInterval - minSpawnInterval) * decay;
        
    }
}
