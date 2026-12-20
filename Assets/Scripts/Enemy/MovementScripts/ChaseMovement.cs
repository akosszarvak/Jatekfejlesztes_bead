using UnityEngine;

public class ChaseMovement : EnemyMovement
{

    [SerializeField] private float retreatDuration = 1.75f;
    [SerializeField] private float safeDistance = 5f;
    [SerializeField] private float retreatSpeedMultiplier = 1.2f;

    private float retreatTimer;
    private Vector2 retreatDirection;

    public void TriggerRetreat(Transform target)
    {
        retreatTimer = retreatDuration;
        retreatDirection = ((Vector2)transform.position - (Vector2)target.position).normalized;
    }
    public override void Move(Transform target, bool isAttacking)
    {
        base.Move(target, isAttacking);
        if (isAttacking)
        {
            return;
        }

       
        
         if (retreatTimer > 0f)
        {
            retreatTimer -= Time.fixedDeltaTime;
            float dist = Vector2.Distance(transform.position, target.position);

            if (dist >= safeDistance)
            {
                retreatTimer = 0f;
                return;
            }

            Vector2 retreatVelocity = retreatDirection * (speed * retreatSpeedMultiplier);
            rb.linearVelocity = retreatVelocity;
            UpdateMovementAnimator(retreatVelocity);
            CheckFlip(retreatVelocity.x);
            return;
        }
        
        Vector2 direction =  ((Vector2)target.position - (Vector2)transform.position).normalized;
        Vector2 velocity = direction * speed;
        rb.linearVelocity = velocity;
        UpdateMovementAnimator(velocity);
        CheckFlip(direction.x);
    }
 
}
