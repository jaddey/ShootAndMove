using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Снаряд")]
    public GameObject bulletPrefab; // Префаб пули (2D или 3D объект с Rigidbody2D)
    public Transform firePoint;    // Точка выстрела (пустой GameObject на дуле пистолета)

    [Header("Настройки")]
    public float bulletSpeed = 15f; // Скорость пули
    public float recoilForce = 3f;  // Сила отдачи
    public float fireRate = 0.5f;   // Задержка между выстрелами (сек)

    private float _nextFireTime;    // Время следующего выстрела
    private Rigidbody2D _rb;       // Ссылка на Rigidbody2D игрока

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Стрельба по ЛКМ с ограничением по fireRate
        if (Input.GetMouseButton(0) && Time.time >= _nextFireTime)
        {
            Shoot();
            _nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // Создаем пулю
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        // Запускаем пулю вперед
        bulletRb.velocity = firePoint.right * bulletSpeed;

        // Отдача: толкаем игрока назад
        _rb.AddForce(-firePoint.right * recoilForce, ForceMode2D.Impulse);

        // Опционально: экранный шейк или эффекты
        Debug.Log("Бах!");
    }
}
