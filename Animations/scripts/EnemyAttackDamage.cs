using UnityEngine;

public class EnemyAttackDamage : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRadius = 1.2f;
    public int damage = 20;
    public LayerMask playerLayer;

    [Header("Attack Timing")]
    public float attackActiveTime = 0.4f;

    private bool canDamage;

    public void StartAttack()
    {
        canDamage = true;
        Invoke(nameof(StopAttack), attackActiveTime);
    }

    void StopAttack()
    {
        canDamage = false;
    }

    void FixedUpdate()
    {
        if (!canDamage) return;

        Collider[] hits = Physics.OverlapSphere(
            attackPoint.position,
            attackRadius,
            playerLayer
        );

        foreach (Collider hit in hits)
        {
            hit.GetComponent<PlayerHealth>()?.TakeDamage(damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
