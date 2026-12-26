using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ChaseState : EnemyState
{
    private float _playerLostTimer = 2f;
    public override void Enter(Enemy enemy)
    {
        Debug.Log("Начал преследование");
    }

    public override void Update(Enemy enemy)
    {
        // 1. Проверяем, жив ли игрок (если у него есть здоровье)
        if (enemy.Player.GetComponent<IDamageable>()?.IsAlive == false)
        {
            enemy.ChangeState(new PatrolState());
            return;
        }

        // 2. Поворачиваемся к игроку
        Vector2 directionToPlayer = (enemy.Player.position - enemy.transform.position).normalized;
        float targetAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
        enemy.transform.rotation = Quaternion.Lerp(
            enemy.transform.rotation,
            Quaternion.Euler(0, 0, targetAngle),
            Time.deltaTime * enemy.RotationSpeed
        );

        // 3. Двигаемся к игроку
        if (Vector2.Distance(enemy.transform.position, enemy.Player.position) > enemy.AttackRange)
        {
            enemy.transform.Translate(Vector2.right * enemy.ChaseSpeed * Time.deltaTime);
        }

        // 4. Проверка условий для атаки
        if (enemy.PlayerInAttackRange())
        {
            if (enemy.CanAttack)
            {
                enemy.ChangeState(new AttackState());
            }
            else
            {
                // Если кулдаун не прошел - делаем небольшой отскок
                enemy.transform.Translate(Vector2.left * enemy.ChaseSpeed * 0.3f * Time.deltaTime);
            }
            return;
        }

        // 5. Проверка потери игрока
        if (!enemy.CanSeePlayer())
        {
            // Ждем 2 секунды перед возвратом в Idle
            if (_playerLostTimer <= 0)
            {
                enemy.ChangeState(new IdleState());
            }
            else
            {
                _playerLostTimer -= Time.deltaTime;
            }
            return;
        }
        else
        {
            // Сбрасываем таймер, если игрок снова виден
            _playerLostTimer = 2f;
        }

        // 6. Если игрок слишком далеко - возвращаемся на маршрут
        if (Vector2.Distance(enemy.transform.position, enemy.Player.position) > enemy.MaxChaseDistance)
        {
            enemy.ChangeState(new PatrolState());
        }
    }

    public override void Exit(Enemy enemy)
    {
        Debug.Log("Прекратил преследование");
    }
}