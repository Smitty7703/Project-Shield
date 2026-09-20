using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "New Consumable Effect", menuName = "Upgrades/Effects/Consumable Item")]
public class ConsumableItemEffect : UpgradeEffect
{
    [Tooltip("Wire this to whatever should happen when the player USES this item - not when they buy it.")]
    public UnityEvent onUse;

    public override void OnPurchased(UpgradeData data, int newStackCount)
    {
        // Consumables are used immediately on purchase (see UpgradeManager.TryPurchase),
        // so this is intentionally a no-op. That also correctly prevents OnUsed from
        // re-firing when a save load replays past purchases - already-used items shouldn't
        // trigger their effect again.
    }

    public override void OnUsed(UpgradeData data)
    {
        onUse?.Invoke();
    }
}
