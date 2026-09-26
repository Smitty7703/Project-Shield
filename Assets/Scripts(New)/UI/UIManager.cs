using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Events;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private int scoreMaxFigure = 8;
    [SerializeField] private GameObject inventoryContainer;
    [SerializeField] private GameObject storeContainer;

    [Header("Dependencies")]
    [SerializeField] private Stat score;
    [SerializeField] private Stat currency;
    [SerializeField] private InventoryData inventoryData;
    [SerializeField] private UpgradeDatabase upgradeDB;


    private void OnEnable()
    {
        score.OnValueChanged.AddListener(UpdateScoreDisplay);
        currency.OnValueChanged.AddListener(UpdateCurrencyDisplay);

        inventoryData.OnCreateSlot.AddListener(CreateInventorySlot);
        inventoryData.OnSlotsChanged.AddListener(UpdateInventoryDisplay);
    }

    private void OnDisable()
    {
        score.OnValueChanged.RemoveListener(UpdateScoreDisplay);
        currency.OnValueChanged.RemoveListener(UpdateCurrencyDisplay);

        
        inventoryData.OnCreateSlot.RemoveListener(CreateInventorySlot);
        inventoryData.OnSlotsChanged.RemoveListener(UpdateInventoryDisplay);
    }

    private void Start()
    {
        inventoryData.slots.Clear();
        inventoryData.CreateSlots();
        UpdateInventoryDisplay();
        PopulateStoreSlots();
    }

    public void UpdateScoreDisplay(float score)
    {
        int s = (int)score;
        scoreText.text = s.ToString("D" + scoreMaxFigure);
    }

    public void UpdateCurrencyDisplay(float currency)
    {
        int c = (int)currency;
        currencyText.text = c.ToString();
    }

    #region Inventory
    private void CreateInventorySlot(GameObject prefab)
    {
        GameObject go = Instantiate(prefab, inventoryContainer.transform);
        inventoryData.AddSlotToList(new InventorySlot(go, null));
    }

    private void UpdateInventoryDisplay()
    {
        foreach (InventorySlot slot in inventoryData.slots)
        {
            if (slot.data != null)
            {
                slot.inventoryButton.gameObject.SetActive(true);
                slot.UpdateInfo();
            }
            else
            {
                slot.inventoryButton.gameObject.SetActive(false);
            }
        }
    }
    #endregion

    private void PopulateStoreSlots()
    {
        foreach (UpgradeData upgrade in upgradeDB.upgrades)
        {
            ShopButton shopButton = Instantiate(upgradeDB.storeSlotPrefab, storeContainer.transform).GetComponentInChildren<ShopButton>();
            shopButton.Initialize(upgrade);
        }
    }
}
