using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BedJumpscare : MonoBehaviour, IInteractable
{

    public Animator ani;
    public TalkingToMyself talk;
    public bool Jumpscared;

    // Start is called before the first frame update
    void Start()
    {
        talk.enabled = false;
        Jumpscared = false;
    }

    public void Interact()
    {
        Debug.Log("Jump em Freddy");

        if (!Jumpscared)
        {
            StartCoroutine(Jumpscare());
        }
    }

    IEnumerator Jumpscare()
    {
        ani.SetBool("activateDummy", true);
        FindObjectOfType<AudioManager>().Play("Jumpscare");
        Jumpscared = true;
        talk.enabled = true;
        Destroy(this);
        yield return null;
    }
}
