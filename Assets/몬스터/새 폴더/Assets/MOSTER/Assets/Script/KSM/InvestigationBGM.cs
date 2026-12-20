using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(UnityEngine.AudioSource))]
public class InvestigationBGM : MonoBehaviour
{
    private static InvestigationBGM instance;

    private UnityEngine.AudioSource bgmSource;

    [Header("조사 배경음악 기본 볼륨")]
    [Range(0f, 1f)]
    public float investigationVolume = 0.25f;

    private void Awake()
    {
        // 이미 조사 음악이 재생 중이면 중복 생성 방지
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // 씬을 이동해도 음악 유지
        DontDestroyOnLoad(gameObject);

        bgmSource = GetComponent<UnityEngine.AudioSource>();

        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.spatialBlend = 0f;

        // 기본 볼륨 적용
        UpdateVolume();

        if (bgmSource.clip != null)
        {
            bgmSource.Play();
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Update()
    {
        // 설정창에서 변경한 BGM 볼륨 적용
        UpdateVolume();
    }

    private void UpdateVolume()
    {
        if (bgmSource == null)
            return;

        bgmSource.volume =
            PlayerPrefs.GetFloat("BGMVolume", 1f)
            * investigationVolume;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 왕궁 내부와 외부에서는 음악 유지
        if (scene.name == "Kingdom_Scene" ||
            scene.name == "KingdomOut_Scene")
        {
            return;
        }

        // 다른 씬으로 이동하면 조사 음악 종료
        bgmSource.Stop();
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (instance == this)
        {
            instance = null;
        }
    }
}