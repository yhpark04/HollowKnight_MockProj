using UnityEngine;

public class PlayerAbilities : MonoBehaviour
{
    public bool HasDash = true;
    public bool HasWallJump = true;
    public void UnlockDash() => HasDash = true;
    public void UnloackWallJump() => HasWallJump = true;
}
