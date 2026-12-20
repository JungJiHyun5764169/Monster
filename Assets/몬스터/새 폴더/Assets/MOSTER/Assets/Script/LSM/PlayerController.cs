using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 5f;
    public float acceleration = 40f;
    public float deceleration = 50f;
    public float airControl = 8f;

    [Header("계단 및 경사 설정")]
    public float stepHeight = 0.5f;
    public float slopeLimit = 50f;

    [Header("점프 설정")]
    public float jumpForce = 7f;
    public float gravity = -20f;
    public float jumpBufferTime = 0.15f;
    public float coyoteTime = 0.15f;

    private float jumpLockTimer = 0f;
    public float jumpLockDuration = 0.7f;
    private bool wasUIOpen = false;

    [Header("대시 설정")]
    public float dashSpeed = 12f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    [Header("물리 오브젝트 밀기")]
    public float pushPower = 5f;

    [Header("효과음 설정")]
    public AudioManager audioManager;
    public AudioSource walkAudioSource;

    public AudioClip walkSound;
    public AudioClip dashSound;
    public AudioClip jumpSound;

    [Range(0f, 1f)]
    public float walkVolume = 1f;

    [Range(0f, 1f)]
    public float dashVolume = 0.25f;

    [Range(0f, 1f)]
    public float jumpVolume = 0.25f;

    [Header("걷기 소리 간격")]
    public float walkInterval = 0.5f;

    private float footstepTimer = 0f;

    private CharacterController controller;
    private Transform cameraTransform;

    // 카메라 연출 연결
    private FirstPersonCameraLook cameraLook;

    public static bool IsUIOpen = false;

    private Vector3 velocity;
    private Vector3 horizontalVelocity;
    private Vector3 dashDirection;

    private float dashTimer;
    private float dashCooldownTimer;

    private float jumpBufferTimer;
    private float coyoteTimer;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // 계단 설정
        controller.stepOffset = Mathf.Clamp(
            stepHeight,
            0f,
            controller.height * 0.5f
        );

        controller.slopeLimit = slopeLimit;
        controller.minMoveDistance = 0f;

        // 카메라 연결
        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            cameraTransform = mainCamera.transform;

            cameraLook =
                mainCamera.GetComponent<FirstPersonCameraLook>();
        }

        // 걷기 전용 AudioSource 준비
        if (walkAudioSource == null)
        {
            walkAudioSource = gameObject.AddComponent<AudioSource>();
        }

        walkAudioSource.playOnAwake = false;
        walkAudioSource.loop = false;
        walkAudioSource.spatialBlend = 0f;
        walkAudioSource.volume = 1f;
    }

    void Update()
    {
        if (controller == null || !controller.enabled)
            return;

        // UI가 열려 있으면 이동 및 걷기 소리 중지
        if (IsUIOpen)
        {
            horizontalVelocity = Vector3.zero;
            velocity.y = 0f;
            dashTimer = 0f;
            jumpBufferTimer = 0f;
            footstepTimer = 0f;

            StopWalkSound();

            wasUIOpen = true;
            return;
        }

        // UI가 닫힌 직후 점프 잠금 시작
        if (wasUIOpen)
        {
            jumpLockTimer = jumpLockDuration;
            jumpBufferTimer = 0f;
            wasUIOpen = false;
        }

        // 점프 잠금 시간 감소
        if (jumpLockTimer > 0f)
        {
            jumpLockTimer -= Time.deltaTime;
            jumpBufferTimer = 0f;
        }

        MovePlayer();
    }

    void MovePlayer()
    {
        Vector2 input = Vector2.zero;

        // WASD 입력
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1;
            if (Keyboard.current.sKey.isPressed) input.y -= 1;
            if (Keyboard.current.aKey.isPressed) input.x -= 1;
            if (Keyboard.current.dKey.isPressed) input.x += 1;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        // 카메라 방향 기준 이동
        Vector3 moveDirection = new Vector3(input.x, 0f, input.y);

        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            moveDirection =
                forward * input.y + right * input.x;

            moveDirection =
                Vector3.ClampMagnitude(moveDirection, 1f);
        }

        // 점프 입력 저장
        if (jumpLockTimer <= 0f &&
            Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpBufferTimer = jumpBufferTime;
        }
        else if (jumpLockTimer <= 0f)
        {
            jumpBufferTimer -= Time.deltaTime;
        }
        else
        {
            jumpBufferTimer = 0f;
        }

        // 바닥 확인 및 코요테 타임
        if (controller.isGrounded)
        {
            coyoteTimer = coyoteTime;

            if (velocity.y < 0f)
            {
                velocity.y = -2f;
            }
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        // 점프 실행
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            velocity.y = jumpForce;

            jumpBufferTimer = 0f;
            coyoteTimer = 0f;

            // 걷기 소리 정지
            StopWalkSound();
            footstepTimer = 0f;

            // 점프 효과음
            if (audioManager != null && jumpSound != null)
            {
                audioManager.PlaySFX(jumpSound, jumpVolume);
            }
        }

        // 중력
        velocity.y += gravity * Time.deltaTime;

        // 대시 쿨타임
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        // 대시 시작
        if (Keyboard.current != null &&
            Keyboard.current.leftShiftKey.wasPressedThisFrame &&
            dashCooldownTimer <= 0f &&
            dashTimer <= 0f)
        {
            if (moveDirection.sqrMagnitude > 0.01f)
            {
                dashDirection = moveDirection.normalized;
            }
            else
            {
                dashDirection = transform.forward;
            }

            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;

            footstepTimer = 0f;
            StopWalkSound();

            // 대시 카메라 연출 실행
            if (cameraLook != null)
            {
                cameraLook.PlayDashEffect(dashDuration);
            }

            // 대시 효과음
            if (audioManager != null && dashSound != null)
            {
                audioManager.PlaySFX(dashSound, dashVolume);
            }
        }

        // 수평 이동
        if (dashTimer > 0f)
        {
            horizontalVelocity = dashDirection * dashSpeed;
            dashTimer -= Time.deltaTime;
        }
        else
        {
            float currentAcceleration;

            if (controller.isGrounded)
            {
                currentAcceleration =
                    moveDirection.sqrMagnitude > 0.01f
                    ? acceleration
                    : deceleration;
            }
            else
            {
                currentAcceleration = airControl;
            }

            Vector3 targetVelocity =
                moveDirection * moveSpeed;

            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity,
                targetVelocity,
                currentAcceleration * Time.deltaTime
            );
        }

        // 최종 이동
        Vector3 finalMove =
            horizontalVelocity + Vector3.up * velocity.y;

        controller.Move(finalMove * Time.deltaTime);

        PlayFootsteps();
    }

    // 걷기 소리 재생
    void PlayFootsteps()
    {
        // 대시 중이거나 공중에 있거나 멈췄으면 정지
        if (dashTimer > 0f ||
            !controller.isGrounded ||
            horizontalVelocity.magnitude < 0.2f)
        {
            StopWalkSound();
            footstepTimer = 0f;
            return;
        }

        if (walkAudioSource == null || walkSound == null)
            return;

        footstepTimer -= Time.deltaTime;

        // 이전 걷기 소리가 끝났을 때만 다음 소리 재생
        if (footstepTimer <= 0f &&
            !walkAudioSource.isPlaying)
        {
            walkAudioSource.PlayOneShot(walkSound, walkVolume);
            footstepTimer = walkInterval;
        }
    }

    // 걷기 소리만 정지
    void StopWalkSound()
    {
        if (walkAudioSource != null &&
            walkAudioSource.isPlaying)
        {
            walkAudioSource.Stop();
        }
    }

    // 물리 오브젝트 밀기
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        if (body == null || body.isKinematic)
            return;

        if (hit.moveDirection.y < -0.3f)
            return;

        Vector3 pushDirection = new Vector3(
            hit.moveDirection.x,
            0f,
            hit.moveDirection.z
        );

        if (pushDirection.sqrMagnitude < 0.001f)
            return;

        body.AddForce(
            pushDirection.normalized * pushPower,
            ForceMode.Force
        );
    }
}