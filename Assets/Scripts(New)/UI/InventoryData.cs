using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;

[System.Serializable]
public class InventorySlot
{
    public GameObject slot;
    public UpgradeData data;
    public int stacks;
    public InventoryButton inventoryButton;

    public InventorySlot(GameObject slot, UpgradeData data)
    {
        this.slot = slot;
        this.data = data;
        inventoryButton = slot.GetComponentInChildren<InventoryButton>();
    }

    public void Use()
    {
        data.ForceActivate();
    }

    public void ClearItem()
    {
        data = null;
        stacks = 0;
    }

    public void UpdateInfo()
    {
        inventoryButton.UpdateInfo(data.text, data.activeSprite);
    }
}

[CreateAssetMenu(fileName = "NewInventory", menuName = "Gameplay/Inventory/NewInventory")]
public class InventoryData : ScriptableObject
{
    [Header("Dependencies")]
    [SerializeField] private GameActionsSO gameActions;
    [SerializeField] private Stat score;
    [SerializeField] private Stat currency;

    [Header("Inventory Info")]
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private int slotCount;

    public List<InventorySlot> slots;

    public UnityEvent<GameObject> OnCreateSlot;
    public UnityEvent OnSlotsChanged;

    private void OnEnable()
    {
        gameActions.OnGameLoad.AddListener(Load);
    }

    private void OnDisable()
    {
        gameActions.OnGameLoad.RemoveListener(Load);
    }

    public void CreateSlots()
    {
        for (int i = 0; i < slotCount; i++)
        {
            OnCreateSlot?.Invoke(slotPrefab);
        }
    }

    public void AddSlotToList(InventorySlot slot)
    {
        slots.Add(slot);
    }

    public void CompactSlots()
    {
        int insertIndex = 0;

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].data != null)
            {
                if (i != insertIndex)
                {
                    //move this slots data into the first available gap
                    slots[insertIndex].data = slots[i].data;
                    slots[i].data = null;
                }
                insertIndex++;
            }
        }
        OnSlotsChanged?.Invoke();
    }

    public bool AddNewItem(UpgradeData data)
    {
        if (data == null) return false;
        for (int i = 0; i < slots.Count; i++)
        {
            if (data.isStackable)
            {
                if (slots[i].data == data)
                {
                    if (data.maxStacks <= slots[i].stacks)
                    {
                        Debug.LogWarning("Too many stacks, cannot purchase more.");
                        return false;
                    }
                    slots[i].stacks++;
                    Debug.Log("Item Added as stack");
                    OnSlotsChanged?.Invoke();
                    return true;
                }
            }

            if (slots[i].data == null)
            {
                slots[i].data = data;
                Debug.Log("Item added as new");
                slots[i].stacks++;
                OnSlotsChanged?.Invoke();
                return true;
            }
        }
        Debug.LogWarning("Inventory Full");
        return false;
    }

    private void RemoveItem(int index)
    {
        slots[index].ClearItem();
        CompactSlots();
    }

    public void UseItem(int index)
    {
        slots[index].Use();
        if (slots[index].data.isConsumable)
        {
            slots[index].stacks--;
            if (slots[index].stacks <= 0)
            {
                RemoveItem(index);
            }
        }
    }

    private bool LoadItem(UpgradeData data)
    {
        if (data == null) return false;
        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].data = data;
            return true;
        }
        return false;
    }

    public void Load(SaveData data)
    {
        score.SetValue(data.score);
        currency.SetValue(data.currency);
        if (data.inventorySlots == null) return;
        foreach (InventorySlot slot in data.inventorySlots)
        {
            LoadItem(slot.data);
        }
    }
}
