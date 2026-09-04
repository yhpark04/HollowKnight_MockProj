using UnityEngine;

public class NecromancerStateMachine : MonoBehaviour
{
    public IBossState CurrentState {  get; private set; }
    public void ChangeState(IBossState newState, NecromancerBoss boss)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState?.Enter(boss);
    }

    public void Tick()
    {
        CurrentState?.Tick();
    }
}
