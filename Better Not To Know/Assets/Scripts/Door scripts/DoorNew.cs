using SUPERCharacter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorNew : MonoBehaviour, IInteractable
{
    private Animator anim;
    public bool canOpen = false;
    public bool open = true;
    public bool animCon = false;

    // Start is called before the first frame update
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        anim.SetBool("open", animCon);
    }

    public void Interact()
    {
        if (canOpen && !open)
        {
            anim.SetBool("open", true);
            FindObjectOfType<AudioManager>().Play("Open");
            open = true;
            canOpen = false;
        }
        else if (!canOpen && open)
        {
            anim.SetBool("open", false);
            FindObjectOfType<AudioManager>().Play("Close");
            open = false;
            canOpen = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Monster" && canOpen == true && open == false)
        {
            anim.SetBool("open", true);
            FindObjectOfType<AudioManager>().Play("Open");
            open = true;
            canOpen = false;
        }
    }
}
