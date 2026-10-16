using NUnit.Framework;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public enum UpgradeType
{
    Passive, //Activated Immediately.
    Active //Moved to the inventory to be activated at a later time by the player.
}

//In the near future, a system must be added for upgrades which have multiple tiers and their behaviors in those tiers

public class UpgradeData : ScriptableObject
{
    [Header("Identifying Data")]
    [SerializeField] protected UpgradeType type;
    public int ID { get; private set; }
    public string text;
    public int cost;
    public int unlockMilestone;
    public bool locked = true;

    [Header("Extras")]
    public bool isStackable;
    public int maxStacks;
    public bool isConsumable;
    public int maxTiers;
    [SerializeField] protected int currentTier;

    [Header("Sprites")]
    public Sprite lockImage;//this will eventually be something else with an animation for unlocking (not available with sprite)
    public Sprite unlockImage;
    public Sprite upgradeSprite;
    public Sprite activeSprite;//sprite for activatable inventory items

    [Header("Dependencies")]
    [SerializeField] protected Stat currency;
    [SerializeField] protected InventoryData inventoryData;
    

    [Header("Events")]
    public UnityEvent<Sprite> OnUpgradeLock;
    public UnityEvent<Sprite> OnUpgradeUnlock;
    public UnityEvent<int, string, Sprite> OnInfoChanged;

    public void LockUpgrade()
    {
        locked = true;
        OnUpgradeLock?.Invoke(lockImage);
        Debug.Log("Upgrade Locked");
    }

    public void UnlockUpgrade()
    {
        locked = false;
        OnUpgradeUnlock?.Invoke(unlockImage);
        Debug.Log("Upgrade Unlocked");
    }

    public virtual void TryPurchase()
    {
        if (currency.value < cost)
        {
            Debug.Log("Not enough currency, no sale");
            return;
        }
        Purchase();
    }
    protected virtual void Purchase()
    {
        currency.AdjustValue(-cost);
    }

    public void ChangeInfo(int cost, string text, Sprite sprite)
    {
        OnInfoChanged?.Invoke(cost, text, sprite);
    }

    public void TryUnlock(int currentMilestone)
    {
        if (currentMilestone >= unlockMilestone && locked)
            UnlockUpgrade();
    }

    public virtual void ForceActivate() { }
}