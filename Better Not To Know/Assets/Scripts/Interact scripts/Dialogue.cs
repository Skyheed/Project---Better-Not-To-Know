using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string sentence;
    public float textSpeed;
    public bool dialogueUp = false;
    public AudioManager sound;
    public Image image;

    public Interactor interact;

    // Start is called before the first frame update
    void Start()
    {
        gameObject.SetActive(false);
        textComponent.text = string.Empty;
        StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        if (!dialogueUp)
        {
            image.gameObject.SetActive(true);
        }
        else if (dialogueUp)
        {
            image.gameObject.SetActive(false);
        }
    }

    public void StartDialogue()
    {
        dialogueUp = true;
        gameObject.SetActive(true);
        StartCoroutine(TypeLine());
    }

    public void StopDialogue()
    {
        dialogueUp = false;
        gameObject.SetActive(false);
        StopCoroutine(TypeLine());
        textComponent.text = "";
    }

    public IEnumerator TypeLine()
    {
        interact.interactable = true;
        foreach (char c in sentence.ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
            sound.Play("Text typing");
        }
        yield return new WaitForSeconds(2.0f);
        interact.interactable = false;
        textComponent.text = "";
        gameObject.SetActive(false);
        dialogueUp = false;
    }
}
