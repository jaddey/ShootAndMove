using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ObjectController : MonoBehaviour
{
    [Header("Impact")]
    [SerializeField, Min(0f)] private float hitForceMultiplier = 30f;
    [SerializeField, Min(0f)] private float pushForce = 2f;

    [Header("Gizmos")]
    [SerializeField] private Color gizmoColor = Color.cyan;
    [SerializeField] private bool alwaysShowGizmo = true;

    private ObjectHitRotation _boxModel;
    private Collider2D _collider;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _boxModel = GetComponentInChildren<ObjectHitRotation>();
        _collider = GetComponent<Collider2D>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contactCount == 0)
            return;

        Vector2 hitDirection = (Vector2)transform.position - collision.GetContact(0).point;
        if (hitDirection.sqrMagnitude <= Mathf.Epsilon)
            return;

        hitDirection.Normalize();

        if (_boxModel != null)
            _boxModel.AddRotationImpulse(hitDirection, hitForceMultiplier);

        _rb.AddForce(hitDirection * pushForce, ForceMode2D.Impulse);
    }

    private void OnDrawGizmos()
    {
        if (alwaysShowGizmo)
            DrawColliderGizmo();
    }

    private void OnDrawGizmosSelected()
    {
        if (!alwaysShowGizmo)
            DrawColliderGizmo();
    }

    private void DrawColliderGizmo()
    {
        if (_collider == null)
            _collider = GetComponent<Collider2D>();

        if (_collider == null)
            return;

        Gizmos.color = gizmoColor;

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
                DrawCapsuleGizmo(capsuleCollider);
                break;
        }
    }

    private void DrawCapsuleGizmo(CapsuleCollider2D capsuleCollider)
    {
        Vector2 size = capsuleCollider.size;
        Vector3 center = transform.position + (Vector3)capsuleCollider.offset;
        float radius = size.x / 2f;
        float halfStraightHeight = Mathf.Max(0f, size.y - size.x) / 2f;

        Gizmos.DrawWireSphere(center + Vector3.up * halfStraightHeight, radius);
        Gizmos.DrawWireSphere(center - Vector3.up * halfStraightHeight, radius);
        Gizmos.DrawLine(
            center + Vector3.left * radius + Vector3.up * halfStraightHeight,
            center + Vector3.left * radius - Vector3.up * halfStraightHeight
        );
        Gizmos.DrawLine(
            center + Vector3.right * radius + Vector3.up * halfStraightHeight,
            center + Vector3.right * radius - Vector3.up * halfStraightHeight
        );
    }
}
