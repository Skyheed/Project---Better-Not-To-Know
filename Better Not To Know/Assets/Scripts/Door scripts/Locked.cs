using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Locked : MonoBehaviour, IInteractable
{
    public Interactor interact;
    public GameObject dialogueBox;
    public DoorNew door;
    public string sentence;

    public bool unlock = false;

    private Dialogue dialogue;

    // Start is called before the first frame update
    void Start()
    {
        dialogue = dialogueBox.GetComponent<Dialogue>();
    }

    public void Interact()
    {
        if (interact.hasKey && unlock)
        {
            StartCoroutine(UnlockDoor());
        }
        else if (!interact.hasKey)
        {
            FindObjectOfType<AudioManager>().Play("Locked");
            dialogue.sentence = sentence;
            dialogue.StartDialogue();
        }
    }

    IEnumerator UnlockDoor()
    {
        FindObjectOfType<AudioManager>().Play("Unlock");
        yield return new WaitForSeconds(0.1f);
        door.enabled = true;
        Destroy(this);
    }
}
