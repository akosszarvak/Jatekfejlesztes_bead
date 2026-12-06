using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAim : MonoBehaviour
{

    private Camera cam;
    public SpriteRenderer sprite;
    public int facingDirection = 1;

    private void Awake()
    {
        cam = Camera.main;
    } 
    
    // Update is called once per frame
    void Update()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        float zDistance = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector2 mouseWorld = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDistance));

        Debug.Log("transform.position" + transform.position);

        Vector2 dir = (mouseWorld - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // flips the gun, Rifle and FirePoint flip too 
        transform.localScale = new Vector3(1f, dir.x < 0 ? -1f : 1f, 1f);
        
        Flip();
    }

    private void Flip()
    {
        float mouseX = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()).x;
        facingDirection = mouseX < transform.position.x ? 1 : -1;
        // flipX mirrors the sprite, doesnt touch transform or scale
        sprite.flipX = facingDirection < 0;
    }
}
