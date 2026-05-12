using SUPERCharacter;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SafePuzzleStart : MonoBehaviour, IInteractable
{
    public GameObject cabinet, chair, hanger, bed, player;
    private Keypad keyPad;
    public SUPERCharacterAIO controller;
    public Image note, background;
    public Canvas num1, num2, num3, num4;
    public BoxCollider colBase, colCab, colBed, colChair, colHanger;

    public TextMeshProUGUI nr1, nr2, nr3, nr4;

    public bool noteUp = false;
    public bool puzzleStart = false;

    // Start is called before the first frame update
    void Start()
    {
        keyPad = GameObject.FindGameObjectWithTag("KeyPad").GetComponent<Keypad>();

        cabinet.GetComponent<TalkingToMyself>().enabled = false;
        chair.GetComponent<TalkingToMyself>().enabled = false;
        hanger.GetComponent<TalkingToMyself>().enabled = false;

        colCab.enabled = false;
        colBed.enabled = false;
        colChair.enabled = false;
        colHanger.enabled = false;

        cabinet.tag = "Untagged";
        bed.tag = "Untagged";
        chair.tag = "Untagged";
        hanger.tag = "Untagged";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact()
    {
        if (!noteUp && !puzzleStart)
        {
            puzzleStart = true;
            noteUp = true;
            FindObjectOfType<AudioManager>().Play("PaperUp");
            note.gameObject.SetActive(true);
            background.gameObject.SetActive(true);
            player.GetComponent<Rigidbody>().velocity = Vector3.zero;
            player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            num1.gameObject.SetActive(true);
            num2.gameObject.SetActive(true);
            num3.gameObject.SetActive(true);
            num4.gameObject.SetActive(true);
            colBase.enabled = false;
            colCab.enabled = true;
            colBed.enabled = true;
            colChair.enabled = true;
            colHanger.enabled = true;
            cabinet.GetComponent<TalkingToMyself>().enabled = true;
            chair.GetComponent<TalkingToMyself>().enabled = true;
            hanger.GetComponent<TalkingToMyself>().enabled = true;
            cabinet.tag = "Interactable";
            bed.tag = "Interactable";
            chair.tag = "Interactable";
            hanger.tag = "Interactable";
            nr1.text = keyPad.Num1;
            nr2.text = keyPad.Num2;
            nr3.text = keyPad.Num3;
            nr4.text = keyPad.Num4;
            controller.enabled = false;
        }
        else if (!noteUp && puzzleStart)
        {
            noteUp = true;
            FindObjectOfType<AudioManager>().Play("PaperUp");
            note.gameObject.SetActive(true);
            background.gameObject.SetActive(true);
            player.GetComponent<Rigidbody>().velocity = Vector3.zero;
            player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            controller.enabled = false;
        }
        else if (noteUp && puzzleStart)
        {
            noteUp = false;
            FindObjectOfType<AudioManager>().Play("PaperDown");
            note.gameObject.SetActive(false);
            background.gameObject.SetActive(false);
            controller.enabled = true;
        }
    }
}
