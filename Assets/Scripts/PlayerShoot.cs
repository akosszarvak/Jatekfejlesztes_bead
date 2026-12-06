using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 0.2f;

    Camera cam;
    private Transform aimTransfom;

    void Awake()
    {
        cam = Camera.main;
        aimTransfom = transform.Find("Rifle");
    }

    // Update is called once per frame
    void Update()
    {

        if( Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }


    void Shoot()
    {
 


  
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearDamping = 0f;
        rb.linearVelocity = firePoint.right * bulletSpeed;

        Destroy(bullet, 2f);
    }
}
