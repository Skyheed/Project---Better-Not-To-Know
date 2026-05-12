using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalObstacle : MonoBehaviour, IInteractable
{
    public GameObject spotlight, battery, dialogueBox, elecSwitch;
    public BoxCollider col;

    public bool canEsc = false;
    public bool canInteract = true;
    public string sentence;
    public string sentenceTwo;

    private Dialogue dialogue;

    public GameObject boxesBefore;
    public GameObject boxesAfter;

    public GameObject MonsterAI;
    public GameObject monsterGate;
    public GameObject monsterGate2;

    public GameObject endScreen;

    // Start is called before the first frame update
    void Start()
    {
        dialogue = dialogueBox.GetComponent<Dialogue>();
        
        battery.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact()
    {
        if (canEsc && canInteract)
        {
            StartCoroutine(End());
        }
        else if (!canEsc && canInteract)
        {
            StartCoroutine(StartFinale());
        }
    }

    IEnumerator StartFinale()
    {
        dialogue.sentence = sentence;
        dialogue.StartDialogue();
        canInteract = false;
        gameObject.tag = "Untagged";
        yield return new WaitForSeconds(1.0f);
        dialogue.StopDialogue();
        FindObjectOfType<AudioManager>().Play("Pop");
        yield return new WaitForSeconds(0.5f);
        FindObjectOfType<AudioManager>().Play("Power Out");
        yield return new WaitForSeconds(1.0f);
        dialogue.sentence = sentenceTwo;
        dialogue.StartDialogue();
        spotlight.SetActive(false);
        battery.SetActive(true);
        boxesBefore.SetActive(false);
        boxesAfter.SetActive(true);
        MonsterAI.SetActive(true);
        monsterGate.SetActive(false);
        monsterGate2.SetActive(true);
    }

    IEnumerator End()
    {
        canEsc = false;
        canInteract = false;
        col.enabled = false;
        elecSwitch.transform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);
        FindObjectOfType<AudioManager>().Play("Pull Switch");
        gameObject.tag = "Untagged";
        endScreen.SetActive(true);
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("End Scene");
    }
}
