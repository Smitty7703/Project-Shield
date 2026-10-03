using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TierDataInstantiator
{
    public List<GameObject> prefabs;
    public List<Vector2> positions;
    public List<Transform> parents;
}

[CreateAssetMenu(fileName = "InstantiatorUpgrade", menuName = "Upgrades/InstantiatorUpgrade")]
public class InstantiatorUpgrade : UpgradeData
{
    [SerializeField] private InstantiateEvent instantiateChannel;
    [SerializeField] private List<TierDataInstantiator> tierDatasets = new List<TierDataInstantiator>();

    public void StartInstantiate()
    {
        TierDataInstantiator data = tierDatasets[currentTier];
        for (int i = 0; i < data.prefabs.Count; i++)
        {
            instantiateChannel?.Raise(data.prefabs[i], data.parents[i], data.positions[i]); //add if childofCore later
        }
        if (currentTier < maxTiers) currentTier++;
    }

    protected override void Purchase()
    {
        bool canPurchase = false;
        if (type == UpgradeType.Passive)
        {
            StartInstantiate();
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
        StartInstantiate();
    }
}
