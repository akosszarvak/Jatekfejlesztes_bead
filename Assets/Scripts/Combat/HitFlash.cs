using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class HitFlash : MonoBehaviour
{
   [SerializeField] private float flashDuration = 0.15f;
   [SerializeField] private Color flashColor = Color.red;

   private Health health;
   private SpriteRenderer sr;
   private Color ogColor;
   private Coroutine flashRoutine;

   private void Awake()
    {
        health = GetComponent<Health>();
        sr = GetComponentInChildren<SpriteRenderer>();
        if(sr != null)
        {
            ogColor = sr.color;
        }
    }

    private void OnEnable() => health.OnDamaged += HandleDamaged;

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamaged;
          if(sr != null)
        {
            sr.color = ogColor;
        }
    }

    private void HandleDamaged()
    {
        if(sr == null) return;
        if(flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        sr.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        sr.color = ogColor;
        flashRoutine = null;
    }
}
