using UnityEngine;

public abstract class CardEffect : ScriptableObject
{
    [SerializeField]
    [TextArea(2, 5)]
    private string effectDescription;

    public string EffectDescription =>
        effectDescription;

    public abstract void Execute(
        EffectContext context
    );
}
