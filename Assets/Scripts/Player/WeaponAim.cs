using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAim : MonoBehaviour
{

    public SpriteRenderer sprite;
    public int facingDirection = 1;

    private Camera cam;
    private void Awake()
    {
        cam = Camera.main;
    } 
    
    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
        if (cam == null) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        float zDistance = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector2 mouseWorld = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDistance));


        Vector2 dir = (mouseWorld - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // flips the gun, Rifle and FirePoint flip too 
        transform.localScale = new Vector3(1f, dir.x < 0 ? -1f : 1f, 1f);
        
        Flip(mouseWorld.x);
    }

    private void Flip(float mouseX)
    {
        facingDirection = mouseX < transform.position.x ? 1 : -1;
        // flipX mirrors the sprite, doesnt touch transform or scale
        if (sprite != null)
        {
        sprite.flipX = facingDirection < 0;
        }
    }
}
