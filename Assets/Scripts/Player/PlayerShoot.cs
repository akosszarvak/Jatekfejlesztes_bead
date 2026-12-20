using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    
    
    [Header("Base Gun Stats")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float bulletSpeed = 12f;
    [SerializeField] private float fireRate = 0.25f;
    [SerializeField] private float bulletLifetime = 2f;


    public event Action OnFired;

    private float nextFireTime;
   

    // Update is called once per frame
    void Update()
    {
    if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
            return;

    bool wantsToShoot = Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame;
    if( wantsToShoot && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }


    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;
         GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        if (bulletObj.TryGetComponent(out Bullet bullet))
            bullet.Init(damage, "Enemy");
       
        if (bulletObj.TryGetComponent(out Rigidbody2D rb)){ 
            rb.gravityScale = 0f;
            rb.linearDamping = 0f;
            rb.linearVelocity = firePoint.right * bulletSpeed;
        }

        Destroy(bulletObj, bulletLifetime);
        OnFired?.Invoke();
    }
}
