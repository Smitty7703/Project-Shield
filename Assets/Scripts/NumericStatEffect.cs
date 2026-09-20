using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "New Numeric Effect", menuName = "Upgrades/Effects/Numeric Stat")]
public class NumericStatEffect : UpgradeEffect
{
    [Tooltip("Wire this to a method that takes a float, e.g. ShieldController.SetShieldSize(float value). IMPORTANT: each tier's effectValue on the UpgradeData should be the TOTAL/absolute value at that tier, not an incremental delta - so this method should SET the stat, not add to it. That keeps re-applying it after a save load correct instead of double-stacking.")]
    public UnityEvent<float> onApply;

    public override void OnPurchased(UpgradeData data, int newStackCount)
    {
        int tierIndex = Mathf.Clamp(newStackCount - 1, 0, data.tiers.Count - 1);
        float value = data.tiers[tierIndex].effectValue;
        onApply?.Invoke(value);
    }
}
