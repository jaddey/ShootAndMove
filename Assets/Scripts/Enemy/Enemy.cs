using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Waypoints")]
    [SerializeField] private Waypoint[] _patrolWaypoints;
    private int _currentWaypointIndex = 0;

    [Header("Attack Settings")]
    [SerializeField] private float _attackWindupTime = 0.7f; // Задержка перед ударом
    [SerializeField] private float _attackCooldown = 2f;    // Общий кулдаун
    [SerializeField] private int _attackDamage = 10;        // Урон
    [SerializeField] private float _attackPushForce = 5f;   // Сила отталкивания

    [Header("Chase Settings")]
    [SerializeField] private float _chaseSpeed = 7f; // Скорость в режиме погони
    [SerializeField] private float _attackRange = 2f;
    [SerializeField] private float _rotationSpeed = 5f;
    [SerializeField] private float _maxChaseDistance = 10f;

    [Header("Patrol Settings")]
    [SerializeField] private float _patrolSpeed = 2f;
    [SerializeField] private float _waypointWaitTime = 1f;

    [Header("Idle Settings")]
    [SerializeField] private float _idleRotationAngle = 30f; // Угол поворота влево/вправо  
    [SerializeField] private float _idleRotationSpeed = 1f;  // Скорость поворота  

    [Header("Detection Settings")]
    [SerializeField] private bool _showGizmos = true;        // Включить/выключить гизмо  
    [SerializeField] private float _detectionRadius = 5f;    // Дальность видимости  
    [SerializeField] private float _detectionAngle = 90f;    // Угол обзора (градусы)  
    [SerializeField] private LayerMask _obstacleLayers;      // Слои препятствий (стены)  
    [SerializeField] private LayerMask _playerLayer;         // Слой игрока  

    [Header("Movie Settings")]
    public float speed = 1f;
    public EnemyState CurrentState { get; private set; } // Делаем свойство приватным для защиты от внешних изменений  

    public float PatrolSpeed => _patrolSpeed;
    public float WaypointWaitTime => _waypointWaitTime;
    public Transform Player { get; private set; } // Ссылка на игрока
    public float ChaseSpeed => _chaseSpeed;
    public float AttackRange => _attackRange;
    public float IdleRotationAngle => _idleRotationAngle;
    public float IdleRotationSpeed => _idleRotationSpeed;
    public Waypoint CurrentWaypoint => _patrolWaypoints[_currentWaypointIndex];
    public Waypoint[] PatrolWaypoints => _patrolWaypoints;
    private float _lastAttackTime;
    public bool CanAttack => Time.time - _lastAttackTime >= _attackCooldown;
    public float AttackWindupTime => _attackWindupTime;
    public int AttackDamage => _attackDamage;
    public float AttackPushForce => _attackPushForce;
    public float RotationSpeed => _rotationSpeed;
    public float MaxChaseDistance => _maxChaseDistance;



    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player").transform; // Инициализация
        ChangeState(new IdleState());
    }


    void Update()
    {
        // Обновляем текущее состояние каждый кадр  
        CurrentState?.Update(this);
    }

    public void ChangeState(EnemyState newState)
    {
        // Выход из предыдущего состояния  
        CurrentState?.Exit(this);

        // Смена состояния  
        CurrentState = newState;

        // Вход в новое состояние  
        CurrentState?.Enter(this);
    }



    private void OnDrawGizmos()
    {
        if (!_showGizmos) return;
        // Рисуем дугу обзора  
        Gizmos.color = Color.yellow;
        Vector2 rightDir = Quaternion.Euler(0, 0, _detectionAngle / 2) * transform.right;
        Vector2 leftDir = Quaternion.Euler(0, 0, -_detectionAngle / 2) * transform.right;
        Gizmos.DrawLine(transform.position, (Vector2)transform.position + rightDir * _detectionRadius);
        Gizmos.DrawLine(transform.position, (Vector2)transform.position + leftDir * _detectionRadius);

        // Рисуем радиус обнаружения  
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }

    public bool CanSeePlayer()
    {
        // 1. Ищем игрока в радиусе  
        Collider2D playerCollider = Physics2D.OverlapCircle(
            transform.position,
            _detectionRadius,
            _playerLayer
        );

        if (playerCollider == null)
            return false;

        // 2. Проверяем угол между направлением взгляда и игроком  
        Vector2 directionToPlayer = (playerCollider.transform.position - transform.position).normalized;
        float angleToPlayer = Vector2.Angle(transform.right, directionToPlayer);

        if (angleToPlayer > _detectionAngle / 2f)
            return false;

        // 3. Проверяем, нет ли стен между врагом и игроком  
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            directionToPlayer,
            _detectionRadius,
            _obstacleLayers
        );

        // Если луч не наткнулся на препятствие — игрок видим  
        return hit.collider == null;
    }
    public void SetNextWaypoint()
    {
        _currentWaypointIndex = (_currentWaypointIndex + 1) % _patrolWaypoints.Length;
    }

    public float LastAttackTime
    {
        get => _lastAttackTime;
        set => _lastAttackTime = value;
    }

    public bool PlayerInAttackRange()
    {
        return Vector2.Distance(transform.position, Player.position) <= _attackRange;
    }
}