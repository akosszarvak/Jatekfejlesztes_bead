using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public int facingDirection = 1;
    private Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer sprite;
    private Vector2 direction;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
       PlayerMovement();

 
       anim.SetFloat("horizontal", Mathf.Abs(direction.x));
       anim.SetFloat("vertical", Mathf.Abs(direction.y));

       if(rb != null)
        {
            rb.linearVelocity = direction * speed;
        } else
        {
            transform.position += (Vector3)direction *speed * Time.deltaTime;
        }
    }

    void PlayerMovement()
    {
        float h = 0f;
        float v = 0f;

        if (Keyboard.current.aKey.isPressed) h = -1f;
        if (Keyboard.current.dKey.isPressed) h = 1f;
        if (Keyboard.current.wKey.isPressed) v = 1f;
        if (Keyboard.current.sKey.isPressed) v = -1f;


        if (h != 0 || v != 0)
        {
            direction = new Vector2(h, v).normalized;
        } else
        {
            direction = Vector2.zero;
        }
    }
}
