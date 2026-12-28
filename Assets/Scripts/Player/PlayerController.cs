using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float rotationDelay = 0.5f;

    private Camera _mainCamera;
    private float _targetAngle;
    private float _currentAngle;
    private float _rotationVelocity;

    private void Awake()
    {
        _mainCamera = Camera.main;
        _currentAngle = transform.eulerAngles.z;

        if (_mainCamera == null)
        {
            Debug.LogError("PlayerController requires a camera tagged MainCamera.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (_mainCamera == null)
            return;

        Vector2 mousePosition = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePosition - (Vector2)transform.position;

        if (direction.sqrMagnitude <= Mathf.Epsilon)
            return;

        _targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _currentAngle = Mathf.SmoothDampAngle(
            _currentAngle,
            _targetAngle,
            ref _rotationVelocity,
            rotationDelay
        );
        transform.rotation = Quaternion.Euler(0f, 0f, _currentAngle);
    }
}
