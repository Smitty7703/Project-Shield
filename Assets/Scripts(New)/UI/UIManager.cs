using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Events;
using System;

public class UIManager : MonoBehaviour //References to all ui elements in each scene should be saved to their own ScriptableObject
{
    //References to all ui elements in each scene should be saved to their own ScriptableObject
    //That way, the UI manager can persist through all scenes and continue to update everything necessary even if not present in the scene.
    //Then, on the load of a particular scene, the UI manager populates the relevant UI with the data which was stored in the Scriptable Object.

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private int scoreMaxFigure = 8;
    [SerializeField] private GameObject inventoryContainer;
    [SerializeField] private GameObject storeContainer;

    [Header("Canvases")]
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject gameplayCanvas;

    [Header("Dependencies")]
    [SerializeField] private Stat score;
    [SerializeField] private Stat currency;
    [SerializeField] private InventoryData inventoryData;
    [SerializeField] private UpgradeDatabase upgradeDB;
    [SerializeField] private GameActionsSO gameActions;

    #region Enable/Disable/Start
    private void OnEnable()
    {
        score.OnValueChanged.AddListener(UpdateScoreDisplay);
        currency.OnValueChanged.AddListener(UpdateCurrencyDisplay);

        inventoryData.OnCreateSlot.AddListener(CreateInventorySlot);
        inventoryData.OnSlotsChanged.AddListener(UpdateInventoryDisplay);

        gameActions.OnSceneChange.AddListener(ChangeCanvas);

        upgradeDB.OnUpgradesLoaded.AddListener(PopulateStoreSlots);
    }

    private void OnDisable()
    {
        score.OnValueChanged.RemoveListener(UpdateScoreDisplay);
        currency.OnValueChanged.RemoveListener(UpdateCurrencyDisplay);

        
        inventoryData.OnCreateSlot.RemoveListener(CreateInventorySlot);
        inventoryData.OnSlotsChanged.RemoveListener(UpdateInventoryDisplay);

        gameActions.OnSceneChange.RemoveListener(ChangeCanvas);

        upgradeDB.OnUpgradesLoaded.RemoveListener(PopulateStoreSlots);
    }

    private void Start()
    {
        inventoryData.slots.Clear();
        inventoryData.CreateSlots();
        UpdateInventoryDisplay();
    }
    #endregion

    #region Stats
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
    #endregion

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

    #region Shop
    private void PopulateStoreSlots()
    {
        foreach (UpgradeData upgrade in upgradeDB.upgrades)
        {
            ShopButton shopButton = Instantiate(upgradeDB.storeSlotPrefab, storeContainer.transform).GetComponentInChildren<ShopButton>();
            shopButton.Initialize(upgrade);
        }
    }
    #endregion

    private void ChangeCanvas(string scene)
    {
        switch (scene)
        {
            case "MainMenu":
                mainMenuCanvas.SetActive(true);
                gameplayCanvas.SetActive(false);
                break;
            case "Gameplay":
                gameplayCanvas.SetActive(true);
                mainMenuCanvas.SetActive(false);
                break;
        }
    }
}
