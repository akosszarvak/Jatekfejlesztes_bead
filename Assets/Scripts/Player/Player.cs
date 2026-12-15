using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class Player : MonoBehaviour
{
    public float speed = 5f;
    public int facingDirection = 1;
    public SpriteRenderer sprite;

    private Rigidbody2D rb;
    public Animator anim;
    private Vector2 direction;

    private bool canMove = true;
    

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

 
    }

    void FixedUpdate()
    {
        if(rb != null && canMove)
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

    public void Knockback(Transform origin, float knockbackPower, float knockbackDuration)
    {
        StartCoroutine(KnockBackRoutine(origin, knockbackPower, knockbackDuration));
    }

    IEnumerator KnockBackRoutine(Transform origin, float knockbackPower, float knockbackDuration)
    {
        disableMovement();

        // calculate knocback direction
        Vector2 direction = (transform.position - origin.position).normalized;
        rb.linearVelocity = direction * knockbackPower;

        yield return new WaitForSeconds(knockbackDuration);
        rb.linearVelocity = Vector2.zero;
        enableMovement();
    }

    void disableMovement()
    {
        canMove = false;
    }

    void enableMovement()
    {
        canMove = true;
    }
}
