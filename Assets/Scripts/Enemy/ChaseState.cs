using UnityEngine;

public class ChaseState : EnemyState
{
    private float _playerLostTimer;
    private Vector2 _lastKnownPlayerPosition;

    public override void Enter(Enemy enemy)
    {
        _playerLostTimer = enemy.SearchDuration;
        if (enemy.Player != null)
            _lastKnownPlayerPosition = enemy.Player.position;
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
            enemy.transform.rotation = Quaternion.RotateTowards(
                enemy.transform.rotation,
                Quaternion.Euler(0f, 0f, targetAngle),
                enemy.RotationSpeed * 90f * Time.deltaTime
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
            _lastKnownPlayerPosition = enemy.Player.position;
            _playerLostTimer = enemy.SearchDuration;
            enemy.transform.position = Vector2.MoveTowards(
                enemy.transform.position,
                _lastKnownPlayerPosition,
                enemy.ChaseSpeed * Time.deltaTime
            );
            return;
        }

        _playerLostTimer -= Time.deltaTime;
        if (_playerLostTimer <= 0f)
        {
            enemy.ChangeState(new ReturnToPatrolState());
            return;
        }

        // Move to the last observed position before giving up the search.
        enemy.transform.position = Vector2.MoveTowards(
            enemy.transform.position,
            _lastKnownPlayerPosition,
            enemy.ChaseSpeed * 0.6f * Time.deltaTime
        );
    }
}
