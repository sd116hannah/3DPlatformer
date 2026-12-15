using UnityEngine;

public class MovingTarget : Target
{
    public AK.Wwise.Event MovingPlatform;

    [Header("Movement")]

    [Tooltip("If it moves foward/back or right/left")]
    [SerializeField] private bool moveForwardBack = false;

    [Tooltip("How far it slides to each side")]
    [SerializeField] private float slideDistance = 2f;

    [Tooltip("How fast it slides")]
    [SerializeField] private float slideSpeed = 2f;

    private Vector3 _startPosition;
    private float _timeOffset;

    public void Start() {
        MovingPlatform.Post(gameObject);
    }

    protected override void Awake()
    {
        base.Awake();

         _startPosition = transform.position;
        _timeOffset = Random.Range(0f, 10f);
    }
    
    protected override void Move()
    {
        float offset = Mathf.Sin((Time.time + _timeOffset) * slideSpeed) * slideDistance;
        Vector3 direction = moveForwardBack ? transform.forward : transform.right;
        transform.position = _startPosition + direction * offset;
    }
}
