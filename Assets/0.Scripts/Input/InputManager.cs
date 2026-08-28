using UnityEngine;
using UnityEngine.InputSystem;
public class InputManager : MonoBehaviour
{
    public static PlayerInput PlayerInput;

    public static Vector2 Movement;
    public static bool JumpWasPressed;
    public static bool JumpIsHeld;
    public static bool JumpWasReleased;
    public static bool DashWasPressed;
    public static bool AttackWasPressed;
    public static bool HealWasPressed;
    public static bool VSSpellWasPressed;

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _dashAction;
    private InputAction _attackAction;
    private InputAction _healAction;
    private InputAction _VSspellAction;

    private void Awake()
    {
        PlayerInput = GetComponent<PlayerInput>();

        _moveAction = PlayerInput.actions["Move"];
        _jumpAction = PlayerInput.actions["Jump"];
        _dashAction = PlayerInput.actions["Dash"];
        _attackAction = PlayerInput.actions["Attack"];
        _healAction = PlayerInput.actions["Heal"];
        _VSspellAction = PlayerInput.actions["VSSpell"];

    }

    private void Update()
    {
        Movement = _moveAction.ReadValue<Vector2>();

        JumpWasPressed = _jumpAction.WasPressedThisFrame();
        JumpIsHeld = _jumpAction.IsPressed();
        JumpWasReleased = _jumpAction.WasReleasedThisFrame();
        DashWasPressed = _dashAction.WasPressedThisFrame();
        AttackWasPressed = _attackAction.WasPressedThisFrame();
        HealWasPressed = _healAction.WasPressedThisFrame();
        VSSpellWasPressed = _VSspellAction.WasPressedThisFrame();

    }


}
