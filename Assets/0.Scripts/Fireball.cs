using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private int damage = 1;
    [SerializeField] private float speed = 7f;
    [SerializeField] private LayerMask hittableLayer;

    private int direction;
    private bool hasCrashed;

    public void Initialize(bool turnRight, LayerMask targetLayers)
    {
        SetDirection(turnRight);
        hittableLayer = targetLayers;
    }

    public void SetDirection(bool turnRight)
    {
        direction = turnRight ? 1 : -1;

        Vector3 scale = transform.localScale;
        scale.x = turnRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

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
        transform.Translate(direction * Vector2.right * Time.deltaTime * speed);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & hittableLayer) == 0)
            return;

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
