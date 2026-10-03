using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class TierDataStat
{
    public List<Stat> stats;
    public List<float> adjustments;
}

[CreateAssetMenu(fileName = "StatChangerUpgrade", menuName = "Upgrades/StatChangerUpgrade")]
public class StatChangerUpgrade : UpgradeData
{
    public UnityEvent<float> OnStatChange;
    [SerializeField] private List<TierDataStat> tierDatasets = new List<TierDataStat>();


    private void OnEnable()
    {
        if (OnStatChange == null)
            OnStatChange = new UnityEvent<float>();
    }

    public void ChangeStats()
    {
        TierDataStat data = tierDatasets[currentTier];
        for (int i = 0; i < data.stats.Count; i++)
        {
            data.stats[i].AdjustValue(data.adjustments[i]);
        }
    }

    protected override void Purchase()
    {
        bool canPurchase= false;
        if (type == UpgradeType.Passive)
        {
            ChangeStats();
            canPurchase = true;
        }
        if (type == UpgradeType.Active)
        {
            canPurchase = inventoryData.AddNewItem(this);
        }
        if (canPurchase)
        {
            base.Purchase();
        }
    }

    public override void ForceActivate()
    {
        ChangeStats();
    }
}
