using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField]
    private int maxHealth = 5;
    public int CurrentHealth {get; private set;} 
    public int MaxHealth => maxHealth;   

    public event Action<int, int> OnHealthChanged;
    public event Action OnDamaged;
    public event Action OnDied;

    private void Awake() => CurrentHealth = maxHealth;



    public virtual void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        OnDamaged?.Invoke();
        if(CurrentHealth == 0) OnDied?.Invoke();
    }
    //    public void ChangeHealth(int amount)
    // {
    //     currentHealth += amount;
    //     if(currentHealth <= 0)
    //     {
    //         gameObject.SetActive(false);
    //     }
  
    // }
 
}
