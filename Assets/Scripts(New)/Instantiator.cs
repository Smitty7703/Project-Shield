using UnityEngine;

public class Instantiator : MonoBehaviour
{
    public InstantiateEvent channel;

    private void OnEnable() => channel.OnInstantiate.AddListener(HandleInstantiate);
    
    private void OnDisable() => channel.OnInstantiate.RemoveListener(HandleInstantiate);

    private void HandleInstantiate(GameObject prefab, Transform parent, Vector2 position)
    {
        GameObject obj = Instantiate(prefab, parent);
        obj.transform.position = position;
    }
}
