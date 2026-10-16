using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ShieldData", menuName = "Gameplay/Player/Shields")]
public class ShieldData : ScriptableObject
{
    [SerializeField] private float radius = 3f;
    [SerializeField] private float rotationSpeed = 120f;
    [SerializeField] private float arcAngleDegrees = 40f;

    [System.NonSerialized]
    public UnityEvent<float> shieldRadiusChangeEvent;
    [System.NonSerialized]
    public UnityEvent<float> shieldRotSpeedChangeEvent;
    [System.NonSerialized]
    public UnityEvent<float> shieldLengthChangeEvent;

    private void OnEnable()
    {
        if (shieldRadiusChangeEvent == null)
            shieldRadiusChangeEvent = new UnityEvent<float>();
        if (shieldRotSpeedChangeEvent == null)
            shieldRotSpeedChangeEvent = new UnityEvent<float>();
        if (shieldLengthChangeEvent == null)
            shieldLengthChangeEvent = new UnityEvent<float>();

        shieldRadiusChangeEvent.Invoke(radius);
        shieldRotSpeedChangeEvent.Invoke(rotationSpeed);
        shieldLengthChangeEvent.Invoke(arcAngleDegrees);
    }

    public void SetShieldRadius(float r)
    {
        radius = r;
        shieldRadiusChangeEvent.Invoke(radius);
    }

    public void SetShieldRotationSpeed(float s)
    {
        rotationSpeed = s;
        shieldRotSpeedChangeEvent.Invoke(rotationSpeed);
    }

    public void SetShieldLength(float l)
    {
        arcAngleDegrees = l;
        shieldLengthChangeEvent.Invoke(arcAngleDegrees);
    }
}
