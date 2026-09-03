using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private int damage = 1;
    [SerializeField] private float speed = 7f;
    
    private bool hasCrashed;

    private void OnEnable()
    {
        hasCrashed = false;
    }
    void Update()
    {
        if(!hasCrashed)
            Move();
    }

    private void Move()
    {
        transform.Translate(Vector2.right * Time.deltaTime * speed);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        hasCrashed = true;
        _animator.SetTrigger("hitWallTrigg");

        if(collision.GetComponent<IDamageable>() != null)
        {
            IDamageable enemy = collision.GetComponent<IDamageable>();
            enemy.TakeDamage(damage, transform.position);
        }
        
        Destroy(gameObject, 0.15f);
    }
}
