using UnityEngine;

public abstract class UpgradeEffect : ScriptableObject
{
    // Called every time this upgrade is purchased - once per tier for Tiered upgrades,
    // once for OneTime, and once per purchase for Consumable (to add it to held inventory).
    // Also replayed after a save load for every currently-owned upgrade, so implementations
    // should be safe to call again and land on the same correct end state (idempotent).
    public abstract void OnPurchased(UpgradeData data, int newStackCount);

    // Called when a Consumable-type upgrade is actually used/activated from inventory.
    // Non-consumable upgrades never call this - default does nothing.
    public virtual void OnUsed(UpgradeData data) { }

    // Called when an Ability-type upgrade is activated by the player from its slot,
    // every time it's pressed (subhject to cooldown, handled by AbilitySlotUI).
    // Non-ability upgrades never call this - default does nothing.
    public virtual void OnActivated(UpgradeData data) { }
}
