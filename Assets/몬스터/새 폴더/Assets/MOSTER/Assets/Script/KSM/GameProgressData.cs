using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameProgressData
{
    public static int currentStage = 0;

    private const string SAVE_KEY = "CurrentGameStage";
    private const string SCENE_KEY = "LastSavedScene";

    static GameProgressData()
    {
        LoadStage();
    }

    // 게임 실행 시 씬 이동 감지
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        LoadStage();

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // 씬 이동 시 자동 저장
    private static void OnSceneLoaded(
        Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Intro_Scene" ||
            scene.name == "Kingdom_Scene" ||
            scene.name == "KingdomOut_Scene" ||
            scene.name == "Trial_Scene")
        {
            SaveScene(scene.name);
        }
    }

    // 사건 진행 단계 저장
    public static void SetStage(int stage)
    {
        currentStage = stage;

        PlayerPrefs.SetInt(SAVE_KEY, currentStage);
        PlayerPrefs.Save();
    }

    // 사건 진행 단계 불러오기
    public static void LoadStage()
    {
        currentStage =
            PlayerPrefs.GetInt(SAVE_KEY, 0);
    }

    // 사건 진행 단계 초기화
    public static void ResetStage()
    {
        currentStage = 0;

        PlayerPrefs.DeleteKey(SAVE_KEY);
        PlayerPrefs.Save();
    }

    // 현재 씬 저장
    public static void SaveScene(string sceneName)
    {
        PlayerPrefs.SetString(SCENE_KEY, sceneName);
        PlayerPrefs.Save();

        Debug.Log("씬 저장 완료: " + sceneName);
    }

    // 마지막 씬 불러오기
    public static string GetSavedScene()
    {
        return PlayerPrefs.GetString(
            SCENE_KEY, "Intro_Scene"
        );
    }

    // 저장 데이터 확인
    public static bool HasSaveData()
    {
        return PlayerPrefs.HasKey(SCENE_KEY) &&
               currentStage < 4;
    }

    // 저장된 씬 초기화
    public static void ResetScene()
    {
        PlayerPrefs.DeleteKey(SCENE_KEY);
        PlayerPrefs.Save();
    }
}