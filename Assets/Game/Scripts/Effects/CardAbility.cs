using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CardAbility
{
    public string abilityName;

    [TextArea(2, 5)]
    public string abilityDescription;

    public EffectTrigger trigger =
        EffectTrigger.OnSummon;

    public List<CardEffect> effects =
        new List<CardEffect>();
}
