using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float rotationDelay = 0.5f;

    [Header("Movement Settings")]
    [SerializeField, Min(0f)] private float speed = 5f;

    private Camera _mainCamera;
    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private float _targetAngle;
    private float _currentAngle;
    private float _rotationVelocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _mainCamera = Camera.main;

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

        if (direction.sqrMagnitude > Mathf.Epsilon)
        {
            _targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            _currentAngle = Mathf.SmoothDampAngle(
                _currentAngle,
                _targetAngle,
                ref _rotationVelocity,
                rotationDelay
            );
            transform.rotation = Quaternion.Euler(0f, 0f, _currentAngle);
        }

        _moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;
    }

    private void FixedUpdate()
    {
        if (_rb == null || _moveInput == Vector2.zero)
            return;

        Vector2 moveDirection = (Vector2)(transform.right * _moveInput.x + transform.up * _moveInput.y);
        _rb.MovePosition(_rb.position + moveDirection * speed * Time.fixedDeltaTime);
    }

    private void OnDisable()
    {
        _moveInput = Vector2.zero;
    }
}
