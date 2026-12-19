using UnityEngine;
using System.Collections.Generic;

public class EffectManager : MonoBehaviour
{
    private class PendingEffect
    {
        public CardEffect Effect { get; }
        public EffectContext Context { get; }

        public PendingEffect(
            CardEffect effect,
            EffectContext context)
        {
            Effect = effect;
            Context = context;
        }
    }

    private readonly Queue<PendingEffect> effectQueue =
        new Queue<PendingEffect>();

    private PendingEffect pendingTargetEffect;

    private bool isResolving = false;

    public bool IsAwaitingTarget =>
        pendingTargetEffect != null;

    public bool IsResolvingEffects =>
        isResolving ||
        IsAwaitingTarget ||
        effectQueue.Count > 0;

    public EffectTarget PendingTargetType =>
        IsAwaitingTarget
            ? pendingTargetEffect.Effect.TargetType
            : EffectTarget.Self;

    public EffectContext PendingTargetContext =>
        IsAwaitingTarget
            ? pendingTargetEffect.Context
            : null;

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
                if (effect == null)
                    continue;

                // Each effect receives its own runtime context.
                EffectContext effectContext =
                    new EffectContext(
                        context.Manager,
                        context.SourceView,
                        context.Owner,
                        context.Opponent
                    );

                effectQueue.Enqueue(
                    new PendingEffect(
                        effect,
                        effectContext
                    )
                );
            }
        }

        ProcessEffectQueue();
    }

    private void ProcessEffectQueue()
    {
        if (isResolving || IsAwaitingTarget)
            return;

        isResolving = true;

        try
        {
            while (effectQueue.Count > 0)
            {
                PendingEffect pending =
                    effectQueue.Dequeue();

                EffectContext context =
                    pending.Context;

                if (context.Manager == null ||
                    context.Manager.IsGameOver)
                {
                    ClearEffectQueue();
                    return;
                }

                context.ClearSelectedTarget();

                if (pending.Effect.RequiresManualTarget)
                {
                    List<CardView> validTargets =
                        EffectTargetResolver
                            .GetValidManualTargets(
                                context,
                                pending.Effect.TargetType
                            );

                    if (validTargets.Count == 0)
                    {
                        Debug.Log(
                            "[EFFECT] No valid targets. " +
                            "Skipping current effect."
                        );

                        continue;
                    }

                    pendingTargetEffect = pending;

                    Debug.Log(
                        "[EFFECT] Awaiting target selection: " +
                        pending.Effect.TargetType
                    );

                    return;
                }

                pending.Effect.Execute(context);

                if (context.Manager.IsGameOver)
                {
                    ClearEffectQueue();
                    return;
                }
            }

            Debug.Log(
                "[EFFECT] Resolution queue completed."
            );
        }
        finally
        {
            isResolving = false;
        }
    }

    public List<CardView> GetPendingValidTargets()
    {
        if (!IsAwaitingTarget)
            return new List<CardView>();

        return EffectTargetResolver.GetValidManualTargets(
            pendingTargetEffect.Context,
            pendingTargetEffect.Effect.TargetType
        );
    }

    public bool IsValidPendingTarget(CardView target)
    {
        if (!IsAwaitingTarget)
            return false;

        return EffectTargetResolver.IsValidManualTarget(
            pendingTargetEffect.Context,
            pendingTargetEffect.Effect.TargetType,
            target
        );
    }

    public bool SubmitTarget(CardView target)
    {
        if (!IsAwaitingTarget || isResolving)
            return false;

        if (!IsValidPendingTarget(target))
        {
            Debug.Log(
                "[EFFECT] Invalid target selection."
            );

            return false;
        }

        PendingEffect pending = pendingTargetEffect;

        pendingTargetEffect = null;

        isResolving = true;

        try
        {
            pending.Context.SetSelectedTarget(target);

            Debug.Log(
                "[EFFECT] Selected target: " +
                target.GetCardData().cardName
            );

            pending.Effect.Execute(pending.Context);
        }
        finally
        {
            pending.Context.ClearSelectedTarget();
            isResolving = false;
        }

        if (pending.Context.Manager.IsGameOver)
        {
            ClearEffectQueue();
            return true;
        }

        ProcessEffectQueue();

        return true;
    }

    public bool SkipUnavailableTarget()
    {
        if (!IsAwaitingTarget || isResolving)
            return false;

        if (GetPendingValidTargets().Count > 0)
            return false;

        Debug.Log(
            "[EFFECT] No valid targets remain. " +
            "Skipping pending effect."
        );

        pendingTargetEffect.Context.ClearSelectedTarget();

        pendingTargetEffect = null;

        ProcessEffectQueue();

        return true;
    }

    public void ClearEffectQueue()
    {
        if (pendingTargetEffect != null)
        {
            pendingTargetEffect.Context
                .ClearSelectedTarget();
        }

        pendingTargetEffect = null;
        effectQueue.Clear();

        Debug.Log("[EFFECT] Resolution queue cleared.");
    }
}
