using UnityEngine;

public class InteractionObject : MonoBehaviour
{
    public enum InteractionType
    {
        Talk,       // 대화하기
        Collect,    // 수집하기
        Open,       // 열기
        Close       // 닫기
    }

    [Header("상호작용 설정")]
    public InteractionType interactionType;

    public string interactionName;

    public string GetInteractionText()
    {
        switch (interactionType)
        {
            case InteractionType.Talk:
                return "E - 대화하기";

            case InteractionType.Collect:
                return "E - 수집하기";

            case InteractionType.Open:
                return "E - 열기";

            case InteractionType.Close:
                return "E - 닫기";
        }

        return "";
    }
}