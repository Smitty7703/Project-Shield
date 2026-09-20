using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class AbilitySlotUI : MonoBehaviour
{
    [Header("Visual References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Button activateButton;
    [Tooltip("An Image set to Type = Filled, Fill Method = Vertical, Fill Origin = Top. Starts empty (0) and fills to 1 on activation, then drains back to 0 over the cooldown.")]
    [SerializeField] private Image cooldownOverlay;
    [Tooltip("Placeholder-only: shows the ability's name until real unique icons replace this prefab.")]
    [SerializeField] private TextMeshProUGUI placeholderNameText;

    private UpgradeData data;
    private float cooldownDuration;
    private Coroutine cooldownRoutine;

    public void Initialize(UpgradeData abilityData, float duration)
    {
        data = abilityData;
        cooldownDuration = duration;

        if (iconImage != null && data.icon != null)
            iconImage.sprite = data.icon;

        if (placeholderNameText != null)
            placeholderNameText.text = data.displayName;

        if (cooldownOverlay != null)
            cooldownOverlay.fillAmount = 0f; // ready to use as soon as it's placed

        activateButton.onClick.AddListener(HandleActivateClicked);
    }

    private void HandleActivateClicked()
    {
        data.effect?.OnActivated(data);

        if (cooldownRoutine != null)
            StopCoroutine(cooldownRoutine);
        cooldownRoutine = StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        activateButton.interactable = false;

        if (cooldownOverlay != null)
            cooldownOverlay.fillAmount = 1f;

        float elapsed = 0f;
        while (elapsed < cooldownDuration)
        {
            elapsed += Time.deltaTime;

            if (cooldownOverlay != null)
                cooldownOverlay.fillAmount = 1f - (elapsed / cooldownDuration);

            yield return null;
        }

        if (cooldownOverlay != null)
            cooldownOverlay.fillAmount = 0f;

        activateButton.interactable = true;
        cooldownRoutine = null;
    }
}
