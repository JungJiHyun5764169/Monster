
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("상호작용 반경")]
    public float interactDistance = 3f;

    [Header("상호작용 안내 UI")]
    public TextMeshProUGUI interactionText;

    [Header("효과음")]
    public AudioManager audioManager;

    private IInteractable closestInteractable;
    private InteractionObject currentInteractionObject;
    private IInteractable lastLoggedInteractable;

    void Update()
    {
        FindClosestInteractable();

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryInteract();
        }
    }

    private void FindClosestInteractable()
    {
        closestInteractable = null;
        currentInteractionObject = null;

        Collider[] hitColliders =
            Physics.OverlapSphere(
                transform.position,
                interactDistance
            );

        float closestDistance = float.MaxValue;

        foreach (Collider hit in hitColliders)
        {
            if (hit == null || !hit.enabled)
                continue;

            // NPC가 있으면 NPCDialogue를 우선 선택
            NPCDialogue npc =
                hit.GetComponentInParent<NPCDialogue>();

            IInteractable interactable;

            if (npc != null)
            {
                interactable = npc;
            }
            else
            {
                interactable =
                    hit.GetComponentInParent<IInteractable>();
            }

            if (interactable == null)
                continue;

            // ClosestPoint 대신 Collider의 Bounds를 이용
            // MeshCollider에서도 안전하게 거리 계산 가능
            Vector3 closestPoint =
                hit.bounds.ClosestPoint(transform.position);

            float distance =
                Vector3.Distance(
                    transform.position,
                    closestPoint
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestInteractable = interactable;

                currentInteractionObject =
                    hit.GetComponentInParent<InteractionObject>();
            }
        }

        // 상호작용 대상 변경 로그
        if (closestInteractable != lastLoggedInteractable)
        {
            lastLoggedInteractable = closestInteractable;

            if (closestInteractable != null)
            {
                MonoBehaviour target =
                    closestInteractable as MonoBehaviour;

                if (target != null)
                {
                    Debug.Log(
                        "현재 상호작용 대상: " +
                        target.gameObject.name
                    );
                }
            }
            else
            {
                Debug.Log("상호작용 대상 없음");
            }
        }

        // UI 처리
        if (interactionText == null)
            return;

        if (closestInteractable is NPCDialogue)
        {
            interactionText.text = "E - 대화하기";
            interactionText.gameObject.SetActive(true);
        }
        else if (closestInteractable is EvidencePickup)
        {
            interactionText.text = "E - 수집하기";
            interactionText.gameObject.SetActive(true);
        }
        else if (closestInteractable is DoorController door)
        {
            interactionText.text =
                door.GetInteractionText();

            interactionText.gameObject.SetActive(true);
        }
        else if (currentInteractionObject != null)
        {
            interactionText.text =
                currentInteractionObject.GetInteractionText();

            interactionText.gameObject.SetActive(true);
        }
        else
        {
            interactionText.gameObject.SetActive(false);
        }
    }

    private void TryInteract()
    {
        if (closestInteractable == null)
            return;

        Debug.Log(
            "상호작용 실행: " +
            closestInteractable.GetType().Name
        );

        // 증거 상호작용 효과음 (Element 3)
        if (closestInteractable is EvidencePickup)
        {
            if (audioManager != null)
            {
                audioManager.PlaySFXByIndex(3);
            }
        }

        closestInteractable.Interact();
    }
}
