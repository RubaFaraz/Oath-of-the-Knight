using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;

    [SerializeField] private int currentHealth;

    private Animator animator;
    private NavMeshAgent agent;
    private Collider enemyCollider;

    private GameManager gameManager;

    private bool isDead = false; 

    void Start()
    {
        currentHealth = maxHealth;

        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        enemyCollider = GetComponent<Collider>();

        gameManager = FindObjectOfType<GameManager>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return; 

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

   void Die()
{
    if (isDead) return;
    isDead = true;

    animator.SetTrigger("Die");

    agent.enabled = false;
    enemyCollider.enabled = false;

    if (gameManager != null)
    {
        gameManager.EnemyKilled();
    }
    float deathAnimLength = animator.GetCurrentAnimatorStateInfo(0).length;

    StartCoroutine(DisableAnimatorAfterDeath(deathAnimLength));

    Destroy(gameObject, 3f);
}

IEnumerator DisableAnimatorAfterDeath(float delay)
{
    yield return new WaitForSeconds(delay);
    animator.enabled = false;
}


}
