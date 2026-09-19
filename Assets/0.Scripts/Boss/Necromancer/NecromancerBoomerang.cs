using UnityEngine;

public class NecromancerBoomerang : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _travelSpeed = 10f;
    [SerializeField] private float _travelDistance = 15f;
 
    [Header("Arc")]
    [SerializeField] private AnimationCurve _arcCurve;
    [SerializeField] private float _arcHeight = 3f;

    [Header("Damage")]
    [SerializeField] private int damageAmount = 1;

    private NecromancerBoss owner;
    private float _direction;
    private float _progress;
    private BoomerangArc _arc;

    private Vector3 _startPosition;

    private bool _returning;
    private bool _initialized;

    private IDamageable iDamageable;

    public void Initialize(NecromancerBoss owner, float direction, BoomerangArc arc) 
    {
        this.owner = owner;
        _direction = direction;
        _arc = arc;

        _startPosition = transform.position;

        _progress = 0f;
        _returning = false;
        _initialized= true;
    }

    private void Update()
    {
        if (!_initialized)
            return;

        UpdateProgress();
        UpdatePosition();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"Collided with: {collision.gameObject.name}");
        iDamageable = collision.gameObject.GetComponent<IDamageable>();
        
        if(iDamageable != null )
            iDamageable.TakeDamage(damageAmount, transform.position);

        Destroy(gameObject, 0.15f);
    }
    private void UpdateProgress()
    {
        float speed = _travelSpeed / _travelDistance;

        if(!_returning)
        {
            _progress += speed * Time.deltaTime;
            _progress = Mathf.Min(_progress, 1f);

            if(_progress >= 1f)
            {
                _returning = true;
            }
        }
        else
        {
            _progress -= speed * Time.deltaTime;
            _progress = Mathf.Max(_progress, 0f);

            if(_progress <= 0f)
            {
                Finish();
            }
        }
    }

    private void UpdatePosition()
    {
        float xOffset = _direction * _travelDistance * _progress;
        float curveValue = _arcCurve.Evaluate(_progress);

        float arcMultiplier = _arc == BoomerangArc.Rising? 1f : -1f;

        float yOffset = curveValue * _arcHeight * arcMultiplier;
        transform.position = _startPosition + new Vector3(xOffset, yOffset, 0f);
    }

    private void Finish()
    {
        owner.OnBoomerangFinished();
        Destroy(gameObject);
    }

}
