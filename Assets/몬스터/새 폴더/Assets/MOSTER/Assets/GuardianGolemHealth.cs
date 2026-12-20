
using UnityEngine;
using UnityEngine.AI;

public class GuardianGolemHealth : MonoBehaviour
{
    public float maxHealth = 200f;
    public float currentHealth;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        Debug.Log("수호골렘 전투 시작! 체력: " + currentHealth);
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("수호골렘 체력: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        Debug.Log("수호골렘 처치 성공! 플레이어 승리!");

        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.enabled = false;
        }

        Destroy(gameObject);
    }
}
