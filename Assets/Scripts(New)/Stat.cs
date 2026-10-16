using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "NewStat", menuName = "Stats/NewStat")]
public class Stat : ScriptableObject
{
    public float value;
    public UnityEvent<float> OnValueChanged;

    public void AdjustValue(float f) => SetValue(value + f);

    public void SetValue(float f)
    {
        value = f;
        OnValueChanged?.Invoke(value);
    }
}
