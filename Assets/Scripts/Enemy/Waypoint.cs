using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private float _idleDuration = 2f;
    [SerializeField] private float _targetRotationZ = 0f;

    public float IdleDuration => _idleDuration;
    public Quaternion TargetRotation => Quaternion.Euler(0, 0, _targetRotationZ);

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position, 0.2f);
        Gizmos.DrawLine(transform.position, transform.position + transform.right * 0.5f);
    }
}
