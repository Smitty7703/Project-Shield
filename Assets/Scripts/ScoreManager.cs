using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set;  }
    public int Score { get; private set; }
    [SerializeField] private int highScore;
    public event Action<int> OnScoreChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetScore(int newScore)
    {
        Score = newScore;
        OnScoreChanged?.Invoke(Score);
    }

    public void AdjustScore(int amount) => SetScore(Score + amount);
}
