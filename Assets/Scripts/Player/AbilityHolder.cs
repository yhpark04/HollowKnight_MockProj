using UnityEngine;

public class AbilityHolder : MonoBehaviour
{
    public AbilitySO ability;
    private float _cooldownTime;
    private float _activeTime;

    enum AbilityState
    {
        ready,
        active,
        cooldown,
    }
    AbilityState state = AbilityState.ready;

    public KeyCode key; // placeholder ((input should be checked by input manager))
    void Update()
    {
        
        switch(state)
        {
            case AbilityState.ready:
                if(InputManager.DashWasPressed)
                {
                    ability.ActivateSkill(gameObject);
                    state = AbilityState.active;
                    _activeTime = ability.activeTime;
                }
                break;
            case AbilityState.active:
                if(_activeTime > 0)
                {
                    _activeTime -= Time.deltaTime;
                }
                else
                {
                    state = AbilityState.cooldown;
                    _cooldownTime = ability.cooldownTime;
                }
                break;
            case AbilityState.cooldown:
                if(_cooldownTime>0)
                {
                    _cooldownTime -= Time.deltaTime;
                }
                else
                {
                    state = AbilityState.ready;
                }
                break;
        }
    }

}
