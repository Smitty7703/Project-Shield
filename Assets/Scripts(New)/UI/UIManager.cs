using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;

[Serializable]
public class AnimatedUIElement
{
    public RectTransform transform;
    public Vector2 showPosition;
    public Vector2 hidePosition;
}

public class UIManager : MonoBehaviour //References to all ui elements in each scene should be saved to their own ScriptableObject
{
    //References to all ui elements in each scene should be saved to their own ScriptableObject
    //That way, the UI manager can persist through all scenes and continue to update everything necessary even if not present in the scene.
    //Then, on the load of a particular scene, the UI manager populates the relevant UI with the data which was stored in the Scriptable Object.

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private TextMeshProUGUI countdownText;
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

    [Header("Animations")]
    [SerializeField] private List<AnimatedUIElement> mainMenuElements;
    [SerializeField] private List<AnimatedUIElement> gameplayMenuElements;

    #region Enable/Disable/Start
    private void OnEnable()
    {
        score.OnValueChanged.AddListener(UpdateScoreDisplay);
        currency.OnValueChanged.AddListener(UpdateCurrencyDisplay);

        inventoryData.OnCreateSlot.AddListener(CreateInventorySlot);
        inventoryData.OnSlotsChanged.AddListener(UpdateInventoryDisplay);

        gameActions.OnSceneChange.AddListener(ChangeCanvas);
        gameActions.OnStartGameCountdown.AddListener(StartCountdown);

        upgradeDB.OnUpgradesLoaded.AddListener(PopulateStoreSlots);
    }

    private void OnDisable()
    {
        score.OnValueChanged.RemoveListener(UpdateScoreDisplay);
        currency.OnValueChanged.RemoveListener(UpdateCurrencyDisplay);

        
        inventoryData.OnCreateSlot.RemoveListener(CreateInventorySlot);
        inventoryData.OnSlotsChanged.RemoveListener(UpdateInventoryDisplay);

        gameActions.OnSceneChange.RemoveListener(ChangeCanvas);
        gameActions.OnStartGameCountdown.RemoveListener(StartCountdown);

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
        Debug.Log("UIManager ChangeCanvas called");
        StartCoroutine(CanvasChangeRoutine(scene));
    }

    private IEnumerator CanvasChangeRoutine(string scene)
    {
        switch (scene)
        {
            case "MainMenu":
                AnimateElements(gameplayMenuElements, false);
                yield return new WaitForSeconds(1);
                gameplayCanvas.SetActive(false);
                mainMenuCanvas.SetActive(true);
                AnimateElements(mainMenuElements, true);
                break;
            case "Gameplay":
                AnimateElements(mainMenuElements, false);
                yield return new WaitForSeconds(1);
                mainMenuCanvas.SetActive(false);
                gameplayCanvas.SetActive(true);
                AnimateElements(gameplayMenuElements, true);
                break;
        }
    }

    private void AnimateElements(List<AnimatedUIElement> elements, bool isShow)
    {
        foreach (var element in elements)
        {
            Vector2 endPos = Vector2.zero;
            Vector2 startPos = Vector2.zero;
            if (isShow)
            {
                endPos = element.showPosition;
                startPos = element.hidePosition;
            }
            else if (!isShow)
            {
                endPos = element.hidePosition;
                startPos = element.showPosition;
            }
            Debug.Log($"Animating element: {element}.");

            AnimationUtils.BounceAnimateUI(this, element.transform, endPos);
            
        }
    }

    private void StartCountdown()
    {
        StartCoroutine(GameCountdown());
    }

    private IEnumerator GameCountdown()
    {
        yield return new WaitForSeconds(2);
        countdownText.gameObject.SetActive(true);
        for (int i = 3; i > 0; i--)
        {
            yield return ShrinkText(countdownText, i.ToString(), 1, 256, 32);
            yield return null;
        }
        countdownText.gameObject.SetActive(false);
        gameActions.OnStartGame?.Invoke();
    }

    private IEnumerator ShrinkText(TextMeshProUGUI ui, string text, float duration, float startSize, float endSize)
    {
        float elapsed = 0f;
        ui.text = text;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            ui.fontSize = Mathf.Lerp(startSize, endSize, elapsed / duration);
            yield return null;
        }
    }
}
