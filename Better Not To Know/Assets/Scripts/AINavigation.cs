using SUPERCharacter;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using UnityEngine.SceneManagement;

public class AINavigation : MonoBehaviour
{
    [SerializeField] float destinationReachThresh = 4;
    GameObject target;
    public bool targetFound = false;
    public bool hiding = false;
    private bool leaveNibba = false;

    public float wanderRadius;
    public float wanderTimer;

    public GameObject deathCam;
    private GameObject playerCam;
    public GameObject deathScreen;

    private NavMeshAgent agent;
    private Animator ani;
    private AudioSource walkSound;
    public AudioSource musicSound;
    public AudioClip walkClip;
    public AudioClip musicClip;
    public AudioClip roarClip;
    private float timer;

    private Vector3 newPos;

    private Ray ray;
    private Ray ray2;
    private Ray ray3;
    private RaycastHit hit;
    private RaycastHit hit2;
    private RaycastHit hit3;
    public float maxDistance = 10f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        walkSound = GetComponent<AudioSource>();
        ani = GetComponent<Animator>();
        playerCam = GameObject.FindGameObjectWithTag("Main Camera");
        musicSound = GameObject.FindGameObjectWithTag("Music").GetComponent<AudioSource>();
        timer = wanderTimer;
        walkSound.clip = walkClip;
        musicSound.clip = musicClip;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        float distanceToTarget = Vector3.Distance(transform.position, newPos);

        ray = new Ray(transform.position, transform.forward);
        ray2 = new Ray(transform.position, transform.forward - transform.right);
        ray3 = new Ray(transform.position, transform.forward + transform.right);

        if (Physics.Raycast(ray, out hit, maxDistance) && hit.collider.gameObject.CompareTag("Player") && !hiding && !targetFound)
        {
            Debug.Log("Player found");
            targetFound = true;
            target = hit.collider.gameObject;
            walkSound.Play();
            musicSound.volume = 0.1f;
            musicSound.Play();
        }
        else if (Physics.Raycast(ray2, out hit2, maxDistance) && hit2.collider.gameObject.CompareTag("Player") && !hiding && !targetFound)
        {
            Debug.Log("Player found");
            targetFound = true;
            target = hit2.collider.gameObject;
            walkSound.Play();
            musicSound.volume = 0.1f;
            musicSound.Play();
        }
        else if (Physics.Raycast(ray3, out hit3, maxDistance) && hit3.collider.gameObject.CompareTag("Player") && !hiding && !targetFound)
        {
            Debug.Log("Player found");
            targetFound = true;
            target = hit3.collider.gameObject;
            walkSound.Play();
            musicSound.volume = 0.1f;
            musicSound.Play();
        }

        if (targetFound == true && hiding == false)
        {
            ani.SetBool("Walk", true);
            agent.destination = target.transform.position;
            hiding = target.GetComponent<SUPERCharacterAIO>().hiding;
        }
        else if (targetFound == false && hiding == false)
        {
            if (timer >= wanderTimer)
            {
                destinationReachThresh = 4;
                agent.speed = 3.5f;
                walkSound.Play();
                ani.SetBool("Walk", true);
                newPos = RandomNavSphere(transform.position, wanderRadius, -1);
                agent.SetDestination(newPos);
                timer = 0;
            }
            else if (distanceToTarget < destinationReachThresh)
            {
                agent.speed = 0;
                timer += Time.deltaTime * 3f;
                ani.SetBool("Walk", false);
                walkSound.Stop();
            }
        }
        else if(targetFound == true && hiding == true)
        {
            float distanceToTarget2 = Vector3.Distance(transform.position, target.transform.position);
            agent.destination = target.transform.position;
            destinationReachThresh = 6;
            if (distanceToTarget2 < destinationReachThresh)
            {
                if(leaveNibba == false)
                {
                    leaveNibba = true;
                    StartCoroutine(Leave());
                }
                agent.speed = 0;
                timer += Time.deltaTime * 3f;
                ani.SetBool("Walk", false);
                walkSound.Stop();
            }
        }
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;

        randDirection += origin;

        NavMeshHit navHit;
        NavMesh.SamplePosition(randDirection, out navHit, dist, layermask);
        return navHit.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            StartCoroutine(Death());
        }
    }

    public IEnumerator Death()
    {
        walkSound.Stop();
        yield return new WaitForSeconds(0.1f);
        walkSound.clip = roarClip;
        walkSound.Play();
        playerCam.SetActive(false);
        deathCam.SetActive(true);
        ani.SetBool("Attack", true);
        target.GetComponent<SUPERCharacterAIO>().enabled = false;
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(FadeAudioSource.StartFade(walkSound, 2f, 0f));
        deathScreen.SetActive(true);
        agent.speed = 0f;
        agent.updateRotation = false;
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Bane 2 Reloaded");
    }

    public IEnumerator Leave()
    {
        yield return new WaitForSeconds(3f);
        targetFound = false;
        hiding = false;
        leaveNibba = false;
        StartCoroutine(FadeAudioSource.StartFade(musicSound, 2f, 0f));
        yield return new WaitForSeconds(2f);
        musicSound.Stop();
    }
}
