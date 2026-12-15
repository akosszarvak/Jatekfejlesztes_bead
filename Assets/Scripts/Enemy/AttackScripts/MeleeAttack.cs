using UnityEngine;

public class MeleeAttack : EnemyAttack
{
    protected override void Execute(Transform player)
    {
        //play anim here
        anim.SetTrigger("attack");

        Debug.Log("CHARGE");
    }
}
