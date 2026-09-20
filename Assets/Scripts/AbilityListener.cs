using UnityEngine;
using UnityEngine.Events;

public class AbilityListener : MonoBehaviour
{
    public AbilityUnlockEffect ability;
    public UnityEvent executeMethod;

    private void OnEnable()
    {
        ability.RegisterListener(this);
    }

    private void OnDisable()
    {
        ability.UnRegisterListener(this);
    }

    public void OnAbilityActivate()
    {
        executeMethod.Invoke();
    }
}
