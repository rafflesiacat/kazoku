public class EffectContext
{
    public GameManager Manager { get; }

    public Card SourceCard { get; }

    public CardView SourceView { get; }

    public PlayerState Owner { get; }

    public PlayerState Opponent { get; }

    public EffectContext(
        GameManager manager,
        CardView sourceView,
        PlayerState owner,
        PlayerState opponent)
    {
        Manager = manager;
        SourceView = sourceView;
        SourceCard = sourceView.GetCardData();
        Owner = owner;
        Opponent = opponent;
    }
}
