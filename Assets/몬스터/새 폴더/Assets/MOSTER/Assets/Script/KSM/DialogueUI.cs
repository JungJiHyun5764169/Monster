using UnityEngine;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueNameText;
    public TextMeshProUGUI dialogueText;

    public void ShowDialogue(string npcName, string line)
    {
        dialoguePanel.SetActive(true);
        dialogueNameText.text = npcName;
        dialogueText.text = line;
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}