using UnityEngine;

public class AttackState : IPlayerState
{
    private float _timer;
    public void Enter(PlayerMovement player)
    {
        _timer = player.MoveStats.AttackDuration;
        // TODO: 공격 애니메이션 추가
        player._animator.SetTrigger("Attack");
    }

    public void Exit(PlayerMovement player)
    {
        player._animator.ResetTrigger("Attack");
    }

    public void PhysicsTick(PlayerMovement player)
    {
        player.HorizontalVelocity = Mathf.Lerp(player.HorizontalVelocity, 0f, player.MoveStats.GroundDeceleration * Time.fixedDeltaTime);
    }

    public void Tick(PlayerMovement player)
    {
        _timer -= Time.deltaTime;
        if(_timer<=0f)
        {
            player.StateMachine.ChangeState(player.IsGrounded ?
                player.States.Grounded : player.States.Fall, player);
            
        }
    }

}
