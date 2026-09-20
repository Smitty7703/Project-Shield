using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class UpgradeInfoPopup : MonoBehaviour
{
    public static UpgradeInfoPopup Instance { get; private set; }

    //[SerializeField] private TextMeshProUGUI nameText;
    //[SerializeField] private TextMeshProUGUI descriptionText;
    //[SerializeField] private RectTransform panelRect;

    //private Coroutine pendingHide;

    //private void Awake()
    //{
    //    Instance = this;
    //    gameObject.SetActive(false);
    //}

    public void Show(UpgradeData data, Vector3 anchorWorldPosition)
    {
    //    if (pendingHide != null)
    //    {
    //        StopCoroutine(pendingHide);
    //        pendingHide = null;
    //    }

    //    nameText.text = data.displayName;
    //    descriptionText.text = data.description;

    //    if (panelRect != null)
    //        panelRect.position = anchorWorldPosition;

    //    gameObject.SetActive(true);
    }

    public void RequestHide()
    {
    //    if (pendingHide != null)
    //        StopCoroutine(pendingHide);

    //    pendingHide = StartCoroutine(HideNextFrame());
    }

    //private IEnumerator HideNextFrame()
    //{
    //    yield return null; // wait one frame so a pointer entering the popup can cancel this first
    //    gameObject.SetActive(false);
    //    pendingHide = null;
    //}

    //public void OnPointerEnter(PointerEventData eventData)
    //{
    //    if (pendingHide != null)
    //    {
    //        StopCoroutine(pendingHide);
    //        pendingHide = null;
    //    }
    //}

    //public void OnPointerExit(PointerEventData eventData)
    //{
    //    RequestHide();
    //}
}
