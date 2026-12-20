using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    public float lookRange = 8f;      // 이 거리 안에 들어오면 쳐다봄
    public float turnSpeed = 5f;      // 클수록 빨리 돎
    public bool onlyWhenNear = true;  // false면 거리 상관없이 항상 쳐다봄

    Transform player;

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        Vector3 dir = player.position - transform.position;
        dir.y = 0f; // 위아래로 기울지 않게 수평으로만 돎

        if (onlyWhenNear && dir.magnitude > lookRange) return;
        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion target = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
    }
}
