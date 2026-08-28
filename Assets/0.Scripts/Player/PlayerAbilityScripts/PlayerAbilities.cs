using UnityEngine;

public class PlayerAbilities : MonoBehaviour
{
    public bool HasDash = true;
    public bool HasWallJump = true;
    public bool HasHeal = true;
    public bool HasVSSpell = true;

    public void UnlockDash() => HasDash = true;
    public void UnloackWallJump() => HasWallJump = true;
    public void UnlockHeal() => HasHeal = true;
    public void UnlockVBSpell() => HasVSSpell = true;
    
}
