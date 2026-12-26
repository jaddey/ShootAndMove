using UnityEngine;

public class PatrolState : EnemyState
{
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
        Vector2 direction = targetPosition - currentPosition;

        enemy.transform.position = Vector2.MoveTowards(
            currentPosition,
            targetPosition,
            enemy.PatrolSpeed * Time.deltaTime
        );

        if (direction.sqrMagnitude > Mathf.Epsilon)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            enemy.transform.rotation = Quaternion.Lerp(
                enemy.transform.rotation,
                Quaternion.Euler(0f, 0f, angle),
                Time.deltaTime * enemy.IdleRotationSpeed
            );
        }

        if (Vector2.Distance(enemy.transform.position, targetPosition) <= enemy.WaypointArrivalDistance)
            enemy.ChangeState(new IdleState());
    }
}
