using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "UpgradeDatabase", menuName = "Gameplay/Store/UpgradeDatabase")]
public class UpgradeDatabase : ScriptableObject
{
    public List<UpgradeData> upgrades;
    public GameObject storeSlotPrefab;

    [SerializeField] private MilestoneData milestoneData;

    private void OnEnable()
    {
        milestoneData.OnMilestoneScore?.AddListener(UnlockUpgrades);
    }

    private void OnDisable()
    {
        milestoneData.OnMilestoneScore?.RemoveListener(UnlockUpgrades);
    }

    private void UnlockUpgrades(int score)
    {
        foreach (var upgrade in upgrades)
        {
            upgrade.TryUnlock(score);
        }
    }
}
