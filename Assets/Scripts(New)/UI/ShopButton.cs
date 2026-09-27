using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopButton : MonoBehaviour
{
    [SerializeField] private UpgradeData data;
    [SerializeField] private TextMeshProUGUI nameTextArea;
    [SerializeField] private TextMeshProUGUI costTextArea;
    [SerializeField] private Image upgradeImageSlot;
    [SerializeField] private Image lockImageSlot;
    [SerializeField] private Button button;

    public void Initialize(UpgradeData data)
    {
        this.data = data;
        UpdateInfo(data.cost, data.text, data.upgradeSprite);
        data.OnUpgradeLock.AddListener(DisplayLockedState);
        data.OnUpgradeUnlock.AddListener(DisplayUnlockedState);
        data.OnInfoChanged.AddListener(UpdateInfo);
        data.LockUpgrade();
    }

    private void OnDisable()
    {
        data.OnUpgradeLock.RemoveListener(DisplayLockedState);
        data.OnUpgradeUnlock.RemoveListener(DisplayUnlockedState);
        data.OnInfoChanged.RemoveListener(UpdateInfo);
    }

    private void UpdateInfo(int cost, string nameText, Sprite upgradeSprite)
    {
        nameTextArea.text = nameText;
        costTextArea.text = cost.ToString();
        upgradeImageSlot.sprite = upgradeSprite;
    }

    private void DisplayLockedState(Sprite locked)
    {
        button.gameObject.SetActive(false);
        lockImageSlot.sprite = locked;
    }

    private void DisplayUnlockedState(Sprite unlocked)
    {
        button.gameObject.SetActive(true);
        lockImageSlot.sprite = unlocked;
        Debug.Log("Displaying Unlocked State");
    }

    public void OnButtonClick()
    {
        data.TryPurchase();
    }
}
