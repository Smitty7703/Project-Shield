using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Stat score;
    [SerializeField] private Stat currency;
    void Start()
    {
        score.SetValue(0);
        currency.SetValue(0);
    }
}
