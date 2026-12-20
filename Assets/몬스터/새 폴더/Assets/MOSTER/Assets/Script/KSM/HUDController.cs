using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("증거 수집도 UI")]
    public Slider investigationSlider;
    public Image investigationFill;
    public TMP_Text stageText;

    [Header("증거 수집도 색상")]
    public Color normalColor = Color.white;

    public Color completeColor =
        new Color32(143, 166, 104, 255);

    void Update()
    {
        int collectedCount = 0;

        for (int i = 0; i < EvidenceData.collectedEvidence.Length; i++)
        {
            if (EvidenceData.IsCollected(i))
            {
                collectedCount++;
            }
        }

        if (investigationSlider != null)
        {
            investigationSlider.value = collectedCount;
        }

        // 필수 증거 5개 수집 여부에 따른 색상 변경
        if (investigationFill != null)
        {
            investigationFill.color =
                EvidenceData.IsAllRequiredEvidenceCollected()
                ? completeColor
                : normalColor;
        }

        // 사건 진행 단계 표시
        if (stageText == null)
            return;

        switch (GameProgressData.currentStage)
        {
            case 0:
                stageText.text = "현재 단계: 사건 시작 전";
                break;

            case 1:
                stageText.text = "현재 단계: 사건 조사 중";
                break;

            case 2:
                stageText.text = "현재 단계: 재판 준비 완료";
                break;

            case 3:
                stageText.text = "현재 단계: 재판 진행 중";
                break;

            case 4:
                stageText.text = "현재 단계: 사건 종료";
                break;
        }
    }
}