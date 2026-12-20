
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class IntroTypewriter : MonoBehaviour
{
    [Header("인트로 글자")]
    public TMP_Text introText;

    [Header("글자 출력 설정")]
    public float typingSpeed = 0.05f;
    public float lineDelay = 2f;

    [Header("타자기 효과음")]
    public AudioSource typingAudioSource;
    public AudioClip typingSound;

    [Range(0f, 1f)]
    public float typingVolume = 0.3f;

    [Header("다음 Scene 이름")]
    public string nextSceneName = "KingdomOut_Scene";

    [Header("인트로 문장")]
    [TextArea(2, 4)]
    public string[] introLines =
    {
        "오래전, 인간과 몬스터는 서로를 적으로 여겼다.",
        "끝없는 전쟁 속에서 수많은 생명이 희생되었다.",
        "그러나 긴 전쟁 끝에 두 종족은 평화를 선택했다.",
        "인간과 몬스터는 평화 조약을 맺었다.",
        "그 약속의 상징으로 평화의 인장이 만들어졌다.",
        "하지만 평화는 모두에게 환영받지 못했다.",
        "그러던 어느 날, 왕궁에 보관되어 있던 평화의 인장이 사라졌다.",
        "현장에는 고블린의 발자국과 찢어진 장갑이 발견되었다.",
        "그리고 범인으로 지목된 것은 고블린, 루크였다.",
        "이제 당신이 그의 변호를 맡게 되었다.",
        "숨겨진 진실을 찾고, 증거를 모아 무죄를 증명하라."
    };

    private int currentLine = 0;
    private bool isTyping = false;
    private bool isFinished = false;
    private bool inputHandled = false;

    private Coroutine typingCoroutine;

    void Start()
    {
        if (introText == null)
        {
            introText = GetComponent<TMP_Text>();
        }

        if (introText == null)
        {
            Debug.LogError("IntroText가 연결되지 않았습니다!");
            return;
        }

        introText.alignment = TextAlignmentOptions.Center;
        introText.textWrappingMode = TextWrappingModes.Normal;

        if (typingAudioSource == null)
        {
            typingAudioSource = GetComponent<AudioSource>();
        }

        if (typingAudioSource != null)
        {
            typingAudioSource.playOnAwake = false;
            typingAudioSource.loop = false;
            typingAudioSource.spatialBlend = 0f;
        }

        ShowLine();
    }

    void Update()
    {
        if (isFinished)
            return;

        bool inputPressed = false;

        // 키보드 입력
        if (Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame)
        {
            inputPressed = true;
        }

        // 마우스 입력
        if (Mouse.current != null &&
            (Mouse.current.leftButton.wasPressedThisFrame ||
             Mouse.current.rightButton.wasPressedThisFrame ||
             Mouse.current.middleButton.wasPressedThisFrame ||
             Mouse.current.backButton.wasPressedThisFrame ||
             Mouse.current.forwardButton.wasPressedThisFrame))
        {
            inputPressed = true;
        }

        if (inputPressed && !inputHandled)
        {
            inputHandled = true;
            NextLine();
        }

        if (!inputPressed)
        {
            inputHandled = false;
        }
    }

    void ShowLine()
    {
        if (currentLine >= introLines.Length)
        {
            LoadNextScene();
            return;
        }

        typingCoroutine = StartCoroutine(
            TypeLine(introLines[currentLine])
        );
    }

    IEnumerator TypeLine(string line)
    {
        isTyping = true;

        introText.text = line;
        introText.maxVisibleCharacters = 0;

        // 타이핑 시작 시 소리 재생
        if (typingSound != null && typingAudioSource != null)
        {
            typingAudioSource.clip = typingSound;
            typingAudioSource.volume = typingVolume;
            typingAudioSource.loop = true;
            typingAudioSource.Play();
        }

        for (int i = 0; i <= line.Length; i++)
        {
            introText.maxVisibleCharacters = i;

            yield return new WaitForSeconds(typingSpeed);
        }

        // 문장이 완성되면 소리 정지
        StopTypingSound();

        isTyping = false;

        yield return new WaitForSeconds(lineDelay);

        if (!isFinished && !isTyping)
        {
            currentLine++;
            ShowLine();
        }
    }

    void NextLine()
    {
        if (isTyping)
        {
            // 타이핑 중 입력하면 현재 문장 완성
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            introText.maxVisibleCharacters = int.MaxValue;

            StopTypingSound();

            isTyping = false;

            typingCoroutine = StartCoroutine(WaitForNextLine());
        }
        else
        {
            // 문장이 완성된 상태에서 입력하면 다음 문장
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            StopTypingSound();

            currentLine++;
            ShowLine();
        }
    }

    IEnumerator WaitForNextLine()
    {
        yield return new WaitForSeconds(lineDelay);

        if (!isFinished)
        {
            currentLine++;
            ShowLine();
        }
    }

    void StopTypingSound()
    {
        if (typingAudioSource != null)
        {
            typingAudioSource.Stop();
            typingAudioSource.loop = false;
        }
    }

    void LoadNextScene()
    {
        if (isFinished)
            return;

        isFinished = true;

        StopTypingSound();

        SceneManager.LoadScene(nextSceneName);
    }
}
