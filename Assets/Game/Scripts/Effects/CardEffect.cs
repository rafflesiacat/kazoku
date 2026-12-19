using UnityEngine;

public abstract class CardEffect : ScriptableObject
{
    [SerializeField]
    [TextArea(2, 5)]
    private string effectDescription;

    public string EffectDescription =>
        effectDescription;

    public virtual bool RequiresManualTarget =>
        false;

    public virtual EffectTarget TargetType =>
        EffectTarget.Self;

    public abstract void Execute(
        EffectContext context
    );
}
