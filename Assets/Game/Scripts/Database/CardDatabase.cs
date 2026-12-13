using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardDatabase", menuName = "TCG/Card Database")]
public class CardDatabase : ScriptableObject
{
    [Header("All Available Cards")]
    public List<CardDefinition> allCards = new List<CardDefinition>();

    public CardDefinition GetCardByID(string cardID)
    {
        return allCards.Find(card => card.cardID == cardID);
    }

    public List<CardDefinition> GetAllCards()
    {
        return allCards;
    }
}
