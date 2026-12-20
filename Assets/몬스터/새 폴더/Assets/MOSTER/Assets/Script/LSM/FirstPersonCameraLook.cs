using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

[RequireComponent(typeof(Camera))]
public class FirstPersonCameraLook : MonoBehaviour
{
    [Header("마우스 설정")]
    public float sensitivity = 0.03f;
    public float minPitch = -60f;
    public float maxPitch = 60f;

    [Header("카메라 줌 설정")]
    public float minFOV = 35f;
    public float maxFOV = 80f;
    public float zoomSpeed = 5f;
    public float zoomSmoothSpeed = 10f;

    [Header("대시 카메라 연출")]
    public float dashFOVIncrease = 15f;
    public float dashShakeIntensity = 0.5f;
    public float dashShakeDuration = 0.15f;

    [Header("대화 카메라 설정")]
    public float dialogueFOV = 50f;
    public float dialogueSmoothSpeed = 6f;

    private Transform dialogueTarget;
    private bool isReturning = false;

    private float pitch = 0f;
    private Transform playerTransform;
    private Camera playerCamera;

    private float targetFOV;
    private float dashEffectTimer;

    private float shakeTimer;
    private float shakeIntensity;
    private float shakeTotalDuration;

    void Start()
    {
        playerTransform = transform.parent;
        playerCamera = GetComponent<Camera>();

        targetFOV = playerCamera.fieldOfView;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // UI가 열려 있으면 카메라 조작 중지
        if (PlayerController.IsUIOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            shakeTimer = 0f;
            dashEffectTimer = 0f;

            return;
        }

        // 대화 카메라 복귀 중에는 마우스 조작 제한
        if (isReturning)
            return;

        if (Mouse.current == null)
            return;

        // 마우스 잠금이 해제된 상태
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (IsPointerOverUI())
                    return;

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            return;
        }

        // 마우스 시점 조작
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float yaw = mouseDelta.x * sensitivity;

        if (playerTransform != null)
        {
            playerTransform.Rotate(Vector3.up * yaw);
        }

        pitch -= mouseDelta.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // 마우스 휠 줌
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0f)
        {
            targetFOV -= Mathf.Sign(scroll) * zoomSpeed;

            targetFOV = Mathf.Clamp(
                targetFOV,
                minFOV,
                maxFOV
            );
        }
    }

    private void LateUpdate()
    {
        if (playerCamera == null)
            return;

        // NPC 대화 카메라
        if (dialogueTarget != null)
        {
            Vector3 direction =
                dialogueTarget.position - transform.position;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    Time.unscaledDeltaTime * dialogueSmoothSpeed
                );
            }

            // NPC 얼굴 확대
            playerCamera.fieldOfView = Mathf.Lerp(
                playerCamera.fieldOfView,
                dialogueFOV,
                Time.unscaledDeltaTime * dialogueSmoothSpeed
            );

            return;
        }

        // 대화 종료 후 기존 카메라로 복귀
        if (isReturning)
        {
            Quaternion originalRotation =
                Quaternion.Euler(pitch, 0f, 0f);

            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                originalRotation,
                Time.unscaledDeltaTime * dialogueSmoothSpeed
            );

            playerCamera.fieldOfView = Mathf.Lerp(
                playerCamera.fieldOfView,
                targetFOV,
                Time.unscaledDeltaTime * dialogueSmoothSpeed
            );

            if (Quaternion.Angle(
                    transform.localRotation,
                    originalRotation) < 0.5f &&
                Mathf.Abs(
                    playerCamera.fieldOfView - targetFOV) < 0.1f)
            {
                transform.localRotation = originalRotation;
                playerCamera.fieldOfView = targetFOV;

                isReturning = false;
            }

            return;
        }

        // 일반 UI가 열렸을 때
        if (PlayerController.IsUIOpen)
        {
            transform.localRotation =
                Quaternion.Euler(pitch, 0f, 0f);

            playerCamera.fieldOfView = targetFOV;

            return;
        }

        // 대시 시야각 효과
        float finalFOV = targetFOV;

        if (dashEffectTimer > 0f)
        {
            finalFOV += dashFOVIncrease;
            dashEffectTimer -= Time.deltaTime;
        }

        finalFOV = Mathf.Clamp(finalFOV, 1f, 179f);

        // 부드러운 시야각 전환
        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            finalFOV,
            Time.deltaTime * zoomSmoothSpeed
        );

        Quaternion baseRotation =
            Quaternion.Euler(pitch, 0f, 0f);

        // 카메라 흔들림
        if (shakeTimer > 0f)
        {
            float fade = Mathf.Clamp01(
                shakeTimer / shakeTotalDuration
            );

            Vector2 randomShake = Random.insideUnitCircle
                * shakeIntensity
                * fade;

            Quaternion shakeRotation = Quaternion.Euler(
                randomShake.x,
                randomShake.y,
                0f
            );

            transform.localRotation =
                baseRotation * shakeRotation;

            shakeTimer -= Time.deltaTime;
        }
        else
        {
            transform.localRotation = baseRotation;
        }
    }

    // 대화 카메라 시작
    public void StartDialogueCamera(Transform target)
    {
        if (target == null)
            return;

        dialogueTarget = target;
        isReturning = false;

        shakeTimer = 0f;
        dashEffectTimer = 0f;
    }

    // 대화 카메라 종료
    public void EndDialogueCamera()
    {
        dialogueTarget = null;
        isReturning = true;
    }

    // 대시 카메라 효과 실행
    public void PlayDashEffect(float duration)
    {
        if (PlayerController.IsUIOpen)
            return;

        dashEffectTimer = Mathf.Max(0f, duration);

        ShakeCamera(
            dashShakeIntensity,
            dashShakeDuration
        );
    }

    // 피격 등 카메라 흔들림
    public void ShakeCamera(float intensity, float duration)
    {
        if (PlayerController.IsUIOpen || duration <= 0f)
            return;

        shakeIntensity = Mathf.Max(0f, intensity);
        shakeTimer = duration;
        shakeTotalDuration = duration;
    }

    // 마우스 클릭 위치가 UI 위인지 확인
    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointerData =
            new PointerEventData(EventSystem.current);

        pointerData.position =
            Mouse.current.position.ReadValue();

        List<RaycastResult> results =
            new List<RaycastResult>();

        EventSystem.current.RaycastAll(pointerData, results);

        return results.Count > 0;
    }
}