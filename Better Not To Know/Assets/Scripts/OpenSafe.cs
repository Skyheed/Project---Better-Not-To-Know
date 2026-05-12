using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenSafe : MonoBehaviour, IInteractable
{
    public GameObject KeyPadObj;
    public Keypad keyPad;
    public GameObject dialogueBox;
    public string sentence;

    private Dialogue dialogue;

    private void Start()
    {
        dialogue = dialogueBox.GetComponent<Dialogue>();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Interact()
    {
        if (keyPad.hasHand)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            KeyPadObj.SetActive(true);
        }  
        else if (!keyPad.hasHand)
        {
            dialogue.sentence = sentence;
            dialogue.StartDialogue();
        }
    }
}
