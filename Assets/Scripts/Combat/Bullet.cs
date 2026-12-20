using UnityEngine;

public class Bullet : MonoBehaviour
{
   [SerializeField] private int bulletDamage = 1;
   [SerializeField] private string targetTag = "Enemy";

    public void Init(int damage, string targetTag)
    {
        this.bulletDamage = damage;
        this.targetTag = targetTag;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //TODO: add Tag wall
        // if (collision.CompareTag("Wall"))
        // {
        //     Destroy(gameObject);
        //     return;
        // }
        if(!string.IsNullOrEmpty(targetTag) && !collision.CompareTag(targetTag)) return;

        if(collision.TryGetComponent(out Health health))
        {
            health.TakeDamage(bulletDamage);
             Destroy(gameObject);
        }
    }
}
