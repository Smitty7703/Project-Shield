using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    public int Currency { get; private set; }

    public event Action<int> OnCurrencyChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SetCurrency(int newAmount)
    {
        Currency = Mathf.Max(0, newAmount);
        OnCurrencyChanged?.Invoke(Currency);
    }

    public void AdjustCurrency(int amount) => SetCurrency(Currency + amount);

    public bool CanAfford(int cost) => Currency >= cost;
}
