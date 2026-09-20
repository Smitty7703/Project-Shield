using System;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [SerializeField] private List<UpgradeData> allUpgrades;

    private Dictionary<string, int> stackCounts = new Dictionary<string, int>();

    // Fires whenever any upgrade's owned/held count changes - from a purchase OR a consumable being used.
    public event Action<UpgradeData, int> OnUpgradeStackChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        foreach (var upgrade in allUpgrades)
        {
            if (!stackCounts.ContainsKey(upgrade.upgradeId))
                stackCounts[upgrade.upgradeId] = 0;
        }
    }

    public int GetStackCount(UpgradeData data)
    {
        return stackCounts.TryGetValue(data.upgradeId, out int count) ? count : 0;
    }

    public bool IsMaxedOut(UpgradeData data)
    {
        return GetStackCount(data) >= data.maxStacks;
    }

    public bool CanAfford(UpgradeData data)
    {
        int cost = data.GetCostForStack(GetStackCount(data));
        return CurrencyManager.Instance.CanAfford(cost);
    }

    public bool TryPurchase(UpgradeData data)
    {
        if (IsMaxedOut(data)) return false;
        if (!CanAfford(data)) return false;

        int cost = data.GetCostForStack(GetStackCount(data));
        CurrencyManager.Instance.AdjustCurrency(-cost);

        int newCount = GetStackCount(data) + 1;
        stackCounts[data.upgradeId] = newCount;

        if (data.purchaseModel == PurchaseModel.Consumable)
            data.effect?.OnUsed(data);
        else
            data.effect?.OnPurchased(data, newCount);

        OnUpgradeStackChanged?.Invoke(data, newCount);

        return true;
    }

    // --- Save/Load support ---

    public List<UpgradeSaveEntry> GetSaveEntries()
    {
        List<UpgradeSaveEntry> entries = new List<UpgradeSaveEntry>();
        foreach (var pair in stackCounts)
        {
            entries.Add(new UpgradeSaveEntry { upgradeId = pair.Key, stackCount = pair.Value });
        }
        return entries;
    }

    public void LoadFromSave(int currency, List<UpgradeSaveEntry> entries)
    {
        if (entries != null)
        {
            foreach (var entry in entries)
            {
                if (stackCounts.ContainsKey(entry.upgradeId))
                    stackCounts[entry.upgradeId] = entry.stackCount;
            }
        }

        CurrencyManager.Instance.SetCurrency(currency);

        // Replay every owned upgrade's effect so gameplay state (stat boosts, unlocks, ability
        // slots) is rebuilt fresh, since the scene has no memory of it on its own after a load.
        foreach (var upgrade in allUpgrades)
        {
            int count = GetStackCount(upgrade);
            if (count > 0)
            {
                upgrade.effect?.OnPurchased(upgrade, count);
                OnUpgradeStackChanged?.Invoke(upgrade, count);
            }
        }
    }
}
