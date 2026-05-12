using SUPERCharacter;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class AIMove : MonoBehaviour
{
    [SerializeField] float destinationReachThresh = 2;
    public GameObject target;
    public GameObject endDestination;
    public Transform stopPos;
    public bool targetFound = false;

    public GameObject closet;

    private NavMeshAgent agent;

    private AudioSource sound;
    public AudioSource soundTwo;
    public AudioSource soundThree;
    public AudioClip clip;
    public AudioClip clipTwo;
    public AudioClip clipThree;
    public AudioClip clipFour;
    public Animator ani;

    public GameObject deathScreen;
    private GameObject player;
    public Transform startPos;
    public GameObject playerCam;
    public GameObject deathCam;
    public GameObject[] lightOnArray;
    public GameObject[] lightOffArray;
    public GameObject singleLight;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        ani = GetComponent<Animator>();
        sound = GetComponent<AudioSource>();
        StartCoroutine(Chase());
    }

    // Update is called once per frame
    void Update()
    {
        float distanceToTarget = Vector3.Distance(transform.position, stopPos.position);
        if(targetFound == true)
        {
            agent.destination = target.transform.position;
            if(closet.GetComponent<Hide>().hidden == true)
            {
                agent.destination = stopPos.position;
                if(distanceToTarget < destinationReachThresh)
                {
                    StartCoroutine(Stahp());
                    targetFound = false;
                }
            }
        }
    }

    public IEnumerator Chase()
    {
        yield return new WaitForSeconds(0.5f);
        soundThree.clip = clipFour;
        soundThree.volume = 0.1f;
        soundThree.Play();
        yield return new WaitForSeconds(1f);
        targetFound = true;
        ani.SetBool("Walk", true);
        sound.clip = clip;
        sound.loop = true;
        sound.Play();
        yield break;
    }

    public IEnumerator Stahp()
    {
        agent.speed = 0f;
        ani.SetBool("Walk", false);
        sound.Stop();
        agent.updateRotation = false;
        yield return new WaitForSeconds(1f);
        sound.loop = false;
        sound.clip = clipTwo;
        sound.Play();
        yield return new WaitForSeconds(5f);
        agent.speed = 6f;
        StartCoroutine(Leave());
    }

    public IEnumerator Leave()
    {
        sound.loop = true;
        sound.clip = clip;
        agent.updateRotation = true;
        agent.destination = endDestination.transform.position;
        ani.SetBool("Walk", true);
        sound.Play();
        StartCoroutine(FadeAudioSource.StartFade(soundThree, 2f, 0f));
        for (int i = 0; i < lightOnArray.Length; i++)
        {
            lightOnArray[i].SetActive(true);
            lightOffArray[i].SetActive(false);
        }
        singleLight.SetActive(false);
        yield return new WaitForSeconds(8f);
        Destroy(this.gameObject);
    }

    public IEnumerator Death()
    {
        soundTwo.clip = clipThree;
        soundTwo.Play();
        playerCam.SetActive(false);
        deathCam.SetActive(true);
        ani.SetBool("Attack", true);
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(FadeAudioSource.StartFade(soundTwo, 1f, 0f));
        deathScreen.SetActive(true);
        agent.speed = 0f; 
        agent.updateRotation = false;
        playerCam.SetActive(true);
        deathCam.SetActive(false);
        for (int i = 0; i < lightOnArray.Length; i++)
        {
            lightOnArray[i].SetActive(true);
            lightOffArray[i].SetActive(false);
        }
        singleLight.SetActive(false);
        yield return new WaitForSeconds(2f);
        soundTwo.Stop();
        soundThree.Stop();
        player.GetComponent<SUPERCharacterAIO>().enabled = true;
        player.transform.position = startPos.position;
        player.transform.rotation = startPos.rotation;
        yield return new WaitForSeconds(0.5f);
        deathScreen.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            StopAllCoroutines();
            sound.Stop();
            player = other.gameObject;
            player.GetComponent<SUPERCharacterAIO>().enabled = false;
            StartCoroutine(Death());
        }
    }
}
