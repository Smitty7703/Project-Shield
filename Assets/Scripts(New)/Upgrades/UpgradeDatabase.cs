using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "UpgradeDatabase", menuName = "Gameplay/Store/UpgradeDatabase")]
public class UpgradeDatabase : ScriptableObject
{
    [Header("Dependencies")]
    [SerializeField] private GameActionsSO gameActions;
    [SerializeField] private MilestoneData milestoneData;

    [Header("Database Info")]
    public List<UpgradeData> defaultUpgradeData;
    public List<UpgradeData> upgrades;
    public GameObject storeSlotPrefab;

    [Header("Events")]
    public UnityEvent OnUpgradesLoaded;


    private void OnEnable()
    {
        milestoneData.OnRewardMilestone?.AddListener(UnlockUpgrades);
        gameActions.OnGameLoad.AddListener(Load);
    }

    private void OnDisable()
    {
        milestoneData.OnRewardMilestone?.RemoveListener(UnlockUpgrades);
        gameActions.OnGameLoad.RemoveListener(Load);
    }

    private void UnlockUpgrades(int score)
    {
        foreach (var upgrade in upgrades)
        {
            if (upgrade == null) continue;
            upgrade.TryUnlock(score);
        }
    }

    public void Load(SaveData data)
    {
        UnlockUpgrades(data.score);
        if (data.upgrades != null)
        {
            this.upgrades = data.upgrades;
        }
        else
        {
            this.upgrades = defaultUpgradeData;
        }
        OnUpgradesLoaded?.Invoke();
    }
}
