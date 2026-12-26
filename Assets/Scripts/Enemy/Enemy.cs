using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Waypoint[] _patrolWaypoints;
    [SerializeField, Min(0f)] private float _patrolSpeed = 2f;
    [SerializeField, Min(0f)] private float _waypointArrivalDistance = 0.12f;
    [SerializeField, Min(0f)] private float _idleRotationSpeed = 1f;

    [Header("Detection")]
    [SerializeField, Min(0f)] private float _detectionRadius = 5f;
    [SerializeField, Range(0f, 360f)] private float _detectionAngle = 90f;
    [SerializeField] private LayerMask _obstacleLayers;
    [SerializeField] private LayerMask _playerLayer;
    [SerializeField] private bool _showGizmos = true;

    [Header("Chase")]
    [SerializeField, Min(0f)] private float _chaseSpeed = 7f;
    [SerializeField, Min(0f)] private float _rotationSpeed = 5f;
    [SerializeField, Min(0f)] private float _maxChaseDistance = 10f;
    [SerializeField, Min(0f)] private float _searchDuration = 2f;

    [Header("Attack")]
    [SerializeField, Min(0f)] private float _attackWindupTime = 0.4f;
    [SerializeField, Min(0f)] private float _attackCooldown = 1f;
    [SerializeField, Min(0)] private int _attackDamage = 6;
    [SerializeField, Min(0f)] private float _attackPushForce = 5f;
    [SerializeField, Min(0f)] private float _attackRange = 2f;

    public EnemyState CurrentState { get; private set; }
    public Transform Player { get; private set; }
    public float PatrolSpeed => _patrolSpeed;
    public float WaypointArrivalDistance => _waypointArrivalDistance;
    public float IdleRotationSpeed => _idleRotationSpeed;
    public float DetectionRadius => _detectionRadius;
    public float DetectionAngle => _detectionAngle;
    public float ChaseSpeed => _chaseSpeed;
    public float RotationSpeed => _rotationSpeed;
    public float MaxChaseDistance => _maxChaseDistance;
    public float SearchDuration => _searchDuration;
    public float AttackWindupTime => _attackWindupTime;
    public float AttackRange => _attackRange;
    public int AttackDamage => _attackDamage;
    public float AttackPushForce => _attackPushForce;
    public Waypoint[] PatrolWaypoints => _patrolWaypoints;
    public Waypoint CurrentWaypoint => HasPatrolWaypoints ? _patrolWaypoints[_currentWaypointIndex] : null;
    public bool HasPatrolWaypoints =>
        _patrolWaypoints != null &&
        _patrolWaypoints.Length > 0 &&
        _currentWaypointIndex >= 0 &&
        _currentWaypointIndex < _patrolWaypoints.Length &&
        _patrolWaypoints[_currentWaypointIndex] != null;

    private int _currentWaypointIndex;
    private float _lastAttackTime = float.NegativeInfinity;

    public bool CanAttack => Time.time >= _lastAttackTime + _attackCooldown;
    public float LastAttackTime
    {
        get => _lastAttackTime;
        set => _lastAttackTime = value;
    }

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
            Debug.LogError("Enemy requires at least one patrol waypoint. Use the Enemy Inspector tools to create a route.", this);
            enabled = false;
            return;
        }

        for (int i = 0; i < _patrolWaypoints.Length; i++)
        {
            if (_patrolWaypoints[i] == null)
            {
                Debug.LogError($"Enemy waypoint at index {i} is not assigned.", this);
                enabled = false;
                return;
            }
        }

        _currentWaypointIndex = GetClosestWaypointIndex();
        ChangeState(new PatrolState());
    }

    private void Update()
    {
        CurrentState?.Update(this);
    }

    public void ChangeState(EnemyState newState)
    {
        if (newState == null)
            return;

        CurrentState?.Exit(this);
        CurrentState = newState;
        CurrentState.Enter(this);
    }

    public bool CanSeePlayer()
    {
        if (Player == null || IsPlayerDead())
            return false;

        Collider2D playerCollider = Physics2D.OverlapCircle(
            transform.position,
            _detectionRadius,
            _playerLayer
        );

        if (playerCollider == null)
            return false;

        Vector2 direction = (playerCollider.bounds.center - (Vector2)transform.position).normalized;
        if (direction.sqrMagnitude <= Mathf.Epsilon ||
            Vector2.Angle(transform.right, direction) > _detectionAngle * 0.5f)
            return false;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction,
            _detectionRadius,
            _obstacleLayers
        );

        return hit.collider == null;
    }

    public bool IsPlayerDead()
    {
        if (Player == null)
            return true;

        IDamageable damageable = Player.GetComponent<IDamageable>();
        return damageable != null && !damageable.IsAlive;
    }

    public bool PlayerInAttackRange()
    {
        return Player != null && !IsPlayerDead() &&
               Vector2.Distance(transform.position, Player.position) <= _attackRange;
    }

    public void AlertFromDamage()
    {
        if (Player == null || IsPlayerDead())
            return;

        if (CurrentState is ChaseState || CurrentState is AttackState)
            return;

        ChangeState(new ChaseState());
    }

    public void AdvanceWaypoint()
    {
        if (_patrolWaypoints == null || _patrolWaypoints.Length == 0)
            return;

        _currentWaypointIndex = (_currentWaypointIndex + 1) % _patrolWaypoints.Length;
    }

    public int GetClosestWaypointIndex()
    {
        if (_patrolWaypoints == null || _patrolWaypoints.Length == 0)
            return -1;

        int closestIndex = 0;
        float closestDistance = float.PositiveInfinity;

        for (int i = 0; i < _patrolWaypoints.Length; i++)
        {
            if (_patrolWaypoints[i] == null)
                continue;

            float distance = (transform.position - _patrolWaypoints[i].transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        return closestIndex;
    }

    public void SetCurrentWaypoint(int index)
    {
        if (_patrolWaypoints == null || index < 0 || index >= _patrolWaypoints.Length)
            return;

        _currentWaypointIndex = index;
    }

    private void OnDrawGizmosSelected()
    {
        if (!_showGizmos)
            return;

        Vector3 origin = transform.position;
        Vector3 forward = transform.right;
        Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.9f);
        Gizmos.DrawWireSphere(origin, _detectionRadius);

        Vector3 left = Quaternion.Euler(0f, 0f, -_detectionAngle * 0.5f) * forward;
        Vector3 right = Quaternion.Euler(0f, 0f, _detectionAngle * 0.5f) * forward;
        Gizmos.DrawLine(origin, origin + left * _detectionRadius);
        Gizmos.DrawLine(origin, origin + right * _detectionRadius);

        if (_patrolWaypoints == null)
            return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < _patrolWaypoints.Length; i++)
        {
            Waypoint waypoint = _patrolWaypoints[i];
            if (waypoint == null)
                continue;

            Gizmos.DrawSphere(waypoint.transform.position, 0.12f);
            if (_patrolWaypoints.Length > 1)
            {
                Waypoint next = _patrolWaypoints[(i + 1) % _patrolWaypoints.Length];
                if (next != null)
                    Gizmos.DrawLine(waypoint.transform.position, next.transform.position);
            }
        }
    }
}
