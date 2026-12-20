using UnityEngine;

public class NPCAnimTrigger : MonoBehaviour
{
    Animator anim;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void PlayTalk()
    {
        if (anim != null) anim.SetTrigger("Talk");
    }
}