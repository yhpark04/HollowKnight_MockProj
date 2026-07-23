using System.Xml.Serialization;
using UnityEngine;

public class AttackState : IPlayerState
{
    private float _timer;
    private AttackDirection _direction;
    private bool _wasGroundedOnEnter;
    private AttackHitbox _activeHitbox;
    private bool _didPogo;

    public void Enter(PlayerMovement player)
    {
        _direction = DetermineDirection(player);
        _wasGroundedOnEnter = player.IsGrounded;
        _timer = player.MoveStats.AttackDuration;
        _didPogo = false;

        _activeHitbox = player.GetHitbox(_direction);
        _activeHitbox.OnHit += HandleHit;
        _activeHitbox.Activate();

        player.Animator.SetBool("isAttacking", true);
        player.Animator.ResetTrigger("AttackSide");
        player.Animator.ResetTrigger("AttackUp");
        player.Animator.ResetTrigger("AttackUpAir");
        player.Animator.ResetTrigger("AttackDown");
        player.Animator.SetTrigger(TriggerAnimationName(_direction, _wasGroundedOnEnter));
    }

    public void Exit(PlayerMovement player)
    {
        player.Animator.SetBool("isAttacking", false);
        EndAttack();
    }

    public void PhysicsTick(PlayerMovement player)
    {
        //player.HorizontalVelocity = Mathf.Lerp(player.HorizontalVelocity, 0f, player.MoveStats.GroundDeceleration * Time.fixedDeltaTime);
        float accel = player.IsGrounded ? player.MoveStats.GroundAcceleration : player.MoveStats.AirAcceleration;
        float decel = player.IsGrounded ? player.MoveStats.GroundDeceleration : player.MoveStats.AirDeceleration;
        player.ApplyMove(accel, decel, InputManager.Movement);

        if(!player.IsGrounded)
        {
            player.ApplyGravity();
        }
    }

    public void Tick(PlayerMovement player)
    {
        _timer -= Time.deltaTime;

        if(_didPogo)
        {
            player.VerticalVelocity = player.MoveStats.PogoBounceVelocity;
            EndAttack();
            player.StateMachine.ChangeState(player.States.Jump, player);
            return;
        }

        if(_timer<=0f)
        {
            EndAttack();

            player.StateMachine.ChangeState(player.IsGrounded ?
                player.States.Grounded : player.States.Fall, player);
            
        }
    }

    private AttackDirection DetermineDirection(PlayerMovement player)
    {
        Vector2 input = InputManager.Movement;

        if (input.y > player.MoveStats.MoveThreshold)
        {
            return AttackDirection.Up;
        }
        if (input.y < -player.MoveStats.MoveThreshold && !player.IsGrounded)
        {
            return AttackDirection.Down;
        }

        return AttackDirection.Side;
    }

    private string TriggerAnimationName(AttackDirection dir, bool isGrounded)
    {
        switch (dir)
        {
            case AttackDirection.Up: return isGrounded? "AttackUp": "AttackUpAir";
            case AttackDirection.Down: return "AttackDown";
            default: return "AttackSide";
        }
    }
    
    private void HandleHit(Collider2D collision)
    {
        if(_direction == AttackDirection.Down)
        {
            _didPogo = true;
        }
    }

    private void EndAttack()
    {
        if (_activeHitbox == null) return;
        _activeHitbox.OnHit -= HandleHit;
        _activeHitbox.Deactivate();
        _activeHitbox = null;
        
    }

}
