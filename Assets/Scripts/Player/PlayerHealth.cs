using TMPro;
using UnityEngine;

public class PlayerHealth : Health
{


   public TMP_Text healthText;
   public Animator healthTextAnim;

    private void Start()
    {
        base.Start();
        healthText.text = "HP: " + currentHealth + " / " + maxHealth;
    }
   public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        healthTextAnim.Play("TextUpdate");
        healthText.text = "HP: " + currentHealth + " / " + maxHealth;
        if(currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
  
    }
}
