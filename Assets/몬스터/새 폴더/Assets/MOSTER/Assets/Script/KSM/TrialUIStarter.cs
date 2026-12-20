
using UnityEngine;

public class TrialUIStarter : MonoBehaviour
{
    public GameObject trialUI;

    private void Start()
    {
        PlayerController.IsUIOpen = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        trialUI.SetActive(true);
    }
}
