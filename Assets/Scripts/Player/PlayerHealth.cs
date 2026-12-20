using TMPro;
using UnityEngine;

// This file cold be moved into Player for simplicity as it's small, but keeping it seperate for now
[RequireComponent(typeof(Health))]
public class PlayerHealth : MonoBehaviour
{
    private Health health;

//    public TMP_Text healthText;
//    public Animator healthTextAnim;

//     private void Start()
//     {
//         base.Start();
//         healthText.text = "HP: " + currentHealth + " / " + maxHealth;
//     }
    private void Awake() => health = GetComponent<Health>();
    private void OnEnable() => health.OnDied += HandleDied;
    private void OnDisable() => health.OnDied -= HandleDied;

    private void HandleDied()
    {
        gameObject.SetActive(false);
        GameManager.Instance.TriggerGameOver();
    }
}
