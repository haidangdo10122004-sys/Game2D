using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunRotate : MonoBehaviour
{
    public Camera cam;
    public Transform firePos;
    public BulletPool bulletPool;
    public float shotDelay = 0.5f;
    private float nextShot;
    private Player player;

    public int maxAmmo = 20;
    public int currentAmmo;

    bool isReloading = false;
    public float reloadTime = 2f;

    public event Action <int, int> OnAmmoChanged;
    public BulletUI ammoUI;
    private void Awake()
    {
        currentAmmo = maxAmmo;
    }
    private void Start()
    {
        player = GetComponentInParent<Player>();
        if (ammoUI != null)
        {
            OnAmmoChanged += ammoUI.UpdateAmmo;

            // cập nhật lần đầu
            ammoUI.UpdateAmmo(currentAmmo, maxAmmo);
        }
    }
    void Update()
    {
        TryReload();
        RotateGun();
        Shoot();
    }

    void RotateGun()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;

        Vector2 direction = worldPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (angle > -90 &&  angle < 90)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, -1, 1);
        }
    }

    void Shoot()
    {
        // Không bắn nếu đang reload
        if (isReloading)
            return;
        if (Mouse.current.leftButton.wasPressedThisFrame && currentAmmo > 0 && Time.time > nextShot)
        {
            if (bulletPool == null)
            {
                Debug.LogError("Thiếu BulletPool reference");
                return;
            }
            if (firePos == null)
            {
                Debug.LogError("Thiếu firePos");
                return;
            }
            if (player == null)
            {
                Debug.LogError("player bị null");
                return;
            }
            nextShot = Time.time + shotDelay;

            GameObject bullet = bulletPool.GetBullet();
            bullet.transform.position = firePos.position;
            bullet.transform.rotation = firePos.rotation;

            currentAmmo--;

            PlayerBullet bulletScript = bullet.GetComponent<PlayerBullet>();

            if (bulletScript != null)
            {
                bulletScript.SetDamage(player.damage);
            }
            else
            {
                Debug.LogError("Bullet thiếu PlayerBullet script");
            }

            OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
        }
    }

    void TryReload()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame && currentAmmo < maxAmmo && !isReloading && Time.time > reloadTime)
        {
            StartCoroutine(ReloadCoroutine());
        }
    }

    IEnumerator ReloadCoroutine()
    {
        isReloading = true;

        Debug.Log("Reloading...");

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);

        isReloading = false;

        Debug.Log("Reloaded!");
    }
}