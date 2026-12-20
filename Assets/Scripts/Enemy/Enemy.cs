using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class Enemy : MonoBehaviour
{
    private Health health;
    
    // gets a centralized Health component with all it's method and properties
    private void Awake() => health = GetComponent<Health>();
    private void OnEnable() => health.OnDied += HandleDied;
    private void OnDisable() => health.OnDied += HandleDied;

    private void HandleDied()
    {
        Collider2D col = GetComponent<Collider2D>();
        if(col != null) col.enabled = false;

        EnemyController controller = GetComponent<EnemyController>();
        if(controller != null) controller.enabled = false;

        // the final flash still plays, magic number, TODO: centralize
        Destroy(gameObject, 0.15f);
    }


  
}
