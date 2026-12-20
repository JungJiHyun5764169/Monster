using UnityEngine;

[System.Serializable]
public class EvidenceInfo
{
    public string evidenceName;
    public string location;

    [TextArea(3, 5)]
    public string description;

    public Sprite image;
    public bool isRequired;

    public EvidenceInfo(
        string name,
        string location,
        string description,
        bool required)
    {
        evidenceName = name;
        this.location = location;
        this.description = description;
        isRequired = required;
    }
}

[CreateAssetMenu(
    fileName = "EvidenceCatalog",
    menuName = "Monster Court/Evidence Catalog")]
public class EvidenceCatalog : ScriptableObject
{
    public EvidenceInfo[] evidences =
    {
        new EvidenceInfo(
            "도리의 증언",
            "왕궁 앞 계단",
            "왕궁 뒤편에서 빠져나간 수상한 인물의 존재를 확인한다.",
            true),

        new EvidenceInfo(
            "고블린 발자국",
            "왕궁 입구",
            "발자국만으로 루크를 범인이라고 단정할 수 없음을 보여준다.",
            true),

        new EvidenceInfo(
            "찢어진 장갑",
            "왕궁 복도",
            "누군가 고블린의 흔적을 일부러 남겼을 가능성을 제기한다.",
            true),

        new EvidenceInfo(
            "왕궁 출입 기록",
            "경비실",
            "사건 당일 출입 기록을 통해 증언의 신빙성을 확인한다.",
            true),

        new EvidenceInfo(
            "루카스의 증언",
            "연무장",
            "목격자가 루크를 정확히 확인하지 못했다는 점을 밝힌다.",
            true),

        new EvidenceInfo(
            "메릴의 증언",
            "왕국 내부",
            "집무실 방향으로 향한 수상한 인물의 행적을 추적한다.",
            false),

        new EvidenceInfo(
            "왕실 문서",
            "아르덴의 집무실",
            "아르덴이 사건을 일으킬 동기가 있었음을 보여준다.",
            false),

        new EvidenceInfo(
            "수상한 열쇠",
            "창고",
            "인장 보관실로 이어지는 별도 접근 경로를 확인한다.",
            false)
    };

    private static EvidenceCatalog instance;

    public static EvidenceCatalog GetCatalog()
    {
        if (instance == null)
        {
            instance = Resources.Load<EvidenceCatalog>(
                "EvidenceCatalog"
            );
        }

        return instance;
    }

    public EvidenceInfo GetEvidence(int index)
    {
        if (index < 0 || index >= evidences.Length)
            return null;

        return evidences[index];
    }
}