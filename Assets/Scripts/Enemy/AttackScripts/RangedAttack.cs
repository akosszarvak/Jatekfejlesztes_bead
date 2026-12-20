using UnityEngine;

public class RangedAttack : EnemyAttack
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private int damage = 1;
    [SerializeField] private float bulletSpeed = 8f;
    [SerializeField] private float bulletLifetime = 3f;

    private EnemyVisuals visuals;

    private void Awake() => visuals = GetComponent<EnemyVisuals>();

    protected override void Execute(Transform player)
    {
        if (bulletPrefab == null) return;
        visuals?.PlayAttack();

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        Vector2 dir = ((Vector2)player.position - (Vector2)spawnPos).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.Euler(0f, 0f, angle));

        if (bulletObj.TryGetComponent(out Bullet bullet))
            bullet.Init(damage, "Player");

        if (bulletObj.TryGetComponent(out Rigidbody2D rb))
        {
            rb.gravityScale = 0f;
            rb.linearDamping = 0f;
            rb.linearVelocity = dir * bulletSpeed;
        }

        Destroy(bulletObj, bulletLifetime);
    }
}