using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [Header("설정 UI")]
    public GameObject settingsPanel;
    public GameObject dimBackground;

    [Header("이어하기 버튼")]
    public Button continueButton;

    private void Start()
    {
        if (continueButton != null)
        {
            continueButton.interactable =
                GameProgressData.HasSaveData();
        }
    }

    // 새 게임 시작
    public void StartGame()
    {
        EvidenceData.ResetData();
        GameProgressData.ResetStage();
        GameProgressData.ResetScene();

        SceneManager.LoadScene("Intro_Scene");
    }

    // 이어하기
    public void ContinueGame()
    {
        if (!GameProgressData.HasSaveData())
            return;

        EvidenceData.LoadData();
        GameProgressData.LoadStage();

        SceneManager.LoadScene(
            GameProgressData.GetSavedScene()
        );
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();
        Application.Quit();
    }

    public void OpenSettings()
    {
        dimBackground.SetActive(true);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        dimBackground.SetActive(false);
    }

    private void Update()
    {
        if (settingsPanel != null &&
            settingsPanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseSettings();
        }
    }
}