using UnityEngine;

public class MeleeAttack : EnemyAttack
{

    [SerializeField] private int damage = 1;
    [SerializeField] private float knockbackPower = 5f;
    [SerializeField] private float knockbackDuration = 0.15f;
    private EnemyVisuals visuals;

    private void Awake() => visuals = GetComponent<EnemyVisuals>();
    // only runs when within range
    protected override void Execute(Transform player)
    {
        //play anim here
        visuals?.PlayAttack();

        if (player.TryGetComponent(out Health health))
            health.TakeDamage(damage);

        if (knockbackPower > 0f && player.TryGetComponent(out Player p))
            p.Knockback(transform, knockbackPower, knockbackDuration);
    
        if (TryGetComponent(out ChaseMovement chase))
            chase.TriggerRetreat(player);
    }
}
