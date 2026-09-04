using UnityEngine;

public class NecromancerVanishState : IBossState
{
    private NecromancerBoss boss;
    private float _timer;
    public void Enter(NecromancerBoss boss)
    {
        this.boss = boss;
        _timer = boss.VanishDuration;

        //boss.Animator.SetTrigger("vanishTrigg");
        boss.SetVisible(false);

        PositionForAttack();
    }

    public void Exit()
    {
        
    }

    public void Tick()
    {
        _timer -= Time.deltaTime;

        if (_timer > 0f) return;

        boss.SetVisible(true);

        ExecuteSelectedAttack();
    }

    #region Position
    private void PositionForAttack()
    {
        switch(boss.SelectedAttack)
        {
            case NecromancerAttackType.Dash:
                //PositionForDash();
                break;
            case NecromancerAttackType.Drop:
                //PositionForDrop();
                break;
            case NecromancerAttackType.Boomerang:
                //PositionForBoomerang();
                break;
        }
    }

    private void PositionForDash()
    {

    }
    private void PositionForDrop()
    {

    }
    private void PositionForBoomerang()
    {

    }
    #endregion

    private void ExecuteSelectedAttack()
    {
        switch(boss.SelectedAttack)
        {
            case NecromancerAttackType.Dash:
                boss.StateMachine.ChangeState(boss.States.Dash, boss);
                break;
            case NecromancerAttackType.Drop:
                boss.StateMachine.ChangeState(boss.States.Drop, boss);
                break;
            case NecromancerAttackType.Boomerang:
                boss.StateMachine.ChangeState(boss.States.Boomerang, boss);
                break;
        }
    }
}
