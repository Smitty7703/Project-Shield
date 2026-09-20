using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "New Unlock Effect", menuName = "Upgrades/Effects/Unlock Flag")]
public class UnlockFlagEffect : UpgradeEffect
{
    [Tooltip("Wire this to whatever should happen when purchased - enabling a component, calling a method that flips a gameplay flag, etc." +
        "Make the target method safe to call more than once.")]
    public UnityEvent onUnlock;

    public override void OnPurchased(UpgradeData data, int newStackCount)
    {
        onUnlock?.Invoke();
    }
}
