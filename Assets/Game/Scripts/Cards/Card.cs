using UnityEngine;

public class Card
{
    // Permanent card information.
    public CardDefinition definition;

    // Individual card information during a match.
    public int currentHealth;
    public bool hasAttacked;
    public CardType cardType => definition.cardType;
    public string cardName => definition.cardName;
    public int manaCost => definition.manaCost;
    public int attack => definition.attack;
    public int health => definition.health;

    public Card(CardDefinition cardDefinition)
    {
        definition = cardDefinition;
        currentHealth = definition.health;
        hasAttacked = false;
    }
}
