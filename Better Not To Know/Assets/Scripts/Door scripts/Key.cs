using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour, IInteractable
{
    public Interactor interact;
    public Locked lockedDoor;
    public BoxCollider col;
    public MeshRenderer mesh;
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
        StartCoroutine(PickUp());
    }

    IEnumerator PickUp()
    {
        FindObjectOfType<AudioManager>().Play("Pick up");
        dialogue.sentence = sentence;
        dialogue.StartDialogue();
        col.enabled = false;
        mesh.enabled = false;
        interact.hasKey = true;
        lockedDoor.unlock = true;
        yield return new WaitForSeconds(5.0f);
        Destroy(gameObject);
    }
}
