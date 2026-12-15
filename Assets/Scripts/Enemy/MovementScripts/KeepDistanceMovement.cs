using UnityEngine;

public class KeepDistanceMovement : EnemyMovement
{
    public float retreatDistance = 4f;
    public float safeDistance = 6f;
    public float retreatSpeedMultiplier = 1.5f;

    private bool retreating;

    public override void Move(Transform target, bool isAttacking)
    {
        base.Move(target, isAttacking);
        if (isAttacking)
        {
            return;
        }
        Vector2 directionToPlayer = target.position - transform.position;
        float distance = Vector2.Distance(transform.position, target.position);

   


        if(!retreating && distance < retreatDistance)
        {
            retreating = true;
        }
        if(retreating &&  distance > safeDistance)
        {
            retreating = false;
        }

        if (retreating)
        {
            CheckFlip(-directionToPlayer.x);
            Vector2 retreatDirection = -directionToPlayer.normalized;
            rb.linearVelocity = retreatDirection * (speed * retreatSpeedMultiplier);

        } else
        {
            CheckFlip(-directionToPlayer.x);
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!retreating)
        {
            return;
        }     
        if(collision.gameObject.CompareTag("Wall"))
        {
            retreating = false;
            rb.linearVelocity = Vector2.zero;
        }
    }
}
