using UnityEngine;

public class DoorController : MonoBehaviour, IInteractable
{
    [Header("회전할 문짝 메쉬")]
    public Transform doorMesh;

    [Header("문 회전 설정")]
    public float openAngle = 90f;
    public float openSpeed = 5f;

    [Header("효과음")]
    public AudioManager audioManager;

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion targetRotation;

    private void Start()
    {
        if (doorMesh == null)
            doorMesh = transform;

        closedRotation = doorMesh.localRotation;
        targetRotation = closedRotation;
    }

    private void Update()
    {
        doorMesh.localRotation = Quaternion.Slerp(
            doorMesh.localRotation,
            targetRotation,
            Time.deltaTime * openSpeed
        );
    }

    public void Interact()
    {
        isOpen = !isOpen;

        if (audioManager != null)
        {
            audioManager.PlaySFXByIndex(isOpen ? 5 : 4);
        }

        targetRotation = isOpen
            ? closedRotation * Quaternion.Euler(0f, openAngle, 0f)
            : closedRotation; 
        }

        public string GetInteractionText()
    {
        return isOpen ? "E - 닫기" : "E - 열기";
    }
}