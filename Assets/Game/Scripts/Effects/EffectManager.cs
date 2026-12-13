using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public void TriggerEffects(
        EffectTrigger trigger,
        EffectContext context)
    {
        if (context == null ||
            context.Manager == null ||
            context.Manager.IsGameOver ||
            context.SourceCard == null ||
            context.SourceCard.definition == null)
        {
            return;
        }

        CardDefinition definition =
            context.SourceCard.definition;

        if (definition.abilities == null)
            return;

        foreach (CardAbility ability in definition.abilities)
        {
            if (ability == null ||
                ability.trigger != trigger ||
                ability.effects == null)
            {
                continue;
            }

            Debug.Log(
                "[EFFECT] " +
                context.SourceCard.cardName +
                " activated: " +
                ability.abilityName
            );

            foreach (CardEffect effect in ability.effects)
            {
                if (context.Manager.IsGameOver)
                    return;

                if (effect == null)
                    continue;

                effect.Execute(context);
            }
        }
    }
}
