using UnityEngine;

public class PatrolMovement : EnemyMovement
{
    public Transform[] patrolPoints;
    public int currentPoint;

   public override void Move(Transform target, bool isAttacking)
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            rb.linearVelocity = Vector2.zero;
            UpdateMovementAnimator(Vector2.zero);
            return;
        }

        base.Move(target, isAttacking);
        if (isAttacking)
        {
           return;
        }

        Vector2 direction = (patrolPoints[currentPoint].position - transform.position).normalized;
        Vector2 velocity = direction * speed;
        rb.linearVelocity = velocity;

        UpdateMovementAnimator(velocity);
        CheckFlip(direction.x);

        ChangePatrolPoint();
    }

    private void ChangePatrolPoint()
    {
        if(Vector2.Distance(transform.position, patrolPoints[currentPoint].position) < 0.1f)
        {
            
            currentPoint++;
            
            if(currentPoint >= patrolPoints.Length)
            {
                currentPoint = 0;
            }
        }
    }
}
