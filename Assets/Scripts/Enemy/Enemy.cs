using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb;


    public int maxHealth = 2;
    private int currentHealth;
    private SpriteRenderer spriteRenderer;
    private Color ogColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        currentHealth = maxHealth;
        ogColor = spriteRenderer.color;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if(currentHealth <= 0)
        {
             StartCoroutine(Die());
        } else
        {
            StartCoroutine(FlashRed());
        }
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = ogColor;
    }

    private IEnumerator Die()
    {
        Collider2D col = GetComponent<Collider2D>();
        if(col != null) col.enabled = false;
        yield return StartCoroutine(FlashRed());
        Destroy(gameObject);
    }
}
