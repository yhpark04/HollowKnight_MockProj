using UnityEditor;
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

    public static bool CastIsHeld;
    public static bool CastWasPressed;
    public static bool CastWasReleased;

    public static bool InteractWasPressed;
    public static bool MapWasPressed;
    public static bool MapIsHeld;

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _dashAction;
    private InputAction _attackAction;
    private InputAction _castAction;
    private InputAction _interactAction;
    private InputAction _mapAction;

    private void Awake()
    {
        PlayerInput = GetComponent<PlayerInput>();

        _moveAction = PlayerInput.actions["Move"];
        _jumpAction = PlayerInput.actions["Jump"];
        _dashAction = PlayerInput.actions["Dash"];
        _attackAction = PlayerInput.actions["Attack"];
        _castAction = PlayerInput.actions["Cast"];

        _interactAction = PlayerInput.actions["Interact"];
        _mapAction = PlayerInput.actions["OpenMap"];

    }

    private void Update()
    {
        Movement = _moveAction.ReadValue<Vector2>();

        JumpWasPressed = _jumpAction.WasPressedThisFrame();
        JumpIsHeld = _jumpAction.IsPressed();
        JumpWasReleased = _jumpAction.WasReleasedThisFrame();

        DashWasPressed = _dashAction.WasPressedThisFrame();

        AttackWasPressed = _attackAction.WasPressedThisFrame();

        CastWasPressed = _castAction.WasPressedThisFrame();
        CastIsHeld = _castAction.IsPressed();
        CastWasReleased = _castAction.WasReleasedThisFrame();

        InteractWasPressed = _interactAction.WasPressedThisFrame();

        MapWasPressed = _mapAction.WasPressedThisFrame();
        MapIsHeld = _mapAction.IsPressed();
       
    }


}
