using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Waypoints")]
    [SerializeField] private Waypoint[] _patrolWaypoints;
    private int _currentWaypointIndex;

    [Header("Attack Settings")]
    [SerializeField, Min(0f)] private float _attackWindupTime = 0.7f;
    [SerializeField, Min(0f)] private float _attackCooldown = 2f;
    [SerializeField, Min(0)] private int _attackDamage = 10;
    [SerializeField, Min(0f)] private float _attackPushForce = 5f;

    [Header("Chase Settings")]
    [SerializeField, Min(0f)] private float _chaseSpeed = 7f;
    [SerializeField, Min(0f)] private float _attackRange = 2f;
    [SerializeField, Min(0f)] private float _rotationSpeed = 5f;
    [SerializeField, Min(0f)] private float _maxChaseDistance = 10f;

    [Header("Patrol Settings")]
    [SerializeField, Min(0f)] private float _patrolSpeed = 2f;

    [Header("Idle Settings")]
    [SerializeField, Min(0f)] private float _idleRotationSpeed = 1f;

    [Header("Detection Settings")]
    [SerializeField] private bool _showGizmos = true;
    [SerializeField, Min(0f)] private float _detectionRadius = 5f;
    [SerializeField, Range(0f, 360f)] private float _detectionAngle = 90f;
    [SerializeField] private LayerMask _obstacleLayers;
    [SerializeField] private LayerMask _playerLayer;

    public EnemyState CurrentState { get; private set; }
    public Transform Player { get; private set; }

    public float PatrolSpeed => _patrolSpeed;
    public float ChaseSpeed => _chaseSpeed;
    public float AttackRange => _attackRange;
    public float IdleRotationSpeed => _idleRotationSpeed;
    public float AttackWindupTime => _attackWindupTime;
    public int AttackDamage => _attackDamage;
    public float AttackPushForce => _attackPushForce;
    public float RotationSpeed => _rotationSpeed;
    public float MaxChaseDistance => _maxChaseDistance;
    public Waypoint CurrentWaypoint =>
        HasPatrolWaypoints ? _patrolWaypoints[_currentWaypointIndex] : null;
    public bool HasPatrolWaypoints =>
        _patrolWaypoints != null &&
        _patrolWaypoints.Length > 0 &&
        _currentWaypointIndex >= 0 &&
        _currentWaypointIndex < _patrolWaypoints.Length &&
        _patrolWaypoints[_currentWaypointIndex] != null;

    private float _lastAttackTime;
    public bool CanAttack => Time.time - _lastAttackTime >= _attackCooldown;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogError("Enemy requires an active GameObject tagged Player.", this);
            enabled = false;
            return;
        }

        Player = playerObject.transform;

        if (_patrolWaypoints == null || _patrolWaypoints.Length == 0)
        {
            Debug.LogError("Enemy requires at least one patrol waypoint.", this);
            enabled = false;
            return;
        }

        for (int i = 0; i < _patrolWaypoints.Length; i++)
        {
            if (_patrolWaypoints[i] == null)
            {
                Debug.LogError($"Enemy patrol waypoint at index {i} is not assigned.", this);
                enabled = false;
                return;
            }
        }

        ChangeState(new IdleState());
    }

    private void Update()
    {
        CurrentState?.Update(this);
    }

    public void ChangeState(EnemyState newState)
    {
        if (newState == null)
        {
            Debug.LogError("Enemy cannot change to a null state.", this);
            return;
        }

        CurrentState?.Exit(this);
        CurrentState = newState;
        CurrentState.Enter(this);
    }

    private void OnDrawGizmos()
    {
        if (!_showGizmos)
            return;

        Gizmos.color = Color.yellow;
        Vector2 rightDirection = Quaternion.Euler(0f, 0f, _detectionAngle / 2f) * transform.right;
        Vector2 leftDirection = Quaternion.Euler(0f, 0f, -_detectionAngle / 2f) * transform.right;

        Gizmos.DrawLine(transform.position, (Vector2)transform.position + rightDirection * _detectionRadius);
        Gizmos.DrawLine(transform.position, (Vector2)transform.position + leftDirection * _detectionRadius);
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }

    public bool CanSeePlayer()
    {
        if (Player == null)
            return false;

        Collider2D playerCollider = Physics2D.OverlapCircle(
            transform.position,
            _detectionRadius,
            _playerLayer
        );

        if (playerCollider == null)
            return false;

        Vector2 directionToPlayer = (playerCollider.transform.position - transform.position).normalized;
        if (Vector2.Angle(transform.right, directionToPlayer) > _detectionAngle / 2f)
            return false;

        RaycastHit2D obstacleHit = Physics2D.Raycast(
            transform.position,
            directionToPlayer,
            _detectionRadius,
            _obstacleLayers
        );

        return obstacleHit.collider == null;
    }

    public void SetNextWaypoint()
    {
        if (_patrolWaypoints == null || _patrolWaypoints.Length == 0)
            return;

        _currentWaypointIndex = (_currentWaypointIndex + 1) % _patrolWaypoints.Length;
    }

    public float LastAttackTime
    {
        get => _lastAttackTime;
        set => _lastAttackTime = value;
    }

    public bool PlayerInAttackRange()
    {
        return Player != null &&
               Vector2.Distance(transform.position, Player.position) <= _attackRange;
    }
}
