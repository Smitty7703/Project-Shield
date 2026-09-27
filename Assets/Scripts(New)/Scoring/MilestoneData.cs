using JetBrains.Annotations;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

[System.Serializable]
public class Milestone
{
    public int scoreGoal;
    public int currencyReward;
}

[CreateAssetMenu(fileName = "Milestone", menuName = "Gameplay/Reward/Milestone")]
public class MilestoneData : ScriptableObject
{
    [SerializeField] private List<Milestone> milestones = new List<Milestone>();
    private HashSet<int> claimedThresholds = new HashSet<int>();

    [SerializeField] private Stat score;
    [SerializeField] private Stat currency;
    public UnityEvent<int> OnMilestoneScore;

    private void OnEnable()
    {
        claimedThresholds.Clear();
        score.OnValueChanged.AddListener(HandleMilestone);
    }

    private void OnDisable()
    {
        score.OnValueChanged.RemoveListener(HandleMilestone);
        claimedThresholds.Clear();
    }

    private void HandleMilestone(float s)
    {
        Debug.Log("handle milestone called");
        foreach (var milestone in milestones)
        {
            if (s >= milestone.scoreGoal && !claimedThresholds.Contains(milestone.scoreGoal))
            {
                Debug.Log("claiming milestone");
                OnMilestoneScore?.Invoke(milestone.scoreGoal);
                currency.AdjustValue(milestone.currencyReward);
                claimedThresholds.Add(milestone.scoreGoal);
            }
        }
    }


}
