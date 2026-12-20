
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TrialUIController : MonoBehaviour
{
    [Header("재판 UI")]
    public GameObject dialoguePanel;
    public GameObject evidenceSelectionPanel;
    public GameObject submitEvidenceButton;

    [Header("증거 카드 버튼 8개")]
    public Button[] evidenceCardButtons;

    [Header("제출 완료 도장")]
    public GameObject[] submittedStamps = new GameObject[8];

    [Header("증인 대화 UI")]
    public GameObject witnessDialoguePanel;
    public TMPro.TMP_Text witnessNameText;
    public TMPro.TMP_Text witnessDialogueText;

    [Header("판사 대화 UI")]
    public TMPro.TMP_Text judgeNameText;
    public TMPro.TMP_Text judgeDialogueText;

    [Header("엔딩 시스템")]
    public TrialEndingController endingController;

    [Header("신뢰도 시스템")]
    public TrustSystem trustSystem;

    private Outline[] cardOutlines;

    private bool waitingForInput = true;
    private bool isWitnessTalking = false;
    private bool isJudgeTalking = false;

    // 이미 제출한 증거 기록
    private bool[] submittedEvidence = new bool[8];

    private int selectedIndex = -1;
    private int dialogueIndex = 0;

    // 현재 재판 질문 번호
    private int currentTrialQuestion = 0;

    // 정답 증거 제출 후 다음 질문으로 이동할지 여부
    private bool pendingQuestionAdvance = false;

    // 핵심 반박 성공 여부
    private bool coreRebuttalSucceeded = true;

    // 중요한 반박 실패 횟수
    private int rebuttalFailCount = 0;

    // 선택 증거 제출 개수
    private int optionalEvidenceCount = 0;

    // 재판 질문별 정답 증거 인덱스
    private int[] correctEvidenceIndexes =
    {
    1, // 고블린의 발자국
    2, // 찢어진 장갑
    4, // 루카스의 증언
    3, // 왕궁 출입 기록
    0, // 도리의 증언
    5, // 메릴의 증언
    6, // 왕실 문서
    7  // 수상한 열쇠
};

    // 재판장의 질문 8개
    private string[] trialQuestions =
    {
    "피고인 루크가 범행 현장에 있었다는 주장의 근거가 무엇인지 밝혀 주십시오. 현장에서 발견된 증거가 있습니까?",
    "현장에서 발견된 물건 중 피고인과 관련이 있다고 판단되는 물증이 있다면 제출하십시오.",
    "증인 루카스는 사건 당일 보관실 인근에서 고블린으로 보이는 인물을 목격했다고 진술했습니다. 변호인은 이 증언에 이의가 있습니까?",
    "사건 당일 왕궁 출입 기록을 확보했다고 들었습니다. 해당 기록을 통해 무엇을 입증하고자 하는지 설명하십시오.",
    "피고인 외에 사건 당일 왕궁에서 수상한 인물을 목격했다는 증인이 있습니까?",
    "왕궁 내부에서 사건과 관련된 수상한 움직임을 목격한 증인이 있습니까?",
    "피고인의 범행 동기와 관련하여 다른 가능성을 제시할 자료가 있다면 제출하십시오.",
    "사건 현장이나 관련 장소에 접근할 수 있었던 인물의 범위를 좁힐 만한 증거가 있습니까?"
};

    private string[] currentDialogue;

    private string[] evidenceNames =
    {
        "도리의 증언",
        "고블린의 발자국",
        "찢어진 장갑",
        "왕궁 출입 기록",
        "루카스의 증언",
        "메릴의 증언",
        "왕실 문서",
        "수상한 열쇠"
    };

    private void Start()
    {
        // 재판 시작 화면
        dialoguePanel.SetActive(true);
        evidenceSelectionPanel.SetActive(false);
        submitEvidenceButton.SetActive(false);
        witnessDialoguePanel.SetActive(false);
        // 재판 시작 단계 저장
        GameProgressData.SetStage(3);

        submitEvidenceButton.GetComponent<Button>().interactable = false;

        // 재판 시작 시 모든 도장 숨기기
        if (submittedStamps != null)
        {
            for (int i = 0; i < submittedStamps.Length; i++)
            {
                if (submittedStamps[i] != null)
                {
                    submittedStamps[i].SetActive(false);
                }
            }
        }

        // 카드별 Outline 설정
        cardOutlines = new Outline[evidenceCardButtons.Length];

        for (int i = 0; i < evidenceCardButtons.Length; i++)
        {
            int index = i;

            // 획득한 증거만 표시하기
            evidenceCardButtons[i].gameObject.SetActive(
                EvidenceData.IsCollected(i)
            );

            cardOutlines[i] =
                evidenceCardButtons[i].GetComponent<Outline>();

            if (cardOutlines[i] != null)
            {
                cardOutlines[i].enabled = false;
            }
            else
            {
                Debug.LogError("Outline이 없는 카드: " + i);
            }

            evidenceCardButtons[i].onClick.AddListener(() =>
            {
                SelectEvidence(index);
            });
        }

        waitingForInput = true;
    }


    private void Update()
    {
        bool advanceDialogue = false;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            advanceDialogue = true;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            advanceDialogue = true;
        }

        if (!advanceDialogue)
            return;

        // 증인 대사 중
        if (isWitnessTalking)
        {
            NextWitnessDialogue();
            return;
        }

        // 판사 대사 중
        if (isJudgeTalking)
        {
            NextJudgeDialogue();
            return;
        }

        // 첫 재판 안내
        if (waitingForInput)
        {
            ShowEvidenceSelection();
            return;
        }
    }


    // 첫 재판 질문과 증거 선택 화면 표시
    private void ShowEvidenceSelection()
    {
        waitingForInput = false;

        // 첫 번째 재판 질문 표시
        ShowNextTrialQuestion();

        Debug.Log("첫 번째 재판 질문 표시");
    }

    // 증거 카드 선택
    private void SelectEvidence(int index)
    {
        if (isWitnessTalking)
            return;

        // 이미 제출한 증거는 선택할 수 없음
        if (submittedEvidence[index])
        {
            Debug.Log("이미 제출한 증거입니다.");
            return;
        }

        selectedIndex = index;

        // 모든 테두리 끄기
        for (int i = 0; i < cardOutlines.Length; i++)
        {
            if (cardOutlines[i] != null)
                cardOutlines[i].enabled = false;
        }

        // 선택한 카드만 테두리 켜기
        if (cardOutlines[selectedIndex] != null)
            cardOutlines[selectedIndex].enabled = true;

        submitEvidenceButton.GetComponent<Button>().interactable = true;

        Debug.Log("선택한 증거: " + evidenceNames[selectedIndex]);
    }

    // 현재 재판 질문의 정답 증거인지 확인
    private bool IsCorrectEvidence(int evidenceIndex)
    {
        if (currentTrialQuestion < 0 ||
            currentTrialQuestion >= correctEvidenceIndexes.Length)
        {
            return false;
        }

        return evidenceIndex ==
               correctEvidenceIndexes[currentTrialQuestion];
    }

    // 증거 제출
    public void SubmitEvidence()
    {
        if (selectedIndex == -1)
        {
            Debug.Log("먼저 증거를 선택해 주세요.");
            return;
        }

        if (isWitnessTalking)
            return;

        // 정답 증거인지 확인
        if (!IsCorrectEvidence(selectedIndex))
        {
            rebuttalFailCount++;

            Debug.Log("잘못된 증거입니다. 실패 횟수: " + rebuttalFailCount);

            ShowJudgeResponse(new string[]
            {
        "변호인, 제출한 증거는 현재 질문에 대한 답변이 되지 않습니다.",
        "질문에 맞는 증거를 다시 제출하십시오."
            });

            return;
        }

        // 정답 증거 제출 처리
        Debug.Log("정답 증거 제출: " + evidenceNames[selectedIndex]);

        // 정답 증거 제출 시 신뢰도 12.5% 증가
        if (trustSystem != null)
        {
            trustSystem.AddTrust(12.5f);
        }

        submittedEvidence[selectedIndex] = true;

        // 선택 증거 제출 개수 기록
        if (selectedIndex >= 5 && selectedIndex <= 7)
        {
            optionalEvidenceCount++;
            Debug.Log("선택 증거 제출 개수: " + optionalEvidenceCount);
        }

        // 대화가 끝난 뒤 다음 질문으로 이동하도록 설정
        pendingQuestionAdvance = true;

        // 제출한 카드 비활성화
        evidenceCardButtons[selectedIndex].interactable = false;

        // 도장 표시
        if (submittedStamps != null &&
            selectedIndex < submittedStamps.Length &&
            submittedStamps[selectedIndex] != null)
        {
            submittedStamps[selectedIndex].SetActive(true);
        }


        switch (selectedIndex)
        {
            case 0:
                ShowWitness(
                    "도리",
                    new string[]
                    {
                        "저는 사건 당일 왕궁 앞에서 장사를 하고 있었습니다.",
                        "그때 누군가 왕궁 뒤편에서 급하게 빠져나가는 모습을 보았습니다.",
                        "얼굴은 정확히 보지 못했지만, 수상한 행동이었습니다."
                    }

                );
                break;

            case 1:
                ShowJudgeResponse(new string[]
                {
        "고블린의 발자국이 발견되었다는 것이군요.",
        "하지만 발자국만으로 루크가 범인이라고 단정할 수는 없습니다."
                });
                break;

            case 2:
                ShowJudgeResponse(new string[]
                {
        "찢어진 장갑이라...",
        "누군가 의도적으로 고블린의 흔적을 남겼을 가능성도 있겠군요."
                });
                break;

            case 3:
                ShowJudgeResponse(new string[]
                {
        "왕궁 출입 기록을 제출했군요.",
        "사건 당일 누가 왕궁에 드나들었는지 확인할 필요가 있겠습니다."
                });
                break;

            case 4:
                ShowWitness(
                    "루카스",
                    new string[]
                    {
                        "저는 사건 당일 왕궁 창고 근처에서 경비를 서고 있었습니다.",
                        "그곳에서 누군가를 목격한 것은 사실입니다.",
                        "하지만 얼굴을 정확히 확인하지 못했기 때문에 그 사람이 루크였다고 확신할 수는 없습니다."
                    }
                );
                break;

            case 5:
                ShowWitness(
                    "메릴",
                    new string[]
                    {
                        "저는 사건 당일 왕궁 내부에서 일을 하고 있었습니다.",
                        "그때 수상한 인물이 아르덴 집무실 방향으로 향하는 모습을 보았습니다.",
                        "당시에는 별일 아니라고 생각했지만, 지금 생각해 보면 이상한 행동이었습니다."
                    }
                );
                break;

            case 6:
                ShowJudgeResponse(new string[]
                {
        "왕실 문서라니, 중요한 자료일 수도 있겠군요.",
        "이 문서가 사건의 동기를 밝혀 줄 수 있을지 살펴보겠습니다."
                });
                break;

            case 7:
                ShowJudgeResponse(new string[]
                {
        "수상한 열쇠를 발견했군요.",
        "이 열쇠가 어디에 사용되는지 확인해야겠습니다."
                });
                break;

            default:
                Debug.Log("이 증거에는 현재 연결된 증인 대사가 없습니다.");
                break;
        }

    }

    // 필수 증거 5개를 모두 제출했는지 확인
    private bool IsAllRequiredEvidenceSubmitted()
    {
        for (int i = 0; i < 5; i++)
        {
            if (!submittedEvidence[i])
            {
                return false;
            }
        }

        return true;
    }

    // 재판 결과 판정
    private void CheckTrialEnding()
    {
        // 재판 종료 단계 저장
        GameProgressData.SetStage(4);

        // 중요한 반박에 3회 이상 실패하면 배드 엔딩
        if (rebuttalFailCount >= 3)
        {
            Debug.Log("배드 엔딩: 반박 실패");
            endingController.ShowEnding("Bad");
            return;
        }

        // 필수 증거 제출 여부 확인
        if (!IsAllRequiredEvidenceSubmitted())
        {
            Debug.Log("배드 엔딩: 필수 증거 부족");
            endingController.ShowEnding("Bad");
            return;
        }

        // 현재 신뢰도 확인
        float currentTrust = 0f;

        if (trustSystem != null)
        {
            currentTrust = trustSystem.trust;
        }

        Debug.Log("최종 신뢰도: " + currentTrust);

        // 선택 증거 2개 이상 + 신뢰도 70% 이상이면 진엔딩
        if (optionalEvidenceCount >= 2 && currentTrust >= 70f)
        {
            Debug.Log("진엔딩");
            endingController.ShowEnding("True");
        }
        else
        {
            Debug.Log("일반 엔딩");
            endingController.ShowEnding("Normal");
        }
    }

    // 판사 반응 대사 표시
    private void ShowJudgeResponse(string[] dialogues)
    {
        // 증거 카드 판과 제출 버튼 숨기기
        evidenceSelectionPanel.SetActive(false);
        submitEvidenceButton.SetActive(false);

        // 판사 대화창 표시
        dialoguePanel.SetActive(true);

        judgeNameText.text = "판사";

        currentDialogue = dialogues;
        dialogueIndex = 0;

        judgeDialogueText.text = currentDialogue[dialogueIndex];

        waitingForInput = false;
        PlayerController.IsUIOpen = true;
        isWitnessTalking = false;
        isJudgeTalking = true;
    }

    // 증인 등장 및 첫 대사 표시
    private void ShowWitness(string witnessName, string[] dialogues)
    {
        // 증거 카드 판과 제출 버튼 숨기기
        evidenceSelectionPanel.SetActive(false);
        submitEvidenceButton.SetActive(false);

        // 증인 대화창 표시
        witnessDialoguePanel.SetActive(true);

        witnessNameText.text = witnessName;

        currentDialogue = dialogues;
        dialogueIndex = 0;

        witnessDialogueText.text = currentDialogue[dialogueIndex];

        isWitnessTalking = true;
        PlayerController.IsUIOpen = true;
    }

    // 다음 증인 대사 표시
    private void NextWitnessDialogue()
    {
        dialogueIndex++;

        if (dialogueIndex >= currentDialogue.Length)
        {
            CloseWitnessDialogue();
            return;
        }

        witnessDialogueText.text = currentDialogue[dialogueIndex];
    }

    // 증인 대화 종료
    private void CloseWitnessDialogue()
    {
        witnessDialoguePanel.SetActive(false);
        isWitnessTalking = false;
        PlayerController.IsUIOpen = false;

        selectedIndex = -1;

        // 선택 테두리 끄기
        for (int i = 0; i < cardOutlines.Length; i++)
        {
            if (cardOutlines[i] != null)
                cardOutlines[i].enabled = false;
        }

        // 정답 증거를 제출한 경우에만 다음 질문으로 이동
        if (pendingQuestionAdvance)
        {
            currentTrialQuestion++;
            pendingQuestionAdvance = false;
        }

        ShowNextTrialQuestion();

        Debug.Log("증인 대화 종료");
    }

    // 다음 판사 대사 표시
    private void NextJudgeDialogue()
    {
        dialogueIndex++;

        // 마지막 대사까지 끝났는지 확인
        if (dialogueIndex >= currentDialogue.Length)
        {
            CloseJudgeDialogue();
            return;
        }

        judgeDialogueText.text = currentDialogue[dialogueIndex];
    }

    // 다음 재판 질문 표시
    private void ShowNextTrialQuestion()
    {
        PlayerController.IsUIOpen = true;
        // 수집하지 않은 선택 증거 질문은 건너뛰기
        while (currentTrialQuestion >= 5 &&
               currentTrialQuestion < correctEvidenceIndexes.Length &&
               !EvidenceData.IsCollected(
                   correctEvidenceIndexes[currentTrialQuestion]))
        {
            Debug.Log("수집하지 않은 선택 증거 질문 건너뛰기: "
                + currentTrialQuestion);

            currentTrialQuestion++;
        }

        // 모든 질문이 끝났는지 확인
        if (currentTrialQuestion >= trialQuestions.Length)
        {
            Debug.Log("모든 재판 질문이 끝났습니다.");

            // 재판 결과 판정
            CheckTrialEnding();

            // 재판 UI 닫기
            dialoguePanel.SetActive(false);
            evidenceSelectionPanel.SetActive(false);
            submitEvidenceButton.SetActive(false);
            witnessDialoguePanel.SetActive(false);

            return;
        }


        // 판사 대화 중에는 증거 선택창 숨기기
        dialoguePanel.SetActive(true);
        evidenceSelectionPanel.SetActive(false);
        submitEvidenceButton.SetActive(false);

        // 판사 질문 표시
        judgeNameText.text = "판사";

        // 현재 질문을 대화 배열에 저장
        currentDialogue = new string[]
        {
    trialQuestions[currentTrialQuestion]
        };

        dialogueIndex = 0;
        judgeDialogueText.text = currentDialogue[dialogueIndex];

        // 대화 상태 설정
        isJudgeTalking = true;
        isWitnessTalking = false;
        selectedIndex = -1;

        // 질문이 끝날 때까지 증거 선택창 숨기기
        evidenceSelectionPanel.SetActive(false);
        submitEvidenceButton.SetActive(false);

        submitEvidenceButton.GetComponent<Button>().interactable = false;

        Debug.Log("현재 재판 질문 번호: " + currentTrialQuestion);
    }

    // 판사 대화 종료
    private void CloseJudgeDialogue()
    {
        dialoguePanel.SetActive(false);
        isJudgeTalking = false;
        PlayerController.IsUIOpen = false;

        selectedIndex = -1;

        if (pendingQuestionAdvance)
        {
            currentTrialQuestion++;
            pendingQuestionAdvance = false;

            ShowNextTrialQuestion();
        }
        else
        {
            evidenceSelectionPanel.SetActive(true);
            submitEvidenceButton.SetActive(true);
            submitEvidenceButton.GetComponent<Button>().interactable = false;
        }

        Debug.Log("판사 대화 종료");
    }
}
