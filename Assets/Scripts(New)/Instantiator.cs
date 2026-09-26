using UnityEngine;

public class Instantiator : MonoBehaviour
{
    public InstantiateEvent channel;

    private void OnEnable() => channel.OnInstantiate += HandleInstantiate;
    private void OnDisable() => channel.OnInstantiate -= HandleInstantiate;

    private void HandleInstantiate(GameObject prefab, Vector2 position)
    {
        Instantiate(prefab, position, Quaternion.identity);
    }
}
