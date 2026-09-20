using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private int scoreMaxFigure = 5;

    private void OnEnable()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScoreDisplay;
            UpdateScoreDisplay(ScoreManager.Instance.Score);
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged += UpdateCurrencyDisplay;
            UpdateCurrencyDisplay(CurrencyManager.Instance.Currency);
        }
    }

    private void OnDisable()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= UpdateScoreDisplay;

        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.OnCurrencyChanged -= UpdateCurrencyDisplay;
    }

    public void UpdateScoreDisplay(int score)
    {
        scoreText.text = score.ToString("D" + scoreMaxFigure);
    }

    public void UpdateCurrencyDisplay(int currency)
    {
        currencyText.text = currency.ToString();
    }
}
