using UnityEngine;

public class IdleState : EnemyState
{
    private float _idleTimer;
    private Quaternion _targetRotation;

    public override void Enter(Enemy enemy)
    {
        Waypoint waypoint = enemy.CurrentWaypoint;
        if (waypoint == null)
        {
            Debug.LogError("IdleState requires a valid current waypoint.", enemy);
            return;
        }

        _idleTimer = waypoint.IdleDuration;
        _targetRotation = waypoint.TargetRotation;
    }

    public override void Update(Enemy enemy)
    {
        enemy.transform.rotation = Quaternion.Lerp(
            enemy.transform.rotation,
            _targetRotation,
            Time.deltaTime * enemy.IdleRotationSpeed
        );

        if (enemy.CanSeePlayer())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        _idleTimer -= Time.deltaTime;
        if (_idleTimer <= 0f)
            enemy.ChangeState(new PatrolState());
    }

    public override void Exit(Enemy enemy)
    {
        enemy.SetNextWaypoint();
    }
}
