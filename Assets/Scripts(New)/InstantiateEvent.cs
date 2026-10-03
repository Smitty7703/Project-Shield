using System;
using UnityEngine;
using UnityEngine.Events;



[CreateAssetMenu(fileName = "InstantiateEvent", menuName = "Events/InstantiateEvent")]
public class InstantiateEvent : ScriptableObject
{
    public UnityEvent<GameObject, Transform, Vector2> OnInstantiate;

    public void Raise(GameObject prefab, Transform parent, Vector2 position)
    {
        OnInstantiate?.Invoke(prefab, parent, position);
    }
}
