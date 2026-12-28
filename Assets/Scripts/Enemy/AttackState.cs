using UnityEngine;

public class AttackState : EnemyState
{
    private enum AttackPhase { Windup, Attacking, Recovery }

    private AttackPhase _currentPhase;
    private float _attackTimer;
    private bool _hasDealtDamage;
    private Vector3 _originalScale;

    public override void Enter(Enemy enemy)
    {
        if (!enemy.CanAttack || !enemy.PlayerInAttackRange())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        _originalScale = enemy.transform.localScale;
        enemy.LastAttackTime = Time.time;
        _currentPhase = AttackPhase.Windup;
        _attackTimer = enemy.AttackWindupTime;
        _hasDealtDamage = false;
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

                AnimateWindup(enemy);

                if (_attackTimer <= 0f)
                {
                    _currentPhase = AttackPhase.Attacking;
                    _attackTimer = 0.1f;
                }
                break;

            case AttackPhase.Attacking:
                AnimateStrike(enemy);

                if (!_hasDealtDamage)
                {
                    DealDamage(enemy);
                    _hasDealtDamage = true;
                }

                if (_attackTimer <= 0f)
                {
                    _currentPhase = AttackPhase.Recovery;
                    _attackTimer = 0.22f;
                }
                break;

            case AttackPhase.Recovery:
                AnimateRecovery(enemy);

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

    public override void Exit(Enemy enemy)
    {
        enemy.transform.localScale = _originalScale;
    }

    private void AnimateWindup(Enemy enemy)
    {
        float pulse = 1f + Mathf.Sin(Time.time * 18f) * 0.04f;
        enemy.transform.localScale = new Vector3(
            _originalScale.x * pulse,
            _originalScale.y / pulse,
            _originalScale.z);
    }

    private void AnimateStrike(Enemy enemy)
    {
        enemy.transform.localScale = new Vector3(
            _originalScale.x * 1.18f,
            _originalScale.y * 0.78f,
            _originalScale.z);
    }

    private void AnimateRecovery(Enemy enemy)
    {
        float t = 1f - Mathf.Clamp01(_attackTimer / 0.22f);
        enemy.transform.localScale = Vector3.Lerp(
            new Vector3(_originalScale.x * 1.18f, _originalScale.y * 0.78f, _originalScale.z),
            _originalScale,
            t);
    }

    private void DealDamage(Enemy enemy)
    {
        if (enemy.Player != null &&
            enemy.Player.TryGetComponent<IDamageable>(out IDamageable damageable))
        {
            Vector2 pushDirection = (enemy.Player.position - enemy.transform.position).normalized;
            damageable.TakeDamage(enemy.AttackDamage, pushDirection, enemy.AttackPushForce);
        }
    }
}