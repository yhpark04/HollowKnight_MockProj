using UnityEngine;

[CreateAssetMenu]
public class DashAbility : AbilitySO
{
    public float dashVelocity;

    private Vector2 _dashDirection;

    public override void ActivateSkill(GameObject parent)
    {
        Debug.Log("Activated Dash");
        PlayerMovement player = parent.GetComponent<PlayerMovement>();

        if(player.canDash)
        {
            _dashDirection = InputManager.Movement;

            player.HorizontalVelocity = _dashDirection.x * dashVelocity;
            player.canDash = false;
        }
        

    }
}
