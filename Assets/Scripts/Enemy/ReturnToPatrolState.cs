using UnityEngine;

public class ReturnToPatrolState : EnemyState
{
    private int _targetWaypointIndex = -1;

    public override void Enter(Enemy enemy)
    {
        _targetWaypointIndex = enemy.GetClosestWaypointIndex();
        if (_targetWaypointIndex < 0)
        {
            Debug.LogError("ReturnToPatrolState cannot find a valid waypoint.", enemy);
            return;
        }

        enemy.SetCurrentWaypoint(_targetWaypointIndex);
    }

    public override void Update(Enemy enemy)
    {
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
