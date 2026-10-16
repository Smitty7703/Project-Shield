using UnityEngine;

public class Core : MonoBehaviour
{
    [SerializeField] private CoreData data;

    private void OnEnable()
    {
        data.positionChangeEvent.AddListener(ChangePos);
        data.core = this.transform;
    }

    private void ChangePos(Vector2 pos)
    {
        transform.position = pos;
    }
}
