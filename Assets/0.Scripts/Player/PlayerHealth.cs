using System;
using UnityEngine;

[RequireComponent(typeof(PlayerMovement))] // 플레이어만 가질 수 있다
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int _maxHealth = 5;
    [SerializeField] private float _invincibilityDuration = 1f;
    [SerializeField] private float _knockbackForce = 8f;

    public int MaxHealth => _maxHealth;

    private int _currentHealth;
    private float _invincibilityTimer;
    private PlayerMovement _movement;

    public bool IsInvincible => _invincibilityTimer > 0f;

    public event Action OnDeath;

    private void Awake()
    {
        _movement = GetComponent<PlayerMovement>();
        _currentHealth = _maxHealth;
    }

    private void Update()
    {
        if(_invincibilityTimer > 0f)
        {
            _invincibilityTimer -= Time.deltaTime;
        }
    }

    public void TakeDamage(int amount, Vector2 sourcePosition)
    {
        if (IsInvincible || _currentHealth <= 0) return;

        _currentHealth = Mathf.Max(0, _currentHealth - amount);
        _invincibilityTimer = _invincibilityDuration;

        _movement.Animator.SetTrigger("hurtTrigg");
        //Vector2 knockbackDir = ((Vector2)transform.position - sourcePosition).normalized; //(피봇 위치 이슈)
        float directionX = transform.position.x < sourcePosition.x ? -1f : 1f;
        Vector2 knockbackDir = new Vector2(directionX, 0.5f).normalized;

        _movement.States.Hurt.KnockbackVelocity = knockbackDir * _knockbackForce;

        _movement.StateMachine.ChangeState(_movement.States.Hurt, _movement);

        //OnHealthUpdate?.Invoke(_currentHealth, _maxHealth);
        EventBus.Publish(new HealthUpdateEvent(_currentHealth, _maxHealth));
        if(_currentHealth <=0)
        {
            OnDeath?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
        //OnHealthUpdate?.Invoke(_currentHealth, _maxHealth);
        EventBus.Publish(new HealthUpdateEvent(_currentHealth, _maxHealth));
    }

    public void SetToMaxHealth()
    {
        _currentHealth = _maxHealth;

        EventBus.Publish(new HealthUpdateEvent(_currentHealth, _maxHealth));
    }
}
