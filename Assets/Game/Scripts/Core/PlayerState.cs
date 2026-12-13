
using System.Collections.Generic;

public class PlayerState
{
    // Game rule constants.
    public const int STARTING_HEALTH = 10000;
    public const int MAX_HEALTH = 12000;
    public const int MAX_MANA = 6;
    public const int MAX_HAND_SIZE = 10;

    // Health.
    public int CurrentHealth { get; private set; }
    public int MaxHealth { get; private set; }

    // Mana.
    public int CurrentMana { get; private set; }
    public int MaxMana { get; private set; }

    // Turn progression.
    public int TurnsTaken { get; private set; }

    // Card collections.
    public List<Card> Deck { get; } = new List<Card>();
    public List<Card> Hand { get; } = new List<Card>();
    public List<Card> Graveyard { get; } = new List<Card>();

    public PlayerState()
    {
        MaxHealth = MAX_HEALTH;
        CurrentHealth = STARTING_HEALTH;

        CurrentMana = 0;
        MaxMana = 0;

        TurnsTaken = 0;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        CurrentHealth -= damage;

        if (CurrentHealth < 0)
            CurrentHealth = 0;
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
            return;

        CurrentHealth += amount;

        if (CurrentHealth > MaxHealth)
            CurrentHealth = MaxHealth;
    }

    public bool IsDefeated()
    {
        return CurrentHealth <= 0;
    }

    public void BeginTurn()
    {
        TurnsTaken++;

        if (MaxMana < MAX_MANA)
        {
            MaxMana++;
        }

        CurrentMana = MaxMana;
    }

    public bool HasEnoughMana(int cost)
    {
        return cost >= 0 && CurrentMana >= cost;
    }

    public bool SpendMana(int amount)
    {
        if (!HasEnoughMana(amount))
            return false;

        CurrentMana -= amount;

        return true;
    }

    public bool IsDeckEmpty()
    {
        return Deck.Count == 0;
    }

    public bool IsHandFull()
    {
        return Hand.Count >= MAX_HAND_SIZE;
    }
}
