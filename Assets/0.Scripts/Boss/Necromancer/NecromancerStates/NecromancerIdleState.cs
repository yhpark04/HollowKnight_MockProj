using UnityEngine;

public class NecromancerIdleState : IBossState
{
    private NecromancerBoss boss;
    public void Enter(NecromancerBoss necromancer)
    {
        boss = necromancer;
        boss.Animator.Play("Idle");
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
