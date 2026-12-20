using UnityEngine;
using UnityEngine.SceneManagement;

public class TrialEndingController : MonoBehaviour
{
    public GameObject endingPanel;

    public TMPro.TMP_Text endingTitleText;
    public TMPro.TMP_Text endingDescriptionText;

    private void Start()
    {
        endingPanel.SetActive(false);
    }

    public void ShowEnding(string endingType)
    {
        endingPanel.SetActive(true);

        switch (endingType)
        {
            case "True":
                endingTitleText.text = "TRUE ENDING";
                endingDescriptionText.text =
                    "루크의 누명이 벗겨졌습니다!\n아르덴의 범죄가 밝혀지고 진범은 체포되었습니다.";
                break;

            case "Normal":
                endingTitleText.text = "NORMAL ENDING";
                endingDescriptionText.text =
                    "루크는 무죄 판결을 받았습니다.\n하지만 진범의 정체는 밝혀지지 않았습니다.";
                break;

            case "Bad":
                endingTitleText.text = "BAD ENDING";
                endingDescriptionText.text =
                    "변호에 실패했습니다.\n루크는 범인으로 판결받았습니다.";
                break;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayerController.IsUIOpen = true;
    }

    public void RestartGame()
    {
        Debug.Log("처음으로 버튼 클릭!");

        PlayerController.IsUIOpen = false;

        SceneManager.LoadScene("KingdomOut_Scene");

        Debug.Log("씬 전환 명령 실행!");
    }

    public void QuitGame()
    {
        Debug.Log("게임 종료 버튼 클릭 확인!");
        Application.Quit();
    }
}