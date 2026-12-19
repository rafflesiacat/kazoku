using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.InputSystem;

public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private Image artworkImage;
    private static GameObject dragTooltip;
    private static RectTransform dragTooltipRect;
    private static CanvasGroup dragTooltipGroup;
    private static GameObject fieldZoomOverlay;
    private static GameObject fieldZoomTooltip;
    private static RectTransform fieldZoomTooltipRect;
    private static CanvasGroup fieldZoomOverlayGroup;
    private static CanvasGroup fieldZoomTooltipGroup;
    private GameObject fieldPreview;
    private bool fieldPreviewOpen = false;
    private float fieldPreviewScale = 1f;
    private Coroutine fieldPreviewFade;
    private Coroutine tooltipFadeCoroutine;
    private Outline cardOutline;
    private Outline hoverPreviewOutline;

    [Header("Card Highlights")]
    [SerializeField] private float outlineFadeDuration = 0.2f;

    [SerializeField]
    private Color effectTargetOutlineColor =
        new Color(1f, 0.85f, 0f, 1f);

    private Color targetOutlineColor = Color.clear;

    private GameObject hoverPreview;
    private Card cardData;
    private Transform originalParent;
    private Transform handParent;
    private int handSiblingIndex;
    private HandManager handManager;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private bool isHovered = false;
    private bool isDragging = false;
    private bool isOnBoard = false;
    private bool hasAttackedThisTurn = false;
    private CanvasGroup graveyardCanvasGroup;
    private BoardSlot[] boardSlots;
    private static CardView fieldZoomOwner;
    
    public Card GetCardData()
    {
        return cardData;
    }

    public int GetManaCost()
    {
        return cardData.manaCost;
    }

    public CardType GetCardType()
    {
        return cardData.cardType;
    }
    
    public int GetAttack()
    {
        return cardData.attack;
    }

    public int GetCurrentHealth()
    {
        return cardData.currentHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        cardData.currentHealth -= damage;

        Debug.Log(cardData.cardName + " took " + damage +
            " damage. Health remaining: " + cardData.currentHealth);
    }

    public int GetMaxHealth()
    {
        return cardData.health;
    }

    public int Heal(int amount)
    {
        if (cardData == null ||
            amount <= 0 ||
            !isOnBoard ||
            IsDefeated())
        {
            return 0;
        }

        int previousHealth = cardData.currentHealth;

        cardData.currentHealth = Mathf.Min(
            cardData.currentHealth + amount,
            GetMaxHealth()
        );

        int actualHealing =
            cardData.currentHealth - previousHealth;

        Debug.Log(
            cardData.cardName +
            " restored " + actualHealing +
            " HP. Health: " +
            cardData.currentHealth +
            "/" + GetMaxHealth()
        );

        return actualHealing;
    }

    public bool IsDefeated()
    {
        return cardData.currentHealth <= 0;
    }

    public bool CanAttack()
    {
        return isOnBoard && !hasAttackedThisTurn;
    }
    
    public bool IsOnBoard()
    {
        return isOnBoard;
    }
    
    public void MarkAsAttacked()
    {
        hasAttackedThisTurn = true;
    }
    
    public void ResetAttack()
    {
        hasAttackedThisTurn = false;
    }

    public void SetCardOutline(Color color, bool visible)
    {
        targetOutlineColor = visible
            ? new Color(color.r, color.g, color.b, 1f)
            : new Color(color.r, color.g, color.b, 0f);
    }

    private void UpdateCardHighlight()
    {
        GameManager manager = GameManager.Instance;

        if (manager == null || cardData == null)
            return;

        // Effect targeting takes highest priority.
        if (manager.IsSelectingEffectTarget)
        {
            if (isOnBoard &&
                !IsDefeated() &&
                manager.IsValidEffectTarget(this))
            {
                SetCardOutline(
                    effectTargetOutlineColor,
                    true
                );
            }
            else
            {
                SetCardOutline(
                    targetOutlineColor,
                    false
                );
            }

            return;
        }

        // Suppress normal highlights during effect resolution.
        if (manager.IsResolvingEffects)
        {
            SetCardOutline(targetOutlineColor, false);
            return;
        }

        // Field character highlights.
        if (isOnBoard)
        {
            BoardSlot slot =
                GetComponentInParent<BoardSlot>();

            if (slot != null && !IsDefeated())
            {
                // Friendly character highlights.
                if (slot.isPlayerSlot &&
                    manager.CanPlayerAttack &&
                    CanAttack())
                {
                    // Selected attacker takes priority.
                    if (manager.SelectedAttacker == this)
                    {
                        SetCardOutline(
                            new Color(1f, 0.75f, 0f, 1f),
                            true
                        );
                    }
                    else
                    {
                        SetCardOutline(Color.red, true);
                    }

                    return;
                }

                // Valid enemy attack targets.
                if (!slot.isPlayerSlot &&
                    manager.IsValidAttackTarget(this))
                {
                    SetCardOutline(Color.red, true);
                    return;
                }
            }
        }

        // Playable cards in hand or being dragged.
        else if (handParent != null &&
                (transform.parent == handParent || isDragging) &&
                manager.HasEnoughMana(this))
        {
            SetCardOutline(Color.green, true);
            return;
        }

        // No valid highlight state.
        SetCardOutline(targetOutlineColor, false);
    }

    private void UpdateOutlineFade()
    {
        if (cardOutline == null)
            return;

        Vector2 thickness = Vector2.one *
            OutlineSettings.CardThickness;

        if (cardOutline.effectDistance != thickness)
        {
            cardOutline.effectDistance = thickness;
        }

        if (hoverPreviewOutline != null &&
            hoverPreviewOutline.effectDistance != thickness)
        {
            hoverPreviewOutline.effectDistance = thickness;
        }

        Color currentColor = cardOutline.effectColor;

        float fadeSpeed = outlineFadeDuration > 0f
            ? Time.unscaledDeltaTime / outlineFadeDuration
            : 1f;

        Color newColor = new Color(
            Mathf.MoveTowards(
                currentColor.r, targetOutlineColor.r, fadeSpeed),
            Mathf.MoveTowards(
                currentColor.g, targetOutlineColor.g, fadeSpeed),
            Mathf.MoveTowards(
                currentColor.b, targetOutlineColor.b, fadeSpeed),
            Mathf.MoveTowards(
                currentColor.a, targetOutlineColor.a, fadeSpeed)
        );

        bool outlineVisible = newColor.a > 0.001f;

        cardOutline.effectColor = newColor;

        if (hoverPreview != null && !isDragging)
        {
            // Only the hover preview should have an outline.
            cardOutline.enabled = false;

            if (hoverPreviewOutline != null)
            {
                hoverPreviewOutline.effectColor = newColor;
                hoverPreviewOutline.enabled = outlineVisible;
            }
        }
        else
        {
            // Restore the outline to the actual card.
            cardOutline.enabled = outlineVisible;

            if (hoverPreviewOutline != null)
            {
                hoverPreviewOutline.enabled = false;
            }
        }
    }

    public static void SetDragTooltip(GameObject tooltip)
    {
        dragTooltip = tooltip;
        dragTooltipRect = tooltip.GetComponent<RectTransform>();

        dragTooltipGroup = tooltip.GetComponent<CanvasGroup>();

        if (dragTooltipGroup == null)
            dragTooltipGroup = tooltip.AddComponent<CanvasGroup>();

        dragTooltipGroup.alpha = 0f;
        dragTooltip.SetActive(false);
    }

    public static void SetFieldZoomObjects(GameObject overlay, GameObject tooltip)
    {
        fieldZoomOverlay = overlay;
        fieldZoomTooltip = tooltip;

        fieldZoomTooltipRect = tooltip.GetComponent<RectTransform>();

        fieldZoomOverlayGroup = overlay.GetComponent<CanvasGroup>();

        if (fieldZoomOverlayGroup == null)
            fieldZoomOverlayGroup = overlay.AddComponent<CanvasGroup>();

        fieldZoomTooltipGroup = tooltip.GetComponent<CanvasGroup>();

        if (fieldZoomTooltipGroup == null)
            fieldZoomTooltipGroup = tooltip.AddComponent<CanvasGroup>();

        fieldZoomOverlayGroup.alpha = 0f;
        fieldZoomTooltipGroup.alpha = 0f;

        fieldZoomOverlay.SetActive(false);
        fieldZoomTooltip.SetActive(false);
    }

    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        if (artworkImage != null)
        {
            artworkImage.raycastTarget = false;
        }

        cardOutline = GetComponent<Outline>();

        if (cardOutline == null)
        {
            cardOutline = gameObject.AddComponent<Outline>();
        }

        cardOutline.effectDistance =
            Vector2.one * OutlineSettings.CardThickness;
        cardOutline.useGraphicAlpha = false;
        cardOutline.effectColor = Color.clear;
        cardOutline.enabled = false;
    }

    public void Setup(Card card)
    {
        cardData = card;
        originalParent = transform.parent;
        handParent = transform.parent;
        handManager = GetComponentInParent<HandManager>();
        Debug.Log("Setting up card: " + card.cardName);

        if (artworkImage == null)
        {
            Debug.LogError("Artwork Image is not assigned!");
            return;
        }

        if (card.definition.artwork != null)
        {
            artworkImage.sprite = card.definition.artwork;
            artworkImage.enabled = true;

            Debug.Log("Artwork loaded for: " + card.cardName);
        }
        else
        {
            artworkImage.sprite = null;
            artworkImage.enabled = false;

            Debug.LogError(
                "No artwork assigned in CardDefinition for: " +
                card.cardName
            );
        }
    }
    
    public void SetHover(bool hovering)
    {
        if (isOnBoard)
            return;

        RectTransform rect = GetComponent<RectTransform>();

        if (hovering)
        {
            rect.localScale = new Vector3(2f, 2f, 1f);
        }
        else
        {
            rect.localScale = Vector3.one;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isDragging || isHovered)
            return;

        isHovered = true;

        if (isOnBoard)
        {
            if (!fieldPreviewOpen && fieldZoomTooltip != null)
            {
                fieldZoomTooltip.SetActive(true);
                fieldZoomTooltipGroup.alpha = 1f;
            }

            return;
        }

        if (handManager != null)
        {
            handManager.SetHoveredCard(this);

            Transform overlay = handManager.GetHoverOverlay();

            if (overlay != null)
            {
                hoverPreview = Instantiate(gameObject, overlay);
                hoverPreviewOutline = hoverPreview.GetComponent<Outline>();

                if (hoverPreviewOutline != null && cardOutline != null)
                {
                    hoverPreviewOutline.effectColor = cardOutline.effectColor;
                    hoverPreviewOutline.effectDistance = cardOutline.effectDistance;
                    hoverPreviewOutline.useGraphicAlpha = false;
                    hoverPreviewOutline.enabled = cardOutline.enabled;

                    // Immediately hide the original card's outline.
                    cardOutline.enabled = false;
                }

                Image[] previewImages =
                    hoverPreview.GetComponentsInChildren<Image>(true);

                foreach (Image img in previewImages)
                    img.enabled = true;

                artworkImage.enabled = false;

                CardView previewCard = hoverPreview.GetComponent<CardView>();

                if (previewCard != null)
                    Destroy(previewCard);

                CanvasGroup previewGroup =
                    hoverPreview.GetComponent<CanvasGroup>();

                if (previewGroup == null)
                    previewGroup = hoverPreview.AddComponent<CanvasGroup>();

                previewGroup.blocksRaycasts = false;
                previewGroup.interactable = false;

                Graphic[] previewGraphics =
                    hoverPreview.GetComponentsInChildren<Graphic>(true);

                foreach (Graphic graphic in previewGraphics)
                    graphic.raycastTarget = false;

                RectTransform previewRect =
                    hoverPreview.GetComponent<RectTransform>();

                RectTransform originalRect =
                    GetComponent<RectTransform>();

                previewRect.position = originalRect.position;
                previewRect.rotation = originalRect.rotation;
                previewRect.sizeDelta = originalRect.rect.size * 1.2f;
                previewRect.localScale = Vector3.one;
                previewRect.position += Vector3.up * 90f;
            }
        }
    }

    private void ClearHandHover()
    {
        isHovered = false;

        if (hoverPreview != null)
        {
            hoverPreview.SetActive(false);
            Destroy(hoverPreview);
        }

        hoverPreview = null;
        hoverPreviewOutline = null;

        if (artworkImage != null)
        {
            artworkImage.enabled = true;
        }

        if (handManager != null)
        {
            handManager.SetHoveredCard(null);
        }

        if (cardOutline != null)
        {
            cardOutline.enabled =
                cardOutline.effectColor.a > 0.001f;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isDragging)
            return;

        if (isOnBoard)
        {
            isHovered = false;

            if (fieldZoomTooltip != null)
            {
                fieldZoomTooltip.SetActive(false);
            }

            return;
        }

        if (isHovered || hoverPreview != null)
        {
            ClearHandHover();
        }
    }

    public void MoveToGraveyard(Transform graveyard)
    {
        BoardSlot currentSlot = GetComponentInParent<BoardSlot>();

        if (currentSlot != null)
        {
            currentSlot.RemoveCard(this);
        }

        isOnBoard = false;
        SetCardOutline(Color.clear, false);

        if (cardOutline != null)
        {
            cardOutline.effectColor = Color.clear;
            cardOutline.enabled = false;
        }

        transform.SetParent(graveyard, false);
        foreach (Transform child in graveyard)
        {
            if (child == transform)
                continue;

            CanvasGroup oldCardGroup = child.GetComponent<CanvasGroup>();

            if (oldCardGroup == null)
                oldCardGroup = child.gameObject.AddComponent<CanvasGroup>();

            oldCardGroup.alpha = 0f;
            oldCardGroup.blocksRaycasts = false;
        }

        RectTransform cardRect = GetComponent<RectTransform>();
        RectTransform graveyardRect = graveyard.GetComponent<RectTransform>();

        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);

        graveyardCanvasGroup = GetComponent<CanvasGroup>();

        if (graveyardCanvasGroup == null)
            graveyardCanvasGroup = gameObject.AddComponent<CanvasGroup>();

        graveyardCanvasGroup.alpha = 1f;
        graveyardCanvasGroup.blocksRaycasts = false;
        cardRect.sizeDelta = graveyardRect.rect.size;
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.localRotation =
            currentSlot != null && !currentSlot.isPlayerSlot
            ? Quaternion.Euler(0f, 0f, 180f)
            : Quaternion.identity;
        cardRect.localScale = Vector3.one;
    }

    public void PlayCard(Transform playerBoard)
    {
        isOnBoard = true;
        transform.SetParent(playerBoard, false);

        RectTransform cardRect = GetComponent<RectTransform>();
        RectTransform slotRect = playerBoard.GetComponent<RectTransform>();

        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);

        cardRect.sizeDelta = slotRect.rect.size;
        cardRect.anchoredPosition = Vector2.zero;

        // Rotate opponent cards so they face the opposite player.
        BoardSlot boardSlot = playerBoard.GetComponent<BoardSlot>();

        if (boardSlot != null && !boardSlot.isPlayerSlot)
        {
            cardRect.localRotation = Quaternion.Euler(0f, 0f, 180f);
        }
        else
        {
            cardRect.localRotation = Quaternion.identity;
        }

        cardRect.localScale = Vector3.one;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isOnBoard || isDragging)
            return;

        GameManager manager = GameManager.Instance;

        // Reject dragging when gameplay is unavailable.
        if (manager == null ||
            manager.IsGameOver ||
            !manager.IsPlayerTurn ||
            manager.IsResolvingEffects)
        {
            ClearHandHover();
            return;
        }

        isDragging = true;

        // Remove the hover preview before dragging.
        ClearHandHover();

        // Remember the original hand position.
        handSiblingIndex = transform.GetSiblingIndex();
        originalParent = handParent;

        if (dragTooltip != null)
        {
            dragTooltip.SetActive(true);
            dragTooltip.transform.SetAsLastSibling();

            if (tooltipFadeCoroutine != null)
                StopCoroutine(tooltipFadeCoroutine);

            tooltipFadeCoroutine = StartCoroutine(
                FadeDragTooltip(1f)
            );
        }

        artworkImage.transform.localScale = Vector3.one;

        GetComponent<RectTransform>().localScale =
            new Vector3(1.5f, 1.5f, 1f);

        transform.SetParent(canvas.transform, true);

        canvasGroup.blocksRaycasts = false;

        boardSlots = FindObjectsByType<BoardSlot>();

        if (manager.HasEnoughMana(this))
        {
            foreach (BoardSlot slot in boardSlots)
            {
                if (slot.isPlayerSlot &&
                    slot.CanAcceptCard(this))
                {
                    slot.ShowOutline();
                }
            }
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || isOnBoard)
            return;

        transform.position = eventData.position;

        if (dragTooltipRect != null)
        {
            dragTooltipRect.position =
                eventData.position + new Vector2(180f, -40f);

            dragTooltipRect.SetAsLastSibling();
        }
    }

    private void Update()
    {
        UpdateCardHighlight();
        UpdateOutlineFade();

        if (Mouse.current == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        // Resize a card while dragging it.
        if (isDragging && !isOnBoard && scroll != 0f)
        {
            RectTransform cardRect = GetComponent<RectTransform>();

            float newScale = cardRect.localScale.x
                + Mathf.Sign(scroll) * 0.1f;

            newScale = Mathf.Clamp(newScale, 1f, 2.5f);

            cardRect.localScale = new Vector3(newScale, newScale, 1f);
        }

        // Update the field preview.
        if (fieldPreviewOpen)
        {

            if (scroll != 0f && fieldPreview != null)
            {
                fieldPreviewScale = Mathf.Clamp(
                    fieldPreviewScale + Mathf.Sign(scroll) * 0.15f,
                    1f,
                    2.5f
                );

                fieldPreview.transform.localScale =
                    Vector3.one * fieldPreviewScale;
            }
        }

        if (isOnBoard && isHovered && !fieldPreviewOpen &&
            fieldZoomTooltip != null && fieldZoomTooltipRect != null)
        {
            fieldZoomTooltipRect.position =
                Mouse.current.position.ReadValue() +
                new Vector2(180f, -40f);
        }
        
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        // Ignore rejected drag attempts.
        if (!isDragging)
            return;

        if (dragTooltip != null && dragTooltip.activeSelf)
        {
            if (tooltipFadeCoroutine != null)
                StopCoroutine(tooltipFadeCoroutine);

            tooltipFadeCoroutine = StartCoroutine(
                FadeDragTooltip(0f)
            );
        }

        if (boardSlots != null)
        {
            foreach (BoardSlot slot in boardSlots)
            {
                if (slot != null)
                {
                    slot.HideOutline();
                }
            }

            boardSlots = null;
        }

        canvasGroup.blocksRaycasts = true;

        if (isOnBoard)
        {
            isDragging = false;
            isHovered = false;
            return;
        }

        transform.SetParent(handParent, false);

        int maxIndex = handParent.childCount - 1;

        transform.SetSiblingIndex(
            Mathf.Clamp(handSiblingIndex, 0, maxIndex)
        );

        GetComponent<RectTransform>().localScale =
            Vector3.one;

        artworkImage.transform.localScale =
            Vector3.one;

        isDragging = false;

        ClearHandHover();
    }
    
    private IEnumerator FadeDragTooltip(float targetAlpha)
    {
        float startAlpha = dragTooltipGroup.alpha;
        float elapsed = 0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            dragTooltipGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / duration
            );

            yield return null;
        }

        dragTooltipGroup.alpha = targetAlpha;

        if (targetAlpha == 0f)
            dragTooltip.SetActive(false);

        tooltipFadeCoroutine = null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isDragging)
            return;

        if (!isOnBoard)
        {
            GameManager manager = GameManager.Instance;

            if (eventData.button ==
                PointerEventData.InputButton.Left)
            {
                if (manager == null ||
                    manager.IsGameOver ||
                    !manager.IsPlayerTurn ||
                    manager.IsResolvingEffects)
                {
                    ClearHandHover();
                }
            }

            return;
        }

        // GameManager handles combat and effect targeting.
        if (eventData.button ==
            PointerEventData.InputButton.Left)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.HandleCardClick(this);

            return;
        }

        if (eventData.button !=
            PointerEventData.InputButton.Middle)
        {
            return;
        }

        GameManager gameManager = GameManager.Instance;

        // Prevent field previews during effect resolution.
        if (gameManager == null ||
            gameManager.IsGameOver ||
            gameManager.IsResolvingEffects)
        {
            return;
        }

        if (fieldPreviewOpen)
        {
            CloseFieldPreview();
            return;
        }

        if (fieldZoomOwner != null &&
            fieldZoomOwner != this)
        {
            fieldZoomOwner.CloseFieldPreview();
        }

        OpenFieldPreview();
    }

    private void OpenFieldPreview()
    {
        Debug.Log("Opening field preview");
        
        if (fieldZoomOverlay == null || fieldZoomTooltip == null)
            return;

        fieldPreviewOpen = true;
        fieldZoomOwner = this;
        fieldPreviewScale = 1f;

        fieldZoomOverlay.SetActive(true);
        fieldZoomTooltip.SetActive(false);

        fieldPreview = Instantiate(gameObject, fieldZoomOverlay.transform);

        CardView previewCard = fieldPreview.GetComponent<CardView>();

        if (previewCard != null)
            previewCard.enabled = false;

        CanvasGroup previewGroup = fieldPreview.GetComponent<CanvasGroup>();
        if (previewGroup == null)
            previewGroup = fieldPreview.AddComponent<CanvasGroup>();

        previewGroup.blocksRaycasts = true;

        Graphic[] graphics = fieldPreview.GetComponentsInChildren<Graphic>(true);
        foreach (Graphic graphic in graphics)
            graphic.raycastTarget = true;

        FieldZoomClickHandler previewClickHandler =
            fieldPreview.AddComponent<FieldZoomClickHandler>();

        previewClickHandler.closePreviewOnClick = false;

        RectTransform previewRect = fieldPreview.GetComponent<RectTransform>();

        previewRect.anchorMin = new Vector2(0.5f, 0.5f);
        previewRect.anchorMax = new Vector2(0.5f, 0.5f);
        previewRect.pivot = new Vector2(0.5f, 0.5f);
        previewRect.sizeDelta = GetComponent<RectTransform>().rect.size * 2f;
        previewRect.anchoredPosition = Vector2.zero;
        previewRect.localRotation = Quaternion.identity;
        previewRect.localScale = Vector3.one;

        fieldZoomTooltip.transform.SetAsLastSibling();

        StartFieldPreviewFade(true);
    }

    private void CloseFieldPreview()
    {
        if (!fieldPreviewOpen)
            return;

        fieldPreviewOpen = false;
        fieldZoomOwner = null;

        StartFieldPreviewFade(false);
    }

    private void StartFieldPreviewFade(bool opening)
    {
        if (fieldPreviewFade != null)
            StopCoroutine(fieldPreviewFade);

        fieldPreviewFade = StartCoroutine(FadeFieldPreview(opening));
    }

    private IEnumerator FadeFieldPreview(bool opening)
    {
        float startAlpha = fieldZoomOverlayGroup.alpha;
        float targetAlpha = opening ? 1f : 0f;
        float elapsed = 0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            fieldZoomOverlayGroup.alpha =
                Mathf.Lerp(startAlpha, targetAlpha, progress);

            yield return null;
        }

        fieldZoomOverlayGroup.alpha = targetAlpha;

        if (!opening)
        {
            if (fieldPreview != null)
                Destroy(fieldPreview);

            fieldPreview = null;

            fieldZoomOverlay.SetActive(false);

            bool shouldShowTooltip = isOnBoard && isHovered;

            fieldZoomTooltip.SetActive(shouldShowTooltip);

            if (shouldShowTooltip)
                fieldZoomTooltipGroup.alpha = 1f;
        }

        fieldPreviewFade = null;
    }
    
    public static void CloseActiveFieldPreview()
    {
        if (fieldZoomOwner != null)
        {
            fieldZoomOwner.CloseFieldPreview();
        }
    }

}