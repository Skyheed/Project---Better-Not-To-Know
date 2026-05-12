using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitLocked : MonoBehaviour, IInteractable
{
    public Interactor interact;
    public GameObject dialogueBox;
    public string sentence;

    public bool unlock = false;

    private Dialogue dialogue;

    public string sceneName = "CompleteScene";

    // Start is called before the first frame update
    void Start()
    {
        dialogue = dialogueBox.GetComponent<Dialogue>();
    }

    public void Interact()
    {
        if (interact.hasExitKey && unlock)
        {
            StartCoroutine(UnlockDoor());
        }
        else if (!interact.hasExitKey)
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
        SceneManager.LoadScene(sceneName);
    }
}
