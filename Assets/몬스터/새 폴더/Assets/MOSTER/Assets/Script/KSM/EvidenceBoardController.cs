using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class EvidenceBoardController : MonoBehaviour
{
    [Header("효과음")]
    public AudioManager audioManager;

    [Header("증거 상세 설명창")]
    public GameObject detailPanel;
    public GameObject dimBackground;

    [Header("증거 보드")]
    public GameObject evidenceBoard;

    [Header("증거 카드 8개")]
    public Button[] evidenceButtons;

    [Header("증거 상세 텍스트")]
    public TMP_Text evidenceTitle;
    public TMP_Text evidenceLocation;
    public TMP_Text evidenceUse;

    [Header("증거 이미지")]
    public Image evidenceImage;
    public Sprite[] evidenceImages;

    [Header("재판 시작 버튼")]
    public Button trialStartButton;

    [Header("증거 수집 여부")]
    public bool[] collectedEvidence = new bool[8];

    private EvidenceCatalog catalog;

    private void Start()
    {
        catalog = EvidenceCatalog.GetCatalog();

        if (catalog == null)
        {
            Debug.LogError("EvidenceCatalog 에셋을 찾을 수 없습니다.");
        }

        PlayerController.IsUIOpen = false;

        evidenceBoard.SetActive(false);
        detailPanel.SetActive(false);
        dimBackground.SetActive(false);

        RefreshEvidence();

        // 증거 카드 클릭 기능 연결
        for (int i = 0; i < evidenceButtons.Length; i++)
        {
            int index = i;

            evidenceButtons[i].onClick.AddListener(() =>
            {
                if (EvidenceData.IsCollected(index))
                {
                    ShowDetail(index);
                }
            });
        }
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // Q키로 증거 보드 열기 / 닫기
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (PlayerController.IsUIOpen &&
                !evidenceBoard.activeSelf)
            {
                return;
            }

            if (evidenceBoard.activeSelf)
            {
                CloseEvidenceBoard();
            }
            else
            {
                OpenEvidenceBoard();
            }
        }
    }

    // 증거 상세 설명 표시
    private void ShowDetail(int index)
    {
        if (catalog == null)
            return;

        EvidenceInfo info = catalog.GetEvidence(index);

        if (info == null)
            return;

        dimBackground.SetActive(true);
        detailPanel.SetActive(true);

        evidenceTitle.text = info.evidenceName;
        evidenceLocation.text = info.location;
        evidenceUse.text = info.description;

        // ScriptableObject 이미지 우선 사용
        if (info.image != null)
        {
            evidenceImage.sprite = info.image;
        }
        // 기존 Inspector 이미지 사용
        else if (index < evidenceImages.Length)
        {
            evidenceImage.sprite = evidenceImages[index];
        }
        else
        {
            evidenceImage.sprite = null;
        }

        ShowMouseCursor();
    }

    // 설명창 닫기
    public void CloseDetail()
    {
        detailPanel.SetActive(false);
        dimBackground.SetActive(false);

        ShowMouseCursor();
    }

    private void ShowMouseCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void HideMouseCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // 증거 수집
    public void CollectEvidence(int index)
    {
        if (index < 0 || index >= collectedEvidence.Length)
            return;

        if (EvidenceData.IsCollected(index))
            return;

        EvidenceData.Collect(index);

        if (audioManager != null)
        {
            audioManager.PlaySFXByIndex(1);
        }

        RefreshEvidence();
    }

    // 필수 증거 확인
    private bool HasAllRequiredEvidence()
    {
        return EvidenceData.IsAllRequiredEvidenceCollected();
    }

    // 재판 시작
    public void StartTrial()
    {
        if (!HasAllRequiredEvidence())
        {
            Debug.Log("필수 증거를 모두 수집해야 합니다.");
            return;
        }

        SceneManager.LoadScene("Trial_Scene");
    }

    // 증거 보드 갱신
    private void RefreshEvidence()
    {
        for (int i = 0; i < collectedEvidence.Length; i++)
        {
            collectedEvidence[i] =
                EvidenceData.IsCollected(i);

            if (i < evidenceButtons.Length &&
                evidenceButtons[i] != null)
            {
                evidenceButtons[i].gameObject.SetActive(
                    collectedEvidence[i]
                );
            }
        }

        trialStartButton.interactable =
            HasAllRequiredEvidence();
    }

    // 증거 보드 열기
    public void OpenEvidenceBoard()
    {
        RefreshEvidence();

        evidenceBoard.SetActive(true);
        PlayerController.IsUIOpen = true;

        if (audioManager != null)
        {
            audioManager.PlaySFXByIndex(2);
        }

        ShowMouseCursor();
    }

    // 증거 보드 닫기
    public void CloseEvidenceBoard()
    {
        detailPanel.SetActive(false);
        dimBackground.SetActive(false);
        evidenceBoard.SetActive(false);

        PlayerController.IsUIOpen = false;

        if (audioManager != null)
        {
            audioManager.PlaySFXByIndex(2);
        }

        HideMouseCursor();
    }
}