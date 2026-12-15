using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    // auto grab from children
    protected Animator anim;

    public float range = 1f;
    public float cooldown;
    public float debugAttackDuration = 0.5f;
    public bool isAttacking;
    private float timer;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void TryAttack(Transform player)
    {
        timer -= Time.deltaTime;
        if(timer > 0)
        {
            return;
        }
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > range)
        {
            return;
        }
        isAttacking = true;
        Execute(player);
        Invoke(nameof(AttackFinished), debugAttackDuration);
        timer = cooldown;
    }

    protected virtual void Execute(Transform player)
    {
        
    }

    public void AttackFinished()
    {
        isAttacking = false;
    }
}
