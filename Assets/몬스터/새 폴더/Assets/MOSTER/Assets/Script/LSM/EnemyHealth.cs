
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("적 체력 설정")]
    public int maxHealth = 5;

    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;

        Debug.Log(gameObject.name + " 체력: " + currentHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log(
            gameObject.name + " 피격! 남은 체력: " + currentHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " 처치!");

        Destroy(gameObject);
    }
}
