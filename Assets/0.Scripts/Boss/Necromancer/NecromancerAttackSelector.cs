using UnityEngine;

public class NecromancerAttackSelector
{
    public NecromancerAttackType AttackType { get; }

    public bool StartFromLeft { get; }
    public bool HighPosition { get; }

    public NecromancerAttackSelector(NecromancerAttackType attackType, bool startFromLeft, bool highPosition)
    {
        AttackType = attackType;
        StartFromLeft = startFromLeft;
        HighPosition = highPosition;
    }
}
