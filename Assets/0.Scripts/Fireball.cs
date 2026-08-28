using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] private Animator _animator;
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
        Destroy(gameObject, 0.15f);
    }
}
