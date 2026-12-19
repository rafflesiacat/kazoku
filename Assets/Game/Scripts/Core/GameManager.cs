using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private HandManager handManager;
    [SerializeField] private CardDatabase cardDatabase;
    [SerializeField] private GameBroadcast gameBroadcast;
    [SerializeField] private Transform playerBoard;
    [SerializeField] private Transform opponentBoard;
    [SerializeField] private Transform playerGraveyard;
    [SerializeField] private Transform opponentGraveyard;
    [SerializeField] private Image[] manaCrystals;
    [SerializeField] private Image[] opponentManaCrystals;
    [SerializeField] private Sprite blueManaSprite;
    [SerializeField] private Sprite purpleManaSprite;
    [SerializeField] private GameObject dragTooltip;
    [SerializeField] private GameObject fieldZoomOverlay;
    [SerializeField] private GameObject fieldZoomTooltip;
    
    [Header("Health UI")]
    [SerializeField] private HealthBarUI playerHealthUI;
    [SerializeField] private HealthBarUI opponentHealthUI;
    
    [Header("Target Highlights")]
    [SerializeField] private TargetHighlight opponentHealthHighlight;

    [Header("Opponent Hand UI")]
    [SerializeField] private OpponentHandUI opponentHandUI;
    
    [Header("Opponent AI")]
    [SerializeField] private CardView opponentCardPrefab;
    [SerializeField] private bool enableOpponentAI = true;
    [SerializeField] private float opponentActionDelay = 0.8f;

    [Header("Card Effects")]
    [SerializeField] private EffectManager effectManager;
    [SerializeField] private EffectTargetingManager effectTargetingManager;

    public bool IsSelectingEffectTarget =>
        effectTargetingManager != null &&
        effectTargetingManager.IsSelectingTarget;

    public bool IsResolvingEffects =>
        effectManager != null &&
        effectManager.IsResolvingEffects;
    
    private PlayerState playerState;
    private PlayerState opponentState;
    private PlayerState activePlayer;
    public bool IsPlayerTurn => activePlayer == playerState;
    public bool IsOpponentTurn => activePlayer == opponentState;
    private const int MAX_HAND_SIZE = 10;
    private const int MIN_DECK_SIZE = 40;
    private const int MAX_DECK_SIZE = 60;
    private const int MAX_COPIES_PER_CARD = 3;
    private int turnNumber = 0;
    private CardView selectedAttacker;
    private bool canPlayerAttack = false;
    private bool isGameOver = false;
    public bool IsGameOver => isGameOver;
    public bool CanPlayerAttack =>
        canPlayerAttack &&
        IsPlayerTurn &&
        !isGameOver &&
        !IsResolvingEffects;
    public CardView SelectedAttacker => selectedAttacker;

    private void Awake()
    {
        Instance = this;

        // Initialize both players.
        playerState = new PlayerState();
        opponentState = new PlayerState();
        activePlayer = playerState;

        Debug.Log("GameManager Awake called. Instance assigned.");

        Debug.Log("Player Health: " + playerState.CurrentHealth);
        Debug.Log("Opponent Health: " + opponentState.CurrentHealth);
    }

    private void Start()
    {
        UpdateHealthDisplays();

        CardView.SetDragTooltip(dragTooltip);

        CardView.SetFieldZoomObjects(
            fieldZoomOverlay,
            fieldZoomTooltip
        );

        // Initialize both players' decks.
        InitializeDeck(playerState);
        InitializeDeck(opponentState);

        // Draw both opening hands.
        DrawOpeningHand(playerState);
        DrawOpeningHand(opponentState);

        // Begin the first turn.
        StartTurn();
    }

    private void UpdateHealthDisplays()
    {
        playerHealthUI.UpdateHealth(
            playerState.CurrentHealth,
            playerState.MaxHealth
        );

        opponentHealthUI.UpdateHealth(
            opponentState.CurrentHealth,
            opponentState.MaxHealth
        );
    }
  
    private void UpdateOpponentHandDisplay()
    {
        if (opponentHandUI != null)
        {
            opponentHandUI.UpdateHandCount(
                opponentState.Hand.Count
            );
        }
    }

    private void UpdateManaDisplay()
    {
        UpdateManaCrystals(playerState, manaCrystals);
        UpdateManaCrystals(opponentState, opponentManaCrystals);
    }

    private void UpdateManaCrystals(PlayerState owner, Image[] crystals)
    {
        if (owner == null || crystals == null)
            return;

        int currentMana = owner.CurrentMana;

        int overflowMana = Mathf.Clamp(
        currentMana - PlayerState.MAX_MANA,
        0,
        crystals.Length
    );

        for (int i = 0; i < crystals.Length; i++)
        {
            if (crystals[i] == null)
                continue;

            if (i >= currentMana)
            {
                crystals[i].sprite = blueManaSprite;
                crystals[i].color = Color.gray;
            }
            else
            {
                crystals[i].color = Color.white;

                crystals[i].sprite =
                    i < overflowMana
                    ? purpleManaSprite
                    : blueManaSprite;
            }
        }
    }

    private void LogPlayerStates()
    {
        Debug.Log(
            "[PLAYER]" +
            " | HP: " + playerState.CurrentHealth +
            " | Mana: " + playerState.CurrentMana +
            "/" + playerState.MaxMana +
            " | Deck: " + playerState.Deck.Count +
            " | Hand: " + playerState.Hand.Count +
            " | Graveyard: " + playerState.Graveyard.Count +
            " | Turns: " + playerState.TurnsTaken
        );

        Debug.Log(
            "[OPPONENT]" +
            " | HP: " + opponentState.CurrentHealth +
            " | Mana: " + opponentState.CurrentMana +
            "/" + opponentState.MaxMana +
            " | Deck: " + opponentState.Deck.Count +
            " | Hand: " + opponentState.Hand.Count +
            " | Graveyard: " + opponentState.Graveyard.Count +
            " | Turns: " + opponentState.TurnsTaken
        );
    }

    private void InitializeDeck(PlayerState owner)
    {
        owner.Deck.Clear();

        AddCardsToDeck(
            owner,
            cardDatabase.GetCardByID("plushkitty"),
            3
        );

        AddCardsToDeck(
            owner,
            cardDatabase.GetCardByID("stealthsnake"),
            3
        );

        AddCardsToDeck(
            owner,
            cardDatabase.GetCardByID("quinnster"),
            3
        );

        AddCardsToDeck(
            owner,
            cardDatabase.GetCardByID("dart"),
            3
        );

        AddCardsToDeck(
            owner,
            cardDatabase.GetCardByID("shark"),
            3
        );

        ShuffleDeck(owner);
    }

    private void AddCardsToDeck(PlayerState owner, CardDefinition definition, int amount)
    {
        if (definition == null)
        {
            Debug.LogError("Cannot add a missing card definition.");
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            owner.Deck.Add(new Card(definition));
        }
    }

    private void ShuffleDeck(PlayerState owner)
    {
        List<Card> cards = owner.Deck;

        for (int i = cards.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            Card temp = cards[i];
            cards[i] = cards[randomIndex];
            cards[randomIndex] = temp;
        }

        Debug.Log("Deck shuffled!");
    }

    private void DrawCard(PlayerState owner)
    {
        if (isGameOver || owner == null)
            return;

        string ownerName = owner == playerState
            ? "Player"
            : "Opponent";

        if (owner.IsDeckEmpty())
        {
            Debug.Log(ownerName + "'s deck is empty!");
            return;
        }

        // Draw the top card.
        Card drawnCard = owner.Deck[0];

        owner.Deck.RemoveAt(0);

        // Enforce the maximum hand size.
        if (owner.IsHandFull())
        {
            Debug.Log(
                ownerName + "'s hand is full! Discarded: " +
                drawnCard.cardName
            );

            return;
        }

        owner.Hand.Add(drawnCard);

        // Only display the local player's cards.
        if (owner == playerState)
        {
            handManager.DisplayHand(
                new List<Card> { drawnCard }
            );

            Debug.Log("Player drew: " + drawnCard.cardName);
        }
        else
        {
            UpdateOpponentHandDisplay();

            Debug.Log("Opponent drew a card.");
        }
    }

    private void DrawOpeningHand(PlayerState owner)
    {
        const int OPENING_HAND_SIZE = 5;

        for (int i = 0; i < OPENING_HAND_SIZE; i++)
        {
            DrawCard(owner);
        }
    }

    private void StartTurn()
    {
        if (isGameOver || activePlayer == null)
            return;

        // Check whether the active player has lost by deck-out.
        if (activePlayer.IsDeckEmpty())
        {
            if (IsPlayerTurn)
            {
                EndGame(false, "Your deck is empty.");
            }
            else
            {
                EndGame(true, "Your opponent's deck is empty.");
            }

            return;
        }

        turnNumber++;

        // Only the starting player is prohibited from
        // attacking during the first turn of the match.
        canPlayerAttack = turnNumber > 1;

        // Increase and replenish the active player's mana.
        activePlayer.BeginTurn();

        // Reset the active player's characters.
        ResetCharacterAttacks(activePlayer);

        string activePlayerName = IsPlayerTurn
            ? "Player"
            : "Opponent";

        Debug.Log(
            "Turn " + turnNumber +
            " | Active Player: " + activePlayerName +
            " | Mana: " + activePlayer.CurrentMana +
            " / " + activePlayer.MaxMana
        );

        UpdateManaDisplay();

        if (IsPlayerTurn)
        {
            ShowBroadcast("Your turn begins!");
        }
        else
        {
            ShowBroadcast("Opponent's turn begins!");
        }

        // Skip drawing only on the first turn of the match.
        if (turnNumber > 1)
        {
            DrawCard(activePlayer);
        }

        LogPlayerStates();
        if (enableOpponentAI && IsOpponentTurn && !isGameOver)
        {
            StartCoroutine(RunOpponentTurn());
        }
    }

    public bool IsValidEffectTarget(CardView target)
    {
        if (isGameOver ||
            !IsPlayerTurn ||
            !IsSelectingEffectTarget ||
            target == null)
        {
            return false;
        }

        EffectContext context =
            effectTargetingManager.CurrentContext;

        if (context == null ||
            context.Owner != playerState)
        {
            return false;
        }

        return effectTargetingManager.IsValidTarget(target);
    }

    private void UpdateEffectTargetingState()
    {
        if (isGameOver || !IsSelectingEffectTarget)
            return;

        ClearAttackerSelection();

        EffectContext context =
            effectTargetingManager.CurrentContext;

        if (context == null)
            return;

        if (context.Owner == playerState)
        {
            CardView.CloseActiveFieldPreview();

            ShowBroadcast(
                effectTargetingManager.GetSelectionPrompt()
            );
        }
        else
        {
            ShowBroadcast(
                "Opponent is selecting a target."
            );
        }
    }

    private void HandleEffectTargetClick(CardView target)
    {
        if (!IsValidEffectTarget(target))
        {
            ShowBroadcast("Invalid target!");
            return;
        }

        bool selected =
            effectTargetingManager.TrySelectTarget(target);

        if (!selected)
            return;

        if (IsSelectingEffectTarget)
        {
            UpdateEffectTargetingState();
        }
        else if (!isGameOver && !IsResolvingEffects)
        {
            ShowBroadcast("Ability resolved!");
        }
    }

    public void HandleCardClick(CardView card)
    {
        if (isGameOver || !IsPlayerTurn)
            return;

        if (card == null || !card.IsOnBoard())
            return;

        // Effect targeting takes priority over combat.
        if (IsSelectingEffectTarget)
        {
            HandleEffectTargetClick(card);
            return;
        }

        // Prevent normal actions during effect resolution.
        if (IsResolvingEffects)
            return;

        BoardSlot slot =
            card.GetComponentInParent<BoardSlot>();

        if (slot == null)
            return;

        if (slot.isPlayerSlot)
        {
            SelectAttacker(card);
        }
        else if (IsValidAttackTarget(card))
        {
            ResolveCombat(selectedAttacker, card);
        }
    }

    public bool IsValidAttackTarget(CardView target)
    {
        if (isGameOver ||
            !IsPlayerTurn ||
            IsResolvingEffects)
        {
            return false;
        }
            
        if (!canPlayerAttack)
            return false;

        if (selectedAttacker == null || target == null)
            return false;

        if (selectedAttacker == target)
            return false;

        if (!selectedAttacker.CanAttack() ||
            selectedAttacker.IsDefeated())
            return false;

        if (!target.IsOnBoard() || target.IsDefeated())
            return false;

        BoardSlot attackerSlot =
            selectedAttacker.GetComponentInParent<BoardSlot>();

        BoardSlot targetSlot =
            target.GetComponentInParent<BoardSlot>();

        if (attackerSlot == null || targetSlot == null)
            return false;

        // The attacker must belong to the player.
        if (!attackerSlot.isPlayerSlot)
            return false;

        // The target must belong to the opponent.
        if (targetSlot.isPlayerSlot)
            return false;

        return true;
    }

    public void HandlePlayerClick(PlayerTarget target)
    {
        if (isGameOver ||
            !IsPlayerTurn ||
            IsResolvingEffects)
        {
            return;
        }

        // No character has been selected.
        if (selectedAttacker == null)
            return;

        // Prevent attacking your own player.
        if (target.IsPlayer)
            return;

        // Prevent attacks during the first turn.
        if (!canPlayerAttack)
        {
            ShowBroadcast("You cannot attack this turn!");
            return;
        }

        // Verify that the selected character can attack.
        if (!selectedAttacker.CanAttack())
        {
            ShowBroadcast("This character cannot attack!");
            return;
        }

        // Verify ownership of the attacking character.
        BoardSlot attackerSlot =
            selectedAttacker.GetComponentInParent<BoardSlot>();

        if (attackerSlot == null || !attackerSlot.isPlayerSlot)
            return;

        // Prevent direct attacks while enemy characters remain.
        if (OpponentHasCharacters())
        {
            ShowBroadcast("Defeat all enemy characters before attacking directly!");
            return;
        }

        ResolveDirectAttack(selectedAttacker);
    }
    
    public void SelectAttacker(CardView card)
    {
        if (isGameOver ||
            !IsPlayerTurn ||
            IsResolvingEffects)
        {
            return;
        }

        if (card == null)
            return;

        if (!canPlayerAttack)
        {
            ShowBroadcast("You cannot attack on your first turn!");
            return;
        }

        BoardSlot slot = card.GetComponentInParent<BoardSlot>();

        if (slot == null || !slot.isPlayerSlot)
            return;

        // Clicking the selected character again deselects it.
        if (selectedAttacker == card)
        {
            ClearAttackerSelection();

            ShowBroadcast("Attacker deselected.");
            return;
        }

        if (!card.CanAttack())
        {
            ShowBroadcast("This character has already attacked!");
            return;
        }

        // Remove the previous selection.
        ClearAttackerSelection();

        selectedAttacker = card;

        selectedAttacker.SetCardOutline(
            new Color(1f, 0.75f, 0f, 1f),
            true
        );

        // Highlight valid attack targets.
        ShowAttackTargetHighlights();

        ShowBroadcast(
            "Selected attacker: " + card.GetCardData().cardName
        );
    }

    private bool OpponentHasCharacters()
    {
        return GetBoardCharacters(opponentState).Count > 0;
    }

    private bool PlayerHasCharacters()
    {
        return GetBoardCharacters(playerState).Count > 0;
    }
    
    private void ResolveDirectAttack(CardView attacker)
    {
        int damage = attacker.GetAttack();

        string attackerName = attacker.GetCardData().cardName;

        attacker.MarkAsAttacked();

        ClearAttackerSelection();

        ShowBroadcast(
            attackerName + " attacked the opponent directly for " +
            damage + " damage!"
        );

        DamageOpponent(damage);
    }

    private void ClearAttackerSelection()
    {
        if (selectedAttacker != null)
        {
            selectedAttacker.SetCardOutline(
                Color.yellow, false
            );
        }

        selectedAttacker = null;

        HideAttackTargetHighlights();
    }

    public bool HasEnoughMana(CardView cardView)
    {
        if (isGameOver ||
            !IsPlayerTurn ||
            IsResolvingEffects ||
            cardView == null)
        {
            return false;
        }

        return playerState.HasEnoughMana(
            cardView.GetManaCost()
        );
    }

    private void SpendMana(CardView cardView)
    {
        if (isGameOver || cardView == null)
            return;

        int cost = cardView.GetManaCost();

        if (!playerState.SpendMana(cost))
        {
            Debug.LogError("Unable to spend mana.");
            return;
        }

        Debug.Log(
            "Mana remaining: " +
            playerState.CurrentMana +
            " / " +
            playerState.MaxMana
        );

        UpdateManaDisplay();
    }

    public bool TryPlayCard(CardView cardView, BoardSlot targetSlot)
    {
        if (isGameOver ||
            !IsPlayerTurn ||
            IsResolvingEffects ||
            cardView == null ||
            targetSlot == null)
        {
            return false;
        }

        if (!targetSlot.isPlayerSlot)
            return false;

        if (!playerState.Hand.Contains(cardView.GetCardData()))
            return false;

        if (!HasEnoughMana(cardView))
        {
            Debug.Log("Not enough mana to play " + cardView.name);
            return false;
        }

        if (targetSlot.TryPlaceCard(cardView))
        {
            playerState.Hand.Remove(cardView.GetCardData());

            SpendMana(cardView);

            TriggerCardEffects(
                cardView,
                playerState,
                EffectTrigger.OnSummon
            );

            return true;
        }
        return false;
    }
    
    public void PlayCard(CardView cardView)
    {
        if (isGameOver ||
            !IsPlayerTurn ||
            cardView == null)
        {
            return;
        }

        BoardSlot targetSlot =
            FindEmptyCharacterSlot(playerState);

        if (targetSlot == null)
        {
            ShowBroadcast("No available character slots!");
            return;
        }

        TryPlayCard(cardView, targetSlot);
    }

    public void DamagePlayer(int damage)
    {
        if (isGameOver)
            return;

        playerState.TakeDamage(damage);

        UpdateHealthDisplays();

        Debug.Log("Player Health: " + playerState.CurrentHealth);

        if (playerState.IsDefeated())
        {
            EndGame(false, "Your health reached zero.");
        }
    }

    private void ShowAttackTargetHighlights()
    {
        if (opponentHealthHighlight == null)
            return;

        if (selectedAttacker != null &&
            !OpponentHasCharacters())
        {
            opponentHealthHighlight.ShowHighlight();
        }
        else
        {
            opponentHealthHighlight.HideHighlight();
        }
    }

    private void HideAttackTargetHighlights()
    {
        if (opponentHealthHighlight != null)
        {
            opponentHealthHighlight.HideHighlight();
        }
    }

    public void HealPlayer(int amount)
    {
        if (isGameOver)
            return;

        playerState.Heal(amount);

        UpdateHealthDisplays();

        Debug.Log("Player Health: " + playerState.CurrentHealth);
    }

    public void DamageOpponent(int damage)
    {
        if (isGameOver)
            return;

        opponentState.TakeDamage(damage);

        UpdateHealthDisplays();

        Debug.Log("Opponent Health: " + opponentState.CurrentHealth);

        if (opponentState.IsDefeated())
        {
            EndGame(true, "Your opponent's health reached zero.");
        }
    }

    public void HealOpponent(int amount)
    {
        if (isGameOver)
            return;

        opponentState.Heal(amount);

        UpdateHealthDisplays();

        Debug.Log("Opponent Health: " + opponentState.CurrentHealth);
    }

    public void HealPlayerState(PlayerState owner, int amount)
    {
        if (isGameOver ||
            owner == null ||
            amount <= 0)
        {
            return;
        }

        if (owner == playerState)
        {
            HealPlayer(amount);
        }
        else if (owner == opponentState)
        {
            HealOpponent(amount);
        }
    }

    private void TriggerCardEffects(CardView cardView, PlayerState owner, EffectTrigger trigger)
    {
        Debug.Log("[EFFECT] TriggerCardEffects called.");

        if (isGameOver)
            return;

        if (cardView == null || owner == null)
        {
            Debug.LogError("[EFFECT] Invalid card or owner.");
            return;
        }

        if (effectManager == null)
        {
            Debug.LogError(
                "[EFFECT] EffectManager is not assigned!"
            );
            return;
        }

        if (owner != playerState &&
            owner != opponentState)
        {
            Debug.LogError("[EFFECT] Invalid owner.");
            return;
        }

        Card card = cardView.GetCardData();

        if (card == null || card.definition == null)
        {
            Debug.LogError("[EFFECT] Missing card definition.");
            return;
        }

        Debug.Log(
            "[EFFECT] Checking " + card.cardName +
            " | Trigger: " + trigger
        );

        if (card.definition.abilities == null ||
            card.definition.abilities.Count == 0)
        {
            Debug.Log(
                "[EFFECT] " + card.cardName +
                " has no assigned abilities."
            );
            return;
        }

        Debug.Log(
            "[EFFECT] Abilities found: " +
            card.definition.abilities.Count
        );

        PlayerState opposingPlayer =
            owner == playerState
            ? opponentState
            : playerState;

        EffectContext context = new EffectContext(
            this,
            cardView,
            owner,
            opposingPlayer
        );

        effectManager.TriggerEffects(trigger, context);

        if (IsSelectingEffectTarget)
        {
            Debug.Log("[EFFECT] Awaiting target selection.");

            UpdateEffectTargetingState();
        }
        else if (!IsResolvingEffects)
        {
            Debug.Log("[EFFECT] Processing completed.");
        }
    }

    public void DamageCharacter(CardView target, int amount)
    {
        if (isGameOver ||
            target == null ||
            amount <= 0 ||
            !target.IsOnBoard() ||
            target.IsDefeated())
        {
            return;
        }

        target.TakeDamage(amount);

        if (target.IsDefeated())
        {
            ClearAttackerSelection();

            SendToGraveyard(target);
        }
    }

    private void ResetCharacterAttacks(PlayerState owner)
    {
        Transform board = owner == playerState
            ? playerBoard
            : opponentBoard;

        if (board == null)
        {
            Debug.LogError("Character board is not assigned!");
            return;
        }

        BoardSlot[] slots =
            board.GetComponentsInChildren<BoardSlot>();

        foreach (BoardSlot slot in slots)
        {
            CardView card = slot.GetComponentInChildren<CardView>();

            if (card != null && card.IsOnBoard())
            {
                card.ResetAttack();
            }
        }
    }
    
    private bool TryOpponentAttack()
    {
        if (isGameOver ||
            !IsOpponentTurn ||
            !canPlayerAttack ||
            IsResolvingEffects)
        {
            return false;
        }

        List<CardView> attackers =
            GetBoardCharacters(opponentState);

        CardView attacker = null;

        // Select the strongest available attacker.
        foreach (CardView character in attackers)
        {
            if (!character.CanAttack())
                continue;

            if (attacker == null ||
                character.GetAttack() > attacker.GetAttack())
            {
                attacker = character;
            }
        }

        if (attacker == null)
            return false;

        List<CardView> defenders =
            GetBoardCharacters(playerState);

        // Attack the player directly if their field is empty.
        if (defenders.Count == 0)
        {
            ResolveOpponentDirectAttack(attacker);
            return true;
        }

        // Otherwise, select the character with the lowest HP.
        CardView target = defenders[0];

        foreach (CardView defender in defenders)
        {
            if (defender.GetCurrentHealth() <
                target.GetCurrentHealth())
            {
                target = defender;
            }
        }

        ResolveCombat(attacker, target);

        return true;
    }

    private void ResolveOpponentDirectAttack(CardView attacker)
    {
        if (isGameOver ||
            !IsOpponentTurn ||
            !canPlayerAttack ||
            attacker == null)
        {
            return;
        }

        if (!attacker.CanAttack() ||
            attacker.IsDefeated() ||
            PlayerHasCharacters())
        {
            return;
        }

        BoardSlot slot =
            attacker.GetComponentInParent<BoardSlot>();

        if (slot == null || slot.isPlayerSlot)
            return;

        int damage = attacker.GetAttack();

        attacker.MarkAsAttacked();

        ShowBroadcast(
            attacker.GetCardData().cardName +
            " attacked you directly for " +
            damage + " damage!"
        );

        DamagePlayer(damage);
    }

    private CardView ChooseOpponentEffectTarget(List<CardView> validTargets, EffectTarget targetType)
    {
        if (validTargets == null ||
            validTargets.Count == 0)
        {
            return null;
        }

        CardView bestTarget = validTargets[0];

        switch (targetType)
        {
            case EffectTarget.SelectedEnemyCharacter:

                // Prioritize enemies with the lowest HP.
                foreach (CardView target in validTargets)
                {
                    if (target.GetCurrentHealth() <
                        bestTarget.GetCurrentHealth())
                    {
                        bestTarget = target;
                    }
                }

                break;

            case EffectTarget.SelectedFriendlyCharacter:

                // Prioritize friendly characters
                // missing the most HP.
                foreach (CardView target in validTargets)
                {
                    int missingHealth =
                        target.GetMaxHealth() -
                        target.GetCurrentHealth();

                    int bestMissingHealth =
                        bestTarget.GetMaxHealth() -
                        bestTarget.GetCurrentHealth();

                    if (missingHealth > bestMissingHealth)
                    {
                        bestTarget = target;
                    }
                }

                break;

            case EffectTarget.SelectedCharacter:

                // Select a random eligible character.
                bestTarget = validTargets[
                    Random.Range(0, validTargets.Count)
                ];

                break;
        }

        return bestTarget;
    }

    private bool TryResolveOpponentEffectTarget()
    {
        if (isGameOver ||
            !IsOpponentTurn ||
            !IsSelectingEffectTarget ||
            effectTargetingManager == null)
        {
            return false;
        }

        EffectContext context =
            effectTargetingManager.CurrentContext;

        if (context == null ||
            context.Owner != opponentState)
        {
            return false;
        }

        List<CardView> validTargets =
            effectTargetingManager.GetValidTargets();

        if (validTargets.Count == 0)
        {
            return effectManager != null &&
                effectManager.SkipUnavailableTarget();
        }

        CardView target = ChooseOpponentEffectTarget(
            validTargets,
            effectTargetingManager.CurrentTargetType
        );

        if (target == null)
            return false;

        Debug.Log(
            "[AI] Selected effect target: " +
            target.GetCardData().cardName
        );

        return effectTargetingManager.TrySelectTarget(target);
    }

    private IEnumerator RunOpponentTurn()
    {
        Debug.Log("[AI] Opponent turn coroutine started.");

        yield return new WaitForSeconds(opponentActionDelay);

        // Summon affordable characters and resolve their effects.
        while (!isGameOver && IsOpponentTurn)
        {
            // Resolve pending manual effects first.
            if (IsSelectingEffectTarget)
            {
                if (!TryResolveOpponentEffectTarget())
                {
                    Debug.LogError(
                        "[AI] Unable to resolve pending effect target."
                    );

                    yield break;
                }

                yield return new WaitForSeconds(
                    opponentActionDelay
                );

                continue;
            }

            // Wait for any other effect resolution.
            if (IsResolvingEffects)
            {
                yield return null;
                continue;
            }

            // Attempt another summon.
            if (!TryPlayOpponentCard())
                break;

            yield return new WaitForSeconds(
                opponentActionDelay
            );
        }

        // Attack using every eligible character.
        while (!isGameOver && IsOpponentTurn)
        {
            // Resolve effects before continuing combat.
            if (IsSelectingEffectTarget)
            {
                if (!TryResolveOpponentEffectTarget())
                {
                    Debug.LogError(
                        "[AI] Unable to resolve pending effect target."
                    );

                    yield break;
                }

                yield return new WaitForSeconds(
                    opponentActionDelay
                );

                continue;
            }

            if (IsResolvingEffects)
            {
                yield return null;
                continue;
            }

            if (!TryOpponentAttack())
                break;

            yield return new WaitForSeconds(
                opponentActionDelay
            );
        }

        if (isGameOver || !IsOpponentTurn)
            yield break;

        yield return new WaitForSeconds(
            opponentActionDelay
        );

        if (!isGameOver &&
            IsOpponentTurn &&
            !IsResolvingEffects)
        {
            AdvanceTurn();
        }
    }

    public void SendToGraveyard(CardView cardView)
    {
        BoardSlot currentSlot = cardView.GetComponentInParent<BoardSlot>();

        if (currentSlot == null)
        {
            Debug.LogError(
                "Cannot send " + cardView.GetCardData().cardName +
                " to the graveyard. Current parent: " +
                cardView.transform.parent.name
            );

            return;
        }

        Transform targetGraveyard;

        if (currentSlot.isPlayerSlot)
        {
            targetGraveyard = playerGraveyard;
            playerState.Graveyard.Add(cardView.GetCardData());
        }
        else
        {
            targetGraveyard = opponentGraveyard;
            opponentState.Graveyard.Add(cardView.GetCardData());
        }

        if (targetGraveyard == null)
        {
            Debug.LogError("The correct graveyard has not been assigned!");
            return;
        }

        cardView.MoveToGraveyard(targetGraveyard);

        Debug.Log("Sent " + cardView.GetCardData().cardName +
                  " to the graveyard.");
    }

    private void ResolveCombat(CardView attacker, CardView defender)
    {
        if (attacker == null || defender == null)
            return;

        int attackerDamage = attacker.GetAttack();
        int defenderDamage = defender.GetAttack();

        ShowBroadcast(
            attacker.GetCardData().cardName + " attacks " +
            defender.GetCardData().cardName + "!"
        );

        // Both characters deal damage simultaneously.
        attacker.TakeDamage(defenderDamage);
        defender.TakeDamage(attackerDamage);

        // The attacker has used its attack for this turn.
        attacker.MarkAsAttacked();

        ClearAttackerSelection();

        // Determine defeat status after both damage calculations.
        bool attackerDefeated = attacker.IsDefeated();
        bool defenderDefeated = defender.IsDefeated();

        // Each defeated character is sent to the graveyard exactly once.
        if (attackerDefeated)
        {
            ShowBroadcast(attacker.GetCardData().cardName + " was defeated!");
            SendToGraveyard(attacker);
        }

        if (defenderDefeated)
        {
            ShowBroadcast(defender.GetCardData().cardName + " was defeated!");
            SendToGraveyard(defender);
        }
    }

    private BoardSlot FindEmptyCharacterSlot(PlayerState owner)
    {
        bool searchingPlayerBoard = owner == playerState;

        Transform board = searchingPlayerBoard
            ? playerBoard
            : opponentBoard;

        if (board == null)
            return null;

        foreach (Transform child in board)
        {
            BoardSlot slot = child.GetComponent<BoardSlot>();

            if (slot != null &&
                !slot.isOccupied &&
                slot.SlotType == BoardSlotType.Character &&
                slot.isPlayerSlot == searchingPlayerBoard)
            {
                return slot;
            }
        }

        return null;
    }

    private Card FindAffordableOpponentCard()
    {
        Card bestCard = null;

        foreach (Card card in opponentState.Hand)
        {
            if (card.cardType != CardType.Character)
                continue;

            if (!opponentState.HasEnoughMana(card.manaCost))
                continue;

            if (bestCard == null ||
                card.manaCost > bestCard.manaCost)
            {
                bestCard = card;
            }
        }

        return bestCard;
    }

    private bool TryPlayOpponentCard()
    {
        Debug.Log("[AI] Attempting to summon a character.");

        if (isGameOver ||
            !IsOpponentTurn ||
            IsResolvingEffects)
        {
            Debug.LogWarning("[AI] Cannot act right now.");
            return false;
        }

        if (opponentCardPrefab == null)
        {
            Debug.LogError("[AI] Opponent Card Prefab is not assigned!");
            return false;
        }

        Debug.Log(
            "[AI] Available mana: " +
            opponentState.CurrentMana +
            " / " + opponentState.MaxMana
        );

        Debug.Log(
            "[AI] Hand size: " +
            opponentState.Hand.Count
        );

        foreach (Card handCard in opponentState.Hand)
        {
            Debug.Log(
                "[AI] Hand card: " +
                handCard.cardName +
                " | Cost: " + handCard.manaCost
            );
        }

        BoardSlot targetSlot =
            FindEmptyCharacterSlot(opponentState);

        if (targetSlot == null)
        {
            Debug.LogWarning("[AI] No available character slots.");
            return false;
        }

        Debug.Log(
            "[AI] Found available slot: " +
            targetSlot.name
        );

        Card card = FindAffordableOpponentCard();

        if (card == null)
        {
            Debug.Log("[AI] No affordable cards in hand.");
            return false;
        }

        Debug.Log(
            "[AI] Selected card: " +
            card.cardName
        );

        CardView cardView = Instantiate(
            opponentCardPrefab,
            opponentBoard
        );

        cardView.Setup(card);

        if (!targetSlot.TryPlaceCard(cardView))
        {
            Debug.LogWarning(
                "[AI] BoardSlot rejected placement of " +
                card.cardName
            );

            Destroy(cardView.gameObject);
            return false;
        }

        opponentState.Hand.Remove(card);
        opponentState.SpendMana(card.manaCost);

        UpdateManaDisplay();
        UpdateOpponentHandDisplay();

        ShowBroadcast(
            "Opponent summoned " + card.cardName + "!"
        );

        Debug.Log(
            "[AI] Successfully summoned " +
            card.cardName +
            " | Remaining mana: " +
            opponentState.CurrentMana
        );

        TriggerCardEffects(
            cardView,
            opponentState,
            EffectTrigger.OnSummon
        );

        return true;
    }

    public List<CardView> GetBoardCharacters(PlayerState owner)
    {
        List<CardView> characters = new List<CardView>();

        if (owner == null || (owner != playerState && owner != opponentState))
        {
            return characters;
        }
        Transform board = owner == playerState
            ? playerBoard
            : opponentBoard;

        if (board == null)
            return characters;

        foreach (Transform child in board)
        {
            BoardSlot slot = child.GetComponent<BoardSlot>();

            if (slot == null ||
                !slot.isOccupied ||
                slot.SlotType != BoardSlotType.Character ||
                slot.isPlayerSlot != (owner == playerState))
            {
                continue;
            }

            CardView card = slot.GetComponentInChildren<CardView>();

            if (card != null &&
                card.IsOnBoard() &&
                !card.IsDefeated())
            {
                characters.Add(card);
            }
        }

        return characters;
    }

    public void ShowBroadcast(string message)
    {
        if (gameBroadcast != null)
        {
            gameBroadcast.ShowMessage(message);
        }
        else
        {
            Debug.LogWarning("Game Broadcast is not assigned!");
        }
    }
    
    private void EndGame(bool playerWon, string reason)
    {
        // Prevent the game from ending more than once.
        if (isGameOver)
            return;

        isGameOver = true;
        canPlayerAttack = false;

        if (effectManager != null)
        {
            effectManager.ClearEffectQueue();
        }

        ClearAttackerSelection();

        string result = playerWon ? "Victory!" : "Defeat!";

        ShowBroadcast(result + " " + reason);

        Debug.Log("GAME OVER: " + result);
        Debug.Log("Reason: " + reason);
    }

    public void EndTurn()
    {
        if (isGameOver)
            return;

        if (IsResolvingEffects)
        {
            ShowBroadcast("Resolve the current ability first!");
            return;
        }

        // Prevent the player from interrupting the AI.
        if (enableOpponentAI && IsOpponentTurn)
            return;

        AdvanceTurn();
    }

    private void AdvanceTurn()
    {
        if (isGameOver || IsResolvingEffects)
            return;

        ClearAttackerSelection();

        activePlayer = IsPlayerTurn
            ? opponentState
            : playerState;

        StartTurn();
    }

}
