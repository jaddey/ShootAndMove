using UnityEngine;

public class PatrolState : EnemyState
{
    public override void Enter(Enemy enemy)
    {
        if (enemy.CurrentWaypoint == null)
            Debug.LogError("PatrolState requires a valid current waypoint.", enemy);
    }

    public override void Update(Enemy enemy)
    {
        if (enemy.CanSeePlayer())
        {
            enemy.ChangeState(new ChaseState());
            return;
        }

        Waypoint target = enemy.CurrentWaypoint;
        if (target == null)
            return;

        Vector2 currentPosition = enemy.transform.position;
        Vector2 targetPosition = target.transform.position;
        Vector2 nextPosition = Vector2.MoveTowards(
            currentPosition,
            targetPosition,
            enemy.PatrolSpeed * Time.deltaTime
        );

        Vector2 direction = targetPosition - currentPosition;
        enemy.transform.position = nextPosition;

        if (direction.sqrMagnitude > Mathf.Epsilon)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            enemy.transform.rotation = Quaternion.Lerp(
                enemy.transform.rotation,
                Quaternion.Euler(0f, 0f, angle),
                Time.deltaTime * enemy.IdleRotationSpeed
            );
        }

        if (Vector2.Distance(nextPosition, targetPosition) < 0.1f)
            enemy.ChangeState(new IdleState());
    }
}
