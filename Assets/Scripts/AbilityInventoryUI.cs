using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityInventoryUI : MonoBehaviour
{
    public static AbilityInventoryUI Instance { get; private set; }

    [Tooltip("The empty placeholder slot containers already laid out in the panel, in the order they should be filled.")]
    [SerializeField] private List<Transform> emptySlots;

    [SerializeField] private GameObject abilitySlotPrefab;

    private HashSet<string> filledAbilityIds = new HashSet<string>();
    private int nextEmptySlotIndex = 0;

    private void Awake()
    {
        Instance = this;
    }

    public void AddAbilitySlot(UpgradeData data, float cooldownDuration)
    {
        if (filledAbilityIds.Contains(data.upgradeId)) return; // already filled - avoids duplicates on save-load replay

        if (nextEmptySlotIndex >= emptySlots.Count)
        {
            Debug.LogWarning($"No empty ability slots left to place '{data.displayName}' into.");
            return;
        }

        Transform targetSlot = emptySlots[nextEmptySlotIndex];
        nextEmptySlotIndex++;

        GameObject slotInstance = Instantiate(abilitySlotPrefab, targetSlot);
        AbilitySlotUI slotUI = slotInstance.GetComponent<AbilitySlotUI>();
        if (slotUI != null)
            slotUI.Initialize(data, cooldownDuration);

        filledAbilityIds.Add(data.upgradeId);
    }
}
