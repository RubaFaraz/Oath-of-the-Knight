using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public Animator animator;

    [Header("Attack Settings")]
    public Transform attackPoint;
    public float attackRadius = 1f;
    public int attackDamage = 25;
    public LayerMask enemyLayer;

    [Header("Attack Timing")]
    public float attackActiveTime = 0.4f;   // how long hitbox stays active

    private bool canDamage;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger("Attack");
            EnableDamage();
        }
    }

    void EnableDamage()
    {
        canDamage = true;
        Invoke(nameof(DisableDamage), attackActiveTime);
    }

    void DisableDamage()
    {
        canDamage = false;
    }

    void FixedUpdate()
    {
        if (!canDamage) return;

        Collider[] enemies = Physics.OverlapSphere(
            attackPoint.position,
            attackRadius,
            enemyLayer
        );

        foreach (Collider enemy in enemies)
        {
            enemy.GetComponent<EnemyHealth>()?.TakeDamage(attackDamage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
