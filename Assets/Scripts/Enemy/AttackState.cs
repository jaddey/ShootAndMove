using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState : EnemyState
{
    private enum AttackPhase
    {
        Windup,     // Подготовка к удару
        Attacking,  // Момент нанесения урона
        Recovery    // Завершение атаки
    }

    private AttackPhase _currentPhase;
    private float _attackTimer;
    private bool _hasDealtDamage;

    public override void Enter(Enemy enemy)
    {
        if (!enemy.CanAttack)
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        enemy.LastAttackTime = Time.time;
        _currentPhase = AttackPhase.Windup;
        _attackTimer = enemy.AttackWindupTime;
        _hasDealtDamage = false;

        Debug.Log("Attack: Начало атаки");
        // Здесь можно запустить анимацию подготовки
    }

    public override void Update(Enemy enemy)
    {
        _attackTimer -= Time.deltaTime;

        switch (_currentPhase)
        {
            case AttackPhase.Windup:
                UpdateWindupPhase(enemy);
                break;

            case AttackPhase.Attacking:
                UpdateAttackingPhase(enemy);
                break;

            case AttackPhase.Recovery:
                UpdateRecoveryPhase(enemy);
                break;
        }
    }

    private void UpdateWindupPhase(Enemy enemy)
    {
        // 1. Если игрок вышел из радиуса - прерываем атаку
        if (!enemy.PlayerInAttackRange())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        // 2. Поворачиваемся к игроку во время замаха
        Vector2 direction = (enemy.Player.position - enemy.transform.position).normalized;
        enemy.transform.right = direction;

        // 3. Завершение фазы замаха
        if (_attackTimer <= 0)
        {
            _currentPhase = AttackPhase.Attacking;
            _attackTimer = 0.1f; // Короткая фаза нанесения урона
        }
    }

    private void UpdateAttackingPhase(Enemy enemy)
    {
        if (!_hasDealtDamage)
        {
            // Наносим урон один раз
            DealDamage(enemy);
            _hasDealtDamage = true;
        }

        if (_attackTimer <= 0)
        {
            _currentPhase = AttackPhase.Recovery;
            _attackTimer = 0.3f; // Фаза восстановления
        }
    }

    private void UpdateRecoveryPhase(Enemy enemy)
    {
        if (_attackTimer <= 0)
        {
            // Проверяем, нужно ли продолжать атаку
            if (enemy.PlayerInAttackRange() && enemy.CanAttack)
            {
                enemy.ChangeState(new AttackState());
            }
            else
            {
                enemy.ChangeState(new ChaseState());
            }
        }
    }

    private void DealDamage(Enemy enemy)
    {
        if (enemy.Player.TryGetComponent<IDamageable>(out var damageable))
        {
            Vector2 pushDirection = (enemy.Player.position - enemy.transform.position).normalized;
            damageable.TakeDamage(enemy.AttackDamage, pushDirection, enemy.AttackPushForce);
            Debug.Log($"Attack: Нанесено {enemy.AttackDamage} урона");
        }
    }

    public override void Exit(Enemy enemy)
    {
        Debug.Log("Attack: Завершение атаки");
        // Здесь можно запустить анимацию завершения
    }
}
