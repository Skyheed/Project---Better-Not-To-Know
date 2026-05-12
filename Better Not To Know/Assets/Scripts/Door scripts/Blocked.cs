using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blocked : MonoBehaviour, IInteractable
{
    public GameObject dialogueBox;
    public string sentence;

    private Dialogue dialogue;

    // Start is called before the first frame update
    void Start()
    {
        dialogue = dialogueBox.GetComponent<Dialogue>();
    }

    public void Interact()
    {
        FindObjectOfType<AudioManager>().Play("Locked");
        dialogue.sentence = sentence;
        dialogue.StartDialogue();
    }
}
