using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("체력 설정")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("체력 UI")]
    public Slider healthSlider;

    [Header("효과음")]
    public AudioManager audioManager;

    [Header("피격 카메라 연출")]
    public FirstPersonCameraLook cameraLook;

    public float hitShakeIntensity = 1.5f;
    public float hitShakeDuration = 0.2f;

    [Header("테스트 기능")]
    public bool enableDebugKeys = true;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        // 카메라 자동 연결
        if (cameraLook == null && Camera.main != null)
        {
            cameraLook =
                Camera.main.GetComponent<FirstPersonCameraLook>();
        }
    }

    /*void Update() // 테스트용
    {
        if (!enableDebugKeys ||
            Keyboard.current == null ||
            PlayerController.IsUIOpen)
        {
            return;
        }

        // H 키: 체력 10 감소
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(10);
        }

        // J 키: 체력 10 회복
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            Heal(10);
        }
    }*/

    // 체력 감소
    public void TakeDamage(float damage)
    {
        // 이미 체력이 0이거나 유효한 피해가 아니면 무시
        if (currentHealth <= 0f || damage <= 0f)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        UpdateHealthUI();

        // 피격 카메라 흔들림
        if (cameraLook != null)
        {
            cameraLook.ShakeCamera(
                hitShakeIntensity,
                hitShakeDuration
            );
        }

        // 효과음 재생
        if (audioManager != null)
        {
            if (currentHealth <= 0f)
            {
                // 죽는 효과음
                audioManager.PlaySFXByIndex(11);
            }
            else
            {
                // 맞는 효과음
                audioManager.PlaySFXByIndex(9);
            }
        }
    }

    // 체력 회복
    public void Heal(float amount)
    {
        if (amount <= 0f)
            return;

        currentHealth += amount;

        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }
}