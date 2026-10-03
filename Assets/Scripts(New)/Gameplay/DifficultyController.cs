using UnityEngine;

[CreateAssetMenu(fileName = "DifficultyController", menuName = "Gameplay/Spawner/DifficultyController")]
public class DifficultyController : ScriptableObject
{
    [Header("References")]
    [SerializeField] private Stat score;
    [SerializeField] private SpawnerData spawnerData;

    [Header("Spawn Interval Curve")]
    [Tooltip("Spawn interval at score 0.")]
    [SerializeField] private float baseSpawnInterval = 2f;
    [Tooltip("The interval can never drop below this, no matter how high score gets.")]
    [SerializeField] private float minSpawnInterval = .05f;
    [Tooltip("Lower values ramp difficulty up faster. Roughly: score needed to close -63% of the gap to minSpawnInterval.")]
    [SerializeField] private float difficultyScalingRate = 500f;
    [SerializeField] private float baseSpawnRadius;

    private void OnEnable()
    {
        score.OnValueChanged.AddListener(HandleScoreChanged);
        HandleScoreChanged(score.value); // apply correct difficulty immediately, e.g. after a save load
        spawnerData.SetSpawnInterval(baseSpawnInterval);
        spawnerData.SetSpawnRadius(baseSpawnRadius);
    }

    private void OnDisable()
    {
        score.OnValueChanged.RemoveListener(HandleScoreChanged);
    }

    private void HandleScoreChanged(float score)
    {
        float interval = GetSpawnIntervalForScore(score);
        spawnerData.SetSpawnInterval(interval);
        Debug.Log($"Setting new spawn interval to {interval} seconds. Score read as {score}.");
    }

    private float GetSpawnIntervalForScore(float score)
    {
        float decay = Mathf.Exp(-score / difficultyScalingRate);
        return minSpawnInterval + (baseSpawnInterval - minSpawnInterval) * decay;
        
    }
}
