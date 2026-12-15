using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public EnemyMovement movement;
    public EnemyAttack attack;
    public Transform player;

    public void Awake()
    {
        if(movement == null)
        {
            movement = GetComponent<EnemyMovement>();
        }
        
        if(attack == null)
        {
            attack = GetComponent<EnemyAttack>();
        }

        // fallback if player is not assigned to enemy prefab
        if(player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if(playerObj != null)
            {
                player = playerObj.transform;
            }
        }
        
    }


    private void Update()
    {
        attack.TryAttack(player);
    }

    private void FixedUpdate()
    {
        if (movement != null && player != null)
        {
            bool isAttacking = attack != null && attack.isAttacking;
            movement.Move(player, isAttacking);
        }
    }
}
