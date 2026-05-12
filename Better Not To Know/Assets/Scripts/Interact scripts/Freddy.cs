using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Freddy : MonoBehaviour, IInteractable
{
    public GameObject dialogueBox;
    public string sentence;

    private Dialogue dialogueScript;

    void Start()
    {
        dialogueScript = dialogueBox.GetComponent<Dialogue>();
    }

    public void Interact()
    {
        FindObjectOfType<AudioManager>().Play("Honk");
        dialogueScript.sentence = sentence;
        dialogueScript.StartDialogue();
    }
}
