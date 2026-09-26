using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class InventoryButton : MonoBehaviour
{
    [SerializeField] private Image itemImageContainer;
    [SerializeField] private TextMeshProUGUI itemText;
    [SerializeField] InventoryData data;
    [SerializeField] private int index;

    public void UpdateInfo(string nameText, Sprite sprite)
    {
        itemImageContainer.sprite = sprite;
        itemText.text = nameText;
    }

    public void OnButtonClick()
    {
        data.UseItem(index);
    }
}
