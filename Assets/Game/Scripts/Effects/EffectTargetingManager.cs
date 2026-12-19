using UnityEngine;
using System.Collections.Generic;

public class EffectTargetingManager : MonoBehaviour
{
    [SerializeField]
    private EffectManager effectManager;

    public bool IsSelectingTarget =>
        effectManager != null &&
        effectManager.IsAwaitingTarget;

    public EffectTarget CurrentTargetType =>
        IsSelectingTarget
            ? effectManager.PendingTargetType
            : EffectTarget.Self;

    public EffectContext CurrentContext =>
        IsSelectingTarget
            ? effectManager.PendingTargetContext
            : null;

    public List<CardView> GetValidTargets()
    {
        if (!IsSelectingTarget)
            return new List<CardView>();

        return effectManager.GetPendingValidTargets();
    }

    public bool IsValidTarget(CardView target)
    {
        if (!IsSelectingTarget || target == null)
            return false;

        return effectManager.IsValidPendingTarget(target);
    }

    public bool TrySelectTarget(CardView target)
    {
        if (!IsSelectingTarget)
            return false;

        if (!IsValidTarget(target))
        {
            Debug.Log("[TARGETING] Invalid target.");

            return false;
        }

        string targetName =
            target.GetCardData().cardName;

        Debug.Log(
            "[TARGETING] Selected: " + targetName
        );

        return effectManager.SubmitTarget(target);
    }

    public string GetSelectionPrompt()
    {
        if (!IsSelectingTarget)
            return string.Empty;

        switch (CurrentTargetType)
        {
            case EffectTarget.SelectedFriendlyCharacter:
                return "Select a friendly character.";

            case EffectTarget.SelectedEnemyCharacter:
                return "Select an enemy character.";

            case EffectTarget.SelectedCharacter:
                return "Select a character.";

            default:
                return "Select a valid target.";
        }
    }
}
