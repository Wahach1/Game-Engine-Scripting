using UnityEngine;
using System.Collections;



public class GunFire : MonoBehaviour
{
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 25f;
    public float projectileLifetime = 10f;

    [Header("Ammo Settings")]
    public int magazineSize = 50;
    public int currentAmmo;
    public float fireRate = 10f; // Shots per second
    public float reloadTime = 2f;

    private float nextFireTime = 0f;
    private bool isReloading = false;

    void Start()
    {
        // Start with a full magazine
        currentAmmo = magazineSize;
    }

    void Update()
    {
        // Don't fire or reload again while already reloading
        if (isReloading)
            return;

        // Press R to reload if the magazine isn't full
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize)
        {
            StartCoroutine(Reload());
            return;
        }

        // Hold left mouse button for automatic fire
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            if (currentAmmo > 0)
            {
                FireProjectile();
                nextFireTime = Time.time + 1f / fireRate;
            }
            else
            {
                // Automatically begin reloading when empty
                StartCoroutine(Reload());
            }
        }
    }

    void FireProjectile()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("Projectile Prefab or Fire Point is not assigned!");
            return;
        }

        // Spawn the projectile at the gun's fire point
        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );

        // Give the projectile forward velocity
        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.velocity = firePoint.forward * projectileSpeed;
        }

        // Destroy the projectile after its lifetime
        Destroy(projectile, projectileLifetime);

        // Use one round of ammunition
        currentAmmo--;

        Debug.Log("Ammo: " + currentAmmo + " / " + magazineSize);
    }

    IEnumerator Reload()
    {
        isReloading = true;
        Debug.Log("Reloading...");

        // Wait for the reload duration
        yield return new WaitForSeconds(reloadTime);

        // Refill the magazine
        currentAmmo = magazineSize;
        isReloading = false;

        Debug.Log("Reload complete! Ammo: " + currentAmmo);
    }
}
