
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MagicProjectile : MonoBehaviour
{
    [Header("투사체 설정")]
    public float speed = 15f;
    public float lifeTime = 35f;
    public int damage = 5;

    private Rigidbody rb;
    private bool isLaunched = false;
    private Transform owner;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Launch(Vector3 direction, Transform projectileOwner = null)
    {
        if (rb == null) return;

        owner = projectileOwner;

        // 발사한 플레이어와 투사체의 충돌 무시
        if (owner != null)
        {
            Collider[] ownerColliders =
                owner.GetComponentsInChildren<Collider>();

            Collider[] projectileColliders =
                GetComponentsInChildren<Collider>();

            foreach (Collider ownerCollider in ownerColliders)
            {
                foreach (Collider projectileCollider in projectileColliders)
                {
                    if (ownerCollider != null && projectileCollider != null)
                    {
                        Physics.IgnoreCollision(
                            ownerCollider,
                            projectileCollider
                        );
                    }
                }
            }
        }

        isLaunched = true;

        rb.linearVelocity = direction.normalized * speed;

        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isLaunched) return;

        // 발사한 플레이어와 충돌했는지 확인
        if (owner != null &&
            collision.transform.IsChildOf(owner))
        {
            return;
        }

        Debug.Log("마법 투사체 충돌 대상: " + collision.gameObject.name);

        // 1. 골렘 체력 확인
        GuardianGolemHealth golem =
            collision.collider.GetComponentInParent<GuardianGolemHealth>();

        if (golem != null)
        {
            golem.TakeDamage(damage);
            Debug.Log("수호골렘에게 데미지 " + damage + " 전달!");
        }
        else
        {
            // 2. 일반 적 체력 확인
            EnemyHealth enemy =
                collision.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("적에게 데미지 " + damage + " 전달!");
            }
            else
            {
                Debug.Log("충돌한 대상에 체력 스크립트가 없습니다.");
            }
        }

        Destroy(gameObject, 0.05f);
    }
}
