using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Range(0, 1)]
    public float rotationDelay = 0.5f; // 0 = мгновенно, 1 = очень медленно
    public float speed = -1;

    private Vector2 _mousePosition;
    private float _targetAngle;
    private float _currentAngle;
    private float _rotationVelocity; // Для плавности
    

    void Update()
    {
        // Получаем позицию мыши в мировых координатах
        _mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // Вычисляем целевой угол (от персонажа к мыши)
        Vector2 direction = _mousePosition - (Vector2)transform.position;
        _targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Плавное изменение угла с задержкой
        _currentAngle = Mathf.SmoothDampAngle(
            _currentAngle,
            _targetAngle,
            ref _rotationVelocity,
            rotationDelay
        );

        // Применяем поворот
        transform.rotation = Quaternion.Euler(0, 0, _currentAngle);
        HandleWASDMovement();
    }


    void HandleWASDMovement()
    {
        Vector2 moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        if (moveInput != Vector2.zero)
        {
            // Движение относительно текущего поворота
            Vector3 moveDirection = transform.right * moveInput.x + transform.up * moveInput.y;
            transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
        }
    }
}
