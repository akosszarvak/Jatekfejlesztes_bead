using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private string targetTag = "Player";
    [SerializeField] private float knockbackPower = 0f;
    [SerializeField] private float knockbackDuration = 0.2f;

    private void OnTriggerEnter2D(Collider2D other) => TryDealDamage(other.gameObject);
    private void OnCollisionEnter2D(Collision2D collision) => TryDealDamage(collision.gameObject);

    private void TryDealDamage(GameObject target)
    {
        if(!string.IsNullOrEmpty(targetTag) && !target.CompareTag(targetTag)) return;

        if(target.TryGetComponent(out Health health))
        {   health.TakeDamage(damage);  }

        if (knockbackPower > 0f && target.TryGetComponent(out Player player))
            player.Knockback(transform, knockbackPower, knockbackDuration);
    }
}
