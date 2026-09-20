using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "New Ability Unlock Effect", menuName = "Upgrades/Effects/Ability Unlock")]
public class AbilityUnlockEffect : UpgradeEffect
{
    private List<AbilityListener> listeners = new List<AbilityListener>();
    public float cooldownDuration = 5f;

    public void RegisterListener(AbilityListener listener)
    {
        listeners.Add(listener);
    }

    public void UnRegisterListener(AbilityListener listener)
    {
        listeners.Remove(listener);
    }

    public void Execute()
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            listeners[i].OnAbilityActivate();
        }
    }

    public override void OnPurchased(UpgradeData data, int newStackCount)
    {
        if (AbilityInventoryUI.Instance != null)
            AbilityInventoryUI.Instance.AddAbilitySlot(data, cooldownDuration);
    }

    
}
