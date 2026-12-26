using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolState : EnemyState
{
    public override void Enter(Enemy enemy)
    {
        Debug.Log("Patrol: Движение к точке " + enemy.CurrentWaypoint.name);
    }

    public override void Update(Enemy enemy)
    {
        // 1. Проверка игрока
        if (enemy.CanSeePlayer())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        // 2. Движение к точке
        Waypoint target = enemy.CurrentWaypoint;
        Vector2 direction = (target.transform.position - enemy.transform.position).normalized;
        enemy.transform.Translate(direction * enemy.PatrolSpeed * Time.deltaTime, Space.World);

        // 3. Поворот в сторону движения
        if (direction != Vector2.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            enemy.transform.rotation = Quaternion.Lerp(
                enemy.transform.rotation,
                Quaternion.Euler(0, 0, angle),
                Time.deltaTime * enemy.IdleRotationSpeed
            );
        }

        // 4. Проверка достижения точки
        if (Vector2.Distance(enemy.transform.position, target.transform.position) < 0.1f)
        {
            enemy.ChangeState(new IdleState());
        }
    }

    public override void Exit(Enemy enemy)
    {
        Debug.Log("Patrol: Точка достигнута");
    }
}