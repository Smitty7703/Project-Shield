using JetBrains.Annotations;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

[System.Serializable]
public class RewardMilestone
{
    public int scoreGoal;
    public int currencyReward;
}

[System.Serializable]
public class DifficultyMilestone
{
    public int scoreGoal;
    public SpawnWave wave;
}


[CreateAssetMenu(fileName = "Milestone", menuName = "Gameplay/Reward/Milestone")]
public class MilestoneData : ScriptableObject
{
    [Header("Dependencies")]
    [SerializeField] private GameActionsSO gameActions;

    [SerializeField] private List<RewardMilestone> rewardMilestones = new List<RewardMilestone>();
    [SerializeField] private List<DifficultyMilestone> difficultyMilestones = new List<DifficultyMilestone>();
    private HashSet<int> claimedRewardThresholds = new HashSet<int>();
    private HashSet<int> claimedDifficultyThresholds = new HashSet<int>();

    [SerializeField] private Stat score;
    [SerializeField] private Stat currency;
    public UnityEvent<int> OnRewardMilestone;
    public UnityEvent<SpawnWave> OnDifficultyMilestone;

    private void OnEnable()
    {
        claimedRewardThresholds.Clear();
        claimedDifficultyThresholds.Clear();

        score.OnValueChanged.AddListener(HandleMilestones);

        gameActions.OnGameLoad.AddListener(LoadMilestones);

        HandleMilestones(0);
    }

    private void OnDisable()
    {
        claimedRewardThresholds.Clear();
        claimedDifficultyThresholds.Clear();

        score.OnValueChanged.RemoveListener(HandleMilestones);

        gameActions.OnGameLoad.RemoveListener(LoadMilestones);
    }

    private void HandleMilestones(float s)
    {
        Debug.Log("handle milestone called");
        foreach (var milestone in rewardMilestones)
        {
            if (s >= milestone.scoreGoal && !claimedRewardThresholds.Contains(milestone.scoreGoal))
            {
                OnRewardMilestone?.Invoke(milestone.scoreGoal);
                currency.AdjustValue(milestone.currencyReward);
                claimedRewardThresholds.Add(milestone.scoreGoal);
            }
        }
        foreach (var milestone in difficultyMilestones)
        {
            if (s >= milestone.scoreGoal && !claimedDifficultyThresholds.Contains(milestone.scoreGoal))
            {
                OnDifficultyMilestone?.Invoke(milestone.wave);
                claimedDifficultyThresholds.Add(milestone.scoreGoal);
            }
        }
    }

    private void LoadMilestones(SaveData data)
    {
        foreach (var milestone in rewardMilestones)
        {
            if (score.value >= milestone.scoreGoal && !claimedRewardThresholds.Contains(milestone.scoreGoal))
            {
                claimedRewardThresholds.Add(milestone.scoreGoal);
            }
        }
        foreach (var milestone in difficultyMilestones)
        {
            if (score.value >= milestone.scoreGoal && !claimedDifficultyThresholds.Contains(milestone.scoreGoal))
            {
                claimedDifficultyThresholds.Add(milestone.scoreGoal);
                OnDifficultyMilestone?.Invoke(milestone.wave);
            }
        }
    }
}
