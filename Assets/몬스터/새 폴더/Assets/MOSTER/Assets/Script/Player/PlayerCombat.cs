
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Camera playerCamera;

    public int attackDamage = 20;
    public float attackRange = 3f;
    public float attackCooldown = 0.8f;

    private float nextAttackTime;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    void Attack()
    {
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, attackRange))
        {
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);
                Debug.Log("수호골렘 공격 성공!");
            }
        }
    }
}
