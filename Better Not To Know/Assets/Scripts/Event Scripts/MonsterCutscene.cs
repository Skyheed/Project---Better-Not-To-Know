using SUPERCharacter;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MonsterCutscene : MonoBehaviour, IInteractable
{
    public GameObject cutsceneCam;
    public GameObject player;
    public GameObject playerCam;
    public GameObject monster;
    public GameObject monsterCutscene;

    public AudioSource sound;
    public AudioSource soundTwo;
    public AudioClip clip;
    public AudioClip clipTwo;

    public Animator aniMove;
    public Animator aniMonster;
    public Animator aniCam;

    public Keypad keyPad;

    public Transform spawnPoint;

    public string sentence;
    public GameObject dialogueBox;
    private Dialogue dialogueScript;

    public GameObject[] lightOnArray;
    public GameObject[] lightOffArray;
    public GameObject singleLight;
    public GameObject[] closetParts;
    public GameObject[] closetPartsTwo;

    public void Start()
    {
        dialogueScript = dialogueBox.GetComponent<Dialogue>();
    }

    public void Interact()
    {
        keyPad.hasHand = true;
        dialogueScript.sentence = sentence;
        dialogueScript.StartDialogue();
        StartCoroutine(CutScene());
    }

    public IEnumerator CutScene()
    {
        player.GetComponent<SUPERCharacterAIO>().enabled = false;
        cutsceneCam.SetActive(true);
        playerCam.GetComponent<Camera>().enabled = false;
        playerCam.GetComponent<AudioListener>().enabled = false;
        for (int i = 0; i < lightOnArray.Length; i++)
        {
            lightOnArray[i].SetActive(false);
            lightOffArray[i].SetActive(true);
        }
        singleLight.SetActive(true);
        for (int i = 0;i < closetParts.Length; i++)
        {
            closetParts[i].SetActive(true);
        }
        for (int i = 0; i < closetPartsTwo.Length; i++)
        {
            closetPartsTwo[i].SetActive(false);
        }
        yield return new WaitForSeconds(2f);
        sound.clip = clip;
        sound.Play();
        aniMove.SetBool("Begin", true);
        yield return new WaitForSeconds(0.5f);
        FindObjectOfType<AudioManager>().Play("Pick up");
        this.gameObject.GetComponent<MeshRenderer>().enabled = false;
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(0.7f);
        sound.Stop();
        yield return new WaitForSeconds(0.8f);
        aniMonster.SetBool("Begin", true);
        soundTwo.clip = clipTwo;
        soundTwo.Play();
        player.transform.position = spawnPoint.position;
        player.transform.rotation = spawnPoint.rotation;
        yield return new WaitForSeconds(1.8f);
        soundTwo.Stop();
        yield return new WaitForSeconds(1f);
        Destroy(monsterCutscene);
        player.GetComponent<SUPERCharacterAIO>().enabled = true;
        Destroy(cutsceneCam);
        playerCam.GetComponent<Camera>().enabled = true;
        playerCam.GetComponent<AudioListener>().enabled = true;
        playerCam.transform.rotation = Quaternion.identity;
        monster.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        Destroy(this.gameObject);
    }
}
