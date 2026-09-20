using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class UpgradeButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private UpgradeData data;

    [Header("Visual References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private GameObject lockedOverlay;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI stackText;

    private void OnEnable()
    {
        if (iconImage != null && data.icon != null)
            iconImage.sprite = data.icon;

        purchaseButton.onClick.AddListener(HandlePurchaseClicked);

        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.OnCurrencyChanged += HandleCurrencyChanged;

        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.OnUpgradeStackChanged += HandleStackChanged;

        RefreshVisuals();
    }

    private void OnDisable()
    {
        purchaseButton.onClick.RemoveListener(HandlePurchaseClicked);

        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.OnCurrencyChanged -= HandleCurrencyChanged;

        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.OnUpgradeStackChanged -= HandleStackChanged;
    }

    private void HandleCurrencyChanged(int newCurrency) => RefreshVisuals();

    private void HandleStackChanged(UpgradeData changedData, int newStackCount)
    {
        if (changedData == data)
            RefreshVisuals();
    }

    private void HandlePurchaseClicked()
    {
        UpgradeManager.Instance.TryPurchase(data);
        //RefreshVisuals() runs automatically via the events above
    }

    private void RefreshVisuals()
    {
        bool maxedOut = UpgradeManager.Instance.IsMaxedOut(data);
        bool affordable = UpgradeManager.Instance.CanAfford(data);
        int currentStack = UpgradeManager.Instance.GetStackCount(data);

        if (lockedOverlay != null)
            lockedOverlay.SetActive(!affordable && !maxedOut);

        purchaseButton.interactable = affordable && !maxedOut;

        if (costText != null)
            costText.text = maxedOut ? "MAX" : data.GetCostForStack(currentStack).ToString();

        if (stackText != null)
        {
            stackText.gameObject.SetActive(data.maxStacks > 1);
            stackText.text = $"{currentStack}/{data.maxStacks}";
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        bool affordable = UpgradeManager.Instance.CanAfford(data);
        bool maxedOut = UpgradeManager.Instance.IsMaxedOut(data);
        bool locked = !affordable && !maxedOut;

        if (!locked && UpgradeInfoPopup.Instance != null)
            UpgradeInfoPopup.Instance.Show(data, transform.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (UpgradeInfoPopup.Instance != null)
            UpgradeInfoPopup.Instance.RequestHide();
    }

}
