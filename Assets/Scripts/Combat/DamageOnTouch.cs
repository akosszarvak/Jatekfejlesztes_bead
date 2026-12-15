using UnityEngine;

public class DamageOnTouch : MonoBehaviour
{
    public int damage;
    public float knockbackPower;
    public float knockbackDuration;

    void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();
        if(health != null)
        {
            health.TakeDamage(damage);
        }
    
        Player player = collision.GetComponent<Player>();
        if(player != null)
        {
            player.Knockback(transform, knockbackPower, knockbackDuration);
        }


    }
}
