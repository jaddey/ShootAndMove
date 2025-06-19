using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ObjectController : MonoBehaviour
{
    [Header("Удар")]
    public float hitForceMultiplier = 30f; // Сила вращения от попадания
    public float pushForce = 2f; // Сила толчка при ударе

    [Header("Gizmos")]
    public Color gizmoColor = Color.cyan;
    public bool alwaysShowGizmo = true;

    private ObjectHitRotation _boxModel;
    private Collider2D _collider;

    void Start()
    {
        _boxModel = GetComponentInChildren<ObjectHitRotation>();
        _collider = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Направление от точки удара к центру объекта
        Vector2 hitDirection = (Vector2)transform.position - collision.contacts[0].point;
        hitDirection.Normalize();

        // Передаем импульс вращения
        _boxModel.AddRotationImpulse(hitDirection, hitForceMultiplier);

        // Толкаем объект
        GetComponent<Rigidbody2D>().AddForce(hitDirection * pushForce, ForceMode2D.Impulse);
    }

    void OnDrawGizmos()
    {
        if (!alwaysShowGizmo) return;
        DrawColliderGizmo();
    }

    void OnDrawGizmosSelected()
    {
        if (alwaysShowGizmo) return;
        DrawColliderGizmo();
    }

    private void DrawColliderGizmo()
    {
        if (_collider == null)
            _collider = GetComponent<Collider2D>();

        if (_collider == null) return;

        Gizmos.color = gizmoColor;

        // Рисуем в зависимости от типа коллайдера
        switch (_collider)
        {
            case BoxCollider2D boxCollider:
                Gizmos.DrawWireCube(
                    transform.position + (Vector3)boxCollider.offset,
                    boxCollider.size
                );
                break;

            case CircleCollider2D circleCollider:
                Gizmos.DrawWireSphere(
                    transform.position + (Vector3)circleCollider.offset,
                    circleCollider.radius
                );
                break;

            case CapsuleCollider2D capsuleCollider:
                // Упрощенная визуализация капсулы
                Vector2 size = capsuleCollider.size;
                Vector3 center = transform.position + (Vector3)capsuleCollider.offset;

                // Рисуем два полукруга и прямоугольник между ними
                float radius = size.x / 2f;
                float height = size.y - size.x;

                // Верхний полукруг
                Gizmos.DrawWireSphere(
                    center + Vector3.up * height / 2f,
                    radius
                );

                // Нижний полукруг
                Gizmos.DrawWireSphere(
                    center - Vector3.up * height / 2f,
                    radius
                );

                // Боковые линии
                Gizmos.DrawLine(
                    center + new Vector3(-radius, height / 2f, 0),
                    center + new Vector3(-radius, -height / 2f, 0)
                );

                Gizmos.DrawLine(
                    center + new Vector3(radius, height / 2f, 0),
                    center + new Vector3(radius, -height / 2f, 0)
                );
                break;
        }
    }
}