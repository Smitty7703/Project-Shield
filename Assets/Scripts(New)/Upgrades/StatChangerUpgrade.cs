using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "StatChangerUpgrade", menuName = "Upgrades/StatChangerUpgrade")]
public class StatChangerUpgrade : UpgradeData
{
    public UnityEvent<float> OnStatChange;
    [SerializeField] private List<float> newStats;
    [SerializeField] private List<Stat> stats;


    private void OnEnable()
    {
        if (OnStatChange == null)
            OnStatChange = new UnityEvent<float>();
    }

    public void ChangeStats()
    {
        for (int i = 0; i < newStats.Count; i++)
        {
            stats[i].AdjustValue(newStats[i]);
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
