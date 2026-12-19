
public class EffectContext
{
    public GameManager Manager { get; }

    public Card SourceCard { get; }

    public CardView SourceView { get; }

    public PlayerState Owner { get; }

    public PlayerState Opponent { get; }

    public CardView SelectedTarget { get; private set; }

    public bool HasSelectedTarget => SelectedTarget != null;

    public EffectContext(
        GameManager manager,
        CardView sourceView,
        PlayerState owner,
        PlayerState opponent)
    {
        Manager = manager;
        SourceView = sourceView;

        SourceCard = sourceView != null
            ? sourceView.GetCardData()
            : null;

        Owner = owner;
        Opponent = opponent;

        SelectedTarget = null;
    }

    public void SetSelectedTarget(CardView target)
    {
        SelectedTarget = target;
    }

    public void ClearSelectedTarget()
    {
        SelectedTarget = null;
    }
}
