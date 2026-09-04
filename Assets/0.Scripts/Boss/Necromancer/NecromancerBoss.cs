using UnityEngine;

public class NecromancerBoss : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator _animator;

    [Header("Attack")]
    [SerializeField] private float vanishDuration = 1f;
    public float VanishDuration => vanishDuration;
    [SerializeField] private float _dashSpeed = 15f;

    [SerializeField] private float _dropSpeed = 20f;
    public Animator Animator => _animator;
    public NecromancerStateMachine StateMachine { get; private set; }
    public NecromancerStates States { get; private set; }

    public NecromancerAttackType SelectedAttack {  get; set; }

    private Transform playerTransform;
    public Transform Player => playerTransform;

    private void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            playerTransform = player.transform;
        }

        States = new NecromancerStates();
        StateMachine = new NecromancerStateMachine();
    }
    public void Activate()
    {
        StateMachine.ChangeState(States.Idle, this);
    }

    public void SetVisible(bool visible)
    {
        // 보여져라
    }
}
