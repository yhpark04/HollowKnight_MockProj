using UnityEngine;

public class NecromancerBoomerang : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _horizontalSpeed = 10f;
    [SerializeField] private float _returnSpeed = 12f;

    [Header("Arc")]
    [SerializeField] private float _arcHeight = 3f;

    [Header("Range")]
    [SerializeField] private float _travelDistance = 15f;

    private float _direction;
    private BoomerangArc _arc;

    private Vector3 _startPosition;
    private Vector3 _turnPosition;

    private bool _returning;
    private bool _initialized;

    private NecromancerBoss owner;

    public void Initialize(NecromancerBoss owner, float direction, BoomerangArc arc) 
    {
        this.owner = owner;
        _direction = direction;
        _arc = arc;

        _startPosition = transform.position;
        _turnPosition = _startPosition + Vector3.right * direction * _travelDistance;

        _returning = false;
        _initialized= true;
    }

    //private void Update()
    //{
    //    if (!_initialized)
    //        return;

    //    if(!_returning)
    //    {
    //        MoveOutward();
    //    }
    //    else
    //    {
    //        MoveBack();
    //    }
    //}
}
