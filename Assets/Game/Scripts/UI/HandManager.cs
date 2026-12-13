
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class HandManager : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform handArea;
    [SerializeField] private Transform hoverOverlay;
    private CardView hoveredCard;
    [SerializeField] private float normalSpacing = -65f;
    [SerializeField] private float hoverSpacing = 45f;
    public void DisplayHand(List<Card> cards)
    {
        // Create a visual card for each card in the hand
        foreach (Card card in cards)
        {
            GameObject newCard = Instantiate(cardPrefab, handArea);

            newCard.name = card.cardName;

            CardView cardView = newCard.GetComponent<CardView>();
            cardView.Setup(card);
        }
    }
    public void SetHoveredCard(CardView card)
    {
        hoveredCard = card;
        UpdateHandSpacing();
    }
    private void UpdateHandSpacing()
    {
        HorizontalLayoutGroup layout =
            handArea.GetComponent<HorizontalLayoutGroup>();

        if (layout == null)
            return;

        layout.spacing = hoveredCard != null
            ? hoverSpacing
            : normalSpacing;
    }
    public Transform GetHoverOverlay()
    {
        return hoverOverlay;
    }
}
