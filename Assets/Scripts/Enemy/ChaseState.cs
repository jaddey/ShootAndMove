using UnityEngine;

public class ChaseState : EnemyState
{
    private float _playerLostTimer;

    public override void Enter(Enemy enemy)
    {
        _playerLostTimer = enemy.SearchDuration;
    }

    public override void Update(Enemy enemy)
    {
        if (enemy.Player == null || enemy.IsPlayerDead())
        {
            enemy.ChangeState(new ReturnToPatrolState());
            return;
        }

        float distanceToPlayer = Vector2.Distance(enemy.transform.position, enemy.Player.position);
        if (distanceToPlayer > enemy.MaxChaseDistance)
        {
            enemy.ChangeState(new ReturnToPatrolState());
            return;
        }

        Vector2 directionToPlayer = (enemy.Player.position - enemy.transform.position).normalized;
        if (directionToPlayer.sqrMagnitude > Mathf.Epsilon)
        {
            float targetAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
            enemy.transform.rotation = Quaternion.Lerp(
                enemy.transform.rotation,
                Quaternion.Euler(0f, 0f, targetAngle),
                Time.deltaTime * enemy.RotationSpeed
            );
        }

        if (enemy.PlayerInAttackRange())
        {
            if (enemy.CanAttack)
                enemy.ChangeState(new AttackState());

            return;
        }

        if (enemy.CanSeePlayer())
        {
            _playerLostTimer = enemy.SearchDuration;
            enemy.transform.position = Vector2.MoveTowards(
                enemy.transform.position,
                enemy.Player.position,
                enemy.ChaseSpeed * Time.deltaTime
            );
            return;
        }

        _playerLostTimer -= Time.deltaTime;
        if (_playerLostTimer <= 0f)
            enemy.ChangeState(new ReturnToPatrolState());
        else
        {
            // Search the last known position briefly instead of instantly snapping back.
            enemy.transform.position += enemy.transform.right * (enemy.ChaseSpeed * 0.35f * Time.deltaTime);
        }
    }
}
