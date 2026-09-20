using System.Collections.Generic;
using UnityEngine;

public enum PurchaseModel
{
    OneTime,     // bought once, ever
    Tiered,      // bought repeatedly, each purchase advances to the next tier in "tiers"
    Consumable   // bought repeatedly, used immediately on purchase, capped by a total-use limit
}

[System.Serializable]
public class UpgradeTier
{
    public int cost;
    [Tooltip("Meaning depends on the effect attached - e.g. the absolute stat value at this tier. Unused by pure unlock effects.")]
    public float effectValue;
}

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrades/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    [Header("Identity")]
    public string upgradeId; // unique key used for saving - never change once you start saving with it
    public string displayName;
    [TextArea(3, 6)]
    public string description;
    public Sprite icon;

    [Header("Purchase Rules")]
    public PurchaseModel purchaseModel = PurchaseModel.OneTime;
    [Tooltip("One entry for OneTime. One entry per tier for Tiered. One entry (or more, for escalating cost) for Consumable.")]
    public List<UpgradeTier> tiers = new List<UpgradeTier> { new UpgradeTier { cost = 100 } };
    [Tooltip("OneTime: leave at 1. Tiered: usually matches tiers.Count. Consumable: total number of times it can be bought/used, ever.")]
    public int maxStacks = 1;

    [Header("Behavior")]
    public UpgradeEffect effect;

    public int GetCostForStack(int currentStackCount)
    {
        int tierIndex = Mathf.Clamp(currentStackCount, 0, tiers.Count - 1);
        return tiers[tierIndex].cost;
    }
}
