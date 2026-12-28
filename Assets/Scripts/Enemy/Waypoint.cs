using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _idleDuration = 2f;
    [SerializeField] private float _targetRotationZ;

    public float IdleDuration => _idleDuration;
    public Quaternion TargetRotation => Quaternion.Euler(0f, 0f, _targetRotationZ);

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position, 0.18f);
        Gizmos.DrawLine(transform.position, transform.position + transform.right * 0.45f);
    }
}
