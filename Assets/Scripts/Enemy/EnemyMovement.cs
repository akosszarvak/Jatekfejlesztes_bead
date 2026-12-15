using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    protected Rigidbody2D rb;
    public float speed;
    // public SpriteRenderer sprite;
    public Animator anim;

    private int facingDirection = 1;

    void Start()
    {

        if (rb == null)
        {
        rb = GetComponent<Rigidbody2D>();    
        }
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>(); 
        }
    }

    public virtual void Move(Transform target, bool isAttacking)
    {
        if (isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
            UpdateMovementAnimator(Vector2.zero);
        }
    }


    protected void UpdateMovementAnimator(Vector2 velocity)
    {
        if (anim == null)
        {
            return;
        }
        anim.SetFloat("horizontal", Mathf.Abs(velocity.x));
        anim.SetFloat("vertical", Mathf.Abs(velocity.y));
    }

    protected void CheckFlip(float direction)
    {
       if(direction > 0.01f && facingDirection < 0)
        {
            Flip();
        }
        else if (direction < -0.01f && facingDirection > 0)
        {
            Flip();
        }
    }

    private void Flip()
    {
        facingDirection *= -1;
        Vector2 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * facingDirection;
        transform.localScale = scale;
    }
}
