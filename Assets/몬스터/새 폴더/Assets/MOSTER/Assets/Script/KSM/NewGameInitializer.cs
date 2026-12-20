
using UnityEngine;

public class NewGameInitializer : MonoBehaviour
{
    private void Awake()
    {
        EvidenceData.ResetData();
        Debug.Log("새 게임 시작: 증거 데이터 초기화 완료");
    }
}
