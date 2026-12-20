using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    // 씬이 전환되어도 유지될 게임 진행 데이터
    public HashSet<string> collectedEvidences = new HashSet<string>();
    public HashSet<string> activatedObjects = new HashSet<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddEvidence(string evidenceId)
    {
        if (collectedEvidences.Add(evidenceId))
        {
            Debug.Log($"[증거 확보] {evidenceId} (총 {collectedEvidences.Count}개)");
        }
    }

    public bool HasEvidence(string evidenceId) => collectedEvidences.Contains(evidenceId);

    public void MarkObjectActivated(string objectId) => activatedObjects.Add(objectId);

    public bool IsObjectActivated(string objectId) => activatedObjects.Contains(objectId);
}