using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EventScript : MonoBehaviour
{
    public GameObject obj;

    public AudioSource sound;
    public AudioClip clip;

    private Animator anim;

    public float time = 3;

    private bool hasEntered = false;

    // Start is called before the first frame update
    void Start()
    {
        anim = obj.GetComponent<Animator>();
        sound = obj.GetComponent<AudioSource>();
        sound.clip = clip;
        hasEntered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && hasEntered == false)
        {
            hasEntered = true;
            StartCoroutine(Event());
        }
    }

    IEnumerator Event()
    {
        sound.Play();
        anim.SetBool("Begin", true);
        yield return new WaitForSeconds(time);
        sound.Stop();
        yield return new WaitForSeconds(0.5f);
        Destroy(this.gameObject);
    }

}
