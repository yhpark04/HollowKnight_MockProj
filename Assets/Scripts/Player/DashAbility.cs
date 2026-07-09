using UnityEngine;

[CreateAssetMenu]
public class DashAbility : AbilitySO
{
    public float dashVelocity;

    private Vector2 _dashDirection;

    public override void ActivateSkill(GameObject parent)
    {
        Debug.Log("Activated Dash");
        Rigidbody2D rb = parent.GetComponent<Rigidbody2D>();

        _dashDirection = InputManager.Movement;
        
        rb.linearVelocity = _dashDirection * dashVelocity;

    }
}
