using UnityEngine;

public class NPCAutoAnim : MonoBehaviour
{
    [Header("점 오브젝트에 붙은 스크립트 이름")]
    public string dotScriptName = "NPCDialogue";

    [Header("콘솔에 찍히는 상호작용 로그 키워드")]
    public string logKeyword = "상호작용 실행";

    [Header("Animator 트리거 이름")]
    public string triggerName = "Talk";

    Animator anim;
    MonoBehaviour myDot;      // 이 NPC와 가장 가까운 점
    MonoBehaviour[] allDots;  // 씬의 모든 점

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        var all = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        var list = new System.Collections.Generic.List<MonoBehaviour>();
        foreach (var m in all)
            if (m != null && m.GetType().Name == dotScriptName) list.Add(m);
        allDots = list.ToArray();

        // 이 NPC와 가장 가까운 점 찾기
        float best = float.MaxValue;
        foreach (var d in allDots)
        {
            float dist = Vector3.Distance(transform.position, d.transform.position);
            if (dist < best) { best = dist; myDot = d; }
        }
    }

    void OnEnable() { Application.logMessageReceived += OnLog; }
    void OnDisable() { Application.logMessageReceived -= OnLog; }

    void OnLog(string msg, string stack, LogType type)
    {
        if (myDot == null || anim == null) return;
        if (!msg.Contains(logKeyword)) return;

        // 플레이어와 가장 가까운 점이 내 점일 때만 재생
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        MonoBehaviour nearest = null;
        float best = float.MaxValue;
        foreach (var d in allDots)
        {
            if (d == null) continue;
            float dist = Vector3.Distance(player.transform.position, d.transform.position);
            if (dist < best) { best = dist; nearest = d; }
        }

        if (nearest == myDot) anim.SetTrigger(triggerName);
    }
}
