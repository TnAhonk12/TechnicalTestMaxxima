using UnityEngine;

public class VehicleShoot : MonoBehaviour
{
    public Transform firePoint; // posisi spawn projectile
    public GameObject projectilePrefab;
    public float fireRate = 1f; // peluru per detik
    public float aimRange = 50f;
    public LayerMask targetMask; // layer/target yang boleh ditembak (mis. Vehicles)
    public bool autoAim = false; // kalau mau auto target nearest
    public float projectileDamage = 25f;

    float cooldown;

    void Update()
    {
        cooldown -= Time.deltaTime;


        // Manual tembak (mis: tekan mouse)
        if (Input.GetButtonDown("Fire1"))
        {
            TryFire(null); // target null => fire forward
        }

    }

    public void AimAt(Vector3 worldPos)
    {
        Vector3 dir = worldPos - firePoint.position;
        if (dir.sqrMagnitude > 0.001f)
        {
            firePoint.forward = dir.normalized;
        }
    }

    void TryFire(GameObject forcedTarget)
    {
        if (cooldown > 0) return;
        Fire(forcedTarget);
        cooldown = 1f / fireRate;
    }

    void Fire(GameObject forcedTarget)
    {
        if (projectilePrefab == null || firePoint == null) return;

        // instantiate projectile
        GameObject p = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        var proj = p.GetComponent<Projectile>();
        if (proj != null)
        {
            proj.owner = gameObject;
            proj.damage = projectileDamage;
        }

        // kalau mau suara / muzzle flash, tambahkan di sini
    }
}
