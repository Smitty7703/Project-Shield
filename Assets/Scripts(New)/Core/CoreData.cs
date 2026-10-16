using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "CoreData", menuName = "Gameplay/Player/Core")]
public class CoreData : ScriptableObject
{
    public UnityEvent<Vector2> positionChangeEvent;

    [SerializeField] private Vector2 defaultPos;
    [SerializeField] private GameObject defaultShieldPrefab;
    public Transform core;

    [Header("Dependencies")]
    [SerializeField] private GameActionsSO gameActions;
    [SerializeField] private InstantiateEvent InstantiateEvent;

    private void OnEnable()
    {
        gameActions.OnStartGame.AddListener(SpawnDefaultShield);
        if (positionChangeEvent == null)
            positionChangeEvent = new UnityEvent<Vector2>();

        SetCorePosition(defaultPos);
    }

    private void OnDisable()
    {
        gameActions.OnStartGame.RemoveListener(SpawnDefaultShield);
    }

    public void SetCorePosition(Vector2 position)
    {
        positionChangeEvent.Invoke(position);
    }

    private void SpawnDefaultShield()
    {
        InstantiateEvent.Raise(defaultShieldPrefab, core, defaultShieldPrefab.transform.position);
    }
}
