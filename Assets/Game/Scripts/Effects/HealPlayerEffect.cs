using UnityEngine;

[CreateAssetMenu(
    fileName = "HealPlayerEffect",
    menuName = "Kazoku/Effects/Heal Player")]
public class HealPlayerEffect : CardEffect
{
    [SerializeField]
    [Min(0)]
    private int healAmount = 500;

    public override void Execute(
        EffectContext context)
    {
        if (context == null ||
            context.Manager == null ||
            context.Owner == null ||
            healAmount <= 0)
        {
            return;
        }

        int previousHealth =
            context.Owner.CurrentHealth;

        context.Manager.HealPlayerState(
            context.Owner,
            healAmount
        );

        int actualHealing =
            context.Owner.CurrentHealth -
            previousHealth;

        context.Manager.ShowBroadcast(
            context.SourceCard.cardName +
            " restored " +
            actualHealing +
            " HP!"
        );
    }
}
