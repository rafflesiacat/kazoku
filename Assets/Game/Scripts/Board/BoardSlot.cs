
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class BoardSlot : MonoBehaviour, IDropHandler
{
    public bool isOccupied = false;
    public bool isPlayerSlot = true;

    [SerializeField] private BoardSlotType slotType =
        BoardSlotType.Character;

    public BoardSlotType SlotType => slotType;

    private CardView placedCard;

    [Header("Slot Highlights")]
    [SerializeField] private float fadeDuration = 0.2f;
    [SerializeField] private Color highlightColor = Color.green;

    private Outline slotOutline;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        slotOutline = GetComponent<Outline>();

        if (slotOutline == null)
        {
            slotOutline = gameObject.AddComponent<Outline>();
        }

        slotOutline.effectDistance = Vector2.one *
            OutlineSettings.SlotThickness;

        slotOutline.useGraphicAlpha = false;

        slotOutline.effectColor = new Color(
            highlightColor.r,
            highlightColor.g,
            highlightColor.b,
            0f
        );

        slotOutline.enabled = false;
    }

    private void Update()
    {
        if (slotOutline == null)
            return;

        Vector2 thickness = Vector2.one *
            OutlineSettings.SlotThickness;

        if (slotOutline.effectDistance != thickness)
        {
            slotOutline.effectDistance = thickness;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObject = eventData.pointerDrag;

        if (droppedObject == null)
            return;

        CardView card = droppedObject.GetComponent<CardView>();

        if (card == null)
            return;

        if (GameManager.Instance == null)
            return;

        GameManager.Instance.TryPlayCard(card, this);
    }

    public bool CanAcceptCard(CardView card)
    {
        if (card == null ||
            card.GetCardData() == null ||
            isOccupied)
        {
            return false;
        }

        return slotType == BoardSlotType.Character &&
               card.GetCardType() == CardType.Character;
    }

    public bool TryPlaceCard(CardView card)
    {
        if (!CanAcceptCard(card))
        {
            Debug.Log(
                "Card placement rejected by " + gameObject.name
            );

            return false;
        }

        card.PlayCard(transform);

        placedCard = card;
        isOccupied = true;

        HideOutline();

        Debug.Log("Card successfully placed!");

        return true;
    }

    public void RemoveCard(CardView card)
    {
        if (placedCard == card)
        {
            placedCard = null;
            isOccupied = false;

            Debug.Log("Card removed from board slot.");
        }
    }

    public void ShowOutline()
    {
        if (isOccupied || slotOutline == null)
            return;

        StartFade(1f);
    }

    public void HideOutline()
    {
        if (slotOutline == null)
            return;

        StartFade(0f);
    }

    private void StartFade(float targetAlpha)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        if (fadeDuration <= 0f)
        {
            SetOutlineAlpha(targetAlpha);
            slotOutline.enabled = targetAlpha > 0f;
            return;
        }

        slotOutline.enabled = true;

        fadeCoroutine = StartCoroutine(
            FadeOutline(targetAlpha)
        );
    }

    private void SetOutlineAlpha(float alpha)
    {
        slotOutline.effectColor = new Color(
            highlightColor.r,
            highlightColor.g,
            highlightColor.b,
            alpha
        );
    }

    private IEnumerator FadeOutline(float targetAlpha)
    {
        float startAlpha = slotOutline.effectColor.a;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            SetOutlineAlpha(
                Mathf.Lerp(startAlpha, targetAlpha, progress)
            );

            yield return null;
        }

        SetOutlineAlpha(targetAlpha);

        slotOutline.enabled = targetAlpha > 0f;

        fadeCoroutine = null;
    }
}
