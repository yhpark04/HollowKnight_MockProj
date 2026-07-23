using UnityEngine;

public class PlayerStateMachine
{
    public IPlayerState CurrentState { get; private set; }

    public void Initialize(IPlayerState startingState, PlayerMovement player)
    {
        CurrentState = startingState;
        CurrentState.Enter(player);
    }

    public void ChangeState(IPlayerState newState, PlayerMovement player)
    {
        Debug.Log($"Changing from {CurrentState} to {newState}");

        if (CurrentState == newState) return;

        CurrentState?.Exit(player);
        CurrentState = newState;
        CurrentState.Enter(player);
    }

    public void Tick(PlayerMovement player) => CurrentState.Tick(player);
    public void PhysicsTick(PlayerMovement player) => CurrentState.PhysicsTick(player);
}
