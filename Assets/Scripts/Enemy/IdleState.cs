using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : EnemyState
{
    private float _idleTimer;
    private Quaternion _targetRotation;

    public override void Enter(Enemy enemy)
    {
        // Берем параметры из текущего Waypoint
        _idleTimer = enemy.CurrentWaypoint.IdleDuration;
        _targetRotation = enemy.CurrentWaypoint.TargetRotation;

        Debug.Log($"Idle: Ожидание {_idleTimer} сек");
    }

    public override void Update(Enemy enemy)
    {
        // 1. Плавный поворот к целевой ориентации
        enemy.transform.rotation = Quaternion.Lerp(
            enemy.transform.rotation,
            _targetRotation,
            Time.deltaTime * enemy.IdleRotationSpeed
        );

        // 2. Проверка игрока
        if (enemy.CanSeePlayer())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        // 3. Таймер ожидания
        _idleTimer -= Time.deltaTime;
        if (_idleTimer <= 0)
        {
            enemy.ChangeState(new PatrolState());
        }
    }

    public override void Exit(Enemy enemy)
    {
        enemy.SetNextWaypoint();
        Debug.Log("Idle: Завершено ожидание");
    }
}
