using UnityEngine;
using System.Collections.Generic;

public static class EffectTargetResolver
{
    public static bool RequiresManualTarget(EffectTarget targetType)
    {
        return targetType == EffectTarget.SelectedFriendlyCharacter ||
               targetType == EffectTarget.SelectedEnemyCharacter ||
               targetType == EffectTarget.SelectedCharacter;
    }

    public static List<CardView> GetValidManualTargets(
        EffectContext context,
        EffectTarget targetType)
    {
        List<CardView> targets = new List<CardView>();

        if (context == null ||
            context.Manager == null ||
            context.Manager.IsGameOver)
        {
            return targets;
        }

        switch (targetType)
        {
            case EffectTarget.SelectedFriendlyCharacter:

                targets.AddRange(
                    context.Manager.GetBoardCharacters(
                        context.Owner
                    )
                );

                break;

            case EffectTarget.SelectedEnemyCharacter:

                targets.AddRange(
                    context.Manager.GetBoardCharacters(
                        context.Opponent
                    )
                );

                break;

            case EffectTarget.SelectedCharacter:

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
        }

        targets.RemoveAll(target =>
            target == null ||
            target.GetCardData() == null ||
            !target.IsOnBoard() ||
            target.IsDefeated() ||
            target.GetCardType() != CardType.Character
        );

        return targets;
    }

    public static bool IsValidManualTarget(
        EffectContext context,
        EffectTarget targetType,
        CardView target)
    {
        if (target == null ||
            !RequiresManualTarget(targetType))
        {
            return false;
        }

        List<CardView> validTargets =
            GetValidManualTargets(context, targetType);

        return validTargets.Contains(target);
    }

    public static List<CardView> GetCharacterTargets(
        EffectContext context,
        EffectTarget targetType)
    {
        List<CardView> targets = new List<CardView>();

        if (context == null ||
            context.Manager == null ||
            context.Manager.IsGameOver)
        {
            return targets;
        }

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

            case EffectTarget.SelectedFriendlyCharacter:
            case EffectTarget.SelectedEnemyCharacter:
            case EffectTarget.SelectedCharacter:

                if (context.HasSelectedTarget &&
                    IsValidManualTarget(
                        context,
                        targetType,
                        context.SelectedTarget))
                {
                    targets.Add(context.SelectedTarget);
                }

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
