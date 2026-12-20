using System.Collections;
using UnityEngine;

public class EnemyVisuals : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private string moveState = "Move";
    [SerializeField] private string attackState = "Attack";

    private int idleHash;
    private int moveHash;
    private int attackHash;
    private int currentState;
    private Vector3 baseScale;

    private void Awake()
    {
        if (anim == null) anim = GetComponentInChildren<Animator>();
        idleHash = Animator.StringToHash(idleState);
        moveHash = Animator.StringToHash(moveState);
        attackHash = Animator.StringToHash(attackState);
        baseScale = transform.localScale;
    }

    public void SetMoving(bool isMoving)
    {
        if (anim == null) return;
        int next = isMoving ? moveHash : idleHash;
        if (next == currentState) return;
        currentState = next;
        anim.CrossFade(next, 0.05f);
    }

    public void PlayAttack()
    {
        if (anim != null)
        {
            currentState = attackHash;
            anim.Play(attackHash, 0, 0f);
        }
        StopAllCoroutines();
        StartCoroutine(AttackPunchRoutine());
    }

    private IEnumerator AttackPunchRoutine()
    {
        transform.localScale = new Vector3(
            Mathf.Sign(transform.localScale.x) * Mathf.Abs(baseScale.x) * 1.15f,
            baseScale.y * 0.9f,
            baseScale.z);
        yield return new WaitForSeconds(0.1f);
        transform.localScale = new Vector3(
            Mathf.Sign(transform.localScale.x) * Mathf.Abs(baseScale.x),
            baseScale.y,
            baseScale.z);
    }
}