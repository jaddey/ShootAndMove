using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRotationController : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Range(0, 1)]
    public float rotationDelay = 0.5f; // 0 = мгновенно, 1 = очень медленно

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
    }
}
