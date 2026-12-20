using UnityEngine;
using UnityEngine.InputSystem;

public class NPCDialogue : MonoBehaviour, IInteractable
{
    [Header("NPC 설정")]
    public string npcName = "경비병";

    [Header("첫 대화 내용")]
    [TextArea(3, 5)]
    public string[] dialogueLines;

    [Header("증언 획득 후 대화 내용")]
    [TextArea(3, 5)]
    public string[] repeatDialogueLines;

    [Header("대화 UI")]
    public DialogueUI dialogueUI;

    [Header("증언 획득")]
    public EvidencePickup evidencePickup;

    [Header("대화 카메라 설정")]
    public Transform dialogueLookTarget;

    private FirstPersonCameraLook cameraLook;

    private int currentLine = 0;
    private bool isTalking = false;
    private bool isRepeatDialogue = false;

    public void Interact()
    {
        if (isTalking)
            return;

        if (dialogueUI == null)
        {
            Debug.LogError("Dialogue UI가 연결되지 않았습니다.");
            return;
        }

        // 증언을 이미 획득했는지 확인
        bool alreadyCollected =
            evidencePickup != null &&
            EvidenceData.IsCollected(evidencePickup.evidenceIndex);

        isRepeatDialogue = alreadyCollected;

        string[] selectedLines = alreadyCollected
            ? repeatDialogueLines
            : dialogueLines;

        if (selectedLines == null || selectedLines.Length == 0)
        {
            Debug.LogWarning("대화 내용이 없습니다.");
            return;
        }

        currentLine = 0;
        isTalking = true;

        // 플레이어 이동 및 시점 조작 제한
        PlayerController.IsUIOpen = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 대화 카메라 시작
        if (Camera.main != null)
        {
            cameraLook =
                Camera.main.GetComponent<FirstPersonCameraLook>();

            if (cameraLook != null && dialogueLookTarget != null)
            {
                cameraLook.StartDialogueCamera(dialogueLookTarget);
            }
            else
            {
                cameraLook = null;
            }
        }

        // 대화 UI 표시
        dialogueUI.ShowDialogue(
            npcName,
            selectedLines[currentLine]
        );
    }

    private void Update()
    {
        if (!isTalking)
            return;

        bool nextPressed =
            (Keyboard.current != null &&
             Keyboard.current.spaceKey.wasPressedThisFrame)
            ||
            (Mouse.current != null &&
             Mouse.current.leftButton.wasPressedThisFrame);

        if (nextPressed)
            NextDialogue();
    }

    private void NextDialogue()
    {
        currentLine++;

        string[] selectedLines = isRepeatDialogue
            ? repeatDialogueLines
            : dialogueLines;

        if (currentLine >= selectedLines.Length)
        {
            isTalking = false;

            dialogueUI.HideDialogue();

            // 첫 대화를 마쳤을 때만 증언 획득
            if (!isRepeatDialogue && evidencePickup != null)
            {
                evidencePickup.CollectAfterDialogue();
            }

            PlayerController.IsUIOpen = false;

            // 기존 카메라 시점으로 복귀
            if (cameraLook != null)
            {
                cameraLook.EndDialogueCamera();
                cameraLook = null;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Debug.Log(npcName + " 대화 종료");

            return;
        }

        dialogueUI.ShowDialogue(
            npcName,
            selectedLines[currentLine]
        );
    }
}