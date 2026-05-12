using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BatteryScript : MonoBehaviour, IInteractable
{
    public FinalObstacle finale;
    public GameObject dialogueBox, battery, elecSwitch;

    BoxCollider col;

    public string sentence;

    private Dialogue dialogue;

    // Start is called before the first frame update
    void Start()
    {
        dialogue = dialogueBox.GetComponent<Dialogue>();

        col = GetComponent<BoxCollider>();
    }

    public void Interact()
    {
        StartCoroutine(PickUp());
    }

    IEnumerator PickUp()
    {
        FindObjectOfType<AudioManager>().Play("Pick up");
        dialogue.sentence = sentence;
        dialogue.StartDialogue();
        battery.SetActive(false);
        col.enabled = false;
        elecSwitch.tag = "Interactable";
        finale.canInteract = true;
        finale.canEsc = true;
        yield return new WaitForSeconds(5.0f);
        gameObject.SetActive(false);
    }
}
