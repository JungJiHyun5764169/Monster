using UnityEngine;

public class EvidenceInteractable : MonoBehaviour, IInteractable
{
    [Header("증거물 정보")]
    public string evidenceID = "Evidence_01";
    public string evidenceName = "왕실의 비밀 편지";
    [TextArea]
    public string description = "왕국 내부의 배신자를 암시하는 내용이 적혀 있다.";

    [Header("37번: 은은한 Emission 맥동 설정")]
    public Renderer targetRenderer;
    public Color uncollectedEmissionColor = new Color(1f, 0.85f, 0.3f);
    public float minEmission = 0.05f;
    public float maxEmission = 0.2f;
    public float pulseSpeed = 2f;

    [Header("38번: 조사 전 반짝이 파티클 (자식 오브젝트 연결)")]
    public GameObject ambientSparkleVfx;

    [Header("04 & 38번: 발견 순간 터지는 이펙트 (선택)")]
    public GameObject discoverVfxPrefab;
    public float vfxLifeTime = 2f;

    private bool isCollected = false;
    private Material instanceMaterial;

    private void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponentInChildren<Renderer>();

        if (targetRenderer != null)
        {
            instanceMaterial = targetRenderer.material;
        }

        if (GameStateManager.Instance != null && GameStateManager.Instance.HasEvidence(evidenceID))
        {
            isCollected = true;
        }

        UpdateVisualState();
    }

    private void Update()
    {
        // 조사 전 상태일 때만 원래 텍스처가 보이도록 아주 약하게 반짝임
        if (!isCollected && instanceMaterial != null)
        {
            float pulse = Mathf.PingPong(Time.time * pulseSpeed, 1f);
            float intensity = Mathf.Lerp(minEmission, maxEmission, pulse);
            instanceMaterial.SetColor("_EmissionColor", uncollectedEmissionColor * intensity);
        }
    }

    public void Interact()
    {
        if (isCollected)
        {
            Debug.Log($"[이미 조사 완료] {evidenceName}: {description}");
            return;
        }

        isCollected = true;

        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.AddEvidence(evidenceID);
        }

        Debug.Log($"[새 증거 획득!] {evidenceName} - {description}");

        UpdateVisualState();

        if (discoverVfxPrefab != null)
        {
            GameObject vfx = Instantiate(discoverVfxPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
            Destroy(vfx, vfxLifeTime);
        }
    }

    private void UpdateVisualState()
    {
        // 38번: 조사 완료 시 맴돌던 파티클 끄기
        if (ambientSparkleVfx != null)
        {
            ambientSparkleVfx.SetActive(!isCollected);
        }

        if (instanceMaterial == null) return;

        // 37번: Emission 상태 전환
        if (!isCollected)
        {
            instanceMaterial.EnableKeyword("_EMISSION");
        }
        else
        {
            instanceMaterial.SetColor("_EmissionColor", Color.black);
            instanceMaterial.DisableKeyword("_EMISSION");
        }
    }
}