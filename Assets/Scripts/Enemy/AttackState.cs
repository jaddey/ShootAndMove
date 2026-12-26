using UnityEngine;

public class AttackState : EnemyState
{
    private enum AttackPhase { Windup, Attacking, Recovery }

    private AttackPhase _currentPhase;
    private float _attackTimer;
    private bool _hasDealtDamage;\n    private Vector3 _originalScale;

    public override void Enter(Enemy enemy)
    {
        if (!enemy.CanAttack || !enemy.PlayerInAttackRange())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        enemy.LastAttackTime = Time.time;
        _currentPhase = AttackPhase.Windup;
        _attackTimer = enemy.AttackWindupTime;
        _hasDealtDamage = false;\n        _originalScale = enemy.transform.localScale;
    }

    public override void Update(Enemy enemy)
    {
        if (enemy.Player == null || enemy.IsPlayerDead())
        {
            enemy.ChangeState(new ReturnToPatrolState());
            return;
        }

        _attackTimer -= Time.deltaTime;

        switch (_currentPhase)
        {
            case AttackPhase.Windup:
                if (!enemy.PlayerInAttackRange())
                {
                    enemy.ChangeState(new ChaseState());
                    return;
                }

                Vector2 direction = (enemy.Player.position - enemy.transform.position).normalized;
                if (direction.sqrMagnitude > Mathf.Epsilon)
                    enemy.transform.right = direction;

                if (_attackTimer <= 0f)
                {
                    _currentPhase = AttackPhase.Attacking;
                    _attackTimer = 0.1f;
                }
                break;

            case AttackPhase.Attacking:
                if (!_hasDealtDamage)
                {
                    DealDamage(enemy);
                    _hasDealtDamage = true;
                }

                if (_attackTimer <= 0f)
                {
                    _currentPhase = AttackPhase.Recovery;
                    _attackTimer = 0.3f;
                }
                break;

            case AttackPhase.Recovery:
                if (_attackTimer <= 0f)
                {
                    if (enemy.PlayerInAttackRange() && enemy.CanAttack)
                        enemy.ChangeState(new AttackState());
                    else
                        enemy.ChangeState(new ChaseState());
                }
                break;
        }
    }

    public override void Exit(Enemy enemy)\n    {\n        enemy.transform.localScale = _originalScale;\n    }\n\n    private void DealDamage(Enemy enemy)
    {
        if (enemy.Player != null &&
            enemy.Player.TryGetComponent<IDamageable>(out IDamageable damageable))
        {
            Vector2 pushDirection = (enemy.Player.position - enemy.transform.position).normalized;
            damageable.TakeDamage(enemy.AttackDamage, pushDirection, enemy.AttackPushForce);
        }
    }
}
