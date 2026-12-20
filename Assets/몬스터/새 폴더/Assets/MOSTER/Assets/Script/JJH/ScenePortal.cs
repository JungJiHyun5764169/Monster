using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [Header("�̵��� �� �̸� (Build Profiles�� ��ϵ� �̸�)")]
    public string targetSceneName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            MoveToTargetScene();
        }
    }

    public void MoveToTargetScene()
    {
        SceneManager.LoadScene(targetSceneName);
    }
}