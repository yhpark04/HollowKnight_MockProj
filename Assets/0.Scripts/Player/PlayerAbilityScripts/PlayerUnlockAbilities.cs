
using UnityEngine;

public class PlayerUnlockAbilities : MonoBehaviour
{
    public bool HasDash = true;
    public bool HasWallJump = true;
    public bool HasHeal = true;
    public bool HasFBSpell = true;

    [SerializeField] private HealAbility _heal;
    [SerializeField] private FireballAbility _fireball;
    public HealAbility Heal => _heal;
    public FireballAbility Fireball => _fireball;

    private float _castTimer;
    private const float HoldThreshold = 0.25f;

    public void UnlockDash() => HasDash = true;
    public void UnloackWallJump() => HasWallJump = true;
    public void UnlockHeal() => HasHeal = true;
    public void UnlockFBSpell() => HasFBSpell = true;
    
    public void HandleCast(PlayerMovement player, bool canHeal, bool canFireball)
    {
        if (InputManager.CastWasPressed)
            _castTimer = 0f;

        if (InputManager.CastIsHeld)
        {
            _castTimer += Time.deltaTime;
            
            if(_castTimer >= HoldThreshold)
            {
                if(HasHeal && canHeal)
                {
                    Heal.StartHealing(player);
                }
                _castTimer = 0f;
            }
        }

        if(InputManager.CastWasReleased)
        {
            if(_castTimer < HoldThreshold)
            {
                if(HasFBSpell && canFireball)
                {
                    Fireball.TryCast();
                }
            }
            _castTimer = 0f;
        }

    }

}
