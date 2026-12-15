using UnityEngine;

public class Health : MonoBehaviour
{
   public int currentHealth;    
    public int maxHealth;


    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }


    public virtual void TakeDamage(int amount)
    {
        currentHealth -= amount;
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
