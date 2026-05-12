using SUPERCharacter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkingToMyself : MonoBehaviour, IInteractable
{
    public GameObject dialogueBox;
    public string sentence;

    private Dialogue dialogueScript;

    public bool NumObj1 = false;
    public bool NumObj2 = false;
    public bool NumObj3 = false;
    public bool NumObj4 = false;

    void Start()
    {
        dialogueScript = dialogueBox.GetComponent<Dialogue>();
    }

    public void Interact()
    {
        dialogueScript.sentence = sentence;
        dialogueScript.StartDialogue();
    }
}
