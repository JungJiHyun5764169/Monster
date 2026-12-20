using UnityEngine;

public class Guard : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] int maxHealth = 200;
    [SerializeField] int blocksBeforeHit = 3;   // 방식 B용 (아래 설명)
    int health;
    int blockCount;
    bool isDead;

    void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        health = maxHealth;
    }

    public void TakePunch(int damage)
    {
        if (isDead) return;

        health -= damage;
        animator.SetTrigger("Block");
        Debug.Log($"경비병 체력: {health}");

        if (health <= 0) Die();
    }

    void Die()
    {
        isDead = true;
        animator.SetTrigger("Die");
        var col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
    }
}