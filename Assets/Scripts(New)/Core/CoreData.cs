using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "CoreData", menuName = "Gameplay/Player/Core")]
public class CoreData : ScriptableObject
{
    public UnityEvent<Vector2> positionChangeEvent;

    [SerializeField] private Vector2 defaultPos;

    private void OnEnable()
    {
        if (positionChangeEvent == null)
            positionChangeEvent = new UnityEvent<Vector2>();

        SetCorePosition(defaultPos);
    }

    public void SetCorePosition(Vector2 position)
    {
        positionChangeEvent.Invoke(position);
    }
}
