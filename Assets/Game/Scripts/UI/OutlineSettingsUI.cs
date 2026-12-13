using UnityEngine;
using UnityEngine.UI;

public class OutlineSettingsUI : MonoBehaviour
{
    [SerializeField] private Slider cardThicknessSlider;
    [SerializeField] private Slider slotThicknessSlider;

    private void Start()
    {
        if (cardThicknessSlider != null)
        {
            cardThicknessSlider.minValue = 1f;
            cardThicknessSlider.maxValue = 15f;

            cardThicknessSlider.SetValueWithoutNotify(
                OutlineSettings.CardThickness
            );

            cardThicknessSlider.onValueChanged.AddListener(
                OutlineSettings.SetCardThickness
            );
        }

        if (slotThicknessSlider != null)
        {
            slotThicknessSlider.minValue = 1f;
            slotThicknessSlider.maxValue = 15f;

            slotThicknessSlider.SetValueWithoutNotify(
                OutlineSettings.SlotThickness
            );

            slotThicknessSlider.onValueChanged.AddListener(
                OutlineSettings.SetSlotThickness
            );
        }
    }

    public void ResetOutlineSettings()
    {
        OutlineSettings.ResetDefaults();

        if (cardThicknessSlider != null)
        {
            cardThicknessSlider.SetValueWithoutNotify(
                OutlineSettings.CardThickness
            );
        }

        if (slotThicknessSlider != null)
        {
            slotThicknessSlider.SetValueWithoutNotify(
                OutlineSettings.SlotThickness
            );
        }
    }

    private void OnDestroy()
    {
        if (cardThicknessSlider != null)
        {
            cardThicknessSlider.onValueChanged.RemoveListener(
                OutlineSettings.SetCardThickness
            );
        }

        if (slotThicknessSlider != null)
        {
            slotThicknessSlider.onValueChanged.RemoveListener(
                OutlineSettings.SetSlotThickness
            );
        }
    }
}
