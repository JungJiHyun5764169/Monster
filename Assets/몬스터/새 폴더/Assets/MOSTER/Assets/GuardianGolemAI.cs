
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardianGolemAI : MonoBehaviour
{
    [Header("플레이어 설정")]
    public Transform player;

    [Header("탐지 및 추적 설정")]
    public float detectionRange = 12f;
    public float attackRange = 2.2f;

    [Header("공격 설정")]
    public float attackDamage = 20f;
    public float attackCooldown = 2f;
    public float attackHitDelay = 0.7f;

    [Header("애니메이션 설정")]
    public Animator animator;
    public string attackTriggerName = "Attack";

    [Header("이동 설정")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 360f;

    [Header("높이 고정")]
    public bool lockYPosition = true;

    private NavMeshAgent agent;
    private PlayerHealth playerHealth;

    private bool isAttacking;
    private bool isDead;

    private float nextAttackTime;
    private float fixedY;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        // 현재 골렘의 높이 저장
        fixedY = transform.position.y;

        // NavMeshAgent가 Transform의 Y 좌표를 변경하지 않도록 설정
        agent.updatePosition = false;
        agent.updateRotation = false;

        agent.speed = moveSpeed;
        agent.angularSpeed = 120f;
        agent.acceleration = 8f;
        agent.stoppingDistance = attackRange * 0.8f;

        // 플레이어 찾기
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
        {
            Debug.LogError("Player를 찾을 수 없습니다. Player 태그를 확인하세요.");
            enabled = false;
            return;
        }

        playerHealth = player.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            Debug.LogError("Player에 PlayerHealth가 없습니다.");

        // NavMesh 위에 골렘이 있는지 확인
        if (!agent.isOnNavMesh)
        {
            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                transform.position,
                out hit,
                3f,
                NavMesh.AllAreas))
            {
                agent.Warp(hit.position);
            }
            else
            {
                Debug.LogError("골렘 주변에서 NavMesh를 찾을 수 없습니다.");
                enabled = false;
                return;
            }
        }

        // 내부 이동 위치 초기화
        agent.nextPosition = agent.nextPosition;

        Debug.Log("수호골렘 AI 시작!");
    }

    void Update()
    {
        if (isDead || player == null || !agent.enabled)
            return;

        if (!agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // 탐지 범위 밖
        if (distance > detectionRange)
        {
            agent.isStopped = true;
            return;
        }

        // 공격 중
        if (isAttacking)
        {
            FacePlayer();
            return;
        }

        // 공격 범위 안
        if (distance <= attackRange)
        {
            agent.isStopped = true;
            FacePlayer();

            if (Time.time >= nextAttackTime)
                StartCoroutine(Attack());

            return;
        }

        // 플레이어 추적
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    void LateUpdate()
    {
        if (agent == null || !agent.enabled)
            return;

        // NavMeshAgent의 이동 위치를 가져오되
        // 기존 Y 좌표는 유지
        Vector3 nextPosition = agent.nextPosition;

        float targetY = lockYPosition
            ? fixedY
            : nextPosition.y;

        transform.position = new Vector3(
            nextPosition.x,
            targetY,
            nextPosition.z
        );
    }

    void FacePlayer()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        agent.isStopped = true;

        FacePlayer();

        if (animator != null)
            animator.SetTrigger(attackTriggerName);

        Debug.Log("수호골렘 공격 시작!");

        yield return new WaitForSeconds(attackHitDelay);

        DealDamage();

        float remainingTime =
            Mathf.Max(0f, attackCooldown - attackHitDelay);

        yield return new WaitForSeconds(remainingTime);

        isAttacking = false;

        if (!isDead && agent.enabled)
            agent.isStopped = false;
    }

    void DealDamage()
    {
        if (isDead || player == null || playerHealth == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance > attackRange + 0.3f)
        {
            Debug.Log("플레이어가 공격 범위에서 벗어났습니다.");
            return;
        }

        playerHealth.TakeDamage(attackDamage);

        Debug.Log("수호골렘 공격 적중! 데미지: " + attackDamage);
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        StopAllCoroutines();

        if (agent != null && agent.enabled)
            agent.isStopped = true;

        Debug.Log("수호골렘 사망!");
    }
}
