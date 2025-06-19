using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerShooting : MonoBehaviour
{
    [Header("Снаряд")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Настройки заряда")]
    public float minBulletSpeed = 10f;    // Минимальная скорость пули
    public float maxBulletSpeed = 25f;    // Максимальная скорость (при полном заряде)
    public float minRecoilForce = 2f;     // Минимальная отдача
    public float maxRecoilForce = 8f;     // Максимальная отдача
    public float maxChargeTime = 3f;      // Время полного заряда (сек)

    [Header("Настройки стрельбы")]
    public float fireRate = 0.5f;         // Задержка между выстрелами

    [Header("UI")]
    public Image chargeBarFill; // Ссылка на Image для заполнения

    [Header("Recoil UI")]
    public Image recoilBarFill;       // Ссылка на Fill для отдачи
    public float recoilDisplayTime = 0.5f; // Время показа полосы после выстрела

    private float _recoilEndTime;     // Время скрытия полосы
    private bool _isRecoilActive;     // Флаг активности отдачи

    private float _nextFireTime;
    private Rigidbody2D _rb;
    private float _chargeStartTime;       // Время начала заряда
    private bool _isCharging;             // Флаг процесса заряда

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        HandleCharging();
        UpdateChargeUI();
        UpdateRecoilUI(); // Обновляем UI отдачи
    }

    void UpdateRecoilUI()
    {
        if (recoilBarFill == null) return;

        // Показываем/скрываем полосу
        bool shouldShowRecoil = _isRecoilActive && Time.time <= _recoilEndTime;
        recoilBarFill.transform.parent.gameObject.SetActive(shouldShowRecoil);

        // Если отдача активна — обновляем Fill
        if (shouldShowRecoil)
        {
            float recoilPower = Mathf.Clamp01((_recoilEndTime - Time.time) / recoilDisplayTime);
            recoilBarFill.fillAmount = recoilPower;
        }
        else
        {
            _isRecoilActive = false;
        }
    }

    void UpdateChargeUI()
    {
        if (chargeBarFill == null) return;

        float chargePower = _isCharging ? GetChargePower() : 0f;
        chargeBarFill.fillAmount = chargePower; // Заполняем шкалу
    }

    void HandleCharging()
    {
        // Начало заряда при нажатии ЛКМ
        if (Input.GetMouseButtonDown(0) && Time.time >= _nextFireTime)
        {
            _isCharging = true;
            _chargeStartTime = Time.time;
        }

        // Отпускание кнопки -> выстрел
        if (Input.GetMouseButtonUp(0) && _isCharging)
        {
            Shoot(GetChargePower());
            _isCharging = false;
            _nextFireTime = Time.time + fireRate;
        }
    }

    // Расчет силы заряда (0-1)
    float GetChargePower()
    {
        if (!_isCharging) return 0f;

        float chargeTime = Time.time - _chargeStartTime;
        float chargePower = Mathf.Clamp01(chargeTime / maxChargeTime);

        // Визуальная индикация заряда (можно заменить на UI)
        Debug.Log($"Заряд: {chargePower * 100}%");
        return chargePower;
    }

    void Shoot(float chargePower)
    {
        // Рассчитываем силу выстрела по уровню заряда
        float currentBulletSpeed = Mathf.Lerp(minBulletSpeed, maxBulletSpeed, chargePower);
        float currentRecoilForce = Mathf.Lerp(minRecoilForce, maxRecoilForce, chargePower);

        // Создаем пулю
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        bulletRb.velocity = firePoint.right * currentBulletSpeed;

        // Отдача
        _rb.AddForce(-firePoint.right * currentRecoilForce, ForceMode2D.Impulse);

        // Эффекты (добавь по необходимости)
        Debug.Log($"Выстрел! Сила: {currentBulletSpeed}, Отдача: {currentRecoilForce}");

        // Активируем отдачу
        _isRecoilActive = true;
        _recoilEndTime = Time.time + recoilDisplayTime;
    }
}