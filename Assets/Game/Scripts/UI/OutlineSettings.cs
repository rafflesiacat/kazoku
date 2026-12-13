
using UnityEngine;

public static class OutlineSettings
{
    public const float DEFAULT_CARD_THICKNESS = 6f;
    public const float DEFAULT_SLOT_THICKNESS = 4f;

    public static float CardThickness { get; private set; }
        = DEFAULT_CARD_THICKNESS;

    public static float SlotThickness { get; private set; }
        = DEFAULT_SLOT_THICKNESS;

    public static void SetCardThickness(float thickness)
    {
        CardThickness = Mathf.Clamp(thickness, 1f, 15f);
    }

    public static void SetSlotThickness(float thickness)
    {
        SlotThickness = Mathf.Clamp(thickness, 1f, 15f);
    }

    public static void ResetDefaults()
    {
        CardThickness = DEFAULT_CARD_THICKNESS;
        SlotThickness = DEFAULT_SLOT_THICKNESS;
    }
}
