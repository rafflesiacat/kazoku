using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(
    fileName = "DamageCharacterEffect",
    menuName = "Kazoku/Effects/Damage Character")]
public class DamageCharacterEffect : CardEffect
{
    [SerializeField]
    private EffectTarget targetType =
        EffectTarget.RandomEnemyCharacter;

    [SerializeField]
    [Min(0)]
    private int damageAmount = 500;
    public override EffectTarget TargetType =>
    targetType;

    public override bool RequiresManualTarget =>
    EffectTargetResolver.RequiresManualTarget(targetType);

    public override void Execute(EffectContext context)
    {
        if (context == null ||
            context.Manager == null ||
            context.Manager.IsGameOver ||
            damageAmount <= 0)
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
            if (context.Manager.IsGameOver)
                break;

            if (target == null ||
                !target.IsOnBoard() ||
                target.IsDefeated())
            {
                continue;
            }

            context.Manager.ShowBroadcast(
                context.SourceCard.cardName +
                " dealt " + damageAmount +
                " damage to " +
                target.GetCardData().cardName + "!"
            );

            context.Manager.DamageCharacter(
                target,
                damageAmount
            );
        }
    }
}
