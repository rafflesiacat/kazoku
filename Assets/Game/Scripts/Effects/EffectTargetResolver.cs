
using UnityEngine;
using System.Collections.Generic;

public static class EffectTargetResolver
{
    public static List<CardView> GetCharacterTargets(
        EffectContext context,
        EffectTarget targetType)
    {
        List<CardView> targets = new List<CardView>();

        if (context == null || context.Manager == null)
            return targets;

        switch (targetType)
        {
            case EffectTarget.Self:

                if (context.SourceView != null &&
                    context.SourceView.IsOnBoard() &&
                    !context.SourceView.IsDefeated())
                {
                    targets.Add(context.SourceView);
                }

                break;

            case EffectTarget.AllFriendlyCharacters:

                targets.AddRange(
                    context.Manager.GetBoardCharacters(
                        context.Owner
                    )
                );

                break;

            case EffectTarget.AllEnemyCharacters:

                targets.AddRange(
                    context.Manager.GetBoardCharacters(
                        context.Opponent
                    )
                );

                break;

            case EffectTarget.AllCharacters:

                targets.AddRange(
                    context.Manager.GetBoardCharacters(
                        context.Owner
                    )
                );

                targets.AddRange(
                    context.Manager.GetBoardCharacters(
                        context.Opponent
                    )
                );

                break;

            case EffectTarget.RandomFriendlyCharacter:

                AddRandomTarget(
                    targets,
                    context.Manager.GetBoardCharacters(
                        context.Owner
                    )
                );

                break;

            case EffectTarget.RandomEnemyCharacter:

                AddRandomTarget(
                    targets,
                    context.Manager.GetBoardCharacters(
                        context.Opponent
                    )
                );

                break;
        }

        return targets;
    }

    private static void AddRandomTarget(
        List<CardView> targets,
        List<CardView> candidates)
    {
        if (candidates == null || candidates.Count == 0)
            return;

        int index = Random.Range(0, candidates.Count);

        targets.Add(candidates[index]);
    }
}
