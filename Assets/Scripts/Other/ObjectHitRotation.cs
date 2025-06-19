using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectHitRotation : MonoBehaviour
{
    [Header("Настройки вращения")]
    public float rotationDecay = 0.5f;
    public float maxAngularSpeed = 100f;
    public Vector3 centerOfMassOffset = Vector3.zero; // Смещение центра масс

    private Vector3 _angularVelocity;
    private Rigidbody _rb; // Для 3D физики
    private Rigidbody2D _rb2D; // Для 2D физики
    private bool _use3DPhysics;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb2D = GetComponent<Rigidbody2D>();
        _use3DPhysics = (_rb != null);

        // Устанавливаем центр масс
        if (_use3DPhysics)
        {
            _rb.centerOfMass = centerOfMassOffset;
        }
        else if (_rb2D != null)
        {
            _rb2D.centerOfMass = centerOfMassOffset;
        }
    }

    void Update()
    {
        if (_angularVelocity.magnitude > 0.1f)
        {
            // Вращение вокруг центра масс
            transform.RotateAround(
                transform.TransformPoint(centerOfMassOffset),
                _angularVelocity.normalized,
                _angularVelocity.magnitude * Time.deltaTime
            );

            // Плавное уменьшение скорости
            _angularVelocity *= (1 - rotationDecay * Time.deltaTime);
        }
    }

    public void AddRotationImpulse(Vector2 hitDirection, float force)
    {
        Vector3 worldHitDir = new Vector3(
            hitDirection.x,
            hitDirection.y,
            Random.Range(-1f, 1f)
        ).normalized;

        // Учитываем центр масс при расчете момента силы
        Vector3 hitPoint = transform.TransformPoint(centerOfMassOffset);
        Vector3 torque = Vector3.Cross(worldHitDir, hitPoint - transform.position) * force;

        _angularVelocity += torque;

        if (_angularVelocity.magnitude > maxAngularSpeed)
        {
            _angularVelocity = _angularVelocity.normalized * maxAngularSpeed;
        }
    }

    // Визуализация центра масс в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.TransformPoint(centerOfMassOffset), 0.1f);
    }
}