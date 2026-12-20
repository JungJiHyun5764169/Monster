
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPunch : MonoBehaviour
{
    [Header("공격 설정")]
    [SerializeField] Animator armsAnimator;
    [SerializeField] Camera cam;
    [SerializeField] float punchRange = 3f;
    [SerializeField] float cooldown = 1f;
    [SerializeField] int damage = 30;

    float nextTime;

    void Awake()
    {
        if (cam == null)
            cam = Camera.main;

        if (armsAnimator == null)
            armsAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        // 마우스 좌클릭으로 공격
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            Time.time >= nextTime)
        {
            nextTime = Time.time + cooldown;

            if (armsAnimator != null)
            {
                armsAnimator.SetTrigger("Punch");
            }
            else
            {
                Debug.LogWarning("Arms Animator가 연결되지 않았습니다.");
            }
        }
    }

    // 펀치 애니메이션의 Animation Event가 호출
    public void PunchHit()
    {
        if (cam == null)
        {
            Debug.LogWarning("Camera가 연결되지 않았습니다.");
            return;
        }

        Ray ray = new Ray(
            cam.transform.position,
            cam.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, punchRange))
        {
            Guard guard = hit.collider.GetComponentInParent<Guard>();

            if (guard != null)
            {
                guard.TakePunch(damage);
                Debug.Log("가드에게 펀치 공격 적중!");
            }
        }
    }
}
