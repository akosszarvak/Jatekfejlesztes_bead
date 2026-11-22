using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 0.2f;

    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {

        AimFirePoint();
        if( Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Shoot();
        }
    }
    void AimFirePoint()
    {
         Vector2 screenPos = Mouse.current.position.ReadValue();

        float zDistance = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector2 mouseWorld = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDistance));

        Vector2 dir = (mouseWorld - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0f, 0f, angle);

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
