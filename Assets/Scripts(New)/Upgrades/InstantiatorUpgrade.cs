using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InstantiatorUpgrade", menuName = "Upgrades/InstantiatorUpgrade")]
public class InstantiatorUpgrade : UpgradeData
{
    [SerializeField] private List<GameObject> prefabs;
    [SerializeField] private List<Vector2> positions;
    [SerializeField] private bool isChildOfCore;
    [SerializeField] private InstantiateEvent instantiateChannel;


    public void StartInstantiate()
    {
        for (int i = 0; i < prefabs.Count; i++)
        {
            instantiateChannel?.Raise(prefabs[i], positions[i]); //add if childofCore later
        }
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
