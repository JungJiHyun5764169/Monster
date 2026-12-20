using UnityEngine;

public class EvidencePickup : MonoBehaviour, IInteractable
{
    public int evidenceIndex;

    private bool collected = false;

    public void Interact()
    {
        if (collected)
            return;

        CollectEvidence();
    }

    // 일반 증거 수집
    private void CollectEvidence()
    {
        EvidenceData.Collect(evidenceIndex);

        collected = true;

        Debug.Log("증거 획득 성공: " + gameObject.name);
        Debug.Log("획득한 증거 번호: " + evidenceIndex);

        gameObject.SetActive(false);
    }

    // NPC 대화 완료 후 증언 수집
    public void CollectAfterDialogue()
    {
        if (collected)
            return;

        EvidenceData.Collect(evidenceIndex);

        collected = true;

        Debug.Log("증언 획득 성공: " + gameObject.name);
        Debug.Log("획득한 증거 번호: " + evidenceIndex);
    }
}