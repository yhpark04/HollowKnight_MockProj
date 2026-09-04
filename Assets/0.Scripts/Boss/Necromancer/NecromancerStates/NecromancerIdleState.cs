using UnityEngine;

public class NecromancerIdleState : IBossState
{
    private float _timer;
    private NecromancerBoss boss;
    public void Enter(NecromancerBoss necromancer)
    {
        boss = necromancer;
        boss.Animator.Play("idle");
    }

    public void Exit()
    {
        
    }

    public void Tick()
    {
        SelectAttack();

        boss.StateMachine.ChangeState(boss.States.Vanish, boss);
    }

    private void SelectAttack()
    {
        boss.SelectedAttack = (NecromancerAttackType)Random.Range(0, 3);
    }


}
