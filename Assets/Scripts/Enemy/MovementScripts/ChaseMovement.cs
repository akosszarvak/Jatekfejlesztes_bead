using UnityEngine;

public class ChaseMovement : EnemyMovement
{
    public override void Move(Transform target)
    {
        Vector2 direction = (target.position - transform.position).normalized;
        Vector2 velocity = direction * speed;
        rb.linearVelocity = velocity;
        UpdateMovementAnimator(velocity);
        CheckFlip(direction.x);
    }

 
}
