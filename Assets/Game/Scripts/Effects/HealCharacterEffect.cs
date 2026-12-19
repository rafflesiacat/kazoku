using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(
    fileName = "HealCharacterEffect",
    menuName = "Kazoku/Effects/Heal Character")]
public class HealCharacterEffect : CardEffect
{
    [SerializeField]
    private EffectTarget targetType =
        EffectTarget.AllFriendlyCharacters;

    [SerializeField]
    [Min(0)]
    private int healAmount = 500;
    public override EffectTarget TargetType =>
    targetType;

    public override bool RequiresManualTarget =>
    EffectTargetResolver.RequiresManualTarget(targetType);

    public override void Execute(EffectContext context)
    {
        if (context == null ||
            context.Manager == null ||
            context.Manager.IsGameOver ||
            healAmount <= 0)
        {
            return;
        }

        List<CardView> targets =
            EffectTargetResolver.GetCharacterTargets(
                context,
                targetType
            );

        foreach (CardView target in targets)
        {
            if (target == null ||
                !target.IsOnBoard() ||
                target.IsDefeated())
            {
                continue;
            }

            int actualHealing = target.Heal(healAmount);

            if (actualHealing > 0)
            {
                context.Manager.ShowBroadcast(
                    context.SourceCard.cardName +
                    " restored " + actualHealing +
                    " HP to " +
                    target.GetCardData().cardName + "!"
                );
            }
        }
    }
}
