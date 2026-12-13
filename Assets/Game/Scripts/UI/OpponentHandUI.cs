using UnityEngine;
using System.Collections.Generic;

public class OpponentHandUI : MonoBehaviour
{
    [Header("Hand Display")]
    [SerializeField] private Transform handContainer;
    [SerializeField] private GameObject cardBackPrefab;

    private readonly List<GameObject> displayedCards =
        new List<GameObject>();

    public void UpdateHandCount(int cardCount)
    {
        if (handContainer == null || cardBackPrefab == null)
        {
            Debug.LogError(
                "OpponentHandUI references are not assigned!"
            );

            return;
        }

        cardCount = Mathf.Clamp(
            cardCount,
            0,
            PlayerState.MAX_HAND_SIZE
        );

        // Add missing card backs.
        while (displayedCards.Count < cardCount)
        {
            GameObject cardBack = Instantiate(
                cardBackPrefab,
                handContainer
            );

            displayedCards.Add(cardBack);
        }

        // Remove excess card backs.
        while (displayedCards.Count > cardCount)
        {
            int lastIndex = displayedCards.Count - 1;

            GameObject cardBack = displayedCards[lastIndex];

            displayedCards.RemoveAt(lastIndex);

            if (cardBack != null)
            {
                cardBack.SetActive(false);
                Destroy(cardBack);
            }
        }
    }
}
