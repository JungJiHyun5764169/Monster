
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;

    public float detectionRange = 10f;
    public float attackRange = 2f;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // 처음에는 제자리에서 대기
        agent.isStopped = true;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // 플레이어가 감지 범위 밖에 있을 때
        if (distance > detectionRange)
        {
            agent.isStopped = true;
            agent.ResetPath();
            return;
        }

        // 플레이어가 가까이 오면 추적
        if (distance > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            // 공격 거리 안에 들어오면 정지
            agent.isStopped = true;
        }
    }
}
