using UnityEngine;

public static class EvidenceData
{
    public static bool[] collectedEvidence = new bool[8];

    private const string SAVE_KEY = "CollectedEvidence_";

    static EvidenceData()
    {
        LoadData();
    }

    // 증거 획득
    public static void Collect(int index)
    {
        if (index < 0 || index >= collectedEvidence.Length)
            return;

        if (collectedEvidence[index])
            return;

        collectedEvidence[index] = true;

        SaveData();

        // 조사 단계로 변경
        if (GameProgressData.currentStage < 1)
        {
            GameProgressData.SetStage(1);
        }

        // 재판 준비 단계로 변경
        if (IsAllRequiredEvidenceCollected() &&
            GameProgressData.currentStage < 2)
        {
            GameProgressData.SetStage(2);
        }
    }

    // 필수 증거 수집 여부
    public static bool IsAllRequiredEvidenceCollected()
    {
        EvidenceCatalog catalog =
            EvidenceCatalog.GetCatalog();

        // ScriptableObject 데이터 사용
        if (catalog != null &&
            catalog.evidences != null &&
            catalog.evidences.Length == collectedEvidence.Length)
        {
            for (int i = 0; i < catalog.evidences.Length; i++)
            {
                if (catalog.evidences[i] == null)
                    return false;

                if (catalog.evidences[i].isRequired &&
                    !IsCollected(i))
                {
                    return false;
                }
            }

            return true;
        }

        // 기존 필수 증거 번호 사용
        int[] requiredEvidence = { 0, 1, 2, 3, 4 };

        foreach (int index in requiredEvidence)
        {
            if (!IsCollected(index))
                return false;
        }

        return true;
    }

    // 증거 획득 여부 확인
    public static bool IsCollected(int index)
    {
        if (index < 0 || index >= collectedEvidence.Length)
            return false;

        return collectedEvidence[index];
    }

    // 증거 저장
    public static void SaveData()
    {
        for (int i = 0; i < collectedEvidence.Length; i++)
        {
            PlayerPrefs.SetInt(
                SAVE_KEY + i,
                collectedEvidence[i] ? 1 : 0
            );
        }

        PlayerPrefs.Save();

        Debug.Log("증거 데이터 저장 완료");
    }

    // 증거 불러오기
    public static void LoadData()
    {
        for (int i = 0; i < collectedEvidence.Length; i++)
        {
            collectedEvidence[i] =
                PlayerPrefs.GetInt(SAVE_KEY + i, 0) == 1;
        }

        Debug.Log("증거 데이터 불러오기 완료");
    }

    // 새 게임 초기화
    public static void ResetData()
    {
        collectedEvidence = new bool[8];

        for (int i = 0; i < collectedEvidence.Length; i++)
        {
            PlayerPrefs.DeleteKey(SAVE_KEY + i);
        }

        PlayerPrefs.Save();

        Debug.Log("증거 데이터 초기화 완료");
    }
}