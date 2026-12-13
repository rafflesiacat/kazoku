using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewCard", menuName = "TCG/Card Definition")]

public class CardDefinition : ScriptableObject
{
    [Header("Identification")]
    public string cardID;
    public string cardName;

    [Header("Card Information")]
    public int manaCost;
    public int attack;
    public int health;

    [Header("Artwork")]
    public Sprite artwork;
    
    [Header("Card Classification")]
    public CardType cardType = CardType.Character;
    
    [Header("Card Abilities")]
    public List<CardAbility> abilities =
        new List<CardAbility>();
}
