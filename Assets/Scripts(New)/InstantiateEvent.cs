using System;
using UnityEngine;

[CreateAssetMenu(fileName = "InstantiateEvent", menuName = "Events/InstantiateEvent")]
public class InstantiateEvent : ScriptableObject
{
    public event Action<GameObject, Vector2> OnInstantiate;

    public void Raise(GameObject prefab, Vector2 position)
    {
        OnInstantiate?.Invoke(prefab, position);
    }
}
