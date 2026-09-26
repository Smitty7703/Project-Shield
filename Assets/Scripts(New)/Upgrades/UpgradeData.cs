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

public class UpgradeData : ScriptableObject
{
    [Header("Identifying Data")]
    [SerializeField] protected UpgradeType type;
    public int ID { get; private set; }
    public string text;
    public int cost;
    public int unlockMilestone;

    [Header("Extras")]
    public bool isStackable;
    public int maxStacks;
    public bool isConsumable;

    [Header("Sprites")]
    public Sprite lockImage;//this will eventually be something else with an animation for unlocking (not available with sprite)
    public Sprite unlockImage;
    public Sprite upgradeSprite;
    public Sprite activeSprite;//sprite for activatable inventory items

    [Header("Dependencies")]
    [SerializeField] private Stat currency;
    [SerializeField] private Stat score;
    [SerializeField] protected InventoryData inventoryData;
    

    [Header("Events")]
    public UnityEvent<Sprite> OnUpgradeLock;
    public UnityEvent<Sprite> OnUpgradeUnlock;
    public UnityEvent<int, string, Sprite> OnInfoChanged;

    private void OnEnable()
    {
        score.OnValueChanged.AddListener(TryUnlock);
    }

    public void LockUpgrade()
    {
        OnUpgradeLock?.Invoke(lockImage);
    }

    public void UnlockUpgrade()
    {
        OnUpgradeUnlock?.Invoke(unlockImage);
    }

    public virtual void TryPurchase()
    {
        if (currency.value < cost) return;
        //purchase logic
        currency.AdjustValue(-cost);
    }

    public void ChangeInfo(int cost, string text, Sprite sprite)
    {
        OnInfoChanged?.Invoke(cost, text, sprite);
    }

    public void TryUnlock(float currentMilestone)
    {
        if (currentMilestone == unlockMilestone)
            UnlockUpgrade();
    }

    public virtual void ForceActivate() { }
}

[CreateAssetMenu(fileName = "InstantiatorUpgrade", menuName = "Upgrades/InstantiatorUpgrade")]
public class InstantiatorUpgrade : UpgradeData
{
    [SerializeField] private List<GameObject> prefabs;
    [SerializeField] private List<Vector2> positions;
    [SerializeField] private bool isChildOfCore;
    [SerializeField] private InstantiateEvent instantiateChannel;
    

    public void StartInstantiate()
    {
        for (int i = 0;  i < prefabs.Count; i++)
        {
            instantiateChannel?.Raise(prefabs[i], positions[i]); //add if childofCore later
        }
    }

    public override void TryPurchase()
    {
        base.TryPurchase();
        if (type == UpgradeType.Passive)
        {
            StartInstantiate();
        }
        if (type == UpgradeType.Active)
        {
            inventoryData.AddNewItem(this);
        }
    }

    public override void ForceActivate()
    {
        StartInstantiate();
    }
}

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

    public override void TryPurchase()
    {
        base.TryPurchase();
        if (type== UpgradeType.Passive)
        {
            ChangeStats();
        }
        if (type== UpgradeType.Active)
        {
            inventoryData.AddNewItem(this);
        }
    }

    public override void ForceActivate()
    {
        ChangeStats();
    }
}
