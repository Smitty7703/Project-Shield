using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MilestoneRewardController : MonoBehaviour
{
    [System.Serializable]
    public class ScoreMilestone
    {
        public int scoreThreshold;
        public int currencyReward;
    }

    [SerializeField] private List<ScoreMilestone> milestones = new List<ScoreMilestone>();

    private HashSet<int> claimedThresholds = new HashSet<int>();

    private void OnEnable()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged += HandleScoreChanged;
    }

    private void OnDisable()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= HandleScoreChanged;
    }

    private void HandleScoreChanged(int newScore)
    {
        foreach (var milestone in milestones)
        {
            if (newScore >= milestone.scoreThreshold && !claimedThresholds.Contains(milestone.scoreThreshold))
            {
                claimedThresholds.Add(milestone.scoreThreshold);
                CurrencyManager.Instance.AdjustCurrency(milestone.currencyReward);
                Debug.Log($"Milestone reached at score {milestone.scoreThreshold}: +{milestone.currencyReward} currency");
            }
        }
    }
}
