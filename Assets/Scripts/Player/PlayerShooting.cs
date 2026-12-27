using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerShooting : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    [Header("Charge Settings")]
    [SerializeField, Min(0f)] private float minBulletSpeed = 10f;
    [SerializeField, Min(0f)] private float maxBulletSpeed = 25f;
    [SerializeField, Min(0f)] private float minRecoilForce = 2f;
    [SerializeField, Min(0f)] private float maxRecoilForce = 8f;
    [SerializeField, Min(0f)] private float propDamage = 25f;
    [SerializeField, Min(0f)] private float propImpactForce = 3f;
    [SerializeField, Min(0.01f)] private float maxChargeTime = 3f;

    [Header("Firing Settings")]
    [SerializeField, Min(0f)] private float fireRate = 0.5f;

    [Header("UI")]
    [SerializeField] private Image chargeBarFill;
    [SerializeField] private Image recoilBarFill;
    [SerializeField, Min(0.01f)] private float recoilDisplayTime = 0.5f;

    private Rigidbody2D _rb;
    private float _nextFireTime;
    private float _chargeStartTime;
    private float _recoilEndTime;
    private bool _isCharging;
    private bool _isRecoilActive;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        if (bulletPrefab == null)
            Debug.LogError("PlayerShooting: Bullet prefab is not assigned.", this);

        if (firePoint == null)
            Debug.LogError("PlayerShooting: Fire point is not assigned.", this);
    }

    private void Update()
    {
        HandleCharging();
        UpdateChargeUI();
        UpdateRecoilUI();
    }

    private void HandleCharging()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= _nextFireTime)
        {
            _isCharging = true;
            _chargeStartTime = Time.time;
        }

        if (Input.GetMouseButtonUp(0) && _isCharging)
        {
            Shoot(GetChargePower());
            _isCharging = false;
            _nextFireTime = Time.time + fireRate;
        }
    }

    private float GetChargePower()
    {
        if (!_isCharging)
            return 0f;

        return Mathf.Clamp01((Time.time - _chargeStartTime) / maxChargeTime);
    }

    private void Shoot(float chargePower)
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        float bulletSpeed = Mathf.Lerp(minBulletSpeed, maxBulletSpeed, chargePower);
        float recoilForce = Mathf.Lerp(minRecoilForce, maxRecoilForce, chargePower);

        Vector2 shotDirection = ((Vector2)firePoint.right).normalized;
        Quaternion bulletRotation = Quaternion.FromToRotation(Vector3.up, shotDirection);
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, bulletRotation);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        ProjectileDamage projectileDamage = bullet.GetComponent<ProjectileDamage>();
        if (projectileDamage == null)
            projectileDamage = bullet.AddComponent<ProjectileDamage>();
        projectileDamage.Initialize(propDamage, propImpactForce);

        if (bulletRb == null)
        {
            Debug.LogError("PlayerShooting: The bullet prefab requires a Rigidbody2D.", bullet);
            Destroy(bullet);
            return;
        }

        bulletRb.velocity = shotDirection * bulletSpeed;
        CombatVfx.MuzzleFlash(firePoint.position, shotDirection, chargePower);
        GameAudio.PlayShot(firePoint.position, chargePower);
        _rb.AddForce(-shotDirection * recoilForce, ForceMode2D.Impulse);

        _isRecoilActive = true;
        _recoilEndTime = Time.time + recoilDisplayTime;
    }

    private void UpdateChargeUI()
    {
        if (chargeBarFill != null)
            chargeBarFill.fillAmount = _isCharging ? GetChargePower() : 0f;
    }

    private void UpdateRecoilUI()
    {
        if (recoilBarFill == null)
            return;

        Transform recoilBarParent = recoilBarFill.transform.parent;
        bool shouldShowRecoil = _isRecoilActive && Time.time <= _recoilEndTime;

        if (recoilBarParent != null)
            recoilBarParent.gameObject.SetActive(shouldShowRecoil);

        if (shouldShowRecoil)
        {
            float remainingTime = _recoilEndTime - Time.time;
            recoilBarFill.fillAmount = Mathf.Clamp01(remainingTime / recoilDisplayTime);
        }
        else
        {
            _isRecoilActive = false;
            recoilBarFill.fillAmount = 0f;
        }
    }
}
