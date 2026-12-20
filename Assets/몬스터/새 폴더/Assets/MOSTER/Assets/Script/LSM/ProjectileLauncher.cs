
using UnityEngine;
using UnityEngine.InputSystem;

public class ProjectileLauncher : MonoBehaviour
{
    [Header("공격 프리팹")]
    public GameObject normalProjectilePrefab;
    public GameObject specialProjectilePrefab;

    [Header("발사 위치")]
    public Transform firePoint;

    [Header("일반 공격")]
    public float attackCooldown = 1f;
    public int normalDamage = 1;

    [Header("특수 공격")]
    public Key specialAttackKey = Key.R;
    public float specialCooldown = 3f;
    public int specialDamage = 3;

    [Header("효과음")]
    public AudioManager audioManager;

    private float lastAttackTime = -1f;
    private float lastSpecialTime = -1f;

    private bool wasGameplayInput = false;

    void Update()
    {
        bool canAttack =
            !PlayerController.IsUIOpen &&
            Cursor.lockState == CursorLockMode.Locked;

        if (!canAttack)
        {
            wasGameplayInput = false;
            return;
        }

        // 게임 입력이 다시 활성화된 첫 프레임은 입력을 받지 않음
        if (!wasGameplayInput)
        {
            wasGameplayInput = true;
            return;
        }

        // 일반 공격: 마우스 왼쪽 클릭
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Fire(
                normalProjectilePrefab,
                normalDamage,
                attackCooldown,
                false
            );
        }

        // 특수 공격: R 키
        if (Keyboard.current != null &&
            Keyboard.current[specialAttackKey].wasPressedThisFrame)
        {
            Fire(
                specialProjectilePrefab,
                specialDamage,
                specialCooldown,
                true
            );
        }
    }

    void Fire(
        GameObject selectedPrefab,
        int damage,
        float cooldown,
        bool isSpecial
    )
    {
        if (selectedPrefab == null)
        {
            Debug.LogWarning(
                isSpecial
                ? "특수 공격 프리팹이 연결되지 않았습니다."
                : "일반 공격 프리팹이 연결되지 않았습니다."
            );
            return;
        }

        if (firePoint == null)
        {
            Debug.LogWarning("FirePoint가 연결되지 않았습니다.");
            return;
        }

        // 공격 쿨타임 확인
        if (isSpecial)
        {
            if (Time.time < lastSpecialTime + cooldown)
                return;
        }
        else
        {
            if (Time.time < lastAttackTime + cooldown)
                return;
        }

        // 선택한 공격 프리팹 생성
        GameObject projectile = Instantiate(
            selectedPrefab,
            firePoint.position,
            firePoint.rotation
        );

        MagicProjectile magic =
            projectile.GetComponent<MagicProjectile>();

        if (magic == null)
        {
            Debug.LogError(
                selectedPrefab.name +
                "에 MagicProjectile 스크립트가 없습니다."
            );

            Destroy(projectile);
            return;
        }

        // 공격력 설정
        magic.damage = damage;

        // 플레이어가 발사한 투사체임을 전달
        magic.Launch(firePoint.forward, transform);

        // 효과음 재생
        if (audioManager != null)
        {
            audioManager.PlaySFXByIndex(10);
        }

        // 쿨타임 기록
        if (isSpecial)
        {
            lastSpecialTime = Time.time;
            Debug.Log("특수 공격 발사! 데미지: " + damage);
        }
        else
        {
            lastAttackTime = Time.time;
            Debug.Log("일반 공격 발사! 데미지: " + damage);
        }
    }
}
